using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;

namespace AiGateway.Infrastructure.Security;

/// <summary>
/// Explicit opt-in for provider endpoints that legitimately live on a local
/// or private address (for example a local Antseed/Ollama proxy in
/// Development). Entries are <c>host</c> or <c>host:port</c> and exempt only
/// that exact host (and port, when given) from the HTTPS and
/// private-network rules in <see cref="ProviderEndpointGuard"/>. The list is
/// empty by default: nothing local is reachable until an operator names it.
/// </summary>
public sealed class ProviderEndpointSecurityOptions
{
    public const string SectionName = "AiGateway:ProviderEndpoints";

    public string[] AllowedLocalHosts { get; set; } = [];

    public static ProviderEndpointSecurityOptions FromConfiguration(
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var options = new ProviderEndpointSecurityOptions();
        configuration.GetSection(SectionName).Bind(options);
        return options;
    }

    public bool IsAllowlisted(string host, int port)
    {
        foreach (var entry in AllowedLocalHosts)
        {
            if (string.IsNullOrWhiteSpace(entry))
                continue;

            var candidate = entry.Trim();
            var separator = candidate.LastIndexOf(':');
            // Only treat the suffix as a port when it parses as one, so bare
            // IPv6 literals keep working as host-only entries.
            if (separator > 0 &&
                int.TryParse(candidate[(separator + 1)..], out var entryPort))
            {
                if (entryPort == port &&
                    string.Equals(
                        NormalizeHost(candidate[..separator]),
                        NormalizeHost(host),
                        StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            else if (string.Equals(
                         NormalizeHost(candidate),
                         NormalizeHost(host),
                         StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string NormalizeHost(string host) =>
        host.Trim().Trim('[', ']').TrimEnd('.');
}

/// <summary>
/// SSRF guard for every outbound provider request. A provider base URL is
/// operator-controlled data, but the credential sent to it belongs to a
/// user and the response body returns to that user, so a malicious or
/// compromised upstream must not be able to aim the gateway at loopback,
/// private, link-local (cloud metadata) or otherwise reserved addresses,
/// downgrade the credential to clear-text HTTP, or escape the configured
/// base path with <c>..</c> segments. Redirects are disabled on the HTTP
/// handlers (see <see cref="CreateHandler"/>), and the connect callback
/// re-validates the resolved addresses so DNS rebinding cannot swap a
/// public name for a private address between validation and connection.
/// </summary>
public static class ProviderEndpointGuard
{
    /// <summary>
    /// Validates a provider base URL and joins a relative endpoint path onto
    /// it without allowing the path to escape the base path.
    /// </summary>
    public static Uri BuildEndpointUri(
        Uri baseUrl,
        string path,
        ProviderEndpointSecurityOptions options)
    {
        ArgumentNullException.ThrowIfNull(baseUrl);
        ArgumentNullException.ThrowIfNull(options);

        ValidateBaseUrl(baseUrl, options);
        var safePath = ValidateRelativePath(path);

        return new Uri(
            $"{baseUrl.AbsoluteUri.TrimEnd('/')}/{safePath}",
            UriKind.Absolute);
    }

    public static void ValidateBaseUrl(
        Uri baseUrl,
        ProviderEndpointSecurityOptions options)
    {
        ArgumentNullException.ThrowIfNull(baseUrl);
        ArgumentNullException.ThrowIfNull(options);

        if (!baseUrl.IsAbsoluteUri ||
            (baseUrl.Scheme != Uri.UriSchemeHttps &&
             baseUrl.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidOperationException(
                "Provider base URL must be an absolute HTTP or HTTPS URL.");
        }

        if (!string.IsNullOrEmpty(baseUrl.UserInfo))
        {
            throw new InvalidOperationException(
                "Provider base URL must not contain user information.");
        }

        if (string.IsNullOrWhiteSpace(baseUrl.Host))
            throw new InvalidOperationException("Provider base URL must contain a host.");

        var allowlisted = options.IsAllowlisted(baseUrl.Host, baseUrl.Port);

        if (baseUrl.Scheme == Uri.UriSchemeHttp && !allowlisted)
        {
            throw new InvalidOperationException(
                "Provider base URL must use HTTPS. Plain HTTP is only allowed " +
                "for hosts explicitly listed in " +
                $"{ProviderEndpointSecurityOptions.SectionName}:AllowedLocalHosts.");
        }

        if (!allowlisted && IsBlockedHost(baseUrl.Host))
        {
            throw new InvalidOperationException(
                "Provider base URL host resolves to a loopback, private, " +
                "link-local or reserved address and is blocked. List it in " +
                $"{ProviderEndpointSecurityOptions.SectionName}:AllowedLocalHosts " +
                "only for a deliberate local provider.");
        }
    }

    public static string ValidateRelativePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new InvalidOperationException("Provider endpoint path is required.");

        var candidate = path.Trim().TrimStart('/');

        if (candidate.Length == 0 ||
            candidate.Contains('\\') ||
            candidate.Contains('?') ||
            candidate.Contains('#') ||
            candidate.Any(char.IsControl) ||
            Uri.TryCreate(candidate, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException(
                "Provider endpoint path must be a relative path without query or fragment.");
        }

        foreach (var rawSegment in candidate.Split('/'))
        {
            var segment = Uri.UnescapeDataString(rawSegment);
            if (segment is ".." or "." ||
                segment.Contains('/') ||
                segment.Contains('\\'))
            {
                throw new InvalidOperationException(
                    "Provider endpoint path must not contain '.' or '..' segments.");
            }
        }

        return candidate;
    }

    /// <summary>
    /// Primary handler for provider/catalog HTTP clients: redirects are
    /// never followed automatically (a 3xx is returned to the caller
    /// instead of being chased to an unvalidated target with the user's
    /// credential attached), and every connection is made to an address
    /// that passed the same private-network check as the base URL.
    /// </summary>
    public static SocketsHttpHandler CreateHandler(
        ProviderEndpointSecurityOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            ConnectCallback = async (context, cancellationToken) =>
            {
                var host = context.DnsEndPoint.Host;
                var port = context.DnsEndPoint.Port;
                var allowlisted = options.IsAllowlisted(host, port);

                IPAddress[] addresses;
                if (IPAddress.TryParse(host, out var literal))
                {
                    addresses = [literal];
                }
                else
                {
                    addresses = await Dns.GetHostAddressesAsync(
                        host, cancellationToken);
                }

                if (addresses.Length == 0)
                    throw new HttpRequestException(
                        "Provider endpoint host did not resolve to any address.");

                if (!allowlisted && addresses.Any(IsBlockedAddress))
                {
                    // Fail closed on any blocked answer: a name that mixes
                    // public and private records is exactly the rebinding
                    // shape this guard exists to stop.
                    throw new HttpRequestException(
                        "Provider endpoint host resolves to a blocked address.");
                }

                Exception? lastError = null;
                foreach (var address in addresses)
                {
                    var socket = new Socket(
                        address.AddressFamily,
                        SocketType.Stream,
                        ProtocolType.Tcp)
                    {
                        NoDelay = true
                    };
                    try
                    {
                        await socket.ConnectAsync(
                            new IPEndPoint(address, port), cancellationToken);
                        return new NetworkStream(socket, ownsSocket: true);
                    }
                    catch (Exception exception)
                        when (exception is SocketException or OperationCanceledException)
                    {
                        lastError = exception;
                        socket.Dispose();
                        if (exception is OperationCanceledException)
                            throw;
                    }
                }

                throw new HttpRequestException(
                    "Provider endpoint connection failed.", lastError);
            }
        };
    }

    public static bool IsBlockedHost(string host)
    {
        var normalized = host.Trim().Trim('[', ']').TrimEnd('.');

        if (IPAddress.TryParse(normalized, out var address))
            return IsBlockedAddress(address);

        return normalized.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
               normalized.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase) ||
               normalized.EndsWith(".local", StringComparison.OrdinalIgnoreCase) ||
               normalized.EndsWith(".internal", StringComparison.OrdinalIgnoreCase) ||
               normalized.EndsWith(".home.arpa", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsBlockedAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        if (IPAddress.IsLoopback(address) ||
            address.Equals(IPAddress.Any) ||
            address.Equals(IPAddress.IPv6Any) ||
            address.Equals(IPAddress.None) ||
            address.Equals(IPAddress.IPv6None))
            return true;

        var bytes = address.GetAddressBytes();

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            return bytes[0] switch
            {
                0 => true,                                  // "this host" / software
                10 => true,                                 // private
                100 => bytes[1] is >= 64 and <= 127,        // CGNAT shared space
                127 => true,                                // loopback
                169 => bytes[1] == 254,                     // link-local / metadata
                172 => bytes[1] is >= 16 and <= 31,         // private
                192 => bytes[1] == 168 ||                   // private
                       (bytes[1] == 0 && bytes[2] == 0) ||  // IETF special registry
                       (bytes[1] == 0 && bytes[2] == 2) ||  // TEST-NET-1
                       (bytes[1] == 88 && bytes[2] == 99),  // 6to4 relay (deprecated)
                198 => bytes[1] is 18 or 19 ||              // benchmarking
                       (bytes[1] == 51 && bytes[2] == 100), // TEST-NET-2
                203 => bytes[1] == 0 && bytes[2] == 113,    // TEST-NET-3
                >= 224 => true,                             // multicast + reserved
                _ => false
            };
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (address.IsIPv6LinkLocal ||
                address.IsIPv6Multicast ||
                address.IsIPv6SiteLocal)
                return true;

            // Unique local fc00::/7 and documentation 2001:db8::/32.
            if ((bytes[0] & 0xfe) == 0xfc)
                return true;
            if (bytes[0] == 0x20 && bytes[1] == 0x01 &&
                bytes[2] == 0x0d && bytes[3] == 0xb8)
                return true;

            return false;
        }

        return true;
    }
}
