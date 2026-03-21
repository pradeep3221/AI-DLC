namespace AiDlc.Worker.Workers;

/// <summary>
/// Demonstrates a long-running, CPU-intensive background task.
/// Runs once on startup, processes a batch, then waits before the next cycle.
/// Interval is configurable via "Worker:CpuIntervalMinutes" (default 10).
/// </summary>
public sealed class CpuIntensiveWorker : BackgroundService
{
    private readonly ILogger<CpuIntensiveWorker> _logger;
    private readonly TimeSpan _interval;

    public CpuIntensiveWorker(ILogger<CpuIntensiveWorker> logger, IConfiguration configuration)
    {
        _logger = logger;
        var minutes = configuration.GetValue("Worker:CpuIntervalMinutes", 10);
        _interval = TimeSpan.FromMinutes(minutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("CpuIntensiveWorker started. Cycle interval: {Interval}", _interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("[{Time}] Starting CPU-intensive batch...", DateTimeOffset.Now);

                // Run heavy computation on a background thread so we don't block the hosted-service thread pool
                await Task.Run(() => ProcessBatch(stoppingToken), stoppingToken);

                _logger.LogInformation("Batch complete. Sleeping for {Interval}...", _interval);
            }
            catch (OperationCanceledException)
            {
                // Graceful shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during CPU-intensive processing");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    /// <summary>
    /// Placeholder for real CPU-bound work (data transformation, image processing,
    /// ML inference, report generation, etc.).
    /// </summary>
    private void ProcessBatch(CancellationToken ct)
    {
        const int totalItems = 50;
        for (var i = 0; i < totalItems; i++)
        {
            ct.ThrowIfCancellationRequested();

            // Simulate CPU work
            Thread.SpinWait(100_000);

            if (i % 10 == 0)
                _logger.LogInformation("  Processed {Current}/{Total}", i + 1, totalItems);
        }

        _logger.LogInformation("  Batch of {Total} items processed.", totalItems);
    }
}
