namespace AiGateway.Application.Catalog;

/// <summary>
/// Executes one source synchronization under a PostgreSQL lease. Source loading
/// is supplied by the caller so deployment bootstrap and Admin refresh can share
/// the same fenced parse/stage/publish lifecycle.
/// </summary>
public sealed class ExternalCatalogSynchronizationService(
    IExternalCatalogLeaseStore leaseStore,
    IExternalCatalogSyncRunStore runStore,
    IExternalCatalogSnapshotStore snapshotStore,
    IEnumerable<IExternalCatalogSourceParser> sourceParsers)
    : IExternalCatalogSynchronizationService
{
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(10);
    private readonly IReadOnlyDictionary<string, IExternalCatalogSourceParser> parsers =
        BuildParserRegistry(sourceParsers);

    public async Task<ExternalCatalogSynchronizationResult> SynchronizeAsync(
        string sourceId,
        string ownerId,
        Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
        ArgumentNullException.ThrowIfNull(loadSourceAsync);

        if (!parsers.TryGetValue(sourceId, out var parser))
            throw new InvalidOperationException($"No external catalog parser is registered for source '{sourceId}'.");

        var lease = await leaseStore.TryAcquireAsync(
            sourceId,
            ownerId,
            LeaseDuration,
            cancellationToken);
        if (lease is null)
            return new ExternalCatalogSynchronizationResult(
                ExternalCatalogSynchronizationStatus.AlreadyRunning);

        try
        {
            var runId = await runStore.TryStartAsync(lease, cancellationToken);
            if (runId is null)
                return new ExternalCatalogSynchronizationResult(
                    ExternalCatalogSynchronizationStatus.AlreadyRunning);

            return await ExecuteClaimedAsync(lease, runId.Value, parser, loadSourceAsync, cancellationToken);
        }
        finally
        {
            await ReleaseLeaseAsync(lease);
        }
    }

    /// <summary>
    /// Executes a run that was already claimed from the durable queue. The
    /// worker must acquire the source lease and claim the run before calling.
    /// This method owns release of the supplied lease, just like
    /// <see cref="SynchronizeAsync"/>.
    /// </summary>
    public async Task<ExternalCatalogSynchronizationResult> SynchronizeClaimedAsync(
        ExternalCatalogLease lease,
        Guid runId,
        Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lease);
        if (runId == Guid.Empty)
            throw new ArgumentException("Run ID cannot be empty.", nameof(runId));
        ArgumentNullException.ThrowIfNull(loadSourceAsync);

        if (!parsers.TryGetValue(lease.SourceId, out var parser))
            throw new InvalidOperationException($"No external catalog parser is registered for source '{lease.SourceId}'.");

        try
        {
            return await ExecuteClaimedAsync(lease, runId, parser, loadSourceAsync, cancellationToken);
        }
        finally
        {
            await ReleaseLeaseAsync(lease);
        }
    }

    private async Task<ExternalCatalogSynchronizationResult> ExecuteClaimedAsync(
        ExternalCatalogLease lease,
        Guid runId,
        IExternalCatalogSourceParser parser,
        Func<CancellationToken, Task<ExternalCatalogSourceDocument>> loadSourceAsync,
        CancellationToken cancellationToken)
    {
        ExternalCatalogSnapshotImport? import = null;
        ExternalCatalogSnapshotImport? import = null;
        var retryCount = 0;

        try
        {
            var sourceDocument = await loadSourceAsync(cancellationToken);
            if (sourceDocument.RetryCount < 0)
                throw new FormatException("Source retry count cannot be negative.");
            retryCount = sourceDocument.RetryCount;

            import = parser.Parse(sourceDocument.Payload, sourceDocument.Manifest);
            var snapshotId = await snapshotStore.TryStageAsync(
                lease,
                runId.Value,
                import,
                cancellationToken);

            if (snapshotId is null)
                throw new ExternalCatalogSynchronizationException(
                    "LeaseLost",
                    "The source lease was no longer current when the snapshot was staged.");

            if (!await snapshotStore.TryPublishAsync(
                    lease,
                    runId.Value,
                    snapshotId.Value,
                    cancellationToken))
                throw new ExternalCatalogSynchronizationException(
                    "PublicationRejected",
                    "The staged snapshot could not be published because a publication guard failed.");

            return new ExternalCatalogSynchronizationResult(
                ExternalCatalogSynchronizationStatus.Succeeded,
                runId,
                snapshotId,
                RetryCount: retryCount);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await TryCompleteAsync(
                lease,
                runId,
                ExternalCatalogRunOutcome.Cancelled,
                import,
                retryCount,
                "Cancelled",
                "Synchronization was cancelled.");

            return new ExternalCatalogSynchronizationResult(
                ExternalCatalogSynchronizationStatus.Cancelled,
                runId,
                FailureCode: "Cancelled",
                FailureMessage: "Synchronization was cancelled.",
                RetryCount: retryCount);
        }
        catch (Exception exception)
        {
            var failureCode = exception switch
            {
                ExternalCatalogSynchronizationException synchronizationException =>
                    synchronizationException.FailureCode,
                FormatException or ArgumentException => "InvalidSourcePayload",
                HttpRequestException or TimeoutException => "SourceUnavailable",
                _ => "SynchronizationFailed"
            };

            await TryCompleteAsync(
                lease,
                runId,
                ExternalCatalogRunOutcome.Failed,
                import,
                retryCount,
                failureCode,
                LimitFailureMessage(exception.Message));

            return new ExternalCatalogSynchronizationResult(
                ExternalCatalogSynchronizationStatus.Failed,
                runId,
                FailureCode: failureCode,
                FailureMessage: LimitFailureMessage(exception.Message),
                RetryCount: retryCount);
        }
    }

    private async Task ReleaseLeaseAsync(ExternalCatalogLease lease)
    {
        try
        {
            await leaseStore.TryReleaseAsync(lease, CancellationToken.None);
        }
        catch
        {
            // The lease has a database expiry; a release failure must not
            // hide the durable run outcome or permit an unfenced publication.
        }
    }

    private async Task TryCompleteAsync(
        ExternalCatalogLease lease,
        Guid? runId,
        ExternalCatalogRunOutcome outcome,
        ExternalCatalogSnapshotImport? import,
        int retryCount,
        string failureCode,
        string failureMessage)
    {
        if (runId is null)
            return;

        try
        {
            await runStore.TryCompleteAsync(
                lease,
                runId.Value,
                outcome,
                import?.SourceSha256,
                import?.Providers.Count ?? 0,
                import?.IndependentModels.Count ?? 0,
                import?.ProviderModels.Count ?? 0,
                retryCount,
                failureCode,
                failureMessage,
                CancellationToken.None);
        }
        catch
        {
            // A database outage or lease takeover can prevent failure recording.
            // Recovery closes interrupted runs; this path must not mask the cause.
        }
    }

    private static IReadOnlyDictionary<string, IExternalCatalogSourceParser> BuildParserRegistry(
        IEnumerable<IExternalCatalogSourceParser> sourceParsers)
    {
        ArgumentNullException.ThrowIfNull(sourceParsers);
        var registry = new Dictionary<string, IExternalCatalogSourceParser>(StringComparer.Ordinal);
        foreach (var parser in sourceParsers)
        {
            ArgumentNullException.ThrowIfNull(parser);
            if (string.IsNullOrWhiteSpace(parser.SourceId))
                throw new InvalidOperationException("External catalog parser source ID is required.");
            if (!registry.TryAdd(parser.SourceId, parser))
                throw new InvalidOperationException(
                    $"More than one external catalog parser is registered for source '{parser.SourceId}'.");
        }

        return registry;
    }

    private static string LimitFailureMessage(string message) =>
        message.Length <= 2000 ? message : message[..2000];
}

public sealed class ExternalCatalogSynchronizationException(
    string failureCode,
    string message) : Exception(message)
{
    public string FailureCode { get; } = failureCode;
}
