# .NET 8 Worker Service Starter

Background worker service demonstrating three patterns: scheduled (cron), queued (Channel), and CPU-intensive batch processing.

## Quick Start

```bash
dotnet run --project src/AiDlc.Worker
```

## Project Structure

```
├── AiDlc.Worker.sln
├── Dockerfile
├── src/AiDlc.Worker/
│   ├── Program.cs
│   ├── Workers/
│   │   ├── ScheduledWorker.cs      # Cron-based via Cronos
│   │   ├── QueuedWorker.cs         # Bounded Channel<T> work queue
│   │   └── CpuIntensiveWorker.cs   # Long-running batch processor
│   └── appsettings.json
└── tests/AiDlc.Worker.Tests/
    └── WorkerTests.cs
```

## Configuration

Edit `appsettings.json`:

```jsonc
{
  "Worker": {
    "Schedule": "*/5 * * * *",    // Cron expression (every 5 min)
    "QueueCapacity": 100,
    "CpuIntervalMinutes": 30
  }
}
```

## Running Tests

```bash
dotnet test
```

## Docker

```bash
docker build -t aidlc-dotnet-worker .
docker run aidlc-dotnet-worker
```

## Conventions

This starter follows the [AI-DLC .NET Guide](../../README.md).
