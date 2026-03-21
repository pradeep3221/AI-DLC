# Contributing to AI-DLC Framework

Thank you for your interest in improving the AI-DLC Framework! This document outlines how to contribute effectively.

---

## How to Contribute

### Reporting Issues
- Open a GitHub Issue with a clear title and description
- Include the file path(s) affected
- For broken links, specify the source file and the target path

### Suggesting Improvements
- Open an Issue tagged `enhancement`
- Describe the problem and proposed solution
- Reference existing documentation where applicable

### Submitting Changes

1. **Fork** the repository
2. **Create a branch** from `main` (`git checkout -b fix/description`)
3. **Make your changes** following the conventions below
4. **Test**: Verify all internal links resolve correctly
5. **Commit** with a clear message (e.g., `fix: correct broken link in NAVIGATION.md`)
6. **Open a Pull Request** against `main`

---

## Conventions

### File & Folder Naming
- Use lowercase with hyphens: `legacy-modernization/`, `code-review-checklist.md`
- Tech-stack folders use numbered prefixes: `project-starters/02-backend/`, `project-starters/03-frontend/`, `project-starters/04-mobile/`, `project-starters/05-integration-platform/`, `project-starters/06-data-platform/`
- Example files: `README-EXAMPLE.md`
- Empty directories tracked via `.gitkeep`

### Documentation Style
- Markdown for all documentation
- Use relative links (not absolute) for internal references
- Include numbered-prefix paths when linking to tech-stack folders
- Keep a consistent heading hierarchy (H1 for title, H2 for sections, H3 for subsections)

### Prompt Library
For detailed contribution guidelines (prompt template, testing checklist, PR review process, style guide, naming conventions), see the comprehensive **[Prompt Library Contribution Guide](prompt-library/docs/CONTRIBUTION-GUIDE.md)**.

Key rules:
- Prompts go in the appropriate subfolder under `prompt-library/`
- Follow the existing YAML frontmatter format for prompt metadata
- Update `prompt-index.md` when adding new prompts
- Ensure new prompts are referenced in the relevant workflow(s)

### Guardrails & Config
- `prompt-library-config.yaml` must remain valid, parseable YAML (no markdown fences)
- Guardrail rules in `prompt-library/guardrails/` follow the existing schema

---

## Code of Conduct

- Be respectful and constructive
- Focus feedback on the work, not the person
- Help others learn from your experience

---

## Questions?

See [NAVIGATION.md](NAVIGATION.md) for finding your way around, or open an Issue for help.
