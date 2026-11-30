using System.Net;
using AiGateway.Application.Health;
using AiGateway.Domain.Health;
using AiGateway.Infrastructure.Health;

namespace AiGateway.Tests;

public sealed class ProviderHealthResponseObserverTests
{
    [Fact]
    public async Task Transport_exception_message_is_not_persisted_as_provider_health_error()
    {
        const string marker = "sensitive-value-must-not-persist";
        var tracker = new CapturingHealthTracker();
        var observer = new ProviderHealthResponseObserver(tracker);

        await observer.ObserveExceptionAsync(
            "provider-a",
            new HttpRequestException($"Request failed at https://example.test/?value={marker}"),
            CancellationToken.None);

        Assert.Equal("Provider request failed due to a transport error.", tracker.LastError);
        Assert.DoesNotContain(marker, tracker.LastError, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Http_reason_phrase_is_not_persisted_as_provider_health_error()
    {
        const string marker = "sensitive-value-must-not-persist";
        var tracker = new CapturingHealthTracker();
        var observer = new ProviderHealthResponseObserver(tracker);
        using var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
        {
            ReasonPhrase = marker
        };

        await observer.ObserveAsync("provider-a", response, CancellationToken.None);

        Assert.Equal("HTTP 503", tracker.LastError);
        Assert.DoesNotContain(marker, tracker.LastError, StringComparison.Ordinal);
    }

    private sealed class CapturingHealthTracker : IProviderHealthTracker
    {
        public string? LastError { get; private set; }

        public Task<ProviderHealth> GetAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult(new ProviderHealth(providerId));

        public Task<IReadOnlyCollection<ProviderHealth>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<ProviderHealth>>(Array.Empty<ProviderHealth>());

        public Task RecordSuccessAsync(string providerId, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task RecordFailureAsync(string providerId, string error, CancellationToken cancellationToken)
        {
            LastError = error;
            return Task.CompletedTask;
        }

        public Task<bool> IsEligibleAsync(string providerId, CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }
}
