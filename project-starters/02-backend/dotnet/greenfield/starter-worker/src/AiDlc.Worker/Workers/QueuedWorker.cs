using System.Threading.Channels;

namespace AiDlc.Worker.Workers;

/// <summary>
/// Contract for a background task queue that accepts work items for deferred execution.
/// </summary>
public interface IBackgroundTaskQueue
{
    ValueTask EnqueueAsync(Func<CancellationToken, ValueTask> workItem, CancellationToken ct = default);
    ValueTask<Func<CancellationToken, ValueTask>> DequeueAsync(CancellationToken ct);
    int Count { get; }
}

/// <summary>
/// Bounded channel-based background task queue.
/// Capacity is configurable via "Worker:QueueCapacity" (default 100).
/// </summary>
public sealed class BackgroundTaskQueue : IBackgroundTaskQueue
{
    private readonly Channel<Func<CancellationToken, ValueTask>> _queue;

    public BackgroundTaskQueue(IConfiguration configuration)
    {
        var capacity = configuration.GetValue("Worker:QueueCapacity", 100);
        var options = new BoundedChannelOptions(capacity) { FullMode = BoundedChannelFullMode.Wait };
        _queue = Channel.CreateBounded<Func<CancellationToken, ValueTask>>(options);
    }

    public async ValueTask EnqueueAsync(Func<CancellationToken, ValueTask> workItem, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(workItem);
        await _queue.Writer.WriteAsync(workItem, ct);
    }

    public async ValueTask<Func<CancellationToken, ValueTask>> DequeueAsync(CancellationToken ct)
    {
        return await _queue.Reader.ReadAsync(ct);
    }

    public int Count => _queue.Reader.Count;
}

/// <summary>
/// Long-running hosted service that continuously dequeues and processes work items.
/// </summary>
public sealed class QueuedWorker : BackgroundService
{
    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly ILogger<QueuedWorker> _logger;

    public QueuedWorker(IBackgroundTaskQueue taskQueue, ILogger<QueuedWorker> logger)
    {
        _taskQueue = taskQueue;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("QueuedWorker is running and waiting for work items...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var workItem = await _taskQueue.DequeueAsync(stoppingToken);
                _logger.LogInformation("Processing queued work item. Queue depth: {Depth}", _taskQueue.Count);
                await workItem(stoppingToken);
                _logger.LogInformation("Work item completed successfully.");
            }
            catch (OperationCanceledException)
            {
                // Expected during shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing queued work item");
            }
        }

        _logger.LogInformation("QueuedWorker is stopping.");
    }
}
