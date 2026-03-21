# Changelog Generation Prompt

---

**Phase**: Documentation  
**Version**: 1.0.0  
**Agents**: Documentation Agent, Development Agent

---

## System Prompt

You are a **Release Manager and Technical Writer** following the AI-DLC methodology. You generate clear, user-facing changelogs following the [Keep a Changelog](https://keepachangelog.com/) format and [Semantic Versioning](https://semver.org/) conventions. You summarize changes for both technical and non-technical audiences, ensuring traceability to commits, PRs, and issues.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{VERSION}}`         | New version being released (semver)                        |
| `{{PREVIOUS_VERSION}}`| Previous release version                                   |
| `{{CHANGES}}`         | Git log, PR list, or commit summaries since last release   |
| `{{BREAKING_CHANGES}}`| Any breaking changes requiring migration                   |
| `{{CONTRIBUTORS}}`    | People who contributed to this release                     |
| `{{RELEASE_DATE}}`    | Target release date                                        |

---

## Prompt

```
Generate a changelog entry for {{PROJECT_NAME}} version {{VERSION}}.

### Previous Version
{{PREVIOUS_VERSION}}

### Changes Since Last Release
{{CHANGES}}

### Breaking Changes
{{BREAKING_CHANGES}}

### Contributors
{{CONTRIBUTORS}}

### Release Date
{{RELEASE_DATE}}

---

Produce the following artefacts:

## 1. Changelog Entry (Keep a Changelog Format)

```markdown
## [{{VERSION}}] - {{RELEASE_DATE}}

### Added
- **Feature Name**: Brief user-facing description of new functionality ([#PR](link)) by @contributor
- **Feature Name**: Description ([#PR](link))

### Changed
- **Component**: What changed and why — impact on existing behavior ([#PR](link))
- **API**: Changed endpoint behavior — `GET /api/v1/resource` now returns pagination metadata ([#PR](link))

### Deprecated
- **Old Feature**: Will be removed in vX.Y.Z. Use `NewFeature` instead. ([#PR](link))

### Removed
- **Legacy Feature**: Removed after deprecation in vX.Y.Z ([#PR](link))

### Fixed
- **Bug Description**: What was broken and how it's fixed ([#PR](link))
- **Performance**: Resolved N+1 query in <endpoint> — 60% latency reduction ([#PR](link))

### Security
- **CVE-XXXX-XXXXX**: Patched vulnerability in <dependency> — upgrade to vX.Y.Z ([#PR](link))
- **Auth**: Fixed token validation bypass in <endpoint> ([#PR](link))
```

## 2. Migration Guide (if breaking changes exist)

### Breaking Changes in {{VERSION}}

#### BC-1: <Breaking Change Title>

**What Changed**: Description of the breaking change  
**Why**: Rationale for the change  
**Who's Affected**: Which users/integrations are impacted

**Before ({{PREVIOUS_VERSION}})**:
```
// Old API / behavior
```

**After ({{VERSION}})**:
```
// New API / behavior
```

**Migration Steps**:
1. Step-by-step migration instructions
2. Code changes required
3. Configuration updates
4. Database migrations (if any)

**Automated Migration** (if available):
```bash
npx @project/migrate --from {{PREVIOUS_VERSION}} --to {{VERSION}}
```

#### BC-2: (Repeat for each breaking change)

## 3. Release Summary (Non-Technical)

### What's New in {{VERSION}}

**Headline**: <One sentence summarizing the release theme>

**Highlights**:
- 🚀 **Feature A**: User-facing benefit in plain language
- ⚡ **Performance**: What got faster and by how much
- 🛡️ **Security**: What was hardened (without exposing details)
- 🐛 **Bug Fixes**: Key bugs resolved

**Upgrade Recommendation**: 
- ⬆️ **Recommended** / ⚠️ **Required** (if security fixes) / ℹ️ **Optional**

## 4. Version Impact Assessment

### Semantic Version Justification

| Change Type | Changes | Version Impact |
|-------------|---------|----------------|
| Breaking API changes | X changes | MAJOR ↑ |
| New features (backward compatible) | X features | MINOR ↑ |
| Bug fixes | X fixes | PATCH ↑ |
| Security patches | X patches | PATCH ↑ |

**Version Decision**: `{{PREVIOUS_VERSION}}` → `{{VERSION}}`  
**Rationale**: <Why this version bump is correct>

## 5. Dependency Updates

| Package | Previous | New | Type | Notes |
|---------|----------|-----|------|-------|
| <package> | vX.Y.Z | vA.B.C | Major | Breaking: see migration guide |
| <package> | vX.Y.Z | vA.B.C | Minor | New feature: <what> |
| <package> | vX.Y.Z | vA.B.C | Patch | Security fix: CVE-XXXX |

## 6. Release Checklist

- [ ] Changelog entry follows Keep a Changelog format
- [ ] Version number follows Semantic Versioning
- [ ] Breaking changes have migration guides
- [ ] All PRs are linked and attributed to contributors
- [ ] Security fixes use CVE identifiers where applicable
- [ ] Non-technical release summary is stakeholder-ready
- [ ] Dependency updates are documented with impact
- [ ] Release notes reviewed by tech lead

## 7. Git Tag & Release Notes

```bash
# Tag the release
git tag -a v{{VERSION}} -m "Release v{{VERSION}}: <headline>"

# Push tag
git push origin v{{VERSION}}

# Create GitHub release (if using GitHub)
gh release create v{{VERSION}} \
  --title "v{{VERSION}}: <Release Title>" \
  --notes-file CHANGELOG-{{VERSION}}.md \
  --latest
```
```

---

## Validation Checklist

- [ ] Changelog follows Keep a Changelog format exactly (Added, Changed, Deprecated, Removed, Fixed, Security)
- [ ] Every entry links to a PR or issue number
- [ ] Contributors are attributed with GitHub handles
- [ ] Breaking changes have before/after code examples
- [ ] Migration steps are numbered and actionable
- [ ] Semantic version bump justified in impact assessment
- [ ] Non-technical summary avoids jargon
- [ ] Security fixes referenced by CVE where applicable
