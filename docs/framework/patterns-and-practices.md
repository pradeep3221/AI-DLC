# AI-DLC Implementation Patterns & Best Practices

## System-Wide Patterns

This document outlines proven patterns and best practices across all AI-DLC projects.

---

## 1. Context Management

### Principle
Maintain comprehensive context at all levels: architectural, code level, and AI agent level.

### Implementation

#### Architectural Context Document
Every project should have:
- System architecture diagram
- Key component descriptions
- Technology choices and rationale
- Integration points
- Data flow diagrams

#### Code Context
- Folder naming reflects domain/feature
- Module organization mirrors architecture
- Comments explain "why", not "what"
- Design patterns documented

#### AI Agent Context
Before each sprint, provide:
- System overview
- Code patterns used
- Previous related changes
- Constraints and requirements
- Performance considerations

### Example
```
Mob Elaboration → Documentation → Sprint → AI Briefing → Code Generation
```

---

## 2. Incremental Development (Bolts)

### Principle
Development happens in focused 2-4 hour sprints, not lengthy planning-heavy phases.

### Pattern

**Bolt Characteristics:**
- Single feature or major component
- Deliverable in 2-4 hours
- Includes code + tests + documentation
- Self-contained and reviewable in one session

**Bolt Sequence:**
1. Mob Elaboration (2-4h) → Plan the Bolt
2. Development (2-4h) → AI generates + human reviews
3. Review → Approve or iterate
4. Next Bolt → Repeat

### Benefits
- Faster feedback loops
- Easier to isolate bugs
- Clear ownership and review
- Reduced context loss

### Anti-Patterns
- ❌ Bolts longer than 4 hours
- ❌ Bolts spanning multiple features
- ❌ Bolts without tests
- ❌ Bolts without documentation

---

## 3. Test-Driven Development Integration

### Pattern

```
Mob Elaboration
    ↓
Define Test Scenarios
    ↓
Implement Feature (with tests)
    ↓
Code Review (test coverage check)
    ↓
Merge
```

### Test Pyramid
```
        E2E Tests (10%)
       ╱              ╲
    Integration Tests (30%)
   ╱                      ╲
Unit Tests (60%)
```

### Minimum Coverage
- **Overall**: 80%+ coverage
- **Critical paths**: 100% coverage
- **Utilities**: 70%+ coverage
- **UI components**: 60%+ coverage

### Code Example

```typescript
// Unit tests for business logic
describe('FeatureService', () => {
  it('should calculate discount correctly', () => {
    const service = new FeatureService();
    expect(service.calculateDiscount(100, 0.1)).toBe(90);
  });
});

// Integration test for API endpoint
describe('Feature API', () => {
  it('should return features', async () => {
    const response = await request(app).get('/api/features');
    expect(response.status).toBe(200);
    expect(response.body).toHaveLength(3);
  });
});
```

---

## 4. Code Organization by Domain

### Principle
Organize code by business domain/feature, not by technical layer.

### Pattern: Backend
```
src/
├── Features/
│   ├── UserManagement/
│   │   ├── Controllers/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   └── Models/
│   ├── OrderProcessing/
│   │   └── ... (same structure)
│   └── Reporting/
│       └── ... (same structure)
└── Shared/
    ├── Constants/
    ├── Exceptions/
    └── Utilities/
```

### Pattern: Frontend
```
src/
├── features/
│   ├── user-management/
│   │   ├── components/
│   │   ├── hooks/
│   │   ├── services/
│   │   └── types.ts
│   ├── order-processing/
│   │   └── (same structure)
│   └── reporting/
│       └── (same structure)
└── shared/
    ├── components/
    ├── hooks/
    └── utils/
```

### Benefits
- ✅ Easy to locate related code
- ✅ Clear responsibility boundaries
- ✅ Easier to parallelize development
- ✅ Better code reusability understanding

---

## 5. Error Handling as First-Class Citizen

### Principle
Explicit error handling at API boundaries and integration points.

### Pattern

**Three Layers of Error Handling:**

1. **Validation Layer** (Input)
   ```csharp
   // .NET example
   var validator = new FeatureValidator();
   var validation = validator.Validate(request);
   if (!validation.IsValid) {
       return BadRequest(validation.Errors);
   }
   ```

2. **Business Logic Layer** (Processing)
   ```csharp
   try {
       var feature = await _service.CreateFeature(request);
   } catch (DuplicateFeatureException) {
       return Conflict("Feature already exists");
   } catch (BusinessRuleException ex) {
       return BadRequest(ex.Message);
   }
   ```

3. **Correlation Layer** (Logging)
   ```csharp
   _logger.LogError(
       "Feature creation failed: {FeatureName}, Error: {Error}",
       request.Name,
       ex.Message
   );
   ```

### Python Equivalents

1. **Validation Layer** (Input — Pydantic)
   ```python
   from pydantic import BaseModel, field_validator

   class CreateFeatureRequest(BaseModel):
       name: str
       description: str

       @field_validator("name")
       @classmethod
       def name_not_empty(cls, v: str) -> str:
           if not v.strip():
               raise ValueError("Feature name must not be blank")
           return v
   ```

