# Project Starters

> Curated starter templates organized by technology stack and project type.

## Overview

This directory contains all project starter templates used by the AI-DLC framework. Each starter provides a pre-configured foundation tailored to a specific technology stack and project scenario.

## Directory Structure

| # | Folder | Description |
|---|--------|-------------|
| 01 | [01-general](01-general/) | Cross-cutting guidance, project-type decision matrix |
| 02 | [02-backend](02-backend/) | Backend services — .NET, Python |
| 03 | [03-frontend](03-frontend/) | Frontend applications — Angular, Blazor, React |
| 04 | [04-mobile](04-mobile/) | Mobile applications — Flutter |
| 05 | [05-integration-platform](05-integration-platform/) | Integration & API platform starters |
| 06 | [06-data-platform](06-data-platform/) | Data platform & analytics starters |
| 07 | [07-operations](07-operations/) | Operations & infrastructure *(placeholder)* |
| 08 | [08-strategic](08-strategic/) | Strategic & governance *(placeholder)* |

## Project Types

Each technology folder contains up to four project-type sub-folders:

| Project Type | When to Use |
|---|---|
| **greenfield** | Brand-new projects starting from scratch |
| **legacy-modernization** | Upgrading or replacing existing legacy systems |
| **cloud-migration** | Moving on-premises workloads to the cloud |
| **digital-transformation** | Re-imagining business processes with modern tech |

## Available Starters

> **Legend**: ✅ Scaffolded (runnable code) | 📖 Guidance README | 📋 Planned (folder reserved)

### Backend (`02-backend/`)

| Technology | Greenfield | Legacy Mod | Cloud Migration | Digital Transform |
|---|:---:|:---:|:---:|:---:|
| .NET | ✅ | 📖 | 📖 | 📖 |
| Python | ✅ | � | 📖 | 📖 |

### Frontend (`03-frontend/`)

| Technology | Greenfield | Legacy Mod | Cloud Migration | Digital Transform |
|---|:---:|:---:|:---:|:---:|
| Angular | ✅ | � | 📖 | 📖 |
| Blazor | ✅ | 📖 | 📖 | 📖 |
| React | ✅ | 📖 | 📖 | 📖 |

### Mobile (`04-mobile/`)

| Technology | Greenfield | Legacy Mod | Cloud Migration | Digital Transform |
|---|:---:|:---:|:---:|:---:|
| Flutter | ✅ | � | 📖 | 📖 |

### Integration Platform (`05-integration-platform/`)

| Greenfield | Legacy Mod | Cloud Migration | Digital Transform |
|:---:|:---:|:---:|:---:|
| 📖 | 📋 | 📋 | 📋 |

### Data Platform (`06-data-platform/`)

| Greenfield | Legacy Mod | Cloud Migration | Digital Transform |
|:---:|:---:|:---:|:---:|
| 📖 | 📋 | 📋 | 📋 |

## Quick Start

1. **Identify your stack** — Choose the technology folder (e.g., `02-backend/dotnet/`)
2. **Pick the project type** — Select the scenario that matches your initiative (e.g., `greenfield/`)
3. **Follow the starter README** — Each starter contains a `README.md` with setup instructions

```bash
# Example: Start a new .NET backend project
cd project-starters/02-backend/dotnet/greenfield
cat README.md
```

## Adding a New Starter

1. Create the technology folder under the appropriate category (e.g., `02-backend/go/`)
2. Add the four project-type sub-folders: `greenfield/`, `legacy-modernization/`, `cloud-migration/`, `digital-transformation/`
3. Include a `README.md` in each with setup instructions
4. Update this README with the new entry

## Related

- [Project Type Decision Matrix](01-general/project-type-decision-matrix.md) — Guidance on choosing the right project type
- [Project Setup Guide](../docs/guides/project-setup.md) — Step-by-step setup instructions
- [Prompt Library](../prompt-library/) — AI prompts organized by SDLC phase
