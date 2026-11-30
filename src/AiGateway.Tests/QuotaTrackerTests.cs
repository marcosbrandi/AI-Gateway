using AiGateway.Domain.Quota;
using AiGateway.Domain.Security;
using AiGateway.Infrastructure.Persistence;
using AiGateway.Infrastructure.Quota;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Xunit;

namespace AiGateway.Tests;

public sealed class QuotaTrackerTests
{
    [Fact]
    public async Task GetAsync_returns_only_the_authenticated_users_upstream_account_observations()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);

        var userA = new AdminUser("a@example.test", "User A", "google", "subject-a", isAdmin: false);
        var userB = new AdminUser("b@example.test", "User B", "google", "subject-b", isAdmin: false);
        var now = DateTimeOffset.UtcNow;

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.AdminUsers.AddRange(userA, userB);
            db.QuotaObservations.AddRange(
                new QuotaObservation(
                    userA.Id, "provider-a", "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 0, 100, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:test", now),
                new QuotaObservation(
                    userB.Id, "provider-a", "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 80, 20, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:test", now));
            await db.SaveChangesAsync();
        }

        var tracker = new PostgresQuotaTracker(factory);

        var observationsA = await tracker.GetAsync("provider-a", "model-a", userA.Id, CancellationToken.None);
        var observationsB = await tracker.GetAsync("provider-a", "model-a", userB.Id, CancellationToken.None);

        Assert.Equal<long?>(0L, Assert.Single(observationsA).Remaining);
        Assert.Equal<long?>(80L, Assert.Single(observationsB).Remaining);
    }

    [Fact]
    public async Task Batch_get_returns_latest_quota_per_model_and_keeps_users_isolated()
    {
        var options = new DbContextOptionsBuilder<AiGatewayDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var factory = new PooledDbContextFactory<AiGatewayDbContext>(options);

        var userA = new AdminUser("a@example.test", "User A", "google", "subject-a", isAdmin: false);
        var userB = new AdminUser("b@example.test", "User B", "google", "subject-b", isAdmin: false);
        var now = DateTimeOffset.UtcNow;

        await using (var db = await factory.CreateDbContextAsync())
        {
            db.AdminUsers.AddRange(userA, userB);
            db.QuotaObservations.AddRange(
                new QuotaObservation(
                    userA.Id, "provider-a", "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 0, 100, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:old", now.AddMinutes(-2)),
                new QuotaObservation(
                    userA.Id, "provider-a", "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 50, 50, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:new", now),
                new QuotaObservation(
                    userA.Id, "provider-a", "model-b", QuotaScope.Model, QuotaUnit.Requests,
                    100, 0, 100, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:model-b", now),
                new QuotaObservation(
                    userB.Id, "provider-a", "model-a", QuotaScope.Model, QuotaUnit.Requests,
                    100, 90, 10, now.AddMinutes(1), "minute", QuotaConfidence.Observed,
                    "ResponseHeaders:user-b", now));
            await db.SaveChangesAsync();
        }

        var tracker = new PostgresQuotaTracker(factory);
        var observations = await tracker.GetAsync(
            "provider-a",
            new[] { "model-a", "model-b", "model-a" },
            userA.Id,
            CancellationToken.None);

        Assert.Equal(2, observations.Count);
        Assert.Equal<long?>(50L, Assert.Single(observations.Where(x => x.ModelId == "model-a")).Remaining);
        Assert.Equal<long?>(0L, Assert.Single(observations.Where(x => x.ModelId == "model-b")).Remaining);
        Assert.DoesNotContain(observations, x => x.Source == "ResponseHeaders:user-b");
    }
}
