using System;
using AiGateway.Domain.Health;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Quota;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace AiGateway.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AiGatewayDbContext))]
partial class AiGatewayDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.4")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity<AdminUser>(b =>
        {
            b.Property<Guid>("Id");
            b.Property<string>("Email").HasMaxLength(320);
            b.Property<string>("DisplayName").HasMaxLength(200);
            b.Property<string>("ExternalProvider").HasMaxLength(50);
            b.Property<string>("ExternalSubject").HasMaxLength(300);
            b.Property<bool>("IsActive");
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<DateTimeOffset>("LastLoginAt");
            b.HasKey("Id");
            b.HasIndex("Email");
            b.HasIndex("ExternalProvider", "ExternalSubject").IsUnique();
            b.ToTable("admin_users");
        });

        modelBuilder.Entity<GatewayApiKey>(b =>
        {
            b.Property<Guid>("Id");
            b.Property<string>("Name").HasMaxLength(200);
            b.Property<string>("KeyPrefix").HasMaxLength(32);
            b.Property<string>("KeyHash").HasMaxLength(64);
            b.Property<bool>("IsActive");
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<DateTimeOffset?>("LastUsedAt");
            b.Property<DateTimeOffset?>("RevokedAt");
            b.HasKey("Id");
            b.HasIndex("KeyHash").IsUnique();
            b.HasIndex("KeyPrefix");
            b.ToTable("gateway_api_keys");
        });

        modelBuilder.Entity<ProviderCredential>(b =>
        {
            b.Property<string>("ProviderId").HasMaxLength(100);
            b.Property<string>("EncryptedSecret").HasMaxLength(4096);
            b.Property<bool>("IsActive");
            b.Property<DateTimeOffset>("CreatedAt");
            b.Property<DateTimeOffset>("UpdatedAt");
            b.HasKey("ProviderId");
            b.HasOne("AiGateway.Domain.Providers.Provider", null)
                .WithMany()
                .HasForeignKey("ProviderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.ToTable("provider_credentials");
        });

        modelBuilder.Entity<ProviderHealth>(b =>
        {
            b.Property<string>("ProviderId").HasMaxLength(100);
            b.Property<int>("ConsecutiveFailures");
            b.Property<DateTimeOffset?>("CooldownUntil");
            b.Property<DateTimeOffset?>("LastFailureAt");
            b.Property<DateTimeOffset?>("LastSuccessAt");
            b.Property<string>("LastError").HasMaxLength(1000);
            b.Property<string>("Status").HasMaxLength(50);
            b.HasKey("ProviderId");
            b.ToTable("provider_health");
        });

        modelBuilder.Entity<Provider>(b =>
        {
            b.Property<string>("Id").HasMaxLength(100);
            b.Property<string>("Name").HasMaxLength(200);
            b.Property<string>("Category").HasMaxLength(50);
            b.Property<string>("Protocol").HasMaxLength(50);
            b.Property<string>("BaseUrl").HasMaxLength(500);
            b.Property<string>("CredentialReference").HasMaxLength(200);
            b.Property<string>("ModelsPath").HasMaxLength(300);
            b.Property<string>("ChatCompletionsPath").HasMaxLength(300);
            b.Property<string>("ResponsesPath").HasMaxLength(300);
            b.Property<string>("VendorHint").HasMaxLength(100);
            b.Property<bool>("Enabled");
            b.Property<bool>("AutoCandidate");
            b.Property<bool>("AllowPaidFallback");
            b.Property<bool>("DiscoveryEnabled");
            b.Property<string>("DiscoveryMode").HasMaxLength(50);
            b.Property<int>("CapabilityHints");
            b.Property<string>("PricingClassHint").HasMaxLength(50);
            b.Property<string>("AllowanceTypeHint").HasMaxLength(50);
            b.HasKey("Id");
            b.ToTable("providers");
        });

        modelBuilder.Entity<DiscoveredModel>(b =>
        {
            b.Property<string>("ProviderId").HasMaxLength(100);
            b.Property<string>("ModelId").HasMaxLength(300);
            b.Property<string>("VendorId").HasMaxLength(100);
            b.Property<string>("CanonicalModelId").HasMaxLength(300);
            b.Property<DateTimeOffset>("DiscoveredAt");
            b.Property<string>("State").HasMaxLength(50);
            b.Property<int>("Capabilities");
            b.Property<string>("PricingClass").HasMaxLength(50);
            b.Property<string>("AllowanceType").HasMaxLength(50);
            b.Property<bool>("HasDiscoveryMetadata");
            b.Property<int>("SupportedExecutionProtocols");
            b.Property<bool>("HasExecutionProtocolMetadata");
            b.HasKey("ProviderId", "ModelId");
            b.ToTable("discovered_models");
        });

        modelBuilder.Entity<ProviderOffer>(b =>
        {
            b.Property<Guid>("Id");
            b.Property<string>("ProviderId").HasMaxLength(100);
            b.Property<string>("ModelId").HasMaxLength(300);
            b.Property<string>("PeerId").HasMaxLength(300);
            b.Property<string>("NetworkId").HasMaxLength(200);
            b.Property<string>("PricingClass").HasMaxLength(50);
            b.Property<string>("AllowanceType").HasMaxLength(50);
            b.Property<decimal?>("Price").HasPrecision(18, 8);
            b.Property<string>("PriceCurrency").HasMaxLength(20);
            b.Property<string>("PriceUnit").HasMaxLength(100);
            b.Property<int?>("TrustScore");
            b.Property<decimal?>("InputPrice").HasPrecision(18, 8);
            b.Property<decimal?>("OutputPrice").HasPrecision(18, 8);
            b.Property<decimal?>("CachedInputPrice").HasPrecision(18, 8);
            b.Property<DateTimeOffset>("DiscoveredAt");
            b.Property<DateTimeOffset>("LastObservedAt");
            b.Property<string>("State").HasMaxLength(50);
            b.HasKey("Id");
            b.HasIndex("ProviderId", "ModelId");
            b.ToTable("provider_offers");
        });

        modelBuilder.Entity<QuotaObservation>(b =>
        {
            b.Property<long>("Id").ValueGeneratedOnAdd();
            b.Property<string>("ProviderId").HasMaxLength(100);
            b.Property<string>("ModelId").HasMaxLength(300);
            b.Property<string>("Scope").HasMaxLength(50);
            b.Property<string>("Unit").HasMaxLength(50);
            b.Property<long?>("Limit");
            b.Property<long?>("Remaining");
            b.Property<long?>("Used");
            b.Property<DateTimeOffset?>("ResetAt");
            b.Property<string>("Window").HasMaxLength(200);
            b.Property<DateTimeOffset>("ObservedAt");
            b.Property<string>("Confidence").HasMaxLength(50);
            b.Property<string>("Source").HasMaxLength(500);
            b.HasKey("Id");
            b.HasIndex("ProviderId", "ModelId", "Scope", "Unit", "ObservedAt");
            b.ToTable("quota_observations");
        });
#pragma warning restore 612, 618
    }
}
