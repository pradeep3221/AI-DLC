# Blazor Frontend

Blazor WebAssembly progressive web app (PWA) projects for the AI-DLC Framework.

## Project Types
| Folder | Description |
|--------|-------------|
| `greenfield/` | New development with Blazor WASM (.NET 8) |
| `legacy-modernization/` | Migrating WinForms/WPF to Blazor |
| `digital-transformation/` | Adding PWA to existing .NET systems |
| `cloud-migration/` | Deploying Blazor apps to cloud |

## Greenfield Starter
A ready-to-run Blazor WebAssembly PWA scaffold lives in [`greenfield/starter/`](greenfield/starter/).

```bash
cd greenfield/starter
dotnet run --project src/AiDlc.BlazorPwa
# http://localhost:5000
```

### Features
- Blazor WebAssembly standalone (.NET 8)
- PWA with service worker (installable, offline-ready)
- Typed HTTP services
- Component-based layout
- bUnit tests
- Dockerfile + nginx
- GitHub Actions CI
