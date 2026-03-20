# Workflow Execution Guide

How to use orchestrated prompts to complete full projects

---

## Quick Start

### 1. Choose Your Workflow

Answer these questions:

| Question | Answer | Workflow |
|----------|--------|----------|
| Building something **new**? | Yes | 🎯 **Microservice Development** (8 hours) |
| Modernizing **legacy** code? | Yes | 🔄 **Legacy Modernization** (8 weeks) |
| Moving to **cloud**? | Yes | ☁️ **Cloud Migration** (10 weeks) |
| Practicing **TDD**? | Yes | 🧪 **TDD Workflow** (2.5 hours) |

### 2. Pick Your AI Tool

| Tool | Best For | Setup |
|------|----------|-------|
| **GitHub Copilot** | Chat-based prompts | Installed with VS Code |
| **Cursor** | Multi-file generation | Replace VS Code with Cursor |
| **Claude (claude.ai)** | Long conversations | Web browser, free or paid |
| **OpenAI API** | Programmatic execution | Python + API key |

### 3. Start Your Workflow

Open workflow file:
```
orchestration/workflows/
├── microservice-development.md
├── legacy-modernization.md
├── cloud-migration.md
└── tdd-workflow.md
```

---

## Detailed Execution Guide

### Using GitHub Copilot

#### Setup

