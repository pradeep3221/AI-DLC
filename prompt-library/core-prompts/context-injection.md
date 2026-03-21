# Context Injection & Management

## Overview
Context is crucial for AI agents. This document explains how to inject context effectively for better prompt results.

---

## Types of Context

### 1. Architectural Context
Share the system design:
```markdown
## System Architecture

### Components
- **API Gateway**: FastAPI service on port 8000
- **Auth Service**: JWT-based authentication
- **Data Store**: PostgreSQL (async SQLAlchemy)
- **Cache Layer**: Redis for session caching
- **Queue**: RabbitMQ for background jobs

### Key Patterns
- Dependency Injection via FastAPI `Depends()`
- Repository pattern for data access
- Service layer for business logic
- Async/await throughout

### Integration Points
- REST APIs with OpenAPI documentation
- Event-driven for notifications
- Webhook callbacks for external systems
```

### 2. Code Pattern Context
Show existing patterns:
```markdown
## Code Patterns in This Project

### Service Layer Example
\`\`\`python
class UserService:
    def __init__(self, repo: UserRepository = Depends()):
        self.repo = repo
    
    async def get_user(self, user_id: int) -> UserDTO:
        # Fetch, validate, return DTO
\`\`\`

### Repository Pattern
\`\`\`python
class UserRepository:
    async def find_by_id(self, user_id: int) -> User:
        return await session.get(User, user_id)
\`\`\`

### API Endpoint
\`\`\`python
@router.get("/users/{user_id}", response_model=UserDTO)
async def get_user(user_id: int, service: UserService = Depends()):
    return await service.get_user(user_id)
\`\`\`
```

### 3. Domain Context
Explain the business domain:
```markdown
## Business Domain

### Core Entities
- **User**: Represents a system user with roles
- **Order**: Customer purchase with items
- **Payment**: Transaction processing
- **Notification**: User alerts and messaging

### Business Rules
- Orders require valid payment before fulfillment
- Users can have multiple payment methods
- Notifications must respect user preferences
- All transactions must be logged for audit

### Domain Events
- `UserRegistered`: New user signup
- `OrderPlaced`: Customer order creation
- `PaymentProcessed`: Successful transaction
- `OrderFulfilled`: Ready for shipment
```

### 4. Technical Constraint Context
Document limitations:
```markdown
## Technical Constraints

### Performance
- API endpoints must respond < 500ms
- Database queries must be optimized with indices
- Batch operations for bulk imports

### Security
- All APIs require authentication
- Input validation on all endpoints
- SQL injection prevention via parameterized queries
- CORS configured for specific domains

### Scalability
- Stateless services (horizontal scaling)
- Database connection pooling
- Caching for frequently accessed data
- Async operations for long-running tasks

### Compliance
- GDPR-compliant data handling
- Audit logging for sensitive operations
- Data retention policies (60 days)
- PII encryption at rest
```

### 5. Dependencies Context
List external dependencies:
```markdown
## Key Dependencies

### Runtime
- fastapi==0.104.1 (Web framework)
- sqlalchemy==2.0.0 (ORM)
- pydantic==2.0.0 (Data validation)
- asyncpg==0.29.0 (Async PostgreSQL)
- pydantic-settings==2.0.0 (Configuration)

### Testing
- pytest==7.4.0 (Test framework)
- pytest-asyncio==0.21.0 (Async test support)
- httpx==0.24.0 (HTTP client for testing)

### DevOps
- docker (Containerization)
- kubernetes (Orchestration)
- terraform (Infrastructure)

### Monitoring
- prometheus (Metrics)
- grafana (Dashboards)
- loki (Logs)
```

---

## Context Injection Strategies

### Strategy 1: Inline Comments
Use comments to inject context during code review:
```python
# Context: This endpoint is called 1000x/day
# Optimization: Cache results for 5 minutes
@router.get("/users/active")
async def get_active_users(cache: RedisCache = Depends()):
    # Generate code for this endpoint
    pass
```

### Strategy 2: Architecture Document
Share the architecture before code generation:
```bash
# 1. Share architecture
You: [Paste system architecture]

# 2. Ask for implementation
You: "Generate the UserRepository implementation 
following the existing pattern for PostgreSQL 
with SQLAlchemy"
```

### Strategy 3: Example-Driven Context
Show existing code as examples:
```bash
You: "Here's an existing repository pattern:
[Paste OrderRepository implementation]

Now implement CustomerRepository following the same pattern"
```

### Strategy 4: Structured Context Brief
Use a context brief document:
```yaml
# AI Agent Context Brief
project:
  name: E-Commerce Platform
  language: python
  framework: fastapi
  
architecture:
  style: service-oriented
  patterns:
    - repository-pattern
    - dependency-injection
    - pipeline
  
stack:
  api: FastAPI + Pydantic
  database: PostgreSQL + SQLAlchemy
  cache: Redis
  queue: RabbitMQ
  
key_constraints:
  performance: <500ms per endpoint
  security: JWT + RBAC
  scalability: stateless, horizontal scaling
  
domain:
  primary_entities:
    - User
    - Order
    - Payment
    - Notification
```

---

## Context Injection Patterns

