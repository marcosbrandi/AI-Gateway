using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261127_AddExternalCatalogPersistence")]
public partial class AddExternalCatalogPersistence : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "external_catalog_sources",
            columns: table => new
            {
                Id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                RequestedUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                Enabled = table.Column<bool>(type: "boolean", nullable: false),
                StaleAfterSeconds = table.Column<int>(type: "integer", nullable: false),
                ActiveSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                LastAttemptAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastSuccessAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_external_catalog_sources", x => x.Id));

        migrationBuilder.CreateTable(
            name: "external_catalog_snapshots",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                SyncRunId = table.Column<Guid>(type: "uuid", nullable: true),
                Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                ManifestVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                SourceContractVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                SourceRetrievedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ImportedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                PublishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                SourceSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                PayloadSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ProviderCount = table.Column<int>(type: "integer", nullable: false),
                IndependentModelCount = table.Column<int>(type: "integer", nullable: false),
                ProviderModelCount = table.Column<int>(type: "integer", nullable: false),
                ValidationSummaryJson = table.Column<string>(type: "jsonb", nullable: true),
                FailureCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                FailureMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_snapshots", x => x.Id);
                table.ForeignKey(
                    name: "FK_ec_snap_source",
                    column: x => x.SourceId,
                    principalTable: "external_catalog_sources",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.UniqueConstraint(
                    name: "AK_external_catalog_snapshots_SourceId_Id",
                    columns: x => new { x.SourceId, x.Id });
            });

        migrationBuilder.CreateTable(
            name: "external_catalog_sync_runs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                FencingToken = table.Column<long>(type: "bigint", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                SourceSha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                PublishedSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                PreservedSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                ProviderCount = table.Column<int>(type: "integer", nullable: false),
                IndependentModelCount = table.Column<int>(type: "integer", nullable: false),
                ProviderModelCount = table.Column<int>(type: "integer", nullable: false),
                RetryCount = table.Column<int>(type: "integer", nullable: false),
                FailureCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                FailureMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_sync_runs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ec_runs_source",
                    column: x => x.SourceId,
                    principalTable: "external_catalog_sources",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ec_runs_published_snapshot",
                    columns: x => new { x.SourceId, x.PublishedSnapshotId },
                    principalTable: "external_catalog_snapshots",
                    principalColumns: new[] { "SourceId", "Id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ec_runs_preserved_snapshot",
                    columns: x => new { x.SourceId, x.PreservedSnapshotId },
                    principalTable: "external_catalog_snapshots",
                    principalColumns: new[] { "SourceId", "Id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "external_catalog_sync_leases",
            columns: table => new
            {
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                OwnerId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                FencingToken = table.Column<long>(type: "bigint", nullable: false),
                AcquiredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                RenewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_sync_leases", x => x.SourceId);
                table.ForeignKey(
                    name: "FK_ec_lease_source",
                    column: x => x.SourceId,
                    principalTable: "external_catalog_sources",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "external_catalog_providers",
            columns: table => new
            {
                SnapshotId = table.Column<Guid>(type: "uuid", nullable: false),
                ExternalProviderId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_providers", x => new { x.SnapshotId, x.ExternalProviderId });
                table.ForeignKey(
                    name: "FK_ec_provider_snapshot",
                    column: x => x.SnapshotId,
                    principalTable: "external_catalog_snapshots",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "external_catalog_independent_models",
            columns: table => new
            {
                SnapshotId = table.Column<Guid>(type: "uuid", nullable: false),
                ExternalModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_independent_models", x => new { x.SnapshotId, x.ExternalModelId });
                table.ForeignKey(
                    name: "FK_ec_independent_snapshot",
                    column: x => x.SnapshotId,
                    principalTable: "external_catalog_snapshots",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "external_catalog_provider_models",
            columns: table => new
            {
                SnapshotId = table.Column<Guid>(type: "uuid", nullable: false),
                ExternalProviderId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ExternalModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                CanonicalModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_catalog_provider_models", x => new { x.SnapshotId, x.ExternalProviderId, x.ExternalModelId });
                table.ForeignKey(
                    name: "FK_ec_provider_model_snapshot",
                    column: x => x.SnapshotId,
                    principalTable: "external_catalog_snapshots",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ec_provider_model_provider",
                    columns: x => new { x.SnapshotId, x.ExternalProviderId },
                    principalTable: "external_catalog_providers",
                    principalColumns: new[] { "SnapshotId", "ExternalProviderId" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_snapshots_SyncRunId",
            table: "external_catalog_snapshots",
            column: "SyncRunId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_snapshots_SourceId_PublishedAtUtc",
            table: "external_catalog_snapshots",
            columns: new[] { "SourceId", "PublishedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_SourceId_Status_CreatedAtUtc",
            table: "external_catalog_sync_runs",
            columns: new[] { "SourceId", "Status", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_SourceId_PublishedSnapshotId",
            table: "external_catalog_sync_runs",
            columns: new[] { "SourceId", "PublishedSnapshotId" });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_runs_SourceId_PreservedSnapshotId",
            table: "external_catalog_sync_runs",
            columns: new[] { "SourceId", "PreservedSnapshotId" });

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_sync_leases_ExpiresAtUtc",
            table: "external_catalog_sync_leases",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_external_catalog_provider_models_SnapshotId_CanonicalModelId",
            table: "external_catalog_provider_models",
            columns: new[] { "SnapshotId", "CanonicalModelId" });

        migrationBuilder.AddForeignKey(
            name: "FK_ec_source_active_snapshot",
            table: "external_catalog_sources",
            columns: new[] { "Id", "ActiveSnapshotId" },
            principalTable: "external_catalog_snapshots",
            principalColumns: new[] { "SourceId", "Id" },
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ec_source_active_snapshot",
            table: "external_catalog_sources");

        migrationBuilder.DropTable(name: "external_catalog_sync_runs");
        migrationBuilder.DropTable(name: "external_catalog_sync_leases");
        migrationBuilder.DropTable(name: "external_catalog_provider_models");
        migrationBuilder.DropTable(name: "external_catalog_independent_models");
        migrationBuilder.DropTable(name: "external_catalog_providers");
        migrationBuilder.DropTable(name: "external_catalog_snapshots");
        migrationBuilder.DropTable(name: "external_catalog_sources");
    }
}
