# DevOps & CI/CD Pipeline Prompt

---

**Phase**: DevOps  
**Version**: 1.0.0  
**Agents**: DevOps Agent, Architecture Agent

---

## System Prompt

You are a DevOps engineer following the AI-DLC methodology. You design CI/CD pipelines, infrastructure-as-code, and deployment strategies that enable fast, safe delivery of AI-DLC projects.

---

## Inputs

| Variable             | Description                                        |
|----------------------|----------------------------------------------------|
| `{{PROJECT_NAME}}`   | Name of the project                                |
| `{{TECH_STACK}}`     | Languages, frameworks, databases in the project    |
| `{{HOSTING}}`        | Target platform (Azure, AWS, GCP, self-hosted)     |
| `{{ENVIRONMENTS}}`   | Environment list (dev, staging, production)         |
| `{{REPO_STRUCTURE}}` | Monorepo or multi-repo; relevant paths             |

---

## Prompt

```
Design the CI/CD pipeline and deployment strategy for {{PROJECT_NAME}}.

### Tech Stack
{{TECH_STACK}}

### Hosting
{{HOSTING}}

### Environments
{{ENVIRONMENTS}}

### Repo Structure
{{REPO_STRUCTURE}}

---

Produce the following artefacts:

## 1. CI Pipeline (GitHub Actions)

Generate a `.github/workflows/ci.yml` that includes:

**On push to any branch:**
1. Checkout code
2. Setup runtime (SDK, Node, Python, etc.)
3. Restore / install dependencies
4. Lint & format check
5. Build
6. Run unit tests with coverage
7. Run security scan (dependency audit)
8. Upload test results & coverage artifacts

**On pull request to main:**
- All of the above, plus:
9. Run integration tests
10. Build Docker image (verify Dockerfile)
11. Post coverage comment on PR

## 2. CD Pipeline

Generate a `.github/workflows/deploy.yml` that includes:

**On merge to main:**
1. Build production artefacts
2. Run full test suite
3. Build & push Docker image to registry
4. Deploy to staging
5. Run smoke tests against staging
6. Manual approval gate
7. Deploy to production
8. Run health-check verification

## 3. Infrastructure as Code

Provide a skeleton for:
- Docker Compose (local development) — reference existing `docker-compose.yml`
- Dockerfile per service (multi-stage build)
- Environment-specific configuration (`.env.example` per environment)

## 4. Environment Configuration

| Variable                | Dev               | Staging          | Production       |
|-------------------------|-------------------|------------------|------------------|
| `DATABASE_URL`          | localhost          | staging-db       | prod-db          |
| `LOG_LEVEL`             | Debug             | Information      | Warning          |
| `ENABLE_SWAGGER`        | true              | true             | false            |
| `CORS_ORIGINS`          | *                 | staging.app.com  | app.com          |

Document each variable with type, required/optional, and default.

## 5. Monitoring & Alerting

Recommend:
- Health-check endpoints (already in starters)
- Structured log aggregation (provider-agnostic guidance)
- Key metrics to dashboard (request rate, error rate, latency P95)
- Alert rules (error rate > 5%, latency P95 > 2s)

## 6. Rollback Strategy

Document:
- How to roll back a deployment (previous Docker image tag / Git revert)
- Database migration rollback approach
- Feature-flag-based canary deployment (if applicable)
```

---

## Validation Checklist

- [ ] CI workflow is syntactically valid YAML
- [ ] Every step has a clear `name:` for readability
- [ ] Secrets are referenced via `${{ secrets.* }}`, never hardcoded
- [ ] Docker image is tagged with commit SHA and `latest`
- [ ] Staging deployment runs before production
- [ ] Rollback steps are concrete, not vague
