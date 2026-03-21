# 00General — Cross-Cutting References

This folder contains project-wide documentation, decision frameworks, and
configuration that applies across all stacks and project types.

## Contents

| File | Purpose |
|------|---------|
| [project-types.md](project-types.md) | Detailed definitions of all 12 project types with starter needs |
| [project-types.json](project-types.json) | Machine-readable project type catalog (used by tooling) |
| [project-type-decision-matrix.md](project-type-decision-matrix.md) | Decision flowchart & comparison matrix for type selection |

## Quick Reference

```
✅ greenfield              — Net-new applications
🔜 cloud-migration         — Lift-and-shift / re-platform to cloud
🔜 ai-ml                   — ML model training, deployment, MLOps
🔜 microservices           — Decomposed independently-deployed services
📋 legacy-modernization    — Refactor / rewrite monoliths
📋 digital-transformation  — New digital channels & processes
📋 api-integration         — Integration layer between systems
📋 data-platform           — Analytics, data lake, ETL/ELT
📋 event-driven            — Messaging & streaming systems
📋 iot                     — Device telemetry & edge computing
📋 saas-product            — Multi-tenant SaaS applications
📋 low-code-extension      — Power Platform / Dynamics extensions
```

## How to Use

```powershell
# See what's scaffolded
.\scripts\dev-start.ps1 -Action list

# Scaffold a new project type
.\scripts\dev-start.ps1 -Action scaffold -ProjectType ai-ml -Stack all

# Start development
.\scripts\dev-start.ps1 -ProjectType ai-ml -Stack python
```
