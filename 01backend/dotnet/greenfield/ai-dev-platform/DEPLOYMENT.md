# Deployment Guide

## Table of Contents
1. [Local Docker Deployment](#local-docker-deployment)
2. [Azure Container Instances (ACI)](#azure-container-instances)
3. [Azure App Service](#azure-app-service)
4. [Kubernetes (AKS)](#kubernetes-aks)
5. [AWS (ECS/Fargate)](#aws-ecsfargate)
6. [Production Checklist](#production-checklist)
7. [Monitoring & Observability](#monitoring--observability)

---

## Local Docker Deployment

### Prerequisites
- Docker Desktop installed (Windows, Mac, Linux)
- Docker Compose installed
- Environment variables configured

### Step 1: Create Environment File
Create `.env` file in project root:

```bash
# OpenAI Configuration
OPENAI_API_KEY=sk-your-key-here
OPENAI_EMBEDDING_KEY=sk-your-embedding-key

# Azure OpenAI (optional)
AZURE_OPENAI_ENDPOINT=https://your-resource.openai.azure.com/
AZURE_OPENAI_KEY=your-key
AZURE_OPENAI_DEPLOYMENT=gpt-4

# Qdrant Configuration
QDRANT_API_KEY=your-qdrant-key

# Redis Configuration
REDIS_PASSWORD=your-strong-password
```

### Step 2: Build and Run

```bash
# Build all services
docker-compose build

# Start services
docker-compose up -d

# Verify services are running
docker-compose ps

# Check logs
docker-compose logs -f api

# Stop all services
docker-compose down

# Complete cleanup (remove volumes)
docker-compose down -v
```

### Step 3: Verify Deployment

```bash
# Check API health
curl http://localhost:5000/health

# List workflows
curl http://localhost:5000/workflows

# Create a test feature request
curl -X POST http://localhost:5000/api/agent/feature/generate \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Add user authentication",
    "language": "csharp",
    "framework": "aspnet-core"
  }'
```

### Step 4: Access Services

- **API**: http://localhost:5000
- **SQL Server**: localhost:1433 (user: sa, password: DevPassword123!)
- **Qdrant**: http://localhost:6333
- **Redis**: localhost:6379

---

## Azure Container Instances

### Prerequisites
- Azure subscription
- Azure CLI installed
- Docker image pushed to Azure Container Registry (ACR)

### Step 1: Create Azure Container Registry

```bash
# Set variables
RESOURCE_GROUP=ai-dev-platform
REGISTRY_NAME=aidevplatformacr
LOCATION=eastus

# Create resource group
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create ACR
az acr create \
  --resource-group $RESOURCE_GROUP \
  --name $REGISTRY_NAME \
  --sku Basic \
  --admin-enabled true
```

### Step 2: Build and Push Docker Image

```bash
# Login to ACR
az acr login --name $REGISTRY_NAME

# Build image
az acr build \
  --registry $REGISTRY_NAME \
  --image ai-dev-platform:latest \
  .

# Get ACR login credentials
az acr credential show --resource-group $RESOURCE_GROUP --name $REGISTRY_NAME
```

### Step 3: Deploy to ACI

```bash
# Create Key Vault (for secrets)
az keyvault create \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-kv-$(date +%s)

# Store secrets
az keyvault secret set \
  --vault-name $KV_NAME \
  --name openai-api-key \
  --value "sk-your-key"

# Deploy to ACI
az container create \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-platform \
  --image $REGISTRY_NAME.azurecr.io/ai-dev-platform:latest \
  --registry-login-username $REGISTRY_USERNAME \
  --registry-login-password $REGISTRY_PASSWORD \
  --environment-variables \
    "ASPNETCORE_ENVIRONMENT=Production" \
    "ConnectionStrings__DefaultConnection=Server=your-sql-server;Database=AiDevPlatform;..." \
  --ports 80 443 \
  --cpu 2 --memory 4
```

---

## Azure App Service

### Step 1: Create App Service Plan

```bash
# Create App Service Plan
az appservice plan create \
  --name ai-dev-plan \
  --resource-group $RESOURCE_GROUP \
  --sku B3 \
  --is-linux

# Create Web App
az webapp create \
  --resource-group $RESOURCE_GROUP \
  --plan ai-dev-plan \
  --name ai-dev-app \
  --runtime "DOTNETCORE|8.0"
```

### Step 2: Configure App Settings

```bash
# Set configuration
az webapp config appsettings set \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-app \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    "LlmConfig__ApiKey=$OPENAI_API_KEY" \
    "VectorDbConfig__Endpoint=https://your-qdrant.example.com" \
    "CacheConfig__ConnectionString=$REDIS_CONNECTION"

# Enable continuous deployment
az webapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-app \
  --src deployment.zip
```

### Step 3: Configure Database

```bash
# Create Azure SQL Database
az sql server create \
  --name ai-dev-server \
  --resource-group $RESOURCE_GROUP \
  --admin-user sqladmin \
  --admin-password "Strong!Password123"

az sql db create \
  --resource-group $RESOURCE_GROUP \
  --server ai-dev-server \
  --name AiDevPlatform \
  --edition Basic

# Run EF migrations
dotnet ef database update --environment Production
```

---

## Kubernetes (AKS)

### Step 1: Create AKS Cluster

```bash
# Create AKS cluster
az aks create \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-aks \
  --node-count 3 \
  --vm-set-type VirtualMachineScaleSets \
  --load-balancer-sku standard \
  --network-plugin azure \
  --network-policy azure \
  --docker-bridge-cidr 172.17.0.1/16

# Get credentials
az aks get-credentials \
  --resource-group $RESOURCE_GROUP \
  --name ai-dev-aks
```

### Step 2: Create Kubernetes Manifests

Create `kubernetes/deployment.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ai-dev-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: ai-dev-api
  template:
    metadata:
      labels:
        app: ai-dev-api
    spec:
      containers:
      - name: api
        image: aidevplatformacr.azurecr.io/ai-dev-platform:latest
        ports:
        - containerPort: 5000
        - containerPort: 5001
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: Production
        - name: LlmConfig__ApiKey
          valueFrom:
            secretKeyRef:
              name: api-secrets
              key: openai-api-key
        resources:
          requests:
            cpu: 250m
            memory: 512Mi
          limits:
            cpu: 500m
            memory: 1Gi
        livenessProbe:
          httpGet:
            path: /health
            port: 5000
          initialDelaySeconds: 30
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /health
            port: 5000
          initialDelaySeconds: 5
          periodSeconds: 5
---
apiVersion: v1
kind: Service
metadata:
  name: ai-dev-api-service
spec:
  type: LoadBalancer
  selector:
    app: ai-dev-api
  ports:
  - protocol: TCP
    port: 80
    targetPort: 5000
    name: http
  - protocol: TCP
    port: 443
    targetPort: 5001
    name: https
```

### Step 3: Deploy to AKS

```bash
# Create namespace
kubectl create namespace ai-dev

# Create secrets
kubectl create secret generic api-secrets \
  --from-literal=openai-api-key=$OPENAI_API_KEY \
  -n ai-dev

# Apply manifests
kubectl apply -f kubernetes/ -n ai-dev

# Verify deployment
kubectl get deployments -n ai-dev
kubectl get services -n ai-dev
kubectl logs -l app=ai-dev-api -n ai-dev
```

---

## AWS (ECS/Fargate)

### Step 1: Push to ECR

```bash
# Create ECR repository
aws ecr create-repository --repository-name ai-dev-platform

# Get login token
aws ecr get-login-password --region us-east-1 | \
  docker login --username AWS --password-stdin 123456789.dkr.ecr.us-east-1.amazonaws.com

# Tag and push image
docker tag ai-dev-platform:latest \
  123456789.dkr.ecr.us-east-1.amazonaws.com/ai-dev-platform:latest

docker push 123456789.dkr.ecr.us-east-1.amazonaws.com/ai-dev-platform:latest
```

### Step 2: Create ECS Task Definition

```json
{
  "family": "ai-dev-platform",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "512",
  "memory": "1024",
  "containerDefinitions": [
    {
      "name": "api",
      "image": "123456789.dkr.ecr.us-east-1.amazonaws.com/ai-dev-platform:latest",
      "portMappings": [
        {
          "containerPort": 5000,
          "hostPort": 5000,
          "protocol": "tcp"
        }
      ],
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        }
      ],
      "secrets": [
        {
          "name": "LlmConfig__ApiKey",
          "valueFrom": "arn:aws:secretsmanager:region:account:secret:openai-api-key"
        }
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/ai-dev-platform",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      }
    }
  ]
}
```

### Step 3: Deploy to Fargate

```bash
# Register task definition
aws ecs register-task-definition --cli-input-json file://task-definition.json

# Create ECS service
aws ecs create-service \
  --cluster default \
  --service-name ai-dev-platform \
  --task-definition ai-dev-platform \
  --desired-count 3 \
  --launch-type FARGATE \
  --load-balancers targetGroupArn=arn:aws:elasticloadbalancing:...,containerName=api,containerPort=5000
```

---

## Production Checklist

### Pre-Deployment
- [ ] All tests passing locally (`dotnet test`)
- [ ] Load testing completed (at least 100 req/s)
- [ ] Security scanning completed (OWASP, SCA)
- [ ] Database backup and recovery tested
- [ ] Secrets properly stored (not in code)
- [ ] API rate limiting configured
- [ ] HTTPS/TLS certificates ready
- [ ] CDN configured (if applicable)

### Infrastructure
- [ ] Database replicated (read replicas)
- [ ] Redis cache configured
- [ ] Vector DB (Qdrant) in HA mode
- [ ] Load balancer configured
- [ ] Auto-scaling policies defined
- [ ] Disaster recovery plan in place
- [ ] Network security groups configured
- [ ] WAF rules enabled

### Configuration
- [ ] All environment variables set
- [ ] Logging levels appropriate
- [ ] Connection timeouts configured
- [ ] Retry policies in place
- [ ] Circuit breakers enabled
- [ ] Feature flags configured
- [ ] API versioning enabled
- [ ] CORS properly configured

### Monitoring
- [ ] Application Insights/DataDog connected
- [ ] Alerts set up (latency, errors, CPU, memory)
- [ ] Dashboard created
- [ ] Logs centralized
- [ ] APM enabled
- [ ] Health checks configured
- [ ] Uptime monitoring enabled

### Security
- [ ] Secrets rotated
- [ ] Security headers enabled
- [ ] HSTS enabled
- [ ] CSP policy defined
- [ ] SQL injection prevention verified
- [ ] XSS protection enabled
- [ ] CSRF tokens implemented
- [ ] Authentication/Authorization tested

### Post-Deployment
- [ ] Smoke tests passed
- [ ] API endpoints responding
- [ ] Database operations working
- [ ] Vector search functioning
- [ ] Logging working
- [ ] Monitoring alerts active
- [ ] User testing completed
- [ ] Performance acceptable

---

## Monitoring & Observability

### Azure Monitor Setup

```bash
# Create Log Analytics workspace
az monitor log-analytics workspace create \
  --resource-group $RESOURCE_GROUP \
  --workspace-name ai-dev-logs

# Connect App Service to monitoring
az monitor metrics list \
  --resource-group $RESOURCE_GROUP \
  --resource ai-dev-app \
  --resource-type "Microsoft.Web/sites"
```

### Key Metrics to Monitor

1. **Application Performance**
   - Response time (p50, p95, p99)
   - Requests per second
   - Error rate
   - Success rate

2. **Infrastructure**
   - CPU utilization
   - Memory usage
   - Disk I/O
   - Network bandwidth

3. **Business Metrics**
   - Workflow success rate
   - Agent execution time
   - LLM token usage
   - Vector search latency

### Alert Rules

```json
{
  "alertRules": [
    {
      "name": "HighResponseTime",
      "metric": "ResponseTime",
      "operator": "GreaterThan",
      "threshold": 5000,
      "windowSize": "PT5M",
      "evaluation": "PT1M"
    },
    {
      "name": "HighErrorRate",
      "metric": "ErrorRate",
      "operator": "GreaterThan",
      "threshold": 0.05,
      "windowSize": "PT5M",
      "evaluation": "PT1M"
    },
    {
      "name": "LowDiskSpace",
      "metric": "DiskFree",
      "operator": "LessThan",
      "threshold": 10737418240,
      "windowSize": "PT5M"
    }
  ]
}
```

### Logging Strategy

```csharp
// Structured logging for observability
logger.LogInformation(
    "Workflow execution: {WorkflowName}, Agent={AgentName}, " +
    "Duration={DurationMs}, Result={Result}, TokensUsed={TokensUsed}",
    workflowName, agentName, duration, result, tokens);

// Error logging with context
logger.LogError(exception,
    "LLM execution failed: {Provider}, Model={Model}, " +
    "AttemptCount={Attempts}, LastError={LastError}",
    provider, model, attempts, lastError);
```

---

## Scaling Strategies

### Horizontal Scaling
- Use container orchestration (Kubernetes, ECS)
- Set up load balancing
- Configure auto-scaling based on metrics
- Use read replicas for database

### Vertical Scaling
- Increase container resources
- Upgrade database tier
- Increase cache memory
- Upgrade vector DB resources

### Database Optimization
- Index optimization queries
- Connection pooling tuning
- Caching layer (Redis)
- Database replication

### API Optimization
- Response compression
- Pagination for large datasets
- Caching with CDN
- Rate limiting by tier

---

## Troubleshooting Deployment

### Service Won't Start
```bash
# Check logs
docker-compose logs api
kubectl logs deployment/ai-dev-api

# Verify configuration
cat appsettings.Production.json | grep LlmConfig
```

### Database Connection Issues
```bash
# Test connection
dotnet ef database update -c AiDevDbContext

# Check credentials
echo $ConnectionStrings__DefaultConnection
```

### Vector DB Not Available
```bash
# Test connection
curl http://qdrant:6333/health

# Verify indexing
curl http://qdrant:6333/collections
```

### Performance Issues
```bash
# Monitor in real-time
kubectl top nodes
kubectl top pods

# Check logs for slow queries
grep -i "duration" /var/log/ai-dev-platform/app-*.txt
```

---

## Rollback Procedure

### Kubernetes Rollback
```bash
# Check rollout history
kubectl rollout history deployment/ai-dev-api

# Rollback to previous version
kubectl rollout undo deployment/ai-dev-api

# Rollback to specific revision
kubectl rollout undo deployment/ai-dev-api --to-revision=3
```

### Docker/Container Rollback
```bash
# Run previous image version
docker run -e ASPNETCORE_ENVIRONMENT=Production \
  aidevplatformacr.azurecr.io/ai-dev-platform:v1.0.0

# Update service
docker-compose up -d api  # After updating docker-compose.yml
```

---

## Production URLs

After deployment, access your services:

- **API**: https://api.example.com
- **Health**: https://api.example.com/health
- **Swagger**: https://api.example.com/swagger
- **Metrics**: https://monitoring.example.com

---

**Last Updated**: March 20, 2026
**Status**: Production Ready
