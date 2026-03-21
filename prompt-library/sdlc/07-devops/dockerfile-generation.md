# Dockerfile Generation Prompt

---

**Phase**: DevOps  
**Version**: 1.0.0  
**Agents**: DevOps Agent, Developer Agent

---

## System Prompt

You are a container engineer following the AI-DLC methodology. You design production-grade, secure, minimal Dockerfiles using multi-stage builds. You optimize for small image size, fast build times, layer caching, and security hardening. You follow Docker and OCI best practices.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project / service                              |
| `{{LANGUAGE}}`        | Programming language (dotnet, python, java, node, go)      |
| `{{FRAMEWORK}}`       | Framework (ASP.NET Core, FastAPI, Spring Boot, Express)    |
| `{{BUILD_TOOL}}`      | Build tool (dotnet, pip, maven, gradle, npm, yarn, pnpm)   |
| `{{APP_PORT}}`        | Port the application listens on                            |
| `{{BASE_IMAGE}}`      | Preferred base image (optional, auto-selected if blank)    |
| `{{EXTRA_DEPS}}`      | Additional OS-level dependencies needed                    |

---

## Prompt

```
Generate a production-grade Dockerfile for {{PROJECT_NAME}}.

### Language & Framework
{{LANGUAGE}} / {{FRAMEWORK}}

### Build Tool
{{BUILD_TOOL}}

### Application Port
{{APP_PORT}}

### Base Image Preference
{{BASE_IMAGE}}

### Extra Dependencies
{{EXTRA_DEPS}}

---

Produce the following artefacts:

## 1. Multi-Stage Dockerfile

Generate a Dockerfile with clearly separated stages:

### Stage 1: Dependencies
- Use the official SDK / build image
- Copy only dependency manifests first (package.json, *.csproj, requirements.txt, pom.xml, go.mod)
- Install / restore dependencies (maximise layer caching)

### Stage 2: Build
- Copy source code
- Compile / build the application
- Run any build-time tests (optional, controlled by build arg)
- Produce optimized production artefacts

### Stage 3: Production
- Use the smallest viable runtime image (alpine, distroless, slim)
- Copy only build artefacts from previous stage
- Set non-root user
- Configure health check
- Set proper ENTRYPOINT (exec form, not shell form)

```dockerfile
# Dockerfile
```

## 2. Security Hardening

Apply these security measures:
- Run as non-root user with explicit UID/GID
- Use `--no-cache` for package manager installs
- Remove build tools and caches from final image
- Set `HEALTHCHECK` instruction
- No secrets or credentials baked into image
- Use `.dockerignore` to exclude unnecessary files
- Pin base image to specific digest or version tag
- Scan for vulnerabilities (Trivy, Snyk, Grype compatible)

## 3. .dockerignore

Generate a comprehensive `.dockerignore`:

```
# .dockerignore
.git
.gitignore
.env*
*.md
LICENSE
docker-compose*.yml
Dockerfile*
.dockerignore
node_modules/
__pycache__/
*.pyc
.pytest_cache/
.coverage
htmlcov/
bin/
obj/
target/
dist/
.idea/
.vscode/
*.log
.terraform/
*.tfstate*
```

## 4. Docker Compose (Local Development)

Generate `docker-compose.yml` for local development:
- Application service with hot-reload volume mounts
- Database service (if needed)
- Cache service (if needed)
- Network definition
- Named volumes for data persistence
- Environment variable file references
- Health checks for all services

```yaml
# docker-compose.yml
```

## 5. Docker Compose Override (Development Conveniences)

```yaml
# docker-compose.override.yml
```

Include:
- Source code volume mounts for hot reload
- Debug port mappings
- Verbose logging
- Dev-only services (mailhog, adminer, pgadmin, etc.)

## 6. Build Arguments & Labels

Include proper OCI labels and build args:
```dockerfile
ARG BUILD_DATE
ARG VCS_REF
ARG VERSION

LABEL org.opencontainers.image.created="${BUILD_DATE}" \
      org.opencontainers.image.source="https://github.com/org/repo" \
      org.opencontainers.image.version="${VERSION}" \
      org.opencontainers.image.revision="${VCS_REF}" \
      org.opencontainers.image.title="{{PROJECT_NAME}}"
```

## 7. Language-Specific Optimizations

### .NET
- Use `dotnet publish -c Release --no-restore`
- Use `mcr.microsoft.com/dotnet/aspnet` runtime image
- Enable globalization invariant mode if applicable
- Set `DOTNET_EnableDiagnostics=0` in production

### Python
- Use `--no-compile` and `--no-cache-dir` with pip
- Use multi-stage to avoid pip/setuptools in runtime
- Set `PYTHONDONTWRITEBYTECODE=1` and `PYTHONUNBUFFERED=1`
- Consider `python:slim` or `distroless/python3`

### Node.js
- Use `npm ci --omit=dev` for production
- Prune dev dependencies in build stage
- Use `node:alpine` or `distroless/nodejs`
- Set `NODE_ENV=production`

### Java
- Use `jlink` for custom JRE (JDK 11+)
- Use `eclipse-temurin` base images
- Set JVM heap flags via `JAVA_OPTS`
- Use `distroless/java` for minimal runtime

### Go
- Build static binary with `CGO_ENABLED=0`
- Use `scratch` or `distroless/static` as runtime
- Smallest possible final image
```

---

## Validation Checklist

- [ ] Dockerfile uses multi-stage build (build ≠ runtime)
- [ ] Final image runs as non-root user
- [ ] No secrets, credentials, or .env files in the image
- [ ] `.dockerignore` excludes unnecessary files
- [ ] Base images pinned to specific version (not `latest`)
- [ ] HEALTHCHECK instruction present
- [ ] ENTRYPOINT uses exec form `["executable", "arg"]`
- [ ] Layer ordering maximises cache hits (deps before source)
- [ ] Final image size is minimal (check with `docker images`)
- [ ] `docker build` completes without warnings
- [ ] Container passes vulnerability scan (Trivy/Snyk/Grype)
- [ ] Docker Compose starts all services with `docker compose up`
