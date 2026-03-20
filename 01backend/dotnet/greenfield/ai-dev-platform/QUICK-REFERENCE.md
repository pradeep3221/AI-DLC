# Quick Reference Card

## 🚀 Start in 5 Minutes

### 1. Clone & Setup
```bash
cd ai-dev-platform
# Copy environment file
cp .env.example .env
# Edit .env with your API keys
```

### 2. Start Services
```bash
docker-compose up -d
```

### 3. Verify
```bash
# Wait 30 seconds for services to start
curl http://localhost:5000/health
```

### 4. Test
```bash
curl -X POST http://localhost:5000/api/agent/feature/generate \
  -H "Content-Type: application/json" \
  -d '{
    "description": "Add authentication",
    "language": "csharp",
    "framework": "aspnet-core"
  }'
```

---

## 📡 API Endpoints

### Agent Execution
```
POST /api/agent/feature/generate    # Generate features
POST /api/agent/review              # Code review
POST /api/agent/debug               # Debug issues
POST /api/agent/migrate             # Infrastructure changes
```

### Workflow Management
```
GET  /workflows                      # List workflows
POST /api/workflow/execute           # Execute workflow
GET  /health                         # Health check
```

### Context Management
```
POST /api/context/build              # Build context
POST /api/context/enrich             # Enrich context
```

### Prompt Management
```
GET  /api/prompt/{name}              # Get prompt
POST /api/prompt                     # Create prompt
GET  /api/prompt/list                # List prompts
```

---

## 🔧 Configuration

### Environment Variables
```bash
# LLM Configuration
OPENAI_API_KEY=sk-...               # OpenAI API key
OPENAI_EMBEDDING_KEY=sk-...         # Embedding API key

# Azure (optional)
AZURE_OPENAI_ENDPOINT=https://...
AZURE_OPENAI_KEY=...

# Vector DB
QDRANT_API_KEY=...                  # Qdrant API key

# Cache
REDIS_PASSWORD=...                  # Redis password
```

### File-based Configuration
- Development: `appsettings.Development.json`
- Production: `appsettings.Production.json`
- Local: `appsettings.json` (git ignored)

---

## 📊 Key Commands

### Docker
```bash
docker-compose up -d                # Start services
docker-compose down                 # Stop services
docker-compose logs -f api          # Watch API logs
docker-compose ps                   # Status check
docker-compose down -v              # Clean everything
```

### .NET
```bash
dotnet build                        # Build project
dotnet run                          # Run locally
dotnet test                         # Run tests
dotnet ef database update           # Apply migrations
```

### Service Status
```bash
curl http://localhost:5000/health   # API health
curl http://localhost:6333/health   # Qdrant health
redis-cli ping                      # Redis check
```

---

## 📁 Important Files

| File | Purpose |
|------|---------|
| `docker-compose.yml` | Container orchestration |
| `appsettings.json` | Local configuration |
| `appsettings.Production.json` | Production settings |
| `.env` | Secrets and API keys |
| `Dockerfile` | Container image |
| `Program.cs` | Application setup |
| `WorkflowControllers.cs` | API endpoints |
| `Agents.cs` | Agent implementations |
| `Workflows.cs` | Workflow orchestration |
| `ContextBuilder.cs` | MCP context system |
| `LlmService.cs` | LLM integration |
| `VectorDbService.cs` | Vector search |

---

## 🎯 Common Tasks

### Index Your Code
```bash
# JSON payload
{
  "documents": [
    {
      "id": "unique-id",
      "content": "your code",
      "contentType": "code",
      "language": "csharp",
      "source": "/path/to/file.cs"
    }
  ],
  "collection": "code-documents",
  "upsert": true
}

# curl call
curl -X POST http://localhost:5000/api/context/index \
  -H "Content-Type: application/json" \
  -d @payload.json
```

### Search Vector DB
```bash
{
  "query": "authentication mechanism",
  "limit": 10,
  "minSimilarity": 0.7
}

curl http://localhost:5000/api/context/search \
  -H "Content-Type: application/json" \
  -d @search.json
```

### Create Custom Agent
See `CUSTOMIZATION.md` for detailed steps, but quick pattern:

```csharp
public class MyAgent : IAgent {
    public AgentName AgentName => AgentName.Create("MyAgent");
    public AgentCapabilities Capabilities => new() { /* ... */ };
    
    public async Task<LlmResult> ExecuteAsync(AiContext context, CancellationToken ct) {
        // Your logic here
        return new LlmResult { Success = true };
    }
    
    public async Task<LlmResult> CompensateAsync(AiContext context, LlmResult previous, CancellationToken ct) {
        // Fallback logic
        return new LlmResult { Success = false };
    }
}
```

