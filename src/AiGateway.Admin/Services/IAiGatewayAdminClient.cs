namespace AiGateway.Admin.Services;

public interface IAiGatewayAdminClient
{
    Task<DashboardMetrics> GetDashboardMetricsAsync(CancellationToken cancellationToken = default);
    Task<DashboardDetailsResponse> GetDashboardDetailsAsync(string metric, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GatewayApiKeySummary>> GetGatewayApiKeysAsync(CancellationToken cancellationToken = default);
    Task<GatewayApiKeyCreated> CreateGatewayApiKeyAsync(string name, CancellationToken cancellationToken = default);
    Task RenameGatewayApiKeyAsync(Guid keyId, string name, CancellationToken cancellationToken = default);
    Task RevokeGatewayApiKeyAsync(Guid keyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlaygroundModel>> GetPlaygroundModelsAsync(CancellationToken cancellationToken = default);
    Task StreamPlaygroundAsync(
        string model,
        IReadOnlyList<PlaygroundChatMessage> messages,
        Func<string, Task> onDelta,
        CancellationToken cancellationToken = default);
    Task<CatalogSyncResult> SynchronizeCatalogAsync(CancellationToken cancellationToken = default);
    Task<OfferSyncResult> SynchronizeOffersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProviderCredentialStatus>> GetProviderCredentialsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountOfferSummary>> GetAccountOffersAsync(CancellationToken cancellationToken = default);
    Task<ModelsDevProviderPage> GetModelsDevProvidersAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ModelsDevProviderModel>> GetModelsDevProviderModelsAsync(string providerId, CancellationToken cancellationToken = default);
    Task<ModelsDevModelPage> GetModelsDevModelsAsync(string? query, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ModelsDevProviderReference>> GetModelsDevModelProvidersAsync(string modelId, CancellationToken cancellationToken = default);
    Task SetProviderEnabledAsync(string providerId, bool enabled, CancellationToken cancellationToken = default);
    Task SetAllProvidersEnabledAsync(bool enabled, CancellationToken cancellationToken = default);
    Task SetProviderCredentialAsync(string providerId, string apiKey, CancellationToken cancellationToken = default);
    Task RemoveProviderCredentialAsync(string providerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AccountUserSummary>> GetAccountUsersAsync(CancellationToken cancellationToken = default);
    Task ApproveAccountUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task RejectAccountUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExternalCatalogSourceStatus>> GetExternalCatalogSourcesAsync(
        CancellationToken cancellationToken = default);
    Task<ExternalCatalogSyncRunPage> GetExternalCatalogRunsAsync(
        string? sourceId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ExternalCatalogSyncRunDetails?> GetExternalCatalogRunAsync(
        Guid runId, CancellationToken cancellationToken = default);
    Task<CatalogInitializationStatus> GetCatalogInitializationStatusAsync(CancellationToken cancellationToken = default);
    Task<ExternalCatalogEnqueueResponse> EnqueueExternalCatalogSynchronizationAsync(
        string sourceId, CancellationToken cancellationToken = default);
}

public sealed record ModelSyncResult(
    int ProvidersProcessed,
    int ModelsDiscovered,
    int ModelsAdded,
    int ModelsReactivated,
    int ModelsMarkedUnavailable);

public sealed record CatalogSyncResult(
    ModelSyncResult Models,
    OfferSyncResult Offers);

public sealed record OfferSyncResult(
    int ProvidersProcessed,
    int OffersDiscovered,
    int OffersAdded,
    int OffersUpdated,
    int OffersMarkedUnavailable);

public sealed record ModelsDevProviderPage(IReadOnlyList<ModelsDevProviderSummary> Items, int Page, int PageSize, int TotalCount);
public sealed record ModelsDevProviderSummary(string ProviderId, string Name, int ModelCount, IReadOnlyList<ModelsDevProviderModel> Models);
public sealed record ModelsDevProviderModel(string ModelId, string Name);
public sealed record ModelsDevModelPage(IReadOnlyList<ModelsDevModelSummary> Items, int Page, int PageSize, int TotalCount);
public sealed record ModelsDevModelSummary(string ModelId, string Name, int ProviderCount, IReadOnlyList<ModelsDevProviderReference> Providers);
public sealed record ModelsDevProviderReference(string ProviderId, string Name);

public sealed record AccountOfferSummary(
    Guid Id,
    string ProviderId,
    string ProviderName,
    string ModelId,
    string CanonicalModelId,
    string ModelState,
    string Capabilities,
    string PricingClass,
    string AllowanceType,
    decimal? Price,
    string? PriceCurrency,
    string? PriceUnit,
    decimal? InputPrice,
    decimal? OutputPrice,
    decimal? CachedInputPrice,
    int? TrustScore,
    string? PeerId,
    string? NetworkId,
    string OfferState,
    DateTimeOffset DiscoveredAt,
    DateTimeOffset LastObservedAt,
    bool ProviderEnabled,
    bool AccountProviderEnabled,
    bool CredentialConfigured,
    string CredentialStatus,
    string HealthStatus,
    bool SetupReady);

public sealed record ProviderCredentialStatus(
    string Id,
    string Name,
    string? WebsiteUrl,
    bool Enabled,
    bool CredentialConfigured,
    string CredentialStatus = "Missing",
    string? ValidationMessage = null,
    DateTimeOffset? LastValidatedAt = null);

public sealed record ExternalCatalogSourceStatus(
    string SourceId,
    bool Enabled,
    Guid? ActiveSnapshotId,
    DateTimeOffset? ActiveSnapshotRetrievedAtUtc,
    DateTimeOffset? ActiveSnapshotImportedAtUtc,
    int? ActiveProviderCount,
    int? ActiveIndependentModelCount,
    int? ActiveProviderModelCount,
    DateTimeOffset? LastAttemptAtUtc,
    DateTimeOffset? LastSuccessAtUtc,
    string? LastError,
    Guid? LatestRunId,
    string? LatestRunStatus,
    DateTimeOffset? LatestRunStartedAtUtc,
    DateTimeOffset? LatestRunCompletedAtUtc,
    Guid? LatestRunPreservedSnapshotId,
    Guid? LatestRunPublishedSnapshotId,
    string? LatestRunFailureCode,
    string? LatestRunFailureMessage);

public sealed record ExternalCatalogSyncRunSummary(
    Guid Id,
    string SourceId,
    string Status,
    long FencingToken,
    DateTimeOffset QueuedAtUtc,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    Guid? PublishedSnapshotId,
    int ProviderCount,
    int IndependentModelCount,
    int ProviderModelCount,
    int RetryCount,
    string? FailureCode);

public sealed record ExternalCatalogSyncRunDetails(
    Guid Id,
    string SourceId,
    string Status,
    long FencingToken,
    DateTimeOffset QueuedAtUtc,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    string? SourceSha256,
    Guid? PublishedSnapshotId,
    Guid? PreservedSnapshotId,
    int ProviderCount,
    int IndependentModelCount,
    int ProviderModelCount,
    int RetryCount,
    string? FailureCode,
    string? FailureMessage);

public sealed record ExternalCatalogSyncRunPage(
    IReadOnlyList<ExternalCatalogSyncRunSummary> Items,
    int Page,
    int PageSize,
    int TotalCount);

public sealed record CatalogInitializationStatus(string Status)
{
    public bool IsReady => string.Equals(Status, "ready", StringComparison.OrdinalIgnoreCase);
}

public sealed record ExternalCatalogEnqueueResponse(
    Guid RunId,
    string Status,
    string StatusUrl);

public sealed record DashboardMetrics(
    int PublicProvidersCount,
    int PublicModelsCount,
    int OperationalProvidersCount,
    int OperationalModelsCount,
    int InvalidProviderKeysCount);

public sealed record DashboardDetailItem(
    string Title,
    string? Subtitle,
    string? Status,
    string? Description);

public sealed record DashboardDetailsResponse(
    IReadOnlyList<DashboardDetailItem> Items,
    int TotalCount);

public sealed record GatewayApiKeySummary(
    Guid Id,
    string Name,
    string KeyPrefix,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastUsedAt,
    DateTimeOffset? RevokedAt);

public sealed record GatewayApiKeyCreated(
    Guid Id,
    string Name,
    string KeyPrefix,
    string ApiKey,
    DateTimeOffset CreatedAt);

public sealed record PlaygroundModel(string Id, string OwnedBy);
public sealed record PlaygroundChatMessage(string Role, string Content);

public sealed record AccountUserSummary(
    Guid Id,
    string Email,
    string DisplayName,
    bool IsAdmin,
    bool IsActive,
    string ApprovalStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastLoginAt);

public sealed record AccountUsersResponse(IReadOnlyList<AccountUserSummary> Users);
