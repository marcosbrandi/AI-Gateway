using System.Net;
using AiGateway.Application.Execution;
using AiGateway.Application.Routing;
using AiGateway.Domain.Models;
using AiGateway.Domain.Providers;
using Xunit;

namespace AiGateway.Tests;

public sealed class AutoExecutionServiceTests
{
    [Fact]
    public async Task StreamFailureAfterOutput_DoesNotFallbackToAnotherProvider()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");
        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        var executor = new StubExecutor(
            new ExecutionStep(
                "first",
                200,
                ContentFactory: () => new OutputThenFailureStream("partial-output")),
            new ExecutionStep("second", 200));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(new[] { "first" }, executor.Calls);

        await Assert.ThrowsAsync<IOException>(() => result.Content.CopyToAsync(Stream.Null));
        Assert.Equal(new[] { "first" }, executor.Calls);
    }

    [Fact]
    public async Task RetryableFailure_FallsBackToNextProvider()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");

        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        var executor = new StubExecutor(
            new ExecutionStep("first", 503),
            new ExecutionStep("second", 200));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(new[] { "first", "second" }, executor.Calls);
    }

    [Fact]
    public async Task ExhaustedFreeCandidate_AllowsConfiguredPaidFallback()
    {
        var freeProvider = CreateProvider("free");
        var paidProvider = CreateProvider("paid");
        paidProvider.ConfigureInitialPolicy(true, true, true);

        var freeModel = CreateModel(freeProvider.Id, "free-model");
        var paidModel = CreateModel(
            paidProvider.Id,
            "paid-model",
            ModelPricingClass.Paid,
            ModelAllowanceType.None);

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(freeModel, freeProvider),
            Evaluation(paidModel, paidProvider)));

        var executor = new StubExecutor(
            new ExecutionStep("free", 503),
            new ExecutionStep("paid", 200));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(new[] { "free", "paid" }, executor.Calls);
    }

    [Fact]
    public async Task ClientError_DoesNotFallback()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");
        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        var executor = new StubExecutor(
            new ExecutionStep("first", 400),
            new ExecutionStep("second", 200));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(400, result.StatusCode);
        Assert.Equal(new[] { "first" }, executor.Calls);
    }

    [Fact]
    public async Task TransportFailure_FallsBackToNextProvider()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");
        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        var executor = new StubExecutor(
            new ExecutionStep("first", Exception: new HttpRequestException("connection failed")),
            new ExecutionStep("second", 200));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(new[] { "first", "second" }, executor.Calls);
    }

    [Fact]
    public async Task WhenAllCandidatesFail_RetryableResponseIsReturned()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");
        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        var executor = new StubExecutor(
            new ExecutionStep("first", 503),
            new ExecutionStep("second", 429));

        var service = new AutoExecutionService(router, executor);

        await using var result = await service.ExecuteAsync(
            new AutoRoutingRequest("auto"),
            new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
            CancellationToken.None);

        Assert.Equal(429, result.StatusCode);
        Assert.Equal(new[] { "first", "second" }, executor.Calls);
    }

    [Fact]
    public async Task Cancellation_DoesNotFallback()
    {
        var firstProvider = CreateProvider("first");
        var secondProvider = CreateProvider("second");
        var firstModel = CreateModel(firstProvider.Id, "first-model");
        var secondModel = CreateModel(secondProvider.Id, "second-model");

        var router = new AutoRouter(new StubEligibilityService(
            Evaluation(firstModel, firstProvider),
            Evaluation(secondModel, secondProvider)));

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var executor = new StubExecutor(
            new ExecutionStep("first", Exception: new OperationCanceledException(cancellation.Token)),
            new ExecutionStep("second", 200));

        var service = new AutoExecutionService(router, executor);

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            service.ExecuteAsync(
                new AutoRoutingRequest("auto"),
                new ProviderExecutionRequest("{}" .ToUtf8Bytes()),
                cancellation.Token));

        Assert.Equal(new[] { "first" }, executor.Calls);
    }

    private static RoutingCandidateEvaluation Evaluation(
        DiscoveredModel model,
        Provider provider) =>
        new(new RoutingCandidate(model, provider), RoutingEligibilityStatus.Eligible);

    private static Provider CreateProvider(string id)
    {
        var provider = new Provider(
            id,
            id,
            ProviderCategory.Direct,
            ProviderProtocol.OpenAiCompatible,
            new Uri("https://example.test"));

        provider.ConfigureInitialPolicy(true, true, false);
        return provider;
    }

    private static DiscoveredModel CreateModel(
        string providerId,
        string modelId,
        ModelPricingClass pricingClass = ModelPricingClass.Free,
        ModelAllowanceType allowanceType = ModelAllowanceType.Recurring)
    {
        var model = new DiscoveredModel(providerId, modelId);
        model.SetClassification(
            ModelCapabilities.Chat,
            pricingClass,
            allowanceType);
        model.MarkAvailable();
        return model;
    }

    private sealed class StubEligibilityService(
        params RoutingCandidateEvaluation[] evaluations)
        : IRoutingEligibilityService
    {
        public Task<IReadOnlyCollection<RoutingCandidateEvaluation>> EvaluateAsync(
            RoutingRequirements requirements,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyCollection<RoutingCandidateEvaluation>>(evaluations);
    }

    private sealed record ExecutionStep(
        string Provider,
        int? StatusCode = null,
        Exception? Exception = null,
        Func<Stream>? ContentFactory = null);

    private sealed class StubExecutor(params ExecutionStep[] steps)
        : IProviderExecutor
    {
        private readonly Queue<ExecutionStep> _steps = new(steps);
        public List<string> Calls { get; } = [];

        public Task<ProviderExecutionResult> ExecuteAsync(
            RouteDecision decision,
            ProviderExecutionRequest request,
            CancellationToken cancellationToken)
        {
            Calls.Add(decision.Provider);
            var step = _steps.Dequeue();

            if (step.Exception is not null)
                throw step.Exception;

            return Task.FromResult(new ProviderExecutionResult(
                step.StatusCode!.Value,
                "application/json",
                step.ContentFactory?.Invoke() ?? new MemoryStream(),
                new Dictionary<string, IEnumerable<string>>()));
        }
    }
    private sealed class OutputThenFailureStream(string output) : Stream
    {
        private readonly byte[] _output = System.Text.Encoding.UTF8.GetBytes(output);
        private int _offset;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => _output.Length;
        public override long Position
        {
            get => _offset;
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_offset == 0)
            {
                var length = Math.Min(count, _output.Length);
                Array.Copy(_output, 0, buffer, offset, length);
                _offset += length;
                return length;
            }

            throw new IOException("Provider stream failed after output was emitted.");
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            Task.FromResult(Read(buffer, offset, count));

        public override void Flush() => throw new NotSupportedException();
        public override Task FlushAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

}

internal static class StringExtensions
{
    public static ReadOnlyMemory<byte> ToUtf8Bytes(this string value) =>
        System.Text.Encoding.UTF8.GetBytes(value);
}
