# Prompt Library User Guide

---

**Version**: 1.0.0  
**Last Updated**: March 20, 2026

---

## Table of Contents

1. [Quick Start](#quick-start)
2. [How Prompts Work](#how-prompts-work)
3. [Finding the Right Prompt](#finding-the-right-prompt)
4. [Using Prompts in Your AI Tool](#using-prompts-in-your-ai-tool)
5. [Prompt-as-Code](#prompt-as-code)
6. [Advanced Workflows](#advanced-workflows)
7. [Tips & Best Practices](#tips--best-practices)
8. [Troubleshooting](#troubleshooting)

---

## Quick Start

### 5-Minute Setup

1. **Clone the Repository**
```bash
git clone <repo>
cd prompt-library
```

2. **Choose Your Context**
- Language: .NET / Python / Java / JavaScript / TypeScript?
- SDLC Phase: Development / Testing / Architecture?
- Project Type: Greenfield / Legacy / Cloud Migration?

3. **Load a Prompt**
```bash
# Example: Python code generation
cat languages/python/code-generation-python.md

# Copy the prompt content
# Paste into your AI tool (Copilot, Cursor, Claude)
```

4. **Execute**
- Paste the prompt your AI tool
- Add your specific requirements
- Get production-ready code

---

## How Prompts Work

### Prompt Structure

Every prompt in the library follows this structure:

```markdown
# Title
---
Version: 1.0.0
Owner: Team
Compatible: [Tools]
Use Case: [Specific application]
---

## Instructions
[System prompt + detailed instructions]

## Code Examples
[Best practices + sample code]

## Common Patterns
[Reusable patterns for this task]

## Generation Template
[Copy-paste template for your request]
```

### Types of Prompts

| Type | Purpose | Example |
|------|---------|---------|
| **System Prompts** | Foundation instructions for AI behavior | core-prompts/system-prompts.md |
| **Code Generation** | Create code for specific languages | languages/python/code-generation-python.md |
| **Architecture** | Design system architecture | sdlc/03-architecture/system-design.md |
| **Testing** | Generate comprehensive tests | sdlc/05-testing/unit-test-generation.md |
| **Legacy** | Analyze & modernize existing systems | project-types/legacy-modernization/ |
| **Workflow** | Multi-step orchestration | orchestration/chain-spec.yaml |

---

## Finding the Right Prompt

### By SDLC Phase

**📋 Phase 1: Requirements**
- `sdlc/requirements/functional-spec.md` - Write detailed specifications
- `sdlc/requirements/user-story-generation.md` - Create user stories
- `sdlc/requirements/acceptance-criteria.md` - Define acceptance criteria

**🏗️ Phase 2: Architecture**
- `sdlc/architecture/system-design.md` - Design overall architecture
- `sdlc/architecture/api-design.md` - Design REST/GraphQL APIs
- `sdlc/architecture/database-design.md` - Design database schema
- `sdlc/architecture/domain-modeling.md` - Model business domains

**💻 Phase 3: Development**
- `languages/[dotnet|python|java|javascript|typescript]/code-generation-*.md`
- `sdlc/development/refactoring-*.md` - Improve existing code
- `sdlc/development/performance-optimization.md` - Optimize performance
- `sdlc/development/standards-enforcement.md` - Apply coding standards

**✅ Phase 4: Testing**
- `sdlc/testing/unit-test-generation.md` - Write unit tests
- `sdlc/testing/integration-test-generation.md` - Write integration tests
- `sdlc/testing/e2e-test-generation.md` - Write end-to-end tests
- `sdlc/testing/test-data-generation.md` - Generate test data

**🚀 Phase 5: DevOps**
- `sdlc/devops/infrastructure-setup.md` - Setup infrastructure
- `sdlc/devops/ci-cd-pipeline.md` - Configure CI/CD
- `sdlc/devops/container-config.md` - Configure Docker/Kubernetes
- `sdlc/devops/monitoring-alerting.md` - Setup monitoring

### By Language

```
languages/
├── dotnet/                  # C#, ASP.NET Core
├── python/                  # FastAPI, Django
├── java/                    # Spring Boot
├── javascript/              # Node.js
├── typescript/              # Angular, React, NestJS
└── go/                      # Go services
```

### By Project Type

```
project-types/
├── greenfield/                  # Start from scratch
├── legacy-modernization/        # Upgrade existing systems
├── cloud-migration/             # Move to cloud
├── digital-transformation/      # Business transformation
└── enhancement/                 # Feature enhancements
```

---

## Using Prompts in Your AI Tool

### GitHub Copilot / VS Code

1. **Open Prompt File**
```
Open: prompt-library/languages/python/code-generation-python.md
```

2. **Copy the Instructions**
- Copy the "Instructions" section
- Leave code examples as reference

3. **Create Chat Session**
- Open Copilot Chat (Ctrl+Shift+I)
- Paste the system prompt
- Add your task requirements

4. **Example**
```
[Paste system prompt from code-generation-python.md]

Now, generate a [Entity] service following the patterns in the prompt.
Requirements:
- [Your specific requirement]
- [Your specific requirement]
```

### Cursor

1. **Add to .cursor/rules**
```bash
# .cursor/rules
[Paste core-prompts/system-prompts.md]
```

2. **Use Commands**
```
You: @codebase Generate a user service with FastAPI
```

3. **Using Composer**
- Open Composers
- Create multi-file implementation
- Reference: `/prompt-library/languages/python/code-generation-python.md`

### Claude (Web or API)

1. **Paste System Prompt**
```
[Paste system prompt]
```

2. **Add Your Task**
```
I need to create a [functionality]. Here's the context:
[Share architecture, existing patterns]

Please generate:
[List of deliverables]
```

3. **Refine in Conversation**
- Claude maintains context across messages
- Reference specific requirements
- Ask for refinements

### OpenAI API / Bedrock

```python
import openai

# Load system prompt
with open("prompt-library/core-prompts/system-prompts.md") as f:
    system_prompt = f.read()

# Use in API call
response = openai.ChatCompletion.create(
    model="gpt-4",
    messages=[
        {"role": "system", "content": system_prompt},
        {"role": "user", "content": "Generate a user service..."}
    ],
    temperature=0.3,
    max_tokens=4000
)

print(response.choices[0].message.content)
```

---

## Prompt-as-Code

### Using YAML Configuration

1. **Load Configuration**
```bash
# Load default configuration
load-config: prompt-library-config.yaml

# Or specify environment
load-config: prompt-library-config.yaml --env production
```

2. **Execute Prompt from Config**
```bash
# Use configured defaults
execute-prompt:
  language: python
  framework: fastapi
  phase: development
  task: code-generation
```

3. **Override Configuration**
```bash
execute-prompt:
  language: python
  ai_tool: claude-3  # Override default
  temperature: 0.2   # Override temperature
  task: code-generation
```

### Creating Custom Configurations

```yaml
# custom-config.yaml
my_project:
  language: python
  framework: fastapi
  project_type: greenfield
  ai_tool: gpt-4
  
  prompts:
    - sdlc/requirements/functional-spec
    - sdlc/architecture/api-design
    - sdlc/development/code-generation
    - sdlc/testing/unit-test-generation
  
  guardrails:
    - minimum_test_coverage: 80
    - maximum_complexity: 15
```

---

## Advanced Workflows

### Multi-Agent Workflow

Use multiple agents for different responsibilities:

```
1. Planner Agent
   Defined in: agents/AGENT-DEFINITIONS.md (Planner section)
   Task: Break down requirements into tasks
   
2. Developer Agent
   Defined in: agents/AGENT-DEFINITIONS.md (Developer section)
   Task: Implement each task
   
3. Reviewer Agent
   Defined in: agents/AGENT-DEFINITIONS.md (Reviewer section)
   Task: Review code for quality
   
4. Tester Agent
   Defined in: agents/AGENT-DEFINITIONS.md (Tester section)
   Task: Create comprehensive tests
```

### Context Injection Workflow

When working on complex features:

```
Step 1: Share Architecture Context
[Paste system architecture from architecture-docs]

Step 2: Share Code Patterns
[Paste 3-5 existing code examples]

Step 3: Share Domain Model
[Paste domain entities and relationships]

Step 4: Request Implementation
"Generate the [Feature] implementation following the 
patterns above and constraints below:
- [Constraint 1]
- [Constraint 2]"
```

### Legacy Modernization Workflow

For upgrading existing systems:

```
Phase 1: Assessment
- Load: project-types/legacy-modernization/code-health-assessment.md
- Load: project-types/legacy-modernization/inventory-discovery.md

Phase 2: Planning
- Load: project-types/legacy-modernization/business-logic-extraction.md
- Document: Business rules and dependencies

Phase 3: Implementation
- Load: sdlc/04-development/refactoring.md
- Generate: Modernized code incrementally

Phase 4: Validation
- Load: sdlc/05-testing/unit-test-generation.md
- Verify: No breaking changes
```

---

## Tips & Best Practices

### 1. Provide Rich Context

❌ **Poor**: "Generate a user service"
```
I need a user service
```

✅ **Good**: "Generate a user service with full context"
```
I'm building an e-commerce platform with these requirements:

**Architecture**:
- Monolithic API with FastAPI
- PostgreSQL async with SQLAlchemy 2.0
- Repository pattern for data access
- Dependency injection via FastAPI Depends

**Domain Model**:
- Users have Roles (Admin, Customer, Guest)
- Users can have multiple Payment Methods
- User-Order relationship is 1-to-many

**Key Constraints**:
- All APIs must respond < 500ms
- Minimum 80% test coverage
- Type-safe with mypy strict mode

Please generate:
1. User entity with relationships
2. UserRepository with CRUD + custom queries
3. UserService with business logic
4. Async/await endpoints
5. >80% test coverage
```

### 2. Use Prompt Variables

Replace placeholders in prompts:

```
Variables:
- [Entity] → "Order"
- [Framework] → "FastAPI"
- [Database] → "PostgreSQL"

Load prompt, then substitute for your specific case
```

### 3. Start with System Prompt

Always use a system prompt:

```
1. Load: core-prompts/system-prompts.md
   [Provides foundation for all subsequent tasks]

2. Load: Language-specific prompt
   [Provides language best practices]

3. Add your specific task
   [Detailed requirements]
```

### 4. Test Coverage is Non-Negotiable

Every generated code should have tests:

```
Request Template:
Generate a [Entity] [Component] with:
- ✅ Happy path tests
- ✅ Error case tests
- ✅ Edge case tests
- ✅ >80% coverage verified
```

### 5. Iterate in Conversation

Don't try to generate everything at once:

```
# First conversation
"Generate the data models and repository for the User entity"

# Second conversation
"Now generate the UserService with business logic"

# Third conversation
"Finally, generate the FastAPI endpoints"

This reduces token usage and improves quality
```

### 6. Reference Existing Code

When refactoring or extending:

```
"I have this existing OrderService: [Paste code]

Now implement a CustomerService following the same 
patterns and architecture.

Requirements:
- Same Repository pattern
- Same Dependency Injection
- Same error handling
- Same test structure"
```

### 7. Leverage Prompts for Documentation

Use prompts to generate documentation:

```
Load: docs/README-TEMPLATE.md

"Document this FastAPI service [Paste code]

Generate:
1. Overview
2. API Endpoints (with examples)
3. Request/Response models
4. Error codes
5. Usage examples"
```

---

## Troubleshooting

### Issue: Generated Code Doesn't Compile/Run

**Solution**:
1. Check language version requirements at top of prompt
2. Verify imports are correct for your environment
3. Install required dependencies listed in prompt
4. Use provided examples as reference

### Issue: Generated Code Missing Error Handling

**Solution**:
1. Use the "Error Handling" section from system prompt
2. Explicitly request: "Include comprehensive error handling"
3. Reference error handling examples in prompt

### Issue: Test Coverage Too Low

**Solution**:
1. Load: `sdlc/testing/unit-test-generation.md`
2. Request: "Increase test coverage to 85%+ by adding tests for:"
3. List specific untested code paths

### Issue: Code Doesn't Follow Team Standards

**Solution**:
1. Share team coding standards in context
2. Load: `core-prompts/quality-standards.md`
3. Request: "Apply [Team] coding standards"

### Issue: Generated Code is Inefficient

**Solution**:
1. Load: `sdlc/development/performance-optimization.md`
2. Share performance constraints
3. Request: "Optimize for [specific metric]"

### Issue: Prompt Not Working with My Tool

**Solution**:
1. Check: AI Tool Compatibility Matrix in README
2. Some prompts use features not all tools support
3. Simplify prompt if complex features not available
4. Contact library maintainers for tool-specific versions

---

## Performance Tips

### Token Efficiency

- **Compress context**: Use bullet points not prose
- **Reference existing code**: "See pattern in OrderService"
- **Split conversations**: Don't generate everything at once
- **Cache prompts**: Reuse system prompts across tasks

### Streaming Configuration

```yaml
# prompt-library-config.yaml
streaming:
  enabled: true
  chunk_size: 1024
```

Benefits:
- Faster response time perception
- Lower memory usage
- Can start using code while generation continues

---

## Integration with CI/CD

### GitHub Actions Example

```yaml
name: AI-DLC Code Generation

on: [workflow_dispatch]

jobs:
  generate:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Load AI-DLC Config
        run: |
          source prompt-library/prompt-library-config.yaml
      
      - name: Generate Code
        run: |
          # Call your prompt engine with configuration
          python execute-prompt.py \
            --config prompt-library-config.yaml \
            --phase development \
            --language python
      
      - name: Run Tests
        run: pytest
      
      - name: Create PR
        run: |
          # Create pull request with generated code
          gh pr create --title "AI-Generated Code: [Feature]"
```

---

## Contributing to Prompt Library

See [CONTRIBUTION-GUIDE.md](CONTRIBUTION-GUIDE.md) for:
- Adding new prompts
- Improving existing prompts
- Reporting issues
- Updating documentation

---

## FAQ

**Q: Can I use these prompts commercially?**  
A: Yes, they're designed for organizational use. Customize as needed.

**Q: Do I need to use all prompts?**  
A: No, pick what's relevant to your situation.

**Q: How often are prompts updated?**  
A: Periodically, follow changelog in repository.

**Q: Can I modify prompts?**  
A: Yes, fork and customize for your team.

**Q: Which AI tool should I use?**  
A: All are supported. GPT-4 and Claude 3.5 generally provide best results.

**Q: How do I report a bad prompt?**  
A: Open an issue on GitHub with example and suggested fix.

**Q: Can I share my prompts?**  
A: Yes! Contributions welcome. See CONTRIBUTION-GUIDE.md

---

## Resources

- 📖 **Main README**: [README.md](../README.md)
- 🤝 **Contributing**: [CONTRIBUTION-GUIDE.md](CONTRIBUTION-GUIDE.md)
- ⚙️ **Configuration**: [prompt-library-config.yaml](../prompt-library-config.yaml)
- 📝 **Versioning**: [VERSIONING-STRATEGY.md](VERSIONING-STRATEGY.md)

---

**Need help?** Open an issue on GitHub.

**Ready to start?** [Choose your SDLC phase](#by-sdlc-phase) above and load the relevant prompts!

