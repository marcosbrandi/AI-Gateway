using AiGateway.Application.Catalog;
using AiGateway.Infrastructure.Models;

namespace AiGateway.Tests;

public sealed class CatalogSynchronizationGateTests
{
    [Fact]
    public async Task Concurrent_operations_are_serialized()
    {
        using var gate = new CatalogSynchronizationGate();
        var firstEntered = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var secondEntered = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var first = gate.ExecuteAsync(
            async cancellationToken =>
            {
                firstEntered.SetResult(true);
                await releaseFirst.Task.WaitAsync(cancellationToken);
                return 1;
            },
            CancellationToken.None);

        await firstEntered.Task;

        var second = gate.ExecuteAsync(
            cancellationToken =>
            {
                secondEntered.SetResult(true);
                return Task.FromResult(2);
            },
            CancellationToken.None);

        await Task.Delay(100);
        Assert.False(secondEntered.Task.IsCompleted);

        releaseFirst.SetResult(true);

        Assert.Equal(1, await first);
        Assert.Equal(2, await second);
        Assert.True(secondEntered.Task.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task Waiting_operation_can_be_cancelled()
    {
        using var gate = new CatalogSynchronizationGate();

        var release = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var first = gate.ExecuteAsync(
            async cancellationToken =>
            {
                await release.Task.WaitAsync(cancellationToken);
                return 1;
            },
            CancellationToken.None);

        using var cancellation = new CancellationTokenSource();
        var second = gate.ExecuteAsync(
            _ => Task.FromResult(2),
            cancellation.Token);

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            async () => await second);

        release.SetResult(true);
        Assert.Equal(1, await first);
    }
}
