# Blazor WebAssembly PWA Starter

.NET 8 Blazor WebAssembly progressive web app with offline support, service worker, and bUnit tests.

## Quick Start

```bash
dotnet run --project src/AiDlc.BlazorPwa
```

Open [https://localhost:5001](https://localhost:5001).

## Project Structure

```
├── AiDlc.BlazorPwa.sln
├── Dockerfile
├── nginx.conf
├── src/AiDlc.BlazorPwa/
│   ├── Program.cs
│   ├── App.razor
│   ├── Layout/MainLayout.razor
│   ├── Pages/
│   │   ├── Home.razor
│   │   └── Features.razor
│   ├── Models/Feature.cs
│   ├── Services/FeatureService.cs   # Typed HTTP CRUD service
│   └── wwwroot/
│       ├── service-worker.js        # PWA offline support
│       └── manifest.webmanifest
└── tests/AiDlc.BlazorPwa.Tests/
    └── HomeTests.cs                 # bUnit + xUnit + FluentAssertions
```

## Key Features

- **PWA** with service worker and web manifest
- **Installable** on desktop and mobile
- **Security headers** (X-Frame-Options, X-Content-Type-Options, Referrer-Policy)
- **WASM MIME types** configured in nginx
- **bUnit tests** for component rendering

## Running Tests

```bash
dotnet test
```

## Docker

```bash
docker build -t aidlc-blazor .
docker run -p 5200:80 aidlc-blazor
```

## Conventions

This starter follows the [AI-DLC Blazor Guide](../../README.md).
