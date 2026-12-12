using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
[Migration("20261001_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "provider_health",
            columns: table => new
            {
                ProviderId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                ConsecutiveFailures = table.Column<int>(type: "integer", nullable: false),
                LastFailureAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastSuccessAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CooldownUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_provider_health", x => x.ProviderId));

        migrationBuilder.CreateTable(
            name: "providers",
            columns: table => new
            {
                Id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Protocol = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                BaseUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CredentialReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                ModelsPath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                ChatCompletionsPath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                ResponsesPath = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                VendorHint = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Enabled = table.Column<bool>(type: "boolean", nullable: false),
                AutoCandidate = table.Column<bool>(type: "boolean", nullable: false),
                AllowPaidFallback = table.Column<bool>(type: "boolean", nullable: false),
                DiscoveryEnabled = table.Column<bool>(type: "boolean", nullable: false),
                DiscoveryMode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                CapabilityHints = table.Column<int>(type: "integer", nullable: false),
                PricingClassHint = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                AllowanceTypeHint = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_providers", x => x.Id));

        migrationBuilder.CreateTable(
            name: "discovered_models",
            columns: table => new
            {
                ProviderId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                VendorId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CanonicalModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                DiscoveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                State = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Capabilities = table.Column<int>(type: "integer", nullable: false),
                PricingClass = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                AllowanceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                HasDiscoveryMetadata = table.Column<bool>(type: "boolean", nullable: false),
                SupportedExecutionProtocols = table.Column<int>(type: "integer", nullable: false),
                HasExecutionProtocolMetadata = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_discovered_models", x => new { x.ProviderId, x.ModelId }));

        migrationBuilder.CreateTable(
            name: "provider_offers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProviderId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                PeerId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                NetworkId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                PricingClass = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                AllowanceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Price = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                PriceCurrency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                PriceUnit = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                TrustScore = table.Column<int>(type: "integer", nullable: true),
                InputPrice = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                OutputPrice = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                CachedInputPrice = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: true),
                DiscoveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastObservedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                State = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_provider_offers", x => x.Id));

        migrationBuilder.CreateTable(
            name: "quota_observations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProviderId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ModelId = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                Scope = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Limit = table.Column<long>(type: "bigint", nullable: true),
                Remaining = table.Column<long>(type: "bigint", nullable: true),
                Used = table.Column<long>(type: "bigint", nullable: true),
                ResetAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Window = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                ObservedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Confidence = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Source = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_quota_observations", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_provider_offers_ProviderId_ModelId",
            table: "provider_offers",
            columns: new[] { "ProviderId", "ModelId" });

        migrationBuilder.CreateIndex(
            name: "IX_quota_observations_ProviderId_ModelId_Scope_Unit_ObservedAt",
            table: "quota_observations",
            columns: new[] { "ProviderId", "ModelId", "Scope", "Unit", "ObservedAt" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "provider_offers");
        migrationBuilder.DropTable(name: "quota_observations");
        migrationBuilder.DropTable(name: "discovered_models");
        migrationBuilder.DropTable(name: "provider_health");
        migrationBuilder.DropTable(name: "providers");
    }
}