2. **Business Logic Layer** (Exception handlers)
   ```python
   from fastapi import HTTPException, status

   async def create_feature(request: CreateFeatureRequest) -> Feature:
       existing = await repository.find_by_name(request.name)
       if existing:
           raise HTTPException(
               status_code=status.HTTP_409_CONFLICT,
               detail="Feature already exists",
           )
       return await repository.create(request)
   ```

3. **Correlation Layer** (Structured logging)
   ```python
   import structlog

   logger = structlog.get_logger()

   logger.error(
       "feature_creation_failed",
       feature_name=request.name,
       error=str(exc),
   )
   ```

### Error Response Format
```json
{
  "status": "error",
  "code": "DUPLICATE_FEATURE",
  "message": "A feature with this name already exists",
  "details": {
    "name": "Feature A",
    "timestamp": "2024-03-20T10:00:00Z",
    "requestId": "req-12345"
  }
}
```

---

## 6. API Versioning & Backward Compatibility

### Principle
APIs evolve, but clients must not break.

### Pattern: URL-Based Versioning
```
v1:  GET /api/v1/features
v2:  GET /api/v2/features  (with field X added)
```

### Pattern: Header-Based Versioning
```
GET /api/features
Headers: Api-Version: 2
```

### Migration Strategy
```
v1 (Stable) → v2 (New) → v3 (Experimental)
     ↓
Support v1 & v2 for 2 release cycles
Then deprecate v2
```

### Example: Adding a Field Without Breaking
```typescript
// Good: Add optional field
interface Feature {
  id: string;
  name: string;
  description: string;
  category?: string;  // New field is optional
}

// Bad: Remove or change existing field structure
interface Feature {
  id: string;
  // removed: name - BREAKING CHANGE
  fullName: string;  // BREAKING CHANGE
}
```

---

## 7. Asynchronous Operations Pattern

### Principle
All I/O should be non-blocking.

### Backend Pattern

```csharp
// ✅ Good: Async all the way
public async Task<Feature> GetFeatureAsync(string id) {
    return await _repository.GetByIdAsync(id);
}

public async Task<IActionResult> GetFeature(string id) {
    var feature = await GetFeatureAsync(id);
    return Ok(feature);
}

// ❌ Bad: Blocking operations
public Feature GetFeature(string id) {
    return _repository.GetById(id);
}

// ❌ Bad: Mixing sync and async
public async Task<Feature> GetFeature(string id) {
    var feature = GetFeatureSync(id);  // Blocks!
    return feature;
}
```

### Backend Pattern (Python / FastAPI)

```python
# ✅ Good: async all the way
async def get_feature(feature_id: str) -> Feature:
    return await repository.get_by_id(feature_id)

@router.get("/features/{feature_id}")
async def get_feature_endpoint(feature_id: str) -> Feature:
    return await get_feature(feature_id)

# ❌ Bad: sync I/O inside an async route
@router.get("/features/{feature_id}")
async def get_feature_endpoint(feature_id: str):
    return requests.get(f"{URL}/{feature_id}").json()  # Blocks the event loop!

# ✅ Good: use httpx for async HTTP
import httpx

async with httpx.AsyncClient() as client:
    response = await client.get(f"{URL}/{feature_id}")
```

### Frontend Pattern (React)

```typescript
// ✅ Good: useEffect cleanup
useEffect(() => {
  let isMounted = true;

  apiClient.getFeatures().then(data => {
    if (isMounted) {
      setFeatures(data);
    }
  });

  return () => {
    isMounted = false;  // Cleanup
  };
}, []);

// ❌ Bad: No cleanup, memory leak risk
useEffect(() => {
  apiClient.getFeatures().then(setFeatures);
}, []);
```

---

## 8. Configuration Management

### Principle
Configuration varies by environment; code does not.

### Pattern

**Environment-Based Configuration:**
```
config/
├── default.ts         # Base configuration
├── development.ts     # Dev overrides
├── staging.ts         # Staging overrides
└── production.ts      # Prod overrides
```

**Secrets Management:**
- Development: `.env` (local only)
- Staging: Secrets manager (Azure Key Vault, etc.)
- Production: Secrets manager (Azure Key Vault, etc.)

### Code Example

```typescript
// ✅ Good: Environment-injected
const apiUrl = process.env.API_URL;
const secretKey = process.env.SECRET_KEY;  // From secrets manager

// ❌ Bad: Hardcoded
const apiUrl = "https://api.prod.example.com";
const secretKey = "super-secret-123";
```

---

## 9. Logging & Monitoring

### Principle
Structured logging for observability and debugging.

### Pattern: Structured Logging

```csharp
// ✅ Good: Structured with context
_logger.LogInformation(
    "Feature created: {FeatureId}, Name: {FeatureName}, UserId: {UserId}",
    feature.Id,
    feature.Name,
    userId
);

// ❌ Bad: String concatenation
_logger.LogInformation(
    $"Feature created: {feature.Id}, Name: {feature.Name}"
);
```