### Pattern 1: Root Context (Best for first interaction)
```markdown
## Project Context

[System Architecture]
[Core Dependencies]
[Design Patterns]
[Key Constraints]
[Domain Model]

---

Now, please [Specific task]
```

### Pattern 2: Incremental Context (Best for conversation flow)
```markdown
## Additional Context

[Relevant source code]
[Business rule]
[Technical constraint]

---

Given this context, [Specific task]
```

### Pattern 3: Problem-Specific Context
```markdown
## Context for [Specific Problem]

[Relevant architecture section]
[Related code examples]
[Specific business rules]
[Performance/security constraints]

---

With this context, please [Specific task]
```

---

## LLM Context Window Optimization

### Token Counting
Estimate tokens (1 token ≈ 4 characters):
- Short class (100 lines) ≈ 250 tokens
- Medium service (500 lines) ≈ 1,250 tokens
- Full domain (2000 lines) ≈ 5,000 tokens

### Context Window Management
- GPT-4: 8K-128K tokens available
- Claude 3: 200K tokens available
- Optimal task context: 2,000-4,000 tokens
- Reserve for response: 1,000-2,000 tokens

### Optimization Techniques
1. **Summarize**: Use bullet points instead of full code
2. **Reference**: "See the existing Order entity as pattern"
3. **Relevant Only**: Share only related patterns
4. **Compress**: Remove comments/whitespace from examples
5. **Separate Conversations**: Split large projects into phases

---

## Context Checklist

Before asking AI for code generation:

- [ ] **Architecture Context**: System design and components
- [ ] **Pattern Context**: Existing code patterns (3-5 examples)
- [ ] **Dependency Context**: Key frameworks and versions
- [ ] **Domain Context**: Business entities and rules
- [ ] **Constraint Context**: Performance, security, compliance
- [ ] **Testing Context**: Testing patterns and frameworks
- [ ] **Deployment Context**: How code reaches production

## Anti-Patterns

❌ **No Context**: "Generate a user service"  
✅ **With Context**: "Generate a user service following the existing OrderService pattern, using SQLAlchemy with async support, and including 80%+ test coverage"

❌ **Outdated Context**: Using 1-year-old architecture  
✅ **Current Context**: Getting latest architecture from main branch

❌ **Missing Examples**: "Follow the pattern"  
✅ **With Examples**: "Follow this pattern [example code]"

❌ **Unclear Requirements**: "Do something with performance"  
✅ **Clear Requirements**: "Optimize to <200ms response time with <10% database CPU"

---

## Refresh Context Periodically

- **Weekly**: Check for architecture changes
- **Per Project**: Share context at project start
- **New Phase**: Refresh when moving to new SDLC phase
- **New Team Member**: Full context onboarding

---

## Anti-Hallucination Context Injection

These injectable blocks anchor AI responses to verifiable facts and prevent fabricated APIs, phantom URLs, and ungrounded assumptions. Inject them into any prompt using the Prompt Engine or manually.

### Pre-Instruction Block

Inject **before** the main task instruction to set factual accuracy rules:

```markdown
## Factual Accuracy Rules — Apply to This Entire Response

1. **No Invented APIs**: Do NOT reference methods, classes, or endpoints unless you can confirm they exist in the specified library version. If uncertain, state: "Verify that [API] exists in [library] v[X]."
2. **No Fabricated URLs**: Do NOT generate documentation links, StackOverflow URLs, or GitHub issue references. Instead say: "Refer to the official [library] documentation for [topic]."
3. **Explicit Assumptions**: List ALL assumptions in an `## Assumptions` section. Never silently assume infrastructure, services, or configuration.
4. **Declare Dependencies**: Any new package must appear under `## New Dependencies Required` with a pinned version and purpose.
5. **Uncertainty Disclosure**: When unsure, say "I'm not certain about [X] — please verify against [source]." Never present guesses as facts.
6. **Bounded Responses**: Only answer within the scope of the provided context. If context is insufficient, state what additional information is needed.
```

### Post-Response Verification Block

Inject **after** the main task instruction to trigger self-verification:

```markdown
## Self-Verification Checklist — Complete Before Submitting

Before finalising your response, confirm each item:
- [ ] Every API, method, and class I referenced exists in the stated library version
- [ ] No URLs or documentation links were fabricated
- [ ] All assumptions are listed in an explicit Assumptions section
- [ ] New dependencies are declared with pinned version numbers
- [ ] Uncertain claims are flagged with verification steps
- [ ] Configuration keys match the framework's documented schema
- [ ] No infrastructure components assumed without evidence from project context
```

### Injection Configuration

Control injection via `prompt-library-config.yaml`:

```yaml
guardrails:
  hallucination_prevention:
    enabled: true
    severity: strict        # off | warn | strict
    apply_to_all_prompts: true
    inject_anchors:
      pre_instruction: true   # Inject factual accuracy rules
      post_verification: true  # Inject self-check checklist
```

### When to Use

| Scenario | Pre-Instruction | Post-Verification |
|---|---|---|
| Code generation | ✅ Always | ✅ Always |
| Architecture design | ✅ Always | ✅ Always |
| Code review | ✅ Always | Optional |
| Documentation | ✅ Always | Optional |
| Refactoring | ✅ Always | ✅ Always |
| Planning / estimation | Optional | Optional |

