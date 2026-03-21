# Angular 18 SPA Starter

Standalone Angular 18 application with lazy-loaded routes, OnPush change detection, and typed HTTP service.

## Quick Start

```bash
npm install
ng serve
```

Open [http://localhost:4200](http://localhost:4200).

## Project Structure

```
├── Dockerfile
├── nginx.conf
├── angular.json
├── package.json
├── tsconfig.json
├── src/
│   ├── main.ts
│   ├── environments/environment.ts
│   └── app/
│       ├── app.component.ts
│       ├── app.config.ts
│       ├── app.routes.ts            # Lazy-loaded routes
│       ├── pages/
│       │   ├── home/
│       │   ├── features/
│       │   └── not-found/
│       └── services/
│           └── feature.service.ts   # Typed HTTP CRUD service
```

## Key Features

- **Standalone components** (no NgModules)
- **Lazy-loaded routes** via `loadComponent()`
- **OnPush change detection** default
- **Typed `HttpClient`** with `withFetch()`
- **Production budgets** (500 kB warn / 1 MB error)
- **Security headers** in nginx.conf

## Running Tests

```bash
ng test
```

## Docker

```bash
docker build -t aidlc-angular .
docker run -p 4200:80 aidlc-angular
```

## Conventions

This starter follows the [AI-DLC Angular Guide](../../README.md).