### Log Levels

| Level | Usage |
|-------|-------|
| **Debug** | Development debugging |
| **Info** | Normal operation events |
| **Warn** | Unexpected but recoverable |
| **Error** | Error requiring attention |
| **Critical** | System-level failures |

### Key Metrics to Log

- API requests/responses
- Database queries (slow queries)
- External API calls
- Errors and exceptions
- State transitions
- Business events

---

## 10. Documentation-First Development

### Principle
Write documentation while writing code, not after.

### Pattern

**What to Document:**
1. **README**: Project overview & setup
2. **Architecture**: System design & decisions
3. **API Docs**: Endpoint specs & examples
4. **Code Comments**: "Why", not "what"
5. **Changelog**: Notable changes

### Code Documentation Example

```typescript
/**
 * Calculates the discount amount for a customer
 * 
 * @param basePrice - The original price
 * @param discountRate - Discount as decimal (0.1 = 10%)
 * @param customerType - Type of customer ('premium' gets extra 5% off)
 * @returns The final price after discount
 * 
 * @example
 * const price = calculateDiscount(100, 0.1, 'regular');
 * // Returns 90
 * 
 * @throws {Error} If discount rate > 0.5 (business rule violation)
 */
function calculateDiscount(
  basePrice: number,
  discountRate: number,
  customerType: 'regular' | 'premium'
): number {
  if (discountRate > 0.5) {
    throw new Error('Maximum discount is 50%');
  }
  
  let total = basePrice * (1 - discountRate);
  
  if (customerType === 'premium') {
    total *= 0.95;  // Additional 5% off
  }
  
  return total;
}
```

---

## 11. Performance by Design

### Principle
Performance is not an afterthought; it's part of design.

### Design Patterns

**Caching Strategy:**
- Cache frequently read data
- Invalidate on write
- Set reasonable TTLs

**Database Query Optimization:**
- Avoid N+1 queries
- Use indexes on frequently queried fields
- Lazy load relationships

**Frontend Performance:**
- Code splitting by route
- Image optimization
- Memoization for expensive computations

### Performance Checklist

- [ ] Database queries profiled
- [ ] No N+1 queries detected
- [ ] API response time < 200ms
- [ ] Front-end bundle < 150KB
- [ ] Page load time < 3 seconds
- [ ] Memory leaks checked
- [ ] Cache strategies defined

---

## 12. Security by Default

### Principle
Security decisions should be made early and enforced consistently.

### Security Checklist

**Input Validation**
- [ ] All inputs validated
- [ ] Type checking enforced
- [ ] Length limits checked
- [ ] Format verification

**Authentication**
- [ ] All endpoints protected (except public)
- [ ] Tokens encrypted
- [ ] Session timeouts configured

**Authorization**
- [ ] Role-based access control
- [ ] Least privilege principle
- [ ] API resource authorization

**Data Protection**
- [ ] Sensitive data encrypted
- [ ] No PII in logs
- [ ] HTTPS only
- [ ] CORS configured

**Dependency Security**
- [ ] No hardcoded credentials
- [ ] Regular dependency updates
- [ ] Security scanning enabled

---

## Best Practice Checklist

### Every Project Should Have

- [ ] Clear README with setup instructions
- [ ] Architecture documentation
- [ ] API documentation (if applicable)
- [ ] Contributing guidelines
- [ ] Code of conduct
- [ ] CHANGELOG
- [ ] CI/CD pipeline
- [ ] Pre-commit hooks
- [ ] Security scanning
- [ ] Performance monitoring

### Every Bolt Sprint Should Include

- [ ] Code following style guide
- [ ] 80%+ test coverage
- [ ] Updated documentation
- [ ] Performance benchmarks
- [ ] Security audit
- [ ] Code review by human
- [ ] Changelog entry

### Every Code Review Should Check

- [ ] Code follows patterns
- [ ] Tests are comprehensive
- [ ] Performance acceptable
- [ ] Security verified
- [ ] Documentation updated
- [ ] No obvious bugs

---

## Common Pitfalls & Solutions

| Pitfall | Solution |
|---------|----------|
| Lost context between sprints | Maintain living documentation |
| Inconsistent code style | Use linters and formatters |
| Test coverage drops | Enforce coverage in CI/CD |
| Performance ignored | Profile regularly, set baselines |
| Small bugs pile up | Code review discipline |
| Documentation falls behind | Document as you code |
| Security overlooked | Security checklist in review |

---

## Pattern Implementation Timeline

```
Week 1: Context Management + Code Organization
Week 2: Testing + Error Handling
Week 3: Performance + Security
Week 4: Monitoring + Documentation
```

**Iteration**: These patterns improve over time. Start with critical ones, add others as team matures.

---

**Remember**: Patterns should serve your team and project, not the other way around. Adapt as needed.
