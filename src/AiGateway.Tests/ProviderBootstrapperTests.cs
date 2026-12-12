using AiGateway.Domain.Providers;
using AiGateway.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiGateway.Tests;

public sealed class ProviderBootstrapperTests
{
    [Fact]
    public async Task SynchronizeAsync_backfills_missing_website_url_without_replacing_existing_provider()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var db = new AiGatewayDbContext(options);
        db.Providers.Add(new Provider(
            "provider-a",
            "Provider A",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.provider-a.example/v1")));
        await db.SaveChangesAsync();

        var added = await new ProviderBootstrapper(db).SynchronizeAsync(
        [
            new Provider(
                "provider-a",
                "Provider A",
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://api.provider-a.example/v1"),
                websiteUrl: new Uri("https://provider-a.example/"))
        ],
        CancellationToken.None);

        Assert.Equal(0, added);
        var stored = await db.Providers.SingleAsync();
        Assert.Equal(new Uri("https://provider-a.example/"), stored.WebsiteUrl);
        Assert.Equal(1, await db.Providers.CountAsync());
    }

    [Fact]
    public async Task SynchronizeAsync_preserves_an_existing_website_url()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var db = new AiGatewayDbContext(options);
        db.Providers.Add(new Provider(
            "provider-a",
            "Provider A",
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://api.provider-a.example/v1"),
            websiteUrl: new Uri("https://custom.example/")));
        await db.SaveChangesAsync();

        await new ProviderBootstrapper(db).SynchronizeAsync(
        [
            new Provider(
                "provider-a",
                "Provider A",
                ProviderCategory.Direct,
                ProviderProtocol.OpenAiCompatible,
                new Uri("https://api.provider-a.example/v1"),
                websiteUrl: new Uri("https://seed.example/"))
        ],
        CancellationToken.None);

        var stored = await db.Providers.SingleAsync();
        Assert.Equal(new Uri("https://custom.example/"), stored.WebsiteUrl);
    }
}
