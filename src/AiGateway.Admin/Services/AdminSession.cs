using System.Net;
using System.Net.Http.Json;

namespace AiGateway.Admin.Services;

public sealed class AdminSession(HttpClient httpClient)
{
    public async Task<AdminUserInfo?> GetCurrentUserAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "admin/auth/me",
            cancellationToken);

        // A cookie challenge answers 302 to the sign-in page and a failed auth answers
        // 401. Both mean "not signed in"; treating anything else as an error hides the
        // difference between a signed-out user and a broken call.
        if (response.StatusCode is HttpStatusCode.Unauthorized
            or HttpStatusCode.Found
            or HttpStatusCode.Redirect)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AdminUserInfo>(
            cancellationToken);
    }

    public async Task<IReadOnlyList<AdminAuthProvider>> GetAvailableProvidersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "admin/auth/providers",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            return [];

        var payload = await response.Content
            .ReadFromJsonAsync<AdminAuthProvidersResponse>(cancellationToken);

        // Only surface providers the API will actually accept. Rendering an
        // unconfigured provider produces a button that always 404s on click.
        return payload?.Providers
            .Where(provider => provider.Configured)
            .ToArray() ?? [];
    }

    public async Task LogoutAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "admin/auth/logout",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}

public sealed record AdminUserInfo(
    string? Id,
    string? Email,
    string? Name,
    string Role,
    bool IsAdmin = false,
    string? ApprovalStatus = null);

public sealed record AdminAuthProvider(
    string Id,
    string DisplayName,
    bool Configured);

public sealed record AdminAuthProvidersResponse(
    IReadOnlyList<AdminAuthProvider> Providers);
