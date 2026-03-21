# Port Mapping

Quick reference for all service ports used across AI-DLC starters.

---

## Backend Services

| Service                        | Port  | URL                               | Starter Path                                    |
|--------------------------------|-------|-----------------------------------|-------------------------------------------------|
| .NET API (Kestrel HTTPS)       | 5001  | https://localhost:5001/swagger    | `project-starters/02-backend/dotnet/greenfield/starter/`           |
| .NET API (Kestrel HTTP)        | 5000  | http://localhost:5000             | `project-starters/02-backend/dotnet/greenfield/starter/`           |
| .NET Worker Service            | —     | (no HTTP endpoint)                | `project-starters/02-backend/dotnet/greenfield/starter-worker/`    |
| Python FastAPI                 | 8000  | http://localhost:8000/docs        | `project-starters/02-backend/python/greenfield/starter/`           |

## Frontend Services

| Service                        | Port  | URL                               | Starter Path                                    |
|--------------------------------|-------|-----------------------------------|-------------------------------------------------|
| Angular (ng serve)             | 4200  | http://localhost:4200             | `project-starters/03-frontend/angular/greenfield/starter/`         |
| Blazor WASM (dotnet run)       | 5002  | https://localhost:5002            | `project-starters/03-frontend/blazor/greenfield/starter/`          |
| React (Vite dev)               | 5173  | http://localhost:5173             | `project-starters/03-frontend/react/greenfield/starter/`           |
| React MFE — Shell              | 3000  | http://localhost:3000             | `project-starters/03-frontend/react/greenfield/starter-mfe/`       |
| React MFE — Remote App         | 3001  | http://localhost:3001             | `project-starters/03-frontend/react/greenfield/starter-mfe/`       |

## Mobile

| Service                        | Port  | Notes                             | Starter Path                                    |
|--------------------------------|-------|-----------------------------------|-------------------------------------------------|
| Flutter (Android Emulator)     | —     | Connects to backend via `10.0.2.2:8000` (configurable via `--dart-define=API_BASE_URL`) | `project-starters/04-mobile/flutter/greenfield/starter/` |
| Flutter (Web)                  | 8080  | `flutter run -d chrome`           | `project-starters/04-mobile/flutter/greenfield/starter/`           |

## Docker Compose

Defined in `docker-compose.yml` at repo root:

| Container                      | Internal Port | Host Port | Notes                              |
|--------------------------------|---------------|-----------|-------------------------------------|
| `backend` (Python FastAPI)     | 8000          | 8000      | Maps to http://localhost:8000       |
| `frontend` (React via nginx)   | 80            | 3000      | Maps to http://localhost:3000       |

## Infrastructure (if applicable)

| Service                        | Port  | Notes                              |
|--------------------------------|-------|------------------------------------|
| PostgreSQL                     | 5432  | Default; configure in `.env`       |
| Redis                          | 6379  | Default; configure in `.env`       |
| RabbitMQ                       | 5672  | AMQP protocol                      |
| RabbitMQ Management            | 15672 | http://localhost:15672              |

---

## Avoiding Conflicts

If you run multiple starters simultaneously, verify no port collisions. Key risk areas:
- .NET API (5001) + Blazor (5002) — safe, different ports
- React Vite (5173) + Angular (4200) — safe
- Docker `frontend` (3000) + React MFE Shell (3000) — **conflict** — stop Docker frontend first

## Changing Ports

| Stack       | Configuration File                          |
|-------------|---------------------------------------------|
| .NET        | `launchSettings.json` or `--urls` flag      |
| Python      | `uvicorn --port XXXX`                       |
| Angular     | `ng serve --port XXXX`                      |
| React       | `vite.config.ts` → `server.port`           |
| Flutter     | `--dart-define=API_BASE_URL=http://host:port` |
| Docker      | `docker-compose.yml` → `ports:`            |
