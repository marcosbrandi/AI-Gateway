using AiGateway.Domain.Security;

namespace AiGateway.Tests;

public sealed class GatewayApiKeyTests
{
    [Fact]
    public void New_key_is_active_and_records_metadata()
    {
        var key = new GatewayApiKey(
            "Test Key",
            "agw_test",
            "ABC123");

        Assert.NotEqual(Guid.Empty, key.Id);
        Assert.Equal("Test Key", key.Name);
        Assert.Equal("agw_test", key.KeyPrefix);
        Assert.Equal("ABC123", key.KeyHash);
        Assert.True(key.IsActive);
        Assert.Null(key.LastUsedAt);
        Assert.Null(key.RevokedAt);
    }

    [Fact]
    public void New_key_records_its_owner_and_can_be_renamed()
    {
        var ownerId = Guid.NewGuid();
        var key = new GatewayApiKey("VS Code", "agw_test", "ABC123", ownerId);

        Assert.Equal(ownerId, key.UserId);
        key.Rename("OpenCode");
        Assert.Equal("OpenCode", key.Name);
    }

    [Fact]
    public void Revoke_deactivates_key()
    {
        var key = new GatewayApiKey("Test Key", "agw_test", "ABC123");
        var now = DateTimeOffset.UtcNow;

        key.Revoke(now);

        Assert.False(key.IsActive);
        Assert.Equal(now, key.RevokedAt);
    }

    [Fact]
    public void RecordUse_updates_last_used_at()
    {
        var key = new GatewayApiKey("Test Key", "agw_test", "ABC123");
        var now = DateTimeOffset.UtcNow;

        key.RecordUse(now);

        Assert.Equal(now, key.LastUsedAt);
    }
}
