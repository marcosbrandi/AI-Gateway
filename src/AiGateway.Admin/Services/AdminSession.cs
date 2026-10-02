using System.Net;
using System.Net.Http.Json;

namespace AiGateway.Admin.Services;

public sealed class AdminSession(HttpClient httpClient)
{
    public async Task<AdminUserInfo?> GetCurrentUserAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "/admin/auth/me",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AdminUserInfo>(
            cancellationToken);
    }

    public async Task LogoutAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            "/admin/auth/logout",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}

public sealed record AdminUserInfo(
    string? Id,
    string? Email,
    string? Name,
    string Role);
