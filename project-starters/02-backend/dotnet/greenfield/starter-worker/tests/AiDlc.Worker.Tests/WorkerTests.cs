using AiDlc.Worker.Workers;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiDlc.Worker.Tests;

public class BackgroundTaskQueueTests
{
    private static IConfiguration BuildConfig(int capacity = 100)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Worker:QueueCapacity", capacity.ToString() }
            })
            .Build();
    }

    [Fact]
    public async Task Enqueue_and_Dequeue_executes_work_item()
    {
        // Arrange
        var queue = new BackgroundTaskQueue(BuildConfig());
        var executed = false;

        // Act
        await queue.EnqueueAsync(ct =>
        {
            executed = true;
            return ValueTask.CompletedTask;
        });

        var workItem = await queue.DequeueAsync(CancellationToken.None);
        await workItem(CancellationToken.None);

        // Assert
        executed.Should().BeTrue();
    }

    [Fact]
    public async Task Queue_count_reflects_pending_items()
    {
        // Arrange
        var queue = new BackgroundTaskQueue(BuildConfig());

        // Act
        await queue.EnqueueAsync(_ => ValueTask.CompletedTask);
        await queue.EnqueueAsync(_ => ValueTask.CompletedTask);

        // Assert
        queue.Count.Should().Be(2);
    }

    [Fact]
    public async Task Enqueue_null_throws_ArgumentNullException()
    {
        // Arrange
        var queue = new BackgroundTaskQueue(BuildConfig());

        // Act
        Func<Task> act = async () => await queue.EnqueueAsync(null!);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}

public class ScheduledWorkerTests
{
    [Fact]
    public async Task ScheduledWorker_stops_gracefully_on_cancellation()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Worker:Schedule", "*/1 * * * *" }
            })
            .Build();

        var logger = NullLogger<ScheduledWorker>.Instance;
        var worker = new ScheduledWorker(logger, config);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(300);

        // Assert — should not throw
        await worker.StopAsync(CancellationToken.None);
    }
}

public class CpuIntensiveWorkerTests
{
    [Fact]
    public async Task CpuIntensiveWorker_stops_gracefully_on_cancellation()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Worker:CpuIntervalMinutes", "60" }
            })
            .Build();

        var logger = NullLogger<CpuIntensiveWorker>.Instance;
        var worker = new CpuIntensiveWorker(logger, config);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));

        // Act
        await worker.StartAsync(cts.Token);
        await Task.Delay(2500);

        // Assert — should not throw
        await worker.StopAsync(CancellationToken.None);
    }
}
