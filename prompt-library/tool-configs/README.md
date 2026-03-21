# AI Coding Tool Configurations

> Template configuration and instruction files for popular AI coding tools.

## Overview

This directory contains ready-to-use configuration templates for AI coding assistants. Copy the relevant file(s) to your project root and customize the `{{PLACEHOLDER}}` variables.

## Supported Tools

| Tool | Config File | Target Location | Description |
|---|---|---|---|
| GitHub Copilot | [copilot-instructions.md](copilot-instructions.md) | `.github/copilot-instructions.md` | Custom instructions for Copilot Chat |
| Cursor | [.cursorrules](.cursorrules) | Project root `.cursorrules` | Project-level rules for Cursor AI |
| Claude Code | [CLAUDE.md](CLAUDE.md) | Project root `CLAUDE.md` | Project context for Claude Code |
| Windsurf | [.windsurfrules](.windsurfrules) | Project root `.windsurfrules` | Rules for Windsurf / Codeium |
| Gravity | [gravity-config.yaml](gravity-config.yaml) | `.gravity/config.yaml` | Configuration for Gravity AI |
| Generic | [.ai-instructions.md](.ai-instructions.md) | Project root | Universal instructions (any tool) |

## Quick Start

```bash
# For GitHub Copilot
mkdir -p .github
cp tool-configs/copilot-instructions.md .github/copilot-instructions.md

# For Cursor
cp tool-configs/.cursorrules .cursorrules

# For Claude Code
cp tool-configs/CLAUDE.md CLAUDE.md

# For Windsurf
cp tool-configs/.windsurfrules .windsurfrules
```

Then open the file and replace all `{{PLACEHOLDER}}` values with your project specifics.

## Customization

Each template includes placeholders for:

| Placeholder | Example Value |
|---|---|
| `{{PROJECT_NAME}}` | MyWebApp |
| `{{PRIMARY_LANGUAGE}}` | C# |
| `{{FRAMEWORK}}` | ASP.NET Core 8 |
| `{{ARCHITECTURE}}` | Clean Architecture |
| `{{DATABASE}}` | PostgreSQL |
| `{{TEST_FRAMEWORK}}` | xUnit |
| `{{NAMING_CONVENTION}}` | PascalCase for public, camelCase for private |
| `{{MAX_FUNCTION_LINES}}` | 30 |
| `{{COVERAGE_TARGET}}` | 80 |

## Best Practices

1. **Commit these files** — They help the entire team get consistent AI assistance
2. **Keep them updated** — When patterns change, update the instructions
3. **Be specific** — The more context you provide, the better the AI output
4. **Reference guardrails** — Point to your `guardrails/` YAML files for automated rules
5. **Version alongside code** — These are part of your codebase, not separate config
