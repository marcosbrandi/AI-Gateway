using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Infrastructure.Persistence;

public sealed class AiGatewayDbContext(DbContextOptions<AiGatewayDbContext> options)
    : DbContext(options)
{
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<DiscoveredModel> DiscoveredModels => Set<DiscoveredModel>();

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
            entity.Property(x => x.CredentialReference).HasMaxLength(200);
        });

        modelBuilder.Entity<DiscoveredModel>(entity =>
        {
            entity.ToTable("discovered_models");
            entity.HasKey(x => new { x.ProviderId, x.ModelId });
            entity.Property(x => x.ProviderId).HasMaxLength(100);
            entity.Property(x => x.ModelId).HasMaxLength(300);
            entity.Property(x => x.State).HasConversion<string>().HasMaxLength(50);\n            entity.Property(x => x.Capabilities).HasConversion<int>();\n            entity.Property(x => x.PricingClass).HasConversion<string>().HasMaxLength(50);\n            entity.Property(x => x.AllowanceType).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.DiscoveredAt).IsRequired();
        });
    }
}
