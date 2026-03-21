# Angular Frontend

Angular single-page application (SPA) projects for the AI-DLC Framework.

## Project Types
| Folder | Description |
|--------|-------------|
| `greenfield/` | New development with Angular 18 |
| `legacy-modernization/` | AngularJS → Angular migration |
| `digital-transformation/` | Adding modern SPA to existing systems |
| `cloud-migration/` | Deploying Angular apps to cloud |

## Greenfield Starter
A ready-to-run Angular 18 SPA scaffold lives in [`greenfield/starter/`](greenfield/starter/).

```bash
cd greenfield/starter
npm install
npm start        # http://localhost:4200
```

### Features
- Standalone components (no NgModules)
- Lazy-loaded routes
- OnPush change detection by default
- Typed HTTP client
- SCSS styling
- Karma/Jasmine tests
- Dockerfile + nginx
- GitHub Actions CI
