using Cronos;

namespace AiDlc.Worker.Workers;

/// <summary>
/// Demonstrates a time-based background worker that executes on a cron schedule.
/// Default schedule: every 5 minutes.  Override via configuration key "Worker:Schedule".
/// </summary>
public sealed class ScheduledWorker : BackgroundService
{
    private readonly ILogger<ScheduledWorker> _logger;
    private readonly CronExpression _cronExpression;
    private readonly TimeZoneInfo _timeZone;

    public ScheduledWorker(ILogger<ScheduledWorker> logger, IConfiguration configuration)
    {
        _logger = logger;
        var cronSchedule = configuration.GetValue<string>("Worker:Schedule") ?? "*/5 * * * *";
        _cronExpression = CronExpression.Parse(cronSchedule);
        _timeZone = TimeZoneInfo.Local;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ScheduledWorker started. Schedule: {Cron}", _cronExpression.ToString());

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.Now;
            var nextOccurrence = _cronExpression.GetNextOccurrence(now.UtcDateTime, _timeZone);

            if (nextOccurrence is null)
            {
                _logger.LogWarning("No next occurrence found — stopping.");
                break;
            }

            var delay = nextOccurrence.Value - DateTimeOffset.UtcNow;
            if (delay > TimeSpan.Zero)
            {
                _logger.LogInformation("Next run at {Next} (in {Delay})", nextOccurrence, delay);
                await Task.Delay(delay, stoppingToken);
            }

            if (stoppingToken.IsCancellationRequested) break;

            try
            {
                await DoScheduledWorkAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during scheduled work execution");
            }
        }
    }

    private Task DoScheduledWorkAsync(CancellationToken ct)
    {
        // TODO: Replace with real scheduled logic (data sync, cleanup, reports, etc.)
        _logger.LogInformation("[{Time}] Scheduled work executed", DateTimeOffset.Now);
        return Task.CompletedTask;
    }
}