1. Install VS Code (free: https://code.visualstudio.com)
2. Install GitHub Copilot extension (Ctrl+Shift+X, search "Copilot")
3. Sign in with GitHub account
4. Enable Copilot Chat (Ctrl+Shift+I)

#### Execution Steps

```
Step 1: Open prompt library
├─ File → Open Folder → Select prompt-library

Step 2: Open workflow
├─ File → Open File → workflows/microservice-development.md

Step 3: Copy first phase prompt
├─ Select text under "Step 1.1"
├─ Copy (Ctrl+C)

Step 4: Open Copilot Chat
├─ Press Ctrl+Shift+I
├─ Paste prompt (Ctrl+V)
├─ Add your specific input:
│  "Build a user authentication service with:
│   - OAuth 2.0 integration
│   - JWT tokens
│   - 80%+ test coverage
│   - MySQL database"

Step 5: Get first output
├─ Read Copilot's response
├─ Copy relevant code
├─ Save to file (create file in IDE)
├─ Review for accuracy

Step 6: Proceed to next phase
├─ Copy next phase prompt (Step 1.2)
├─ Paste previous output in new message
├─ Ask for next phase
├─ ("Based on this user story, create acceptance criteria...")

Step 7: Repeat through workflow
├─ Save outputs as you go
├─ Don't skip quality reviews
├─ Test code before proceeding to next phase
```

#### Example Conversation Flow

```
User (Message 1):
[Paste: requirements/write-user-story prompt]
I need user stories for a payment processing service that:
- Supports multiple payment methods (cards, PayPal, transfers)
- Real-time transaction confirmation
- PCI compliance required

Copilot:
[Generates 5 detailed user stories with acceptance criteria]

User (Message 2):
[Paste previous output as context]
Now create detailed acceptance criteria and constraints for these stories

Copilot:
[Generates comprehensive acceptance criteria checklist]

User (Message 3):
[Paste both previous outputs]
Now design a REST API specification (OpenAPI 3.1) for this service

Copilot:
[Generates complete OpenAPI specification]

[Continue for each phase...]
```

**Time per message**: 2-5 minutes (including review)  
**Messages per workflow**: 7-10  
**Total time**: 2-4 hours for microservice (following workflow)

---

### Using Cursor

#### Setup

1. Download Cursor (https://cursor.sh) - VS Code-based
2. Sign in or create account
3. Create `.cursor/rules` file in project root

#### .cursor/rules File

```
# Order Management Service Development Rules

You are an expert development AI generating production code.

Project Context:
- Service: Order Management API
- Framework: ASP.NET Core 8
- Database: SQL Server
- Testing: xUnit
- Quality: >80% coverage, SOLID principles

Development Rules:
1. All code must be async/await
2. Dependency injection required for all services
3. Include XML documentation on public types
4. Use Problem Details (RFC 7807) for errors
5. Include unit tests for all public methods
6. No SQL injection (use parameterized queries)
7. Validate all inputs
8. Log important business events
9. Follow coding-standards.yaml

When I ask you to generate code:
- Do not add explanations, just generate code
- Create complete, production-ready files
- Include tests in separate files
- Use best practices from our prompt library

Project Structure:
```
├── src/
│   ├── Domain/           # Business logic, entities
│   ├── Application/      # Services, DTOs
│   ├── Infrastructure/   # Database, external services
│   └── Api/              # Controllers, endpoints
├── tests/
│   ├── UnitTests/
│   └── IntegrationTests/
└── docs/
    └── Architecture.md
```

Reference these prompts when needed:
- languages/dotnet/code-generation-dotnet.md
- sdlc/testing/unit-test-generation.md
- guardrails/coding-standards.yaml
```

#### Execution Steps

```
Step 1: Create project structure
├─ Use File → Create Files feature
├─ Create all directories and initial files

Step 2: Open Composer
├─ Cmd+Shift+A (open Composer)
├─ Large text-based code generation

Step 3: Input full requirement
├─ Paste workflow phase prompt
├─ Add your project context
├─ Describe what to generate

Step 4: Let Composer generate multiple files
├─ Specify output files needed:
│  "Generate:
│   - src/Domain/Order.cs
│   - src/Application/OrderService.cs
│   - src/Api/OrdersController.cs
│   - tests/OrderServiceTests.cs"

Step 5: Review & iterate
├─ Review generated code
├─ Use @codebase to reference existing code
├─ Ask for refinements

Step 6: Automatic context
├─ Cursor automatically includes @codebase
├─ References previous outputs
├─ Maintains consistency
```

#### Example Cursor Workflow

```
User (Composer):
@codebase

I'm at the Development phase (Phase 3) of microservice-development workflow.

I've completed:
- requirements/write-user-story.md
- architecture/api-design-openapi.md
- architecture/database-design.md

Now generate complete implementation:
1. Domain models (Order, OrderItem, Payment)
2. Service classes (OrderService, PaymentIntegration)
3. API Controller (OrdersController)
4. Unit tests (OrderServiceTests)

Follow:
- ASP.NET Core 8 best practices
- .NET coding standards (PascalCase, async, DI, XML docs)
- xUnit testing patterns
- 85%+ coverage target

Use async/await throughout. No sync code.

Cursor:
[Generates complete, multi-file implementation]
[Automatically formats and organizes]
[Includes comprehensive tests]

User:
@OrderService.cs - Add error handling for payment failures

Cursor:
[Updates specific file with enhancements]
[Maintains consistency with rest of code]
[Preserves existing functionality]
```

**Time per request**: 3-7 minutes (multi-file generation)  
**Requests per workflow**: 5-8  
**Total time**: 2-3 hours for microservice (Cursor is fast for multi-file)

---

### Using Claude (claude.ai)

#### Setup

1. Open https://claude.ai
2. Create account (free or paid)
3. Start new conversation

#### Execution Steps

```
Step 1: Start new conversation
├─ Clear context for fresh start

Step 2: Paste system prompt (optional but recommended)
├─ Paste from: core-prompts/system-prompts.md
├─ Choose "Universal Developer" or "Code Generator"

Step 3: Paste first workflow phase
├─ Message 1: Paste requirements/write-user-story prompt
├─ Add your project details

Step 4: Iterate through workflow
├─ Each message: Paste previous output + next prompt
├─ Claude maintains long context (200K tokens!)
├─ Can handle entire workflow in one conversation

Step 5: Save outputs
├─ Copy code sections
├─ Save to files locally

Step 6: Continue workflow
├─ Claude remembers all previous context
├─ Reference back: "Based on the API spec we designed..."
```

#### Example Claude Conversation

```
Message 1 (System):
[Paste: core-prompts/system-prompts.md - Code Generator section]

This is the system prompt that defines my role and responsibilities.

Message 2 (User):
[Paste: requirements/write-user-story prompt]
Here's the prompt for writing user stories.

Context:
We're building a notification service for an e-commerce platform.
Features:
- Email notifications (instant)
- SMS notifications (important orders only)
- Push notifications (mobile app)
- Batch digests (daily summary)
- Preference management (users choose channels)

Please write 5 comprehensive user stories.

Claude:
[Writes detailed user stories with acceptance criteria]

Message 3 (User):
Based on the 5 user stories I requested, now create detailed acceptance criteria using this prompt:
[Paste: requirements/acceptance-criteria-and-constraints]

Plus these constraints:
- Handle 10,000 notifications/hour peak
- Email delivery within 5 minutes
- SMS delivery within 2 minutes
- 99.9% uptime for notification service
- GDPR compliant (manage user preferences, right to forget)

Claude:
[Generates comprehensive acceptance criteria]

Message 4 (User):
Here's our API design. Now generate the databases schema:
[Paste: architecture/database-design-entityframework]

Our models:
- User (ID, email, phone, preferences)
- Notification (ID, type, status, createdAt, sentAt)
- NotificationTemplate (ID, channel, subject, body)
- UserPreference (userID, channel, enabled)

Database: PostgreSQL (we use asyncpg and SQLAlchemy)

Claude:
[Generates complete database schema]

Message 5 (User):
Now generate production-ready Python code:
[Paste: languages/python/code-generation-python]

Implement NotificationService with:
- Async support throughout
- FastAPI endpoints for managing preferences
- SQLAlchemy ORM for database access
- Background task queue for sending (Celery)
- 80%+ test coverage with pytest

Use the API spec and schema we designed above.

Claude:
[Generates complete NotificationService implementation]
[Includes models, services, tests]

[Continue through workflow phases...]
```

**Time per message**: 1-3 minutes  
**Messages per workflow**: 8-12  
**Total time**: 1-2 hours for microservice (very articulate, long context)

**Advantage**: Can paste almost entire workflow in one conversation  
**Limitation**: Slower generation than Copilot (more thoughtful)

---

### Using OpenAI API (Programmatic)

#### Setup

```python
import openai
import json

openai.api_key = "sk-..." # Get from https://platform.openai.com/api/keys

MODEL = "gpt-4"  # Or gpt-4-turbo, gpt-3.5-turbo
```

#### Execution Script

```python
import json

# Load prompts from library
with open('core-prompts/system-prompts.md') as f:
    system_prompt = f.read()

with open('requirements/write-user-story.md') as f:
    user_story_prompt = f.read()

# Define workflow phases
workflow_phases = [
    {
        'phase': 'requirements',
        'prompt_file': 'requirements/write-user-story.md',
        'output_file': 'outputs/01-user-stories.md',
        'input': 'Feature request for order management service'
    },
    {
        'phase': 'architecture', 
        'prompt_file': 'architecture/api-design-openapi.md',
        'output_file': 'outputs/02-api-spec.yaml',
        'input': 'See previous output for user stories'
    },
    # ... more phases
]

# Execute workflow
for phase in workflow_phases:
    print(f"\n{'='*60}")
    print(f"Phase: {phase['phase']}")
    print(f"{'='*60}")
    
    # Load phase prompt
    with open(phase['prompt_file']) as f:
        phase_prompt = f.read()
    
    # Call OpenAI
    response = openai.ChatCompletion.create(
        model=MODEL,
        temperature=0.7,
        max_tokens=4000,
        messages=[
            {
                "role": "system",
                "content": system_prompt
            },
            {
                "role": "user",
                "content": f"{phase_prompt}\n\nContext: {phase['input']}"
            }
        ]
    )
    
    # Extract and save output
    output = response['choices'][0]['message']['content']
    
    with open(phase['output_file'], 'w') as f:
        f.write(output)
    
    print(f"Output saved to: {phase['output_file']}")
    
    # Use output for next phase
    with open(phase['output_file']) as f:
        phase['input'] = f"Previous output:\n{f.read()}"

print("\n✅ Workflow complete!")
print("Generated files:")
for phase in workflow_phases:
    print(f"  - {phase['output_file']}")
```

#### Advanced: Workflow with Validation

```python
def execute_workflow_with_validation(feature_request: str):
    """Execute workflow with quality gates"""
    
    outputs = {}
    current_context = feature_request
    
    # Phase 1: Requirements
    outputs['stories'] = call_claude(
        system_prompt="code-generator",
        prompt=load_prompt('requirements/write-user-story'),
        context=current_context
    )
    
    # Validate: Minimum 3 stories?
    story_count = len(outputs['stories'].split('Story'))
    assert story_count >= 3, "Need at least 3 user stories"
    current_context = outputs['stories']
    
    # Phase 2: Architecture
    outputs['api_spec'] = call_claude(
        system_prompt="architect",
        prompt=load_prompt('architecture/api-design-openapi'),
        context=current_context
    )
    
    # Validate: Is valid OpenAPI?
    validate_openapi(outputs['api_spec'])
    current_context = outputs['api_spec']
    
    # Phase 3: Development
    outputs['code'] = call_claude(
        system_prompt="code-generator",
        prompt=load_prompt('languages/dotnet/code-generation-dotnet'),
        context=current_context
    )
    
    # Validate: Does it compile?
    compilation_ok = try_compile(outputs['code'])
    if not compilation_ok:
        print("⚠️  Code doesn't compile, retrying with error context...")
        outputs['code'] = call_claude(
            system_prompt="code-generator",
            prompt=load_prompt('languages/dotnet/code-generation-dotnet'),
            context=f"{current_context}\n\nFix compilation errors",
            retry=True
        )
    
    # Phase 4: Testing
    outputs['tests'] = call_claude(
        system_prompt="test-engineer",
        prompt=load_prompt('sdlc/testing/unit-test-generation'),
        context=outputs['code']
    )
    
    # Validate: CodeCoverage >= 80%?
    coverage = measure_coverage(outputs['code'], outputs['tests'])
    assert coverage >= 0.80, f"Coverage only {coverage*100}%, need 80%+"
    
    # Phase 5: Quality
    outputs['quality_report'] = validate_standards(
        outputs['code'],
        outputs['tests'],
        standards_file='guardrails/coding-standards.yaml'
    )
    
    return outputs

# Run workflow
results = execute_workflow_with_validation(
    feature_request="Build Order Management microservice with..."
)

print("✅ Workflow Complete!")
for phase, output in results.items():
    print(f"  {phase}: OK")
```

**Time per phase**: 30-60 seconds (API calls fast)  
**Total for workflow**: 5-10 minutes (very fast, parallel possible)  
**Best for**: Automation, batch processing, integration with other tools

---

## Workflow Comparison

| Aspect | Copilot | Cursor | Claude | OpenAI API |
|--------|---------|--------|---------|------------|
| **Setup** | Easy | Easy | Very Easy | Medium |
| **Speed** | ⚡⚡⚡ | ⚡⚡⚡ | ⚡⚡ | ⚡⚡⚡⚡ |
| **Multi-file** | ❌ | ✅ | Limited | ✅ |
| **Context** | Short | Medium | Long (200K) | Long |
| **Cost** | $20/mo | $20/mo | Free/Paid | Pay-as-you-go |
| **Best for** | Quick tasks | Projects | Complex work | Automation |

---

## Quality Assurance During Execution

### Gate 1: Requirements Acceptance

After Phase 1 (Requirements), verify:
- [ ] User stories are clear and testable
- [ ] Acceptance criteria are specific (not vague)
- [ ] Business rules documented
- [ ] No ambiguity remains
- **Action if failed**: Ask AI to refine/expand

### Gate 2: Architecture Approval

After Phase 2 (Design), verify:
- [ ] Architecture decisions documented
- [ ] API fits requirements
- [ ] Database schema normalized
- [ ] Scalability addressed
- **Action if failed**: Ask to redesign specific component

### Gate 3: Code Quality

After Phase 3 (Development), verify:
- [ ] Code compiles/runs
- [ ] Follows standards (naming, async, DI)
- [ ] Error handling present
- [ ] No hardcoded values
- **Action if failed**: Ask for refactoring specific section

### Gate 4: Test Coverage

After Phase 4 (Testing), verify:
- [ ] Coverage >= 80% (goal 85%+)
- [ ] Edge cases tested
- [ ] Error scenarios tested
- [ ] Happy path tested
- **Action if failed**: Ask for additional test generation

### Gate 5: Security & Compliance

After Phase 5 (Review), verify:
- [ ] No SQL injection vectors
- [ ] No exposed credentials
- [ ] Input validation present
- [ ] OWASP Top 10 addressed
- **Action if failed**: Ask for security fixes/review

### Recovery: If Phase Fails Validation

```
Problem: Code doesn't compile or tests fail

Solution:
1. Identify specific error/failure
2. Send to AI with context:
   "The generated code has this error: [ERROR]
    Here's the context: [RELEVANT CODE]
    Please fix this specific issue"
3. AI regenerates with error context
4. Retry validation
5. If 2nd attempt also fails, consider:
   - Simplify requirement
   - Break into smaller pieces
   - Try different prompt
```

---

## Tips for Success

### ✅ Do's

1. **Read prompts carefully before sending**
   - They have specific instructions
   - Follow them exactly

2. **Provide rich context**
   - Include previous outputs
   - Add project-specific details
   - Mention constraints

3. **Run quality checks**
   - Test code before moving ahead
   - Verify outputs match requirements
   - Don't just accept first response

4. **Save outputs as you go**
   - Each phase creates artifacts
   - Use previous output as context for next
   - Build knowledge management library

5. **Use @codebase references** (Cursor)
   - Let AI see your existing code
   - Maintains consistency
   - Faster, better results

6. **Iterate and refine**
   - Initial output not perfect? Ask for improvements
   - "Add error handling", "Optimize performance"
   - Build toward perfect result

### ❌ Don'ts

1. **Don't skip phases**
   - Each phase builds on previous
   - Skipping creates inconsistencies

2. **Don't over-rely on AI**
   - Review all generated code
   - Verify it matches requirements
   - Use AI as tool, not replacement

3. **Don't ignore error messages**
   - If code doesn't compile, fix it
   - Don't proceed with broken code
   - Quality gates exist for reason

4. **Don't lose context**
   - Save all outputs
   - Reference previous work
   - Build comprehensive knowledge base

5. **Don't generate without testing**
   - Always verify output quality
   - Test critical code (payments, auth)
   - Security review for sensitive areas

6. **Don't copy-paste without review**
   - Understand what you're pasting
   - Modify as needed for your context
   - Ensure it matches your requirements

---

## Example: Complete Microservice Workflow

### Setup (5 minutes)
```
1. Open GitHub Copilot Chat (Ctrl+Shift+I)
2. Set up for order management service
3. Gather requirements
```

### Phase 1: Requirements (30 minutes)
```
Message 1: [Paste write-user-story prompt + feature description]
Response: 5 detailed user stories
Save to: outputs/01-user-stories.md

Message 2: [Provide user stories from Message 1]
         [Paste acceptance-criteria prompt]
Response: Detailed acceptance criteria
Save to: outputs/02-acceptance-criteria.md
```

### Phase 2: Architecture (30 minutes)
```
Message 3: [Provide both previous outputs]
          [Paste api-design prompt]
Response: Complete OpenAPI specification
Save to: outputs/03-api-specification.yaml

Message 4: [Provide schema/requirements]
          [Paste database-design prompt]
Response: Entity Framework entities
Save to: outputs/04-database-schema.cs
```

### Phase 3: Development (2 hours)
```
Message 5: [Provide API spec + schema]
          [Paste code-generation-dotnet prompt]
Response: Domain models and services
Save to: outputs/Models/ and outputs/Services/

Message 6: [Provide generated code]
          [Paste controller-generation prompt]
Response: API controllers
Save to: outputs/Controllers/

Message 7: [Paste integration prompt]
Response: External service integration
Save to: outputs/Services/Integration/
```

### Phase 4: Testing (1 hour)
```
Message 8: [Provide all service code]
          [Paste unit-test prompt]
Response: Unit tests,  >80% coverage
Save to: outputs/Tests/

Message 9: [Provide tests + code]
          [Paste integration-test prompt]
Response: Integration tests
Save to: outputs/Tests/Integration/
```

### Phase 5: Quality (30 minutes)
```
Message 10: [Paste security-review prompt]
Response: Security review findings
Save to: outputs/SECURITY-REVIEW.md

Message 11: [Paste performance-review prompt]
Response: Performance recommendations
Save to: outputs/PERFORMANCE-REVIEW.md

Final: Review all outputs, verify quality
```

### Deploy
```
✅ Microservice development complete
✅ All tests passing
✅ Security reviewed
✅ Performance optimized
✅ Ready for deployment
```

**Total Time**: ~5 hours with reviews and quality checks

---

## Common Issues & Solutions

### Issue: Output is too generic/doesn't match our needs

**Solution**: Add more specific context
```
Instead of: "Generate a user service"
Try: "Generate a user service that:
     - Uses Azure AD for authentication
     - Integrates with our existing customer database
     - Supports multi-tenant architecture
     - Specific to [project]"
```

### Issue: Code doesn't compile

**Solution**: Provide error context
```
"The generated code fails with this error:
[ERROR MESSAGE]
Here's the context: [CODE SNIPPET]
Please fix this issue"
```

### Issue: Too much output at once

**Solution**: Break into smaller pieces
```
First: "Generate just the domain models"
Then: "Generate the repository pattern"
Then: "Generate the service classes"
Combine as pieces are reviewed
```

### Issue: Loses context after many messages

**Solution**: Summarize and re-establish
```
"Let's recap what we've built:
[SUMMARY OF OUTPUTS]
Now let's proceed with [NEXT PHASE]"
```

### Issue: Generated tests don't pass

**Solution**: Provide test output
```
"The test [TEST_NAME] is failing with:
[TEST OUTPUT]
The implementation code is [CODE]
Please fix the test or implementation"
```

---

## Next Steps

1. **Choose a workflow** that matches your project
2. **Pick an AI tool** (start with Copilot if you have it)
3. **Follow the step-by-step guide** in the workflow
4. **Save all outputs** and review quality
5. **Iterate and refine** based on your project needs
6. **Share results** with team for feedback

---

## Workflow Checklist

Before starting any workflow:

- [ ] Requirements gathered and documented
- [ ] Team has access to necessary tools (Copilot/Cursor/Claude)
- [ ] Output directory ready for saving files
- [ ] Quality standards reviewed (coding-standards.yaml)
- [ ] Time allocated (don't rush)
- [ ] Review process defined (who approves each phase?)
- [ ] Testing environment ready (for code compilation)

---

## Still Need Help?

**For prompt-specific questions:**
→ See [docs/USER-GUIDE.md](../docs/USER-GUIDE.md)

**For specific technology questions:**
→ See [languages/](../languages/) directory for language-specific guidance

**For testing questions:**
→ See [sdlc/testing/](../sdlc/testing/) for comprehensive test guidance

**For governance questions:**
→ See [guardrails/](../guardrails/) for standards and compliance

**For examples:**
→ See [examples/](../examples/) for real-world walkthroughs

---

## Success!

You're now ready to execute orchestrated workflows using the prompt library.

With this approach, you can:
- ✅ Build complete features in hours (not days)
- ✅ Maintain high quality (>80% coverage, standards compliance)
- ✅ Work confidently with AI assistance
- ✅ Scale to full applications
- ✅ Maintain consistency across projects

Good luck with your projects! 🚀
