# Prompt Versioning Strategy

---

**Version**: 1.0.0  
**Owner**: Prompt Engineering Team  
**Last Updated**: March 21, 2026

---

## Overview

All prompts in this library are treated as **Prompt-as-Code** — versioned, reviewed, tested, and deployed just like application source code. This document defines the versioning, governance, and lifecycle management strategy.

---

## Version Format

Prompts follow **Semantic Versioning (SemVer)**: `MAJOR.MINOR.PATCH`

| Component | When to Increment | Example |
|---|---|---|
| **MAJOR** | Breaking change — output format changes, removed sections, incompatible with previous consumers | 1.0.0 → 2.0.0 |
| **MINOR** | New capability — added sections, new variables, expanded instructions | 1.0.0 → 1.1.0 |
| **PATCH** | Bug fix — typo correction, wording clarification, minor improvement | 1.0.0 → 1.0.1 |

---

## Frontmatter Metadata Standard

Every prompt file **must** include YAML-style metadata in its header:

```markdown
# Prompt Title

---

**Phase**: Development
**Version**: 1.2.0
**Agents**: Coding Agent, Review Agent
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf
**Use Case**: Brief description
**Last Updated**: March 21, 2026

---
```

### Required Fields

| Field | Description | Example |
|---|---|---|
| **Phase** | SDLC phase or category | Development, Planning, Architecture |
| **Version** | SemVer string | 1.0.0 |
| **Compatible** | AI tools this prompt works with | GitHub Copilot, Cursor, Claude Code |
| **Last Updated** | Date of last modification | March 21, 2026 |

### Optional Fields

| Field | Description | Example |
|---|---|---|
| **Agents** | AI-DLC agents that use this prompt | Coding Agent, Review Agent |
| **Owner** | Team or person responsible | Platform Team |
| **Use Case** | When to use this prompt | Greenfield backend services |
| **Deprecated** | If true, prompt is scheduled for removal | true |
| **Superseded-By** | ID of the replacement prompt | code-gen-v2 |

---

## Git-Based Versioning Workflow

### Branch Strategy

```
main                    ← stable, released prompts
├── prompt/add-debugging-prompt     ← new prompt
├── prompt/improve-code-gen         ← prompt improvement
└── prompt/v2-architecture-prompts  ← major version bump
```

### Pull Request Process

1. Create a feature branch with `prompt/` prefix
2. Make changes to prompt files
3. Update the version in the prompt header
4. Update `CHANGELOG.md` with the change description
5. Run validation: `python scripts/validate_frontmatter.py`
6. Create PR with:
   - **What** changed
   - **Why** it changed
   - **Testing** — example output from the updated prompt
7. Require at least 1 reviewer
8. Merge to `main`

### Release Tags

For significant library-wide releases:

```bash
# Tag format: prompt-lib-vMAJOR.MINOR.PATCH
git tag prompt-lib-v2.0.0
git push origin prompt-lib-v2.0.0
```

---

## Prompt Lifecycle

```
┌─────────┐     ┌────────┐     ┌────────┐     ┌────────────┐     ┌─────────┐
│  Draft   │ ──► │ Review │ ──► │ Active │ ──► │ Deprecated │ ──► │ Retired │
└─────────┘     └────────┘     └────────┘     └────────────┘     └─────────┘
```

| State | Description | Visibility |
|---|---|---|
| **Draft** | Under development, not ready for use | Feature branch only |
| **Review** | In PR, being reviewed by team | PR only |
| **Active** | Merged to main, available for use | Public |
| **Deprecated** | Marked for removal, superseded by newer version | Public (with warning) |
| **Retired** | Removed from the library | Archived in git history |

### Deprecation Rules

- Add `**Deprecated**: true` to the prompt header
- Add `**Superseded-By**: <new-prompt-id>` if a replacement exists
- Deprecated prompts remain available for **at least 1 major version cycle**
- Add a deprecation notice at the top of the prompt file:

```markdown
> ⚠️ **DEPRECATED** — This prompt is deprecated and will be removed in v3.0.0.
> Use [new-prompt-name](path/to/new-prompt.md) instead.
```

---

## Prompt Registry

The [prompt-index.md](../prompt-index.md) file serves as the central registry. It is the source of truth for all available prompts and their locations.

### Automated Validation

The `scripts/validate_frontmatter.py` script ensures:

- [ ] All prompts have valid metadata headers
- [ ] Version numbers follow SemVer format
- [ ] Required fields are present
- [ ] Last Updated date is valid
- [ ] No duplicate prompt IDs
- [ ] Referenced files exist

Run before every PR merge:

```bash
python scripts/validate_frontmatter.py
```

---

## Prompt-as-Code Principles

1. **Git is the source of truth** — All prompts live in this repository
2. **Every change is reviewed** — No direct commits to main
3. **Every change is documented** — CHANGELOG.md is always updated
4. **Every prompt is testable** — Can be executed via the Prompt Engine
5. **Metadata is mandatory** — No prompt without proper frontmatter
6. **Backward compatibility matters** — Breaking changes require major version bumps
7. **Prompts are modular** — Each prompt is self-contained and composable
8. **Variables are standardized** — Use `{{UPPER_SNAKE_CASE}}` consistently

---

## Changelog Format

Use [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format:

```markdown
## [1.2.0] - March 21, 2026

### Added
- New TypeScript-specific variant for code generation

### Changed
- Improved error handling section with retry patterns

### Deprecated
- Legacy code-review prompt (use pr-review instead)

### Removed
- Removed outdated Python 2 references
```

---

## Integration with Prompt Engine

The versioning strategy integrates with the Prompt Engine (`engine/`):

1. **Template Loading**: Engine reads metadata to identify prompts
2. **Version Selection**: Consumers can request a specific version
3. **Deprecation Warnings**: Engine logs warnings when deprecated prompts are used
4. **Validation**: Engine validates frontmatter before rendering
