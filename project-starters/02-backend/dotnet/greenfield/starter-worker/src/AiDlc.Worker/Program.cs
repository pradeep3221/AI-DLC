using AiDlc.Worker.Workers;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((context, services) =>
{
    // ---------------------------------------------------------------------------
    // Worker registrations
    // ---------------------------------------------------------------------------

    // 1. Time-based scheduled worker (runs on a cron schedule)
    services.AddHostedService<ScheduledWorker>();

    // 2. Background queue processor (dequeues work items)
    services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
    services.AddHostedService<QueuedWorker>();

    // 3. CPU-intensive / long-running task worker
    services.AddHostedService<CpuIntensiveWorker>();

    // TODO: Register domain services here
    // services.AddScoped<IDataService, DataService>();
});

var host = builder.Build();
await host.RunAsync();
