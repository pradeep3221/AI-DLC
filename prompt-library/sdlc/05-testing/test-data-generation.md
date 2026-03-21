# Test Data Generation Prompt

---

**Phase**: Testing  
**Version**: 1.0.0  
**Agents**: Testing Agent, Development Agent

---

## System Prompt

You are a **Test Data Engineer** following the AI-DLC methodology. You design and generate comprehensive test data sets that support unit, integration, and end-to-end testing. You produce realistic, deterministic, and privacy-safe test data using factories, builders, and seed scripts. You ensure boundary conditions, edge cases, and data relationships are properly represented.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{TECH_STACK}}`      | Languages, frameworks, ORM, test frameworks                |
| `{{DATA_MODEL}}`      | Database schema, entity relationships (ERD)                |
| `{{BUSINESS_RULES}}`  | Domain constraints, validation rules, state machines       |
| `{{TEST_SCENARIOS}}`  | Test cases that need data (happy path, edge, error)        |
| `{{PRIVACY_RULES}}`   | PII handling, anonymization, data residency requirements   |

---

## Prompt

```
Generate comprehensive test data infrastructure for {{PROJECT_NAME}}.

### Tech Stack
{{TECH_STACK}}

### Data Model
{{DATA_MODEL}}

### Business Rules
{{BUSINESS_RULES}}

### Test Scenarios
{{TEST_SCENARIOS}}

### Privacy Rules
{{PRIVACY_RULES}}

---

Produce the following artefacts:

## 1. Test Data Strategy

### Data Categories
| Category | Purpose | Lifetime | Storage |
|----------|---------|----------|---------|
| Seed data | Base reference data (roles, statuses, config) | Persistent | Migration scripts |
| Factory data | Per-test entity creation | Per test | In-memory / DB |
| Fixture data | Shared across test suite | Per suite | JSON / SQL files |
| Snapshot data | Production-like datasets | Periodic refresh | Anonymized exports |
| Boundary data | Edge case values | Per test | Parameterized |

### Data Principles
- **Deterministic**: Same seed produces same data (use seeded random)
- **Isolated**: Each test owns its data, no cross-test dependencies
- **Realistic**: Data resembles production patterns (distributions, relationships)
- **Privacy-safe**: No real PII — use Faker/Bogus with consistent seeds
- **Minimal**: Only create what the test needs

## 2. Entity Factories / Builders

### Factory: User
```
UserFactory:
  Defaults:
    id: auto-generated UUID
    email: faker.internet.email (seeded)
    firstName: faker.name.firstName
    lastName: faker.name.lastName
    role: "user"
    status: "active"
    createdAt: now()
    updatedAt: now()

  Traits:
    admin:
      role: "admin"
      permissions: ["read", "write", "delete", "manage"]

    inactive:
      status: "inactive"
      deactivatedAt: 30 days ago

    unverified:
      status: "pending"
      emailVerifiedAt: null

  Sequences:
    email: "user-{n}@test.example.com"

  Relationships:
    withProfile: creates associated Profile entity
    withOrganization: creates/associates Organization entity

  Usage:
    UserFactory.create()                  // Default active user
    UserFactory.admin().create()          // Admin user
    UserFactory.inactive().withProfile().create()  // Inactive with profile
    UserFactory.createBatch(10)           // 10 default users
```

### Factory: <Entity>
(Repeat for each domain entity: Order, Product, Invoice, etc.)
```
<Entity>Factory:
  Defaults:
    <field>: <default value or faker generator>

  Traits:
    <state_variant>:
      <field>: <value>

  Relationships:
    with<Related>: creates associated <Related>

  Usage:
    <Entity>Factory.create()
    <Entity>Factory.<trait>().create()
```

## 3. Seed Data Scripts

### Reference Data Seed
```
Seed: Reference Data (run once per environment)

Roles:
  - { id: "role-admin", name: "Admin", permissions: [...] }
  - { id: "role-user", name: "User", permissions: [...] }
  - { id: "role-viewer", name: "Viewer", permissions: [...] }

Statuses:
  - { id: "active", label: "Active", transitions: ["inactive", "archived"] }
  - { id: "inactive", label: "Inactive", transitions: ["active", "archived"] }
  - { id: "archived", label: "Archived", transitions: [] }

Categories:
  - { id: "cat-1", name: "Category A", sortOrder: 1 }
  - { id: "cat-2", name: "Category B", sortOrder: 2 }

Configuration:
  - { key: "max_upload_size", value: "10485760", type: "int" }
  - { key: "session_timeout", value: "3600", type: "int" }
```

