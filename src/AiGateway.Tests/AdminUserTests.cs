using AiGateway.Domain.Security;

namespace AiGateway.Tests;

public sealed class AdminUserTests
{
    [Fact]
    public void New_admin_user_is_active_and_records_identity()
    {
        var nowBefore = DateTimeOffset.UtcNow;

        var user = new AdminUser(
            "admin@example.com",
            "Admin User",
            "Google",
            "google-subject");

        var nowAfter = DateTimeOffset.UtcNow;

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("admin@example.com", user.Email);
        Assert.Equal("Admin User", user.DisplayName);
        Assert.Equal("Google", user.ExternalProvider);
        Assert.Equal("google-subject", user.ExternalSubject);
        Assert.True(user.IsActive);
        Assert.InRange(user.CreatedAt, nowBefore, nowAfter);
        Assert.Equal(user.CreatedAt, user.LastLoginAt);
    }

    [Fact]
    public void Deactivate_makes_admin_user_inactive()
    {
        var user = new AdminUser(
            "admin@example.com",
            "Admin User",
            "GitHub",
            "github-subject");

        user.Deactivate();

        Assert.False(user.IsActive);
    }

    [Fact]
    public void Activate_makes_admin_user_active()
    {
        var user = new AdminUser(
            "admin@example.com",
            "Admin User",
            "GitHub",
            "github-subject");

        user.Deactivate();
        user.Activate();

        Assert.True(user.IsActive);
    }

    [Fact]
    public void RecordLogin_updates_last_login_without_changing_identity()
    {
        var user = new AdminUser(
            "admin@example.com",
            "Admin User",
            "Google",
            "google-subject");
        var loginAt = DateTimeOffset.UtcNow.AddMinutes(5);

        user.RecordLogin(loginAt);

        Assert.Equal(loginAt, user.LastLoginAt);
        Assert.Equal("admin@example.com", user.Email);
        Assert.Equal("google-subject", user.ExternalSubject);
    }
}
