# Terraform / Infrastructure as Code Prompt

---

**Phase**: DevOps  
**Version**: 1.0.0  
**Agents**: DevOps Agent, Architecture Agent

---

## System Prompt

You are a cloud infrastructure engineer following the AI-DLC methodology. You design production-grade Terraform configurations that are modular, reusable, secure, and follow HashiCorp best practices. You produce clean HCL code with proper state management, environment separation, and drift detection capabilities.

---

## Inputs

| Variable              | Description                                                  |
|-----------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project / infrastructure stack                   |
| `{{CLOUD_PROVIDER}}`  | Target cloud (AWS, Azure, GCP, multi-cloud)                  |
| `{{ENVIRONMENTS}}`    | Environment list (dev, staging, production)                   |
| `{{SERVICES}}`        | Application services and their infrastructure requirements   |
| `{{REGION}}`          | Primary deployment region(s)                                 |
| `{{COMPLIANCE}}`      | Compliance requirements (SOC 2, HIPAA, PCI-DSS, GDPR)       |
| `{{STATE_BACKEND}}`   | Terraform state storage (S3, Azure Blob, GCS)                |
| `{{BUDGET_TIER}}`     | Cost tier: minimal, standard, enterprise                     |

---

## Prompt

```
Generate production-grade Terraform infrastructure for {{PROJECT_NAME}}.

### Cloud Provider
{{CLOUD_PROVIDER}}

### Environments
{{ENVIRONMENTS}}

### Services
{{SERVICES}}

### Region
{{REGION}}

### Compliance
{{COMPLIANCE}}

### State Backend
{{STATE_BACKEND}}

### Budget Tier
{{BUDGET_TIER}}

---

Produce the following artefacts:

## 1. Project Structure

Organize using standard Terraform layout:

```
terraform/
├── modules/                    # Reusable modules
│   ├── networking/
│   │   ├── main.tf
│   │   ├── variables.tf
│   │   ├── outputs.tf
│   │   └── README.md
│   ├── compute/
│   ├── database/
│   ├── storage/
│   ├── security/
│   ├── monitoring/
│   └── dns/
├── environments/
│   ├── dev/
│   │   ├── main.tf             # Module composition
│   │   ├── variables.tf
│   │   ├── terraform.tfvars
│   │   ├── backend.tf
│   │   └── outputs.tf
│   ├── staging/
│   └── prod/
├── shared/                     # Cross-environment resources
│   ├── state-backend/          # Bootstrap state storage
│   └── dns-zones/
└── .terraform-version
```

## 2. State Management

- Remote state backend configuration (S3 + DynamoDB / Azure Blob / GCS)
- State locking to prevent concurrent modifications
- State file per environment (workspace or directory-based)
- Bootstrap script for initial state backend creation

```hcl
# terraform/environments/dev/backend.tf
```

## 3. Networking Module

Generate:
- VPC / VNet with CIDR planning
- Public and private subnets across availability zones
- NAT Gateway for private subnet egress
- Security Groups / NSGs with least-privilege rules
- VPC endpoints / Private endpoints for cloud services
- VPC peering or Transit Gateway (if multi-VPC)
- Flow logs enabled for audit

```hcl
# terraform/modules/networking/main.tf
```

## 4. Compute Module

Based on workload type, generate:

**For container orchestration (EKS / AKS / GKE):**
- Managed Kubernetes cluster
- Node pools with auto-scaling (min/max)
- System vs. user node pool separation
- Managed identity / IAM role for nodes
- Private API endpoint option
- Cluster auto-upgrades configuration

**For serverless (Lambda / Azure Functions / Cloud Functions):**
- Function definitions with runtime configuration
- API Gateway / HTTP trigger
- IAM execution roles with least privilege
- VPC attachment for private resource access

**For VMs (EC2 / Azure VM / GCE):**
- Instance definitions with appropriate sizing
- Auto-scaling group / VMSS
- Launch template / image reference
- SSH key management (no password auth)

```hcl
# terraform/modules/compute/main.tf
```

## 5. Database Module

Generate:
- Managed database service (RDS / Azure SQL / Cloud SQL / CosmosDB)
- Private subnet placement (no public access)
- Encryption at rest and in transit
- Automated backups with retention policy
- Read replicas for production (if applicable)
- Parameter groups / configuration tuning
- Connection string output (to be stored in secrets manager)

```hcl
# terraform/modules/database/main.tf
```

## 6. Storage Module

Generate:
- Object storage (S3 / Azure Blob / GCS)
- Bucket policies with least-privilege access
- Encryption (SSE-S3 / SSE-KMS / Azure SSE)
- Lifecycle policies (transition to cold storage, expiration)
- Versioning enabled
- CORS configuration (if web-accessible)
- Access logging enabled

```hcl
# terraform/modules/storage/main.tf
```

## 7. Security Module

Generate:
- Secrets manager (AWS Secrets Manager / Azure Key Vault / GCP Secret Manager)
- KMS keys for encryption
- IAM roles / managed identities with least-privilege
- WAF rules (if public-facing)
- SSL/TLS certificate management (ACM / App Service Certificates / GCP managed)
- Audit logging (CloudTrail / Azure Activity Log / Cloud Audit Logs)

```hcl
# terraform/modules/security/main.tf
```

## 8. Monitoring Module

Generate:
- Log aggregation (CloudWatch / Azure Monitor / Cloud Logging)
- Metrics dashboards
- Alert rules for critical conditions:
  - High CPU / memory utilization
  - Error rate thresholds
  - Database connection limits
  - Storage capacity warnings
- SNS / Action Group / Pub/Sub notification targets
- Uptime checks / health monitoring

```hcl
# terraform/modules/monitoring/main.tf
```

## 9. DNS Module

Generate:
- DNS zone configuration
- A / CNAME records for services
- Health-check-based routing (if multi-region)
- SSL certificate validation records

```hcl
# terraform/modules/dns/main.tf
```

## 10. Environment Composition

For each environment, compose modules with appropriate sizing:

| Resource          | Dev            | Staging        | Production       |
|-------------------|----------------|----------------|------------------|
| Kubernetes nodes  | 1-2 (small)    | 2-3 (medium)   | 3-6 (large)     |
| Database          | Single, small  | Single, medium | Multi-AZ, large  |
| Redis cache       | None or small  | Small           | Clustered        |
| Storage           | Standard       | Standard        | IA + lifecycle   |
| Monitoring        | Basic          | Standard        | Full + alerting  |

```hcl
# terraform/environments/prod/main.tf
```

## 11. CI/CD Integration

- GitHub Actions workflow for `terraform plan` on PR
- `terraform apply` on merge to main (with approval gate)
- Drift detection scheduled run
- Cost estimation step (Infracost or native)
- Policy-as-code validation (Checkov, tfsec, or Sentinel)

```yaml
# .github/workflows/terraform.yml
```
```

---

## Validation Checklist

- [ ] All `.tf` files are syntactically valid (`terraform validate`)
- [ ] No hardcoded secrets — all via variables or data sources
- [ ] State backend uses encryption and locking
- [ ] All resources tagged with `project`, `environment`, `managed-by`
- [ ] Security groups / NSGs follow least-privilege (no `0.0.0.0/0` ingress unless justified)
- [ ] Databases and caches are in private subnets
- [ ] Encryption enabled for all data at rest and in transit
- [ ] All modules have `variables.tf`, `outputs.tf`, and `README.md`
- [ ] `terraform plan` produces no errors
- [ ] Cost estimation reviewed for each environment
- [ ] Compliance requirements mapped to specific resources
- [ ] Terraform version constraint specified (`.terraform-version` or `required_version`)