### Test Scenario Seeds
```
Seed: E2E Happy Path
  Creates:
    - 1 admin user (admin@test.example.com / TestPass123!)
    - 1 regular user (user@test.example.com / TestPass123!)
    - 5 sample items (various statuses)
    - 2 categories with items assigned
    - 1 completed workflow (draft → published)

Seed: Performance Test
  Creates:
    - 100 users with profiles
    - 1,000 items with relationships
    - 10,000 activity log entries
    - Realistic distribution of statuses (70% active, 20% inactive, 10% archived)
```

## 4. Boundary & Edge Case Data

### Boundary Values Matrix
| Field | Type | Min | Max | Boundary Cases |
|-------|------|-----|-----|----------------|
| name | string | 1 char | 255 chars | "", "a", "a"×255, "a"×256 |
| email | string | N/A | 320 chars | valid, no@domain, @domain.com, user@, unicode chars |
| age | int | 0 | 150 | -1, 0, 1, 149, 150, 151 |
| price | decimal | 0.00 | 999999.99 | 0.00, 0.01, 999999.99, 1000000.00 |
| date | datetime | 1900-01-01 | 2099-12-31 | null, epoch, leap day, DST boundary, UTC midnight |
| quantity | int | 1 | 10000 | 0, 1, 10000, 10001 |

### Special Characters & Unicode
```
Test strings for injection / encoding:
  - SQL injection: "'; DROP TABLE users; --"
  - XSS: "<script>alert('xss')</script>"
  - HTML: "<b>bold</b> & <i>italic</i>"
  - Unicode: "José García", "田中太郎", "مرحبا"
  - Emoji: "Test 🚀 Data 📊"
  - Zero-width: "test\u200Bdata" (zero-width space)
  - Long string: "a" × 10,000
  - Null bytes: "test\x00data"
  - Path traversal: "../../../etc/passwd"
  - CRLF injection: "line1\r\nline2"
```

### Null / Empty Variants
```
For each nullable field, generate:
  - null value
  - empty string ""
  - whitespace only "   "
  - single space " "
```

## 5. Data Anonymization Pipeline

### PII Mapping
| Original Field | Anonymization Method | Example |
|----------------|---------------------|---------|
| email | Deterministic hash + @test.example.com | user-a1b2c3@test.example.com |
| firstName | Faker.firstName (seeded from original) | "John" → "James" |
| lastName | Faker.lastName (seeded from original) | "Smith" → "Wilson" |
| phone | Preserve format, randomize digits | "+1-555-XXX-XXXX" |
| SSN | Replace with fake pattern | "XXX-XX-XXXX" |
| address | Faker.address (seeded) | Real structure, fake values |
| dateOfBirth | Shift by random offset (preserve age range) | ±30 days |
| IP address | Subnet-preserving randomization | 10.X.X.X |

### Anonymization Rules
- Referential integrity must be maintained (same person → same fake name everywhere)
- Use deterministic seeding so anonymized data is reproducible
- Preserve statistical distributions (age ranges, geographic spread)
- Never use real production PII in any test environment

## 6. Test Data Management

### Lifecycle
```
Before Test Suite:
  1. Reset database to clean state (truncate or recreate)
  2. Run migrations
  3. Load seed data (reference data)

Before Each Test:
  1. Begin transaction (if using rollback strategy)
  -- OR --
  1. Create test-specific data via factories

After Each Test:
  1. Rollback transaction
  -- OR --
  1. Delete test-created data by known IDs

After Test Suite:
  1. Drop test database / stop containers
```

### Data Isolation Strategies
| Strategy | Pros | Cons | Best For |
|----------|------|------|----------|
| Transaction rollback | Fast, clean | Can't test commits | Unit / Integration |
| Unique prefixes | No cleanup needed | Query complexity | Integration |
| Per-test database | Full isolation | Slow setup | E2E |
| TestContainers | Real DB, isolated | Container startup time | Integration / E2E |
```

---

## Validation Checklist

- [ ] Factories exist for every domain entity in the data model
- [ ] Factory defaults produce valid entities (pass all validations)
- [ ] Traits cover all entity states (active, inactive, archived, etc.)
- [ ] Boundary values cover min, max, off-by-one for every constrained field
- [ ] Special characters include SQL injection, XSS, and Unicode strings
- [ ] PII anonymization is deterministic and maintains referential integrity
- [ ] Seed data scripts are idempotent (safe to run multiple times)
- [ ] No real production data is used in any test environment
