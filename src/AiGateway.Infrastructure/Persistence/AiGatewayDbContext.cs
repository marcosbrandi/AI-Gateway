using AiGateway.Domain.Health;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using AiGateway.Domain.Quota;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence.ExternalCatalog;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence;

public sealed class AiGatewayDbContext(DbContextOptions<AiGatewayDbContext> options)
    : DbContext(options)
{
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<DiscoveredModel> DiscoveredModels => Set<DiscoveredModel>();
    public DbSet<QuotaObservation> QuotaObservations => Set<QuotaObservation>();
    public DbSet<ProviderHealth> ProviderHealth => Set<ProviderHealth>();
    public DbSet<ProviderOffer> ProviderOffers => Set<ProviderOffer>();
    public DbSet<GatewayApiKey> GatewayApiKeys => Set<GatewayApiKey>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<AdminUserIdentity> AdminUserIdentities => Set<AdminUserIdentity>();
    public DbSet<ProviderCredential> ProviderCredentials => Set<ProviderCredential>();
    public DbSet<UserProviderConfiguration> UserProviderConfigurations => Set<UserProviderConfiguration>();
    public DbSet<ExternalCatalogSource> ExternalCatalogSources => Set<ExternalCatalogSource>();
    public DbSet<ExternalCatalogSnapshot> ExternalCatalogSnapshots => Set<ExternalCatalogSnapshot>();
    public DbSet<ExternalCatalogSyncRun> ExternalCatalogSyncRuns => Set<ExternalCatalogSyncRun>();
    public DbSet<ExternalCatalogSyncLease> ExternalCatalogSyncLeases => Set<ExternalCatalogSyncLease>();
    public DbSet<ExternalCatalogProvider> ExternalCatalogProviders => Set<ExternalCatalogProvider>();
    public DbSet<ExternalCatalogIndependentModel> ExternalCatalogIndependentModels => Set<ExternalCatalogIndependentModel>();
    public DbSet<ExternalCatalogProviderModel> ExternalCatalogProviderModels => Set<ExternalCatalogProviderModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Provider>(entity =>
        {
            entity.ToTable("providers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasMaxLength(100);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Category).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Protocol).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.BaseUrl).HasConversion<string>().HasMaxLength(500);
            entity.Property(x => x.WebsiteUrl).HasConversion<string>().HasMaxLength(500);
            entity.Property(x => x.CredentialReference).HasMaxLength(200);
            entity.Property(x => x.ModelsPath).HasMaxLength(300);
            entity.Property(x => x.ChatCompletionsPath).HasMaxLength(300);
            entity.Property(x => x.ResponsesPath).HasMaxLength(300);
            entity.Property(x => x.VendorHint).HasMaxLength(100);
            entity.Property(x => x.DiscoveryMode).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.CapabilityHints).HasConversion<int>();
            entity.Property(x => x.PricingClassHint).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.AllowanceTypeHint).HasConversion<string>().HasMaxLength(50);
        });

        modelBuilder.Entity<ProviderHealth>(entity =>
        {
            entity.ToTable("provider_health");
            entity.HasKey(x => x.ProviderId);
            entity.Property(x => x.ProviderId).HasMaxLength(100);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.LastError).HasMaxLength(1000);
            entity.Property(x => x.ConsecutiveFailures).IsRequired();
        });

        modelBuilder.Entity<QuotaObservation>(entity =>
        {
            entity.ToTable("quota_observations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UserId);
            entity.Property(x => x.ProviderId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ModelId).HasMaxLength(300);
            entity.Property(x => x.Scope).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Unit).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Confidence).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Window).HasMaxLength(200);
            entity.Property(x => x.Source).HasMaxLength(500).IsRequired();
            entity.Property(x => x.ObservedAt).IsRequired();
            entity.HasIndex(x => new
            {
                x.ProviderId,
                x.ModelId,
                x.Scope,
                x.Unit,
                x.ObservedAt
            });
            entity.HasIndex(x => new
            {
                x.UserId,
                x.ProviderId,
                x.ModelId,
                x.ObservedAt
            });
            entity.HasOne<AdminUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProviderOffer>(entity =>
        {
            entity.ToTable("provider_offers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProviderId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ModelId).HasMaxLength(300).IsRequired();
            entity.Property(x => x.PeerId).HasMaxLength(300);
            entity.Property(x => x.NetworkId).HasMaxLength(200);
            entity.Property(x => x.PricingClass).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.AllowanceType).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Price).HasPrecision(18, 8);
            entity.Property(x => x.PriceCurrency).HasMaxLength(20);
            entity.Property(x => x.PriceUnit).HasMaxLength(100);
            entity.Property(x => x.InputPrice).HasPrecision(18, 8);
            entity.Property(x => x.OutputPrice).HasPrecision(18, 8);
            entity.Property(x => x.CachedInputPrice).HasPrecision(18, 8);
            entity.Property(x => x.DiscoveredAt).IsRequired();
            entity.Property(x => x.State).HasConversion<string>().HasMaxLength(50);
            entity.HasIndex(x => new { x.ProviderId, x.ModelId });
        });

        modelBuilder.Entity<GatewayApiKey>(entity =>
        {
            entity.ToTable("gateway_api_keys");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.UserId);
            entity.Property(x => x.KeyPrefix).HasMaxLength(32).IsRequired();
            entity.Property(x => x.KeyHash).HasMaxLength(64).IsRequired();
            entity.Property(x => x.IsActive).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.HasIndex(x => x.KeyHash).IsUnique();
            entity.HasIndex(x => x.KeyPrefix);
            entity.HasIndex(x => x.UserId);
            entity.HasOne<AdminUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProviderCredential>(entity =>
        {
            entity.ToTable("provider_credentials");
            entity.HasKey(x => new { x.UserId, x.ProviderId });
            entity.Property(x => x.UserId).IsRequired();
            entity.Property(x => x.ProviderId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.EncryptedSecret).IsRequired();
            entity.Property(x => x.EncryptedSecret).HasMaxLength(4096);
            entity.Property(x => x.IsActive).IsRequired();
            entity.Property(x => x.ValidationStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.ValidationMessage).HasMaxLength(500);
            entity.Property(x => x.LastValidatedAt);
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();
            entity.HasIndex(x => x.ProviderId);
            entity.HasOne<AdminUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Provider>()
                .WithMany()
                .HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserProviderConfiguration>(entity =>
        {
            entity.ToTable("user_provider_configurations");
            entity.HasKey(x => new { x.UserId, x.ProviderId });
            entity.Property(x => x.UserId).IsRequired();
            entity.Property(x => x.ProviderId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.IsEnabled).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.UpdatedAt).IsRequired();
            entity.HasOne<AdminUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Provider>()
                .WithMany()
                .HasForeignKey(x => x.ProviderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("admin_users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ExternalProvider).HasMaxLength(50);
            entity.Property(x => x.ExternalSubject).HasMaxLength(300);
            entity.Property(x => x.IsActive).IsRequired();
            entity.Property(x => x.ApprovalStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(AccountApprovalStatus.Approved)
                .IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.LastLoginAt).IsRequired();
            entity.HasIndex(x => new { x.ExternalProvider, x.ExternalSubject }).IsUnique();
            entity.HasIndex(x => x.Email);
        });

        modelBuilder.Entity<AdminUserIdentity>(entity =>
        {
            entity.ToTable("admin_user_identities");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AdminUserId).IsRequired();
            entity.Property(x => x.Issuer).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(300).IsRequired();
            entity.Property(x => x.CreatedAt).IsRequired();
            entity.HasIndex(x => new { x.Issuer, x.Subject }).IsUnique();
            entity.HasIndex(x => x.AdminUserId).IsUnique();
            entity.HasOne<AdminUser>()
                .WithMany()
                .HasForeignKey(x => x.AdminUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DiscoveredModel>(entity =>
        {
            entity.ToTable("discovered_models");
            entity.HasKey(x => new { x.ProviderId, x.ModelId });
            entity.Property(x => x.ProviderId).HasMaxLength(100);
            entity.Property(x => x.ModelId).HasMaxLength(300);
            entity.Property(x => x.VendorId).HasMaxLength(100);
            entity.Property(x => x.CanonicalModelId).HasMaxLength(300);
            entity.Property(x => x.State).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Capabilities).HasConversion<int>();
            entity.Property(x => x.PricingClass).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.AllowanceType).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.SupportedExecutionProtocols).HasConversion<int>();
            entity.Property(x => x.HasExecutionProtocolMetadata).IsRequired();
            entity.Property(x => x.DiscoveredAt).IsRequired();
        });
        ExternalCatalogModelConfiguration.Configure(modelBuilder);
    }
}
