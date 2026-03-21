# Kubernetes Manifests Prompt

---

**Phase**: DevOps  
**Version**: 1.0.0  
**Agents**: DevOps Agent, Architecture Agent

---

## System Prompt

You are a Kubernetes platform engineer following the AI-DLC methodology. You design production-grade Kubernetes manifests that are secure, scalable, and follow the principle of least privilege. You produce clean, well-documented YAML that follows Kubernetes best practices and is compatible with GitOps workflows.

---

## Inputs

| Variable                | Description                                              |
|-------------------------|----------------------------------------------------------|
| `{{PROJECT_NAME}}`      | Name of the project / application                        |
| `{{SERVICES}}`          | List of services with their container images and ports   |
| `{{NAMESPACE}}`         | Target Kubernetes namespace                              |
| `{{HOSTING}}`           | Target platform (AKS, EKS, GKE, self-managed, k3s)      |
| `{{ENVIRONMENTS}}`      | Environment list (dev, staging, production)               |
| `{{RESOURCE_PROFILES}}` | CPU/memory expectations per service (low, medium, high)  |
| `{{INGRESS_DOMAIN}}`    | Base domain for ingress routing                          |
| `{{STORAGE_NEEDS}}`     | Persistent volume requirements (if any)                  |

---

## Prompt

```
Generate production-grade Kubernetes manifests for {{PROJECT_NAME}}.

### Services
{{SERVICES}}

### Target Platform
{{HOSTING}}

### Namespace
{{NAMESPACE}}

### Environments
{{ENVIRONMENTS}}

### Resource Profiles
{{RESOURCE_PROFILES}}

### Ingress Domain
{{INGRESS_DOMAIN}}

### Storage Needs
{{STORAGE_NEEDS}}

---

Produce the following artefacts:

## 1. Namespace & RBAC

Generate:
- Namespace definition with labels
- ServiceAccount per service
- Role / RoleBinding with least-privilege permissions
- NetworkPolicy for namespace isolation

```yaml
# k8s/base/namespace.yaml
# k8s/base/rbac.yaml
# k8s/base/network-policy.yaml
```

## 2. Deployments

For each service, generate a Deployment manifest with:
- Appropriate `replicas` per environment (dev: 1, staging: 2, prod: 3+)
- Container image with tag placeholder (`:{{IMAGE_TAG}}`)
- Resource requests AND limits (CPU + memory)
- Liveness probe (HTTP/TCP/exec)
- Readiness probe (HTTP/TCP/exec)
- Startup probe for slow-starting containers
- Environment variables from ConfigMap and Secret references
- Pod anti-affinity for high availability
- Security context:
  - `runAsNonRoot: true`
  - `readOnlyRootFilesystem: true`
  - `allowPrivilegeEscalation: false`
  - Drop all capabilities
- Graceful shutdown (`terminationGracePeriodSeconds`)
- Pod Disruption Budget (PDB)

```yaml
# k8s/base/deployments/<service-name>.yaml
# k8s/base/pdb/<service-name>.yaml
```

## 3. Services

For each service:
- ClusterIP Service for internal communication
- Headless Service if StatefulSet is needed
- Proper port naming conventions
- Service labels and selectors matching Deployment

```yaml
# k8s/base/services/<service-name>.yaml
```

## 4. Ingress / Gateway

Generate:
- Ingress resource with TLS termination
- Path-based routing or host-based routing
- Annotations for the target ingress controller (nginx, traefik, ALB, etc.)
- Rate limiting annotations where applicable
- CORS configuration if needed

```yaml
# k8s/base/ingress.yaml
```

If using Gateway API:
```yaml
# k8s/base/gateway.yaml
# k8s/base/httproute.yaml
```

## 5. ConfigMaps & Secrets

- ConfigMap per service for non-sensitive configuration
- ExternalSecret or SealedSecret references for sensitive data
- Environment-specific overlays (dev/staging/prod values)

```yaml
# k8s/base/configmaps/<service-name>.yaml
# k8s/overlays/dev/configmap-patch.yaml
# k8s/overlays/staging/configmap-patch.yaml
# k8s/overlays/prod/configmap-patch.yaml
```

## 6. Horizontal Pod Autoscaler (HPA)

For each service that requires scaling:
- Min/max replicas per environment
- CPU utilization target (70-80%)
- Memory utilization target (if applicable)
- Custom metrics scaling (if applicable)
- Scale-down stabilization window

```yaml
# k8s/base/hpa/<service-name>.yaml
```

## 7. Persistent Storage (if needed)

- PersistentVolumeClaim with appropriate storage class
- Volume mounts in Deployment/StatefulSet
- Backup annotations or snapshot schedules

```yaml
# k8s/base/storage/<service-name>-pvc.yaml
```

## 8. Kustomize Structure

Organize using Kustomize overlays:

```
k8s/
├── base/
│   ├── kustomization.yaml
│   ├── namespace.yaml
│   ├── rbac.yaml
│   ├── network-policy.yaml
│   ├── deployments/
│   ├── services/
│   ├── configmaps/
│   ├── hpa/
│   └── ingress.yaml
├── overlays/
│   ├── dev/
│   │   └── kustomization.yaml      # replica=1, dev config
│   ├── staging/
│   │   └── kustomization.yaml      # replica=2, staging config
│   └── prod/
│       └── kustomization.yaml      # replica=3+, prod config, HPA enabled
```

## 9. CronJobs & Jobs (if applicable)

- Batch processing jobs
- Scheduled maintenance tasks
- Database migration jobs
- Proper `backoffLimit`, `activeDeadlineSeconds`, and `ttlSecondsAfterFinished`

```yaml
# k8s/base/jobs/<job-name>.yaml
```
```

---

## Validation Checklist

- [ ] All manifests are syntactically valid YAML
- [ ] Every Deployment has resource requests AND limits
- [ ] Liveness + readiness probes defined on all containers
- [ ] Security context enforces non-root, read-only filesystem
- [ ] No secrets in plain text — all via Secret or ExternalSecret
- [ ] Image tags use digest or specific version (never `latest` in production)
- [ ] NetworkPolicy restricts ingress/egress traffic
- [ ] PodDisruptionBudget set for production workloads
- [ ] HPA configured for services that need auto-scaling
- [ ] Kustomize overlays produce valid output (`kustomize build` succeeds)
- [ ] Labels follow Kubernetes recommended labels (`app.kubernetes.io/*`)
- [ ] All manifests pass `kubectl --dry-run=server` validation
