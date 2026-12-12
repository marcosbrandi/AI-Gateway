using System.Net;
using AiGateway.Api;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using AiGateway.Infrastructure.Security;

namespace AiGateway.Tests;

public sealed class AdminAuthenticationEndpointTests
{
    [Theory]
    [InlineData("google", "Google", "/admin/auth/external-callback/google")]
    [InlineData("github", "GitHub", "/admin/auth/external-callback/github")]
    public async Task External_oauth_callback_preserves_forwarded_api_prefix(
        string provider,
        string scheme,
        string callbackPath)
    {
        await using var app = CreateApp(provider, scheme);

        using var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
        client.DefaultRequestHeaders.Add("X-Forwarded-Host", "gateway.example.test");
        client.DefaultRequestHeaders.Add("X-Forwarded-Prefix", "/api");

        var response = await client.GetAsync(
            $"/admin/auth/login/{provider}");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        var location = response.Headers.Location;
        Assert.NotNull(location);

        Assert.StartsWith(
            "https://",
            location!.ToString(),
            StringComparison.OrdinalIgnoreCase);

        Assert.Contains(
            Uri.EscapeDataString($"https://gateway.example.test/api{callbackPath}"),
            location.ToString(),
            StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "/admin/auth/callback/github")]
    [InlineData("/api", "/api/admin/auth/callback/github")]
    [InlineData("/gateway/v1", "/gateway/v1/admin/auth/callback/github")]
    public void External_callback_redirect_preserves_path_base(
        string pathBase,
        string expected)
    {
        var redirectUri = AdminAuthenticationEndpoints.BuildExternalCallbackRedirectUri(
            new PathString(pathBase),
            "github");

        Assert.Equal(expected, redirectUri);
    }

    private static WebApplication CreateApp(string provider, string scheme)
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        builder.Configuration["Authentication:Google:ClientId"] = "google-client-id";
        builder.Configuration["Authentication:Google:ClientSecret"] = "google-client-secret";
        builder.Configuration["Authentication:GitHub:ClientId"] = "github-client-id";
        builder.Configuration["Authentication:GitHub:ClientSecret"] = "github-client-secret";

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor |
                ForwardedHeaders.XForwardedProto |
                ForwardedHeaders.XForwardedHost |
                ForwardedHeaders.XForwardedPrefix;

            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AdminAuthenticationEndpoints.CookieScheme;
                options.DefaultSignInScheme = AdminAuthenticationEndpoints.CookieScheme;
                options.DefaultChallengeScheme = AdminAuthenticationEndpoints.CookieScheme;
            })
            .AddCookie(AdminAuthenticationEndpoints.CookieScheme)
            .AddCookie("External")
            .AddGoogle("Google", options =>
            {
                options.SignInScheme = "External";
                options.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
                options.CallbackPath = "/admin/auth/external-callback/google";
            })
            .AddOAuth("GitHub", options =>
            {
                options.SignInScheme = "External";
                options.ClientId = builder.Configuration["Authentication:GitHub:ClientId"]!;
                options.ClientSecret = builder.Configuration["Authentication:GitHub:ClientSecret"]!;
                options.AuthorizationEndpoint = "https://github.com/login/oauth/authorize";
                options.TokenEndpoint = "https://github.com/login/oauth/access_token";
                options.UserInformationEndpoint = "https://api.github.com/user";
                options.CallbackPath = "/admin/auth/external-callback/github";
            });

        builder.Services.AddExternalAuthenticationProviders();

        var app = builder.Build();

        app.UseForwardedHeaders();
        app.UseAuthentication();
        app.MapAdminAuthentication();

        app.Start();
        return app;
    }
}
