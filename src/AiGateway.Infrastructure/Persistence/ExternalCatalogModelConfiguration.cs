using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence;

internal static class ExternalCatalogModelConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExternalCatalogSource>(entity =>
        {
            entity.ToTable("external_catalog_sources");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasMaxLength(100);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.RequestedUrl).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.Enabled).IsRequired();
            entity.Property(x => x.StaleAfterSeconds).IsRequired();
            entity.Property(x => x.LastError).HasMaxLength(2000);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => new { x.Id, x.ActiveSnapshotId })
                .HasPrincipalKey(x => new { x.SourceId, x.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExternalCatalogSnapshot>(entity =>
        {
            entity.ToTable("external_catalog_snapshots");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SourceId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SyncRunId);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.ManifestVersion).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SourceContractVersion).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SourceRetrievedAtUtc).IsRequired();
            entity.Property(x => x.ImportedAtUtc).IsRequired();
            entity.Property(x => x.SourceSha256).HasMaxLength(64).IsRequired();
            entity.Property(x => x.PayloadSha256).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ValidationSummaryJson).HasColumnType("jsonb");
            entity.Property(x => x.FailureCode).HasMaxLength(100);
            entity.Property(x => x.FailureMessage).HasMaxLength(2000);
            entity.HasAlternateKey(x => new { x.SourceId, x.Id });
            entity.HasIndex(x => new { x.SourceId, x.PublishedAtUtc });
            entity.HasIndex(x => x.SyncRunId).IsUnique();
            entity.HasOne<ExternalCatalogSource>()
                .WithMany()
                .HasForeignKey(x => x.SourceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExternalCatalogSyncRun>(entity =>
        {
            entity.ToTable("external_catalog_sync_runs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SourceId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.FencingToken).IsRequired();
            entity.Property(x => x.QueuedAtUtc).IsRequired();
            entity.Property(x => x.StartedAtUtc);
            entity.Property(x => x.SourceSha256).HasMaxLength(64);
            entity.Property(x => x.FailureCode).HasMaxLength(100);
            entity.Property(x => x.FailureMessage).HasMaxLength(2000);
            entity.HasIndex(x => new { x.SourceId, x.QueuedAtUtc });
            entity.HasIndex(x => new { x.Status, x.QueuedAtUtc });
            entity.HasIndex(x => new { x.SourceId, x.PublishedSnapshotId });
            entity.HasIndex(x => new { x.SourceId, x.PreservedSnapshotId });
            entity.HasOne<ExternalCatalogSource>()
                .WithMany()
                .HasForeignKey(x => x.SourceId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => new { x.SourceId, x.PublishedSnapshotId })
                .HasPrincipalKey(x => new { x.SourceId, x.Id })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => new { x.SourceId, x.PreservedSnapshotId })
                .HasPrincipalKey(x => new { x.SourceId, x.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExternalCatalogSyncLease>(entity =>
        {
            entity.ToTable("external_catalog_sync_leases");
            entity.HasKey(x => x.SourceId);
            entity.Property(x => x.SourceId).HasMaxLength(100);
            entity.Property(x => x.OwnerId).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ExpiresAtUtc).IsRequired();
            entity.Property(x => x.FencingToken).IsRequired();
            entity.Property(x => x.AcquiredAtUtc).IsRequired();
            entity.Property(x => x.RenewedAtUtc).IsRequired();
            entity.HasIndex(x => x.ExpiresAtUtc);
            entity.HasOne<ExternalCatalogSource>()
                .WithMany()
                .HasForeignKey(x => x.SourceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExternalCatalogProvider>(entity =>
        {
            entity.ToTable("external_catalog_providers");
            entity.HasKey(x => new { x.SnapshotId, x.ExternalProviderId });
            entity.Property(x => x.ExternalProviderId).HasMaxLength(200);
            entity.Property(x => x.Name).HasMaxLength(300);
            entity.Property(x => x.MetadataJson).HasColumnType("jsonb");
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => x.SnapshotId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExternalCatalogIndependentModel>(entity =>
        {
            entity.ToTable("external_catalog_independent_models");
            entity.HasKey(x => new { x.SnapshotId, x.ExternalModelId });
            entity.Property(x => x.ExternalModelId).HasMaxLength(300);
            entity.Property(x => x.Name).HasMaxLength(300);
            entity.Property(x => x.MetadataJson).HasColumnType("jsonb");
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => x.SnapshotId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExternalCatalogProviderModel>(entity =>
        {
            entity.ToTable("external_catalog_provider_models");
            entity.HasKey(x => new { x.SnapshotId, x.ExternalProviderId, x.ExternalModelId });
            entity.Property(x => x.ExternalProviderId).HasMaxLength(200);
            entity.Property(x => x.ExternalModelId).HasMaxLength(300);
            entity.Property(x => x.CanonicalModelId).HasMaxLength(300);
            entity.Property(x => x.MetadataJson).HasColumnType("jsonb");
            entity.HasIndex(x => new { x.SnapshotId, x.CanonicalModelId });
            entity.HasOne<ExternalCatalogSnapshot>()
                .WithMany()
                .HasForeignKey(x => x.SnapshotId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<ExternalCatalogProvider>()
                .WithMany()
                .HasForeignKey(x => new { x.SnapshotId, x.ExternalProviderId })
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