### Deploy to Production
See `DEPLOYMENT.md` for full options. Quick:

```bash
# Azure
az group create --name mygroup --location eastus
az acr create --resource-group mygroup --name myregistry
docker tag ai-dev-platform myregistry.azurecr.io/ai-dev:latest
docker push myregistry.azurecr.io/ai-dev:latest

# Or use docker-compose on server
scp docker-compose.yml user@server:/app/
ssh user@server "cd /app && docker-compose up -d"
```

---

## 🐛 Troubleshooting

### API Not Starting
```bash
# Check configuration
docker-compose logs api | tail -50

# Verify settings
cat appsettings.Development.json | grep LlmConfig

# Restart
docker-compose restart api
```

### Vector DB Issues
```bash
# Check connection
curl http://localhost:6333/health

# Check collections
curl http://localhost:6333/collections

# Docker logs
docker-compose logs qdrant | tail -20
```

### LLM Failures
```bash
# Verify API key
echo $OPENAI_API_KEY

# Check quota and billing
# Visit: https://platform.openai.com/account/billing/overview

# Test directly
curl https://api.openai.com/v1/models \
  -H "Authorization: Bearer $OPENAI_API_KEY"
```

### Database Issues
```bash
# Apply migrations
dotnet ef database update

# Check connection string
cat appsettings.Development.json | grep DefaultConnection

# Access SQL Server
# Server: localhost,1433
# User: sa
# Password: DevPassword123!
```

---

## 📈 Monitoring

### Real-time Logs
```bash
docker-compose logs -f api          # API logs
docker-compose logs -f qdrant       # Vector DB logs
docker-compose logs -f redis        # Cache logs
```

### Health Endpoints
```bash
curl http://localhost:5000/health   # Full health
curl http://localhost:5000/api/info # API info
curl http://localhost:5000/workflows # Available workflows
```

### Performance Test
```bash
# Simple load test (using Apache Bench)
ab -n 100 -c 10 http://localhost:5000/health

# Or use wrk
wrk -t4 -c100 -d30s http://localhost:5000/health
```

---

## 🔐 Security Quick Tips

1. **Never commit .env file** - Add to .gitignore
2. **Use Key Vault** - Store secrets in Azure Key Vault, not in config
3. **Rotate API Keys** - Regularly rotate OpenAI and other keys
4. **Enable HTTPS** - Use HTTPS in production only
5. **CORS Carefully** - Restrict to known origins
6. **Rate Limit** - Enable rate limiting in production
7. **Validate Input** - Validate all user input
8. **Log Safely** - Don't log sensitive data

---

## 📚 Documentation Map

- **README.md** - Start here for overview
- **GETTING-STARTED.md** - Step-by-step setup (30 min)
- **ARCHITECTURE-MCP.md** - Deep dive: context protocol
- **ARCHITECTURE-SAGA.md** - Deep dive: agent patterns
- **CUSTOMIZATION.md** - How to extend (create agents/workflows)
- **DEPLOYMENT.md** - How to deploy to cloud
- **INTEGRATION-SUMMARY.md** - What was added (phase 2)
- **This file** - Quick reference

---

## 🆘 Need Help?

### Check Logs First
```bash
docker-compose logs api | grep -i error
```

### Verify Services
```bash
docker-compose ps
# All should show "Up"
```

### Test Components
```bash
# API
curl http://localhost:5000/health

# SQL Server
sqlcmd -S localhost,1433 -U sa -P DevPassword123! -Q "SELECT 1"

# Qdrant
curl http://localhost:6333/health

# Redis
redis-cli ping
```

### Reset Everything
```bash
docker-compose down -v
docker-compose up -d
# Wait 30 seconds
curl http://localhost:5000/health
```

---

## ⏱️ Expected Times

| Task | Time |
|------|------|
| Initial setup | 5 min |
| First API call | 2 min |
| Custom agent creation | 30-60 min |
| Data indexing (100 files) | 5-10 min |
| Deployment to Azure | 20-30 min |
| Full production setup | 1-2 hours |

---

## 🎯 Success Criteria

You'll know it's working when:
- ✅ `curl http://localhost:5000/health` returns 200
- ✅ Feature generation completes in <10 seconds
- ✅ Vector search returns results in <100ms
- ✅ Custom agent loads and executes
- ✅ Docker services are all "Up"
- ✅ Logs show no errors

---

**Use this card as your daily reference!**
