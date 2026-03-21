# Getting Started with AI-DLC Prompt System

**Quick Start Guide**  
**Read Time**: 10 minutes

---

## 🎯 What Is This?

A **professional AI prompt library system** that:

✅ Defines development standards once  
✅ Auto-applies to all code generation  
✅ Supports multiple AI tools (Copilot, Cursor, Claude, GPT-4)  
✅ Powers multi-step development workflows  
✅ Provides web dashboard for team access

---

## 🚀 Get Started in 3 Steps

### Step 1: Install & Test CLI (2 min)

```bash
cd src/PromptEngine.CLI

# Build
dotnet build

# Test
dotnet run -- --list-tools
```

**Output** should show: `gpt-4`, `claude-3`, `copilot`, `cursor`

### Step 2: Generate Your First Prompt (3 min)

```bash
dotnet run -- \
  --template languages/dotnet/code-generation-dotnet.yaml \
  --tool gpt-4 \
  --param language=csharp \
  --param framework=aspnetcore
```

**Result**: A formatted prompt ready to use with GPT-4

### Step 3: Use the Web Dashboard (2 min)

```bash
cd src/PromptLibrary.UI

npm install
npm start

# Opens: http://localhost:3000
```

**Then:**
1. Click "Select Prompt Template"
2. Choose ".NET/C# Service"
3. Enter parameters
4. Click "Build Prompt"
5. Copy to ChatGPT!

---

## 📚 Three Ways to Use

### Option A: IDE (Automatic)
**For**: Developers using Copilot or Cursor

```bash
# No setup needed!
# Copilot automatically reads .github/copilot-instructions.md
# Cursor automatically reads .cursorrules

# All your code generation follows project standards
```

**Example:**
```
You (in Copilot Chat): "Generate a C# User service"
Copilot: Checks copilot-instructions.md
         Follows blocks/error-handling.yaml
         Generates async code with logging
         Result: Production-ready code ✨
```

### Option B: CLI (For Power Users)

```bash
cd src/PromptEngine.CLI

# Generate with parameters
dotnet run -- \
  --template sdlc/development/code-generation-python.yaml \
  --tool claude-3 \
  --param framework=fastapi \
  --param database=postgresql \
  --output generated-api.txt

# Search library
dotnet run -- --search "unit test" --tool gpt-4

# List all tools
dotnet run -- --list-tools
```

### Option C: Web Dashboard (For Teams)

```bash
cd src/PromptLibrary.UI
npm start
# http://localhost:3000

# 1. Search 50+ prompts
# 2. Configure parameters visually
# 3. Preview final prompt
# 4. Copy to ChatGPT, Claude, or Copilot
```

---

## 📖 Common Tasks

### Generate a C# Service

```bash
dotnet run -- \
  --template languages/dotnet/code-generation-dotnet.yaml \
  --tool gpt-4 \
  --param language=csharp \
  --param framework=aspnetcore \
  --param entity=Order \
  --param operations=CRUD \
  --output order-service.txt

# Use output-service.txt in ChatGPT
```

### Generate Python API

```bash
dotnet run -- \
  --template languages/python/code-generation-python.yaml \
  --tool claude-3 \
  --param framework=fastapi \
  --param database=postgresql \
  --param auth=jwt
```

### Generate Unit Tests

```bash
dotnet run -- \
  --template sdlc/testing/unit-test-generation.md \
  --tool gpt-4 \
  --param language=csharp \
  --param entity=User \
  --param coverage_target=85%
```

### Find System Design Prompts

```bash
dotnet run -- --search "system design" --tool claude-3
```

---

## 🔧 How It Works

### Core Components

```
1. BLOCKS (Reusable patterns)
   ├─ error-handling.yaml       → Exception handling
   ├─ logging-standards.yaml    → Structured logging
   ├─ async-patterns.yaml       → Async/await
   ├─ security-headers.yaml     → Security best practices
   └─ testing-setup.yaml        → Testing patterns

2. PROMPTS (50+ templates)
   ├─ languages/               → Language-specific
   ├─ sdlc/                    → Phase-specific
   ├─ project-types/           → Project-specific
   └─ orchestration/           → Multi-step workflows

3. ENGINE (.NET)
   ├─ Load YAML
   ├─ Resolve blocks ({{include: blocks/...yaml}})
   ├─ Substitute variables ({{language}}, {{framework}})
   ├─ Format for tool (GPT-4, Claude, etc.)
   └─ Output to terminal or file

4. INTERFACES
   ├─ IDE         → Copilot/Cursor rules
   ├─ CLI         → dtnet run --template ...
   └─ Web         → React dashboard
```

### Example Flow

```
Template File (code-generation-dotnet.yaml)
       ↓
[PromptEngine loads YAML]
       ↓
[Finds {{include: blocks/error-handling.yaml}}]
       ↓
[Inserts error handling patterns]
       ↓
[Replaces {{language}} with "csharp"]
       ↓
[Formats for GPT-4]
       ↓
Final Prompt → Copy to ChatGPT → Generate Code
```

---

## 🎓 Key Concepts

### What Are Blocks?

