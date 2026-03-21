# Changelog

All notable changes to the AI-DLC framework will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [Unreleased]

### Added
- **Guardrails**: `security-rules.yaml`, `performance-rules.yaml`, `compliance-rules.yaml`, `output-validation.md`
- **Core Prompts**: `error-handling.md`, `quality-standards.md`
- **SDLC Prompts**: `requirements-gathering.md`, `architecture-decision.md`, `bolt-sprint.md`, `cicd-pipeline.md`
- **Language Prompts**: Java (`code-generation-java.md`), JavaScript (`code-generation-js.md`), TypeScript (`code-generation-ts.md`)
- **Example**: End-to-end TaskFlow walkthrough in `prompt-library/examples/`
- Per-starter `README.md` files for all 7 greenfield starters
- Per-starter `.gitignore` files for all 7 greenfield starters
- `.editorconfig` at repo root for consistent formatting
- Integration starter guidance (`04integrations/greenfield/README.md`)
- Data pipeline starter guidance (`05data-platform/greenfield/starter/README.md`)
- Shared health-check module (`shared/utilities/health-check.md`)
- Non-greenfield guidance READMEs (legacy-modernization, cloud-migration, digital-transformation)
- `CHANGELOG.md` (this file)
- `PORT-MAPPING.md` for service port reference

### Changed
- **Bash script** (`dev-start.sh`): Full feature parity with PowerShell — scaffold, list, project-type support
- **Prompt index** (`prompt-index.md`): Right-sized with ✅/📋 status indicators and accurate file references
- **Feature model**: Unified across React and Flutter to match backend `{id, name, description}` contract
- **Flutter**: Configurable API base URL via `--dart-define` (removed hardcoded emulator IP)
- **Prompt library stats**: Updated to honest counts ("15+ templates, 50+ planned")
- **Prompt library status**: Changed from "Production Ready" to "Active Development"
- Python equivalents added to `patterns-and-practices.md` (error handling, async patterns)
- Variable syntax standardised to `{{VARIABLE}}` in `code-health-assessment.md`

### Fixed
- React `nginx.conf` missing security headers (X-Frame-Options, X-Content-Type-Options, Referrer-Policy)
- `02frontend/README.md` missing Blazor section
- `WORKFLOW-FRAMEWORK.md` broken paths to workflow files (now use subdirectory structure)

---

## [0.1.0] — 2024-03-20

### Added
- Initial framework structure with 5 major sections (backend, frontend, mobile, integrations, data)
- Backend starters: .NET API, .NET Worker, Python FastAPI
- Frontend starters: Angular, Blazor, React, React MFE
- Mobile starter: Flutter
- Prompt library with orchestration workflows, agent definitions, and coding standards
- Development scripts (`dev-start.ps1`, `dev-start.sh`)
- Docker Compose configuration for local development
- GitHub Actions CI workflows (8 pipelines)
- Documentation: CONTRIBUTING, NAVIGATION, framework guides
