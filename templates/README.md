# Templates

> **Version**: 1.0.0 | **Last Updated**: 2026-03-21

Templates for the AI-DLC two-phase development workflow: **Elaborate → Execute**.

---

## Workflow Overview

```
┌─────────────────────────┐       ┌─────────────────────────┐
│  Mob Elaboration        │       │  Bolt Sprint            │
│  (Plan & Design)        │ ───►  │  (Build & Deliver)      │
│                         │       │                         │
│  • Requirements         │       │  • AI code generation   │
│  • Architecture         │       │  • Testing              │
│  • AI agent briefing    │       │  • Review & deployment  │
│  • Sprint planning      │       │  • Retrospective        │
└─────────────────────────┘       └─────────────────────────┘
```

One **Mob Elaboration** session produces one or more **Bolt Sprint** plans.

---

## Templates

| Template | Purpose | When to Use |
|----------|---------|-------------|
| [mob-elaboration-template.md](mob-elaboration-template.md) | Collaborative planning session | Before starting any new feature, epic, or significant change |
| [bolt-sprint-template.md](bolt-sprint-template.md) | Focused AI-assisted coding sprint | After a Mob Elaboration has defined scope and requirements |

---

## How to Use

### Step 1: Mob Elaboration

1. Copy `mob-elaboration-template.md` to your project's working directory
2. Name it: `MOB-YYYY-MM-DD-NNN-[feature-name].md` (e.g., `MOB-2026-03-21-001-user-auth.md`)
3. Fill in all sections during the collaborative session
4. Review the [Applicable Guardrails](#guardrail-integration) checklist
5. Get sign-off before proceeding to sprints

### Step 2: Bolt Sprint(s)

1. Copy `bolt-sprint-template.md` for **each** sprint identified in the elaboration
2. Name it: `BOLT-YYYY-MM-DD-NNN-[sprint-name].md` (e.g., `BOLT-2026-03-21-001-auth-api.md`)
3. Link back to the parent Mob Elaboration session by Session ID
4. Follow checkpoints during execution
5. Complete the review, deployment, and retrospective sections

---

## Guardrail Integration

Both templates reference the project's guardrail files. Before each session/sprint, review:

| Guardrail | File | Scope |
|-----------|------|-------|
| Coding Standards | [`../prompt-library/guardrails/coding-standards.yaml`](../prompt-library/guardrails/coding-standards.yaml) | Naming, formatting, async, error handling |
| Security Rules | [`../prompt-library/guardrails/security-rules.yaml`](../prompt-library/guardrails/security-rules.yaml) | OWASP Top 10, auth, encryption |
| Performance Rules | [`../prompt-library/guardrails/performance-rules.yaml`](../prompt-library/guardrails/performance-rules.yaml) | Response times, DB queries, caching |
| Hallucination Prevention | [`../prompt-library/guardrails/hallucination-prevention.yaml`](../prompt-library/guardrails/hallucination-prevention.yaml) | No invented APIs, fabricated metrics |
| Compliance Rules | [`../prompt-library/guardrails/compliance-rules.yaml`](../prompt-library/guardrails/compliance-rules.yaml) | Regulatory compliance checks |
| Output Validation | [`../prompt-library/guardrails/output-validation.md`](../prompt-library/guardrails/output-validation.md) | AI output verification |

---

## Related Documentation

- [AI Agent Context Brief](../docs/guides/ai-agent-context-brief.md) — How to brief the AI agent
- [Patterns & Practices](../docs/framework/patterns-and-practices.md) — Approved design patterns
- [AI-DLC Principles](../docs/framework/ai-dlc-principles.md) — Core framework principles
- [Code Review Checklist](../docs/guides/code-review-checklist.md) — Review standards

---

## Naming Conventions

| Item | Format | Example |
|------|--------|---------|
| Mob Elaboration | `MOB-YYYY-MM-DD-NNN-[feature].md` | `MOB-2026-03-21-001-user-auth.md` |
| Bolt Sprint | `BOLT-YYYY-MM-DD-NNN-[sprint].md` | `BOLT-2026-03-21-001-auth-api.md` |

Use sequential numbers (`001`, `002`, ...) within the same day to disambiguate multiple sessions/sprints.

---

## Placeholder Convention

All templates use square-bracket placeholders: `[PLACEHOLDER]`. When filling in a template:

- Replace **all** `[bracketed text]` with actual values
- Remove HTML comments (`<!-- ... -->`) after reading the guidance they contain
- Check off all applicable checklist items (`- [ ]` → `- [x]`)
