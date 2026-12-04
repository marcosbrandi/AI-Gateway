namespace AiGateway.Infrastructure.Persistence.ExternalCatalog;

public enum ExternalCatalogSnapshotStatus
{
    Staging,
    Published,
    Failed,
    Cancelled
}

public enum ExternalCatalogSyncRunStatus
{
    Pending,
    Running,
    Succeeded,
    Failed,
    Cancelled
}

/// <summary>Configuration and active-snapshot pointer for one external source.</summary>
public sealed class ExternalCatalogSource
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string RequestedUrl { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public int StaleAfterSeconds { get; set; } = 604800;
    public Guid? ActiveSnapshotId { get; set; }
    public DateTimeOffset? LastAttemptAtUtc { get; set; }
    public DateTimeOffset? LastSuccessAtUtc { get; set; }
    public string? LastError { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}

/// <summary>Immutable provenance and validation result for one source snapshot.</summary>
public sealed class ExternalCatalogSnapshot
{
    public Guid Id { get; set; }
    public string SourceId { get; set; } = string.Empty;
    public Guid? SyncRunId { get; set; }
    public ExternalCatalogSnapshotStatus Status { get; set; }
    public string ManifestVersion { get; set; } = string.Empty;
    public string SourceContractVersion { get; set; } = string.Empty;
    public DateTimeOffset SourceRetrievedAtUtc { get; set; }
    public DateTimeOffset ImportedAtUtc { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public string SourceSha256 { get; set; } = string.Empty;
    public string PayloadSha256 { get; set; } = string.Empty;
    public int ProviderCount { get; set; }
    public int IndependentModelCount { get; set; }
    public int ProviderModelCount { get; set; }
    public string? ValidationSummaryJson { get; set; }
    public string? FailureCode { get; set; }
    public string? FailureMessage { get; set; }
}

/// <summary>Durable execution history; separate from current source availability.</summary>
public sealed class ExternalCatalogSyncRun
{
    public Guid Id { get; set; }
    public string SourceId { get; set; } = string.Empty;
    public ExternalCatalogSyncRunStatus Status { get; set; }
    public long FencingToken { get; set; }
    public DateTimeOffset QueuedAtUtc { get; set; }
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? SourceSha256 { get; set; }
    public Guid? PublishedSnapshotId { get; set; }
    public Guid? PreservedSnapshotId { get; set; }
    public int ProviderCount { get; set; }
    public int IndependentModelCount { get; set; }
    public int ProviderModelCount { get; set; }
    public int RetryCount { get; set; }
    public string? FailureCode { get; set; }
    public string? FailureMessage { get; set; }
}

/// <summary>Cross-replica lease with a monotonically increasing fencing token.</summary>
public sealed class ExternalCatalogSyncLease
{
    public string SourceId { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public long FencingToken { get; set; }
    public DateTimeOffset AcquiredAtUtc { get; set; }
    public DateTimeOffset RenewedAtUtc { get; set; }
}

/// <summary>Provider identity scoped to a source snapshot, never an operational Provider.</summary>
public sealed class ExternalCatalogProvider
{
    public Guid SnapshotId { get; set; }
    public string ExternalProviderId { get; set; } = string.Empty;
    public string? Name { get; set; }
    /// <summary>Allowlisted source metadata projection; never the raw source payload.</summary>
    public string? MetadataJson { get; set; }
}

/// <summary>Provider-independent model identity scoped to a source snapshot.</summary>
public sealed class ExternalCatalogIndependentModel
{
    public Guid SnapshotId { get; set; }
    public string ExternalModelId { get; set; } = string.Empty;
    public string? Name { get; set; }
    /// <summary>Allowlisted source metadata projection; never the raw source payload.</summary>
    public string? MetadataJson { get; set; }
}

/// <summary>Provider-specific source model identity; canonical references may be unresolved.</summary>
public sealed class ExternalCatalogProviderModel
{
    public Guid SnapshotId { get; set; }
    public string ExternalProviderId { get; set; } = string.Empty;
    public string ExternalModelId { get; set; } = string.Empty;
    public string? CanonicalModelId { get; set; }
    /// <summary>Allowlisted source metadata projection; never the raw source payload.</summary>
    public string? MetadataJson { get; set; }
}