**Blocks** are reusable code patterns defined once, used everywhere:

```yaml
# blocks/error-handling.yaml
[Exception handling patterns for C#, Python, Java, TypeScript]

# Any prompt can include it:
{{include: blocks/error-handling.yaml}}

# Result: If you update the block, ALL prompts get the fix!
```

###What Are Tool Rules?

**Tool Rules** configure GitHub Copilot & Cursor automatically:

```
.github/copilot-instructions.md  → Copilot behavior
.cursorrules                       → Cursor behavior

When you use Copilot/Cursor in this repo:
✅ Automatically follows the rules
✅ Uses blocks for consistency
✅ Generates production-ready code
```

### What Are Workflows?

**Workflows** chain multiple prompts for complex tasks:

```yaml
greenfield-workflow.yaml
  1. Requirements Analysis (generate functional spec)
     ↓
  2. System Design (generate architecture)
     ↓
  3. Code Generation (for each service)
     ↓
  4. Testing (unit, integration, E2E)
     ↓
  5. DevOps Setup (infrastructure)
     ↓
  Complete Project Ready ✨
```

---

## 📝 Update Standards

### Change Error Handling Pattern

**Old way**: Update 20 different prompt files  
**New way**: Update ONE block

```bash
# Edit: prompt-library/blocks/error-handling.yaml
# Save file
# Result: All 20+ prompts using this block get the update automatically!
```

### Impact
```
Before:          After:
File 1 ✏️         blocks/error-handling.yaml ✏️
File 2 ✏️         [All 20+ prompts auto-updated]
File 3 ✏️
File 4 ✏️
...
File 20 ✏️
```

---

## 🔍 Explore the Library

### Web Dashboard
```bash
npm start
# Browse, search, preview prompts visually
```

### CLI Search
```bash
dotnet run -- --search "async patterns"
dotnet run -- --search "unit test" --tool claude
```

### By Category
```
prompt-library/
├── languages/          # .NET, Python, Java, JavaScript, TypeScript
├── sdlc/              # Requirements, Architecture, Development, Testing, DevOps
├── project-types/     # Greenfield, Legacy, Cloud Migration, Transformation
└── blocks/            # Reusable patterns
```

---

## 🚀 Advanced: Generate a Complete Project

```bash
# Week 1: Greenfield Development Workflow
dotnet run -- --execute-workflow greenfield-workflow.yaml \
  --project-name "MyApp" \
  --language csharp \
  --framework aspnetcore \
  --database postgresql

# Result: 
# ✅ Functional spec
# ✅ System architecture
# ✅ API design
# ✅ Database schema
# ✅ Generated code (all services)
# ✅ Unit tests
# ✅ Infrastructure code
# ✅ CI/CD pipeline
# ✅ Deployment guide
```

---

## 📞 Get Help

### Common Questions

**Q: How do I add a new parameter?**
```yaml
# Edit the prompt YAML, add to parameters section
parameters:
  - name: "new_param"
    description: "What this does"
    required: true
```

**Q: How do I create a custom block?**
```bash
# Create: prompt-library/blocks/my-custom-block.yaml
# Edit: Add it to relevant prompts
{{include: blocks/my-custom-block.yaml}}
```

**Q: How do I update team standards?**
```bash
# Edit the relevant block file
# Commit to git
# All team members' code generation updates automatically!
```

---

## ✅ Checklist: First Day

- [ ] Installed .NET 8.0+
- [ ] Built PromptEngine CLI: `dotnet build`
- [ ] Listed tools: `dotnet run -- --list-tools`
- [ ] Generated first prompt (C# service)
- [ ] Opened web dashboard at http://localhost:3000
- [ ] Searched for "testing" prompts
- [ ] Copied a prompt to ChatGPT or Claude
- [ ] Reviewed `prompt-library/blocks/` directory
- [ ] Read `.github/copilot-instructions.md`
- [ ] Read `.cursorrules`

---

## 📊 What's Included

```
✅ 5 reusable blocks (error-handling, logging, async, security, testing)
✅ 50+ production prompts (all SDLC phases, 5 languages)
✅ 4 project type guides (greenfield, legacy, cloud, transformation)
✅ 2 orchestration workflows (greenfield dev, legacy modernization)
✅ .NET 8 CLI tool for programmatic execution
✅ React dashboard for web access
✅ Tool integration (Copilot, Cursor)
✅ Complete documentation (100+ pages)
```

---

## 🎉 Next Steps

1. **Today**: Run your first prompt (5 min)
2. **This Week**: Generate code for a real project task
3. **This Month**: Customize blocks for your team's domain
4. **This Quarter**: Integrate into CI/CD pipeline

---

**Ready?** Start with:
```bash
cd src/PromptEngine.CLI
dotnet run -- --help
```

**Questions?** See the full documentation:
- `IMPLEMENTATION-GUIDE.md` - Complete overview
- `src/PromptEngine/README.md` - CLI tool guide
- `src/PromptLibrary.UI/README.md` - Web dashboard guide
- `prompt-library/SYSTEM-OVERVIEW.md` - Architecture details
