# Integration Test Generation Prompt

---

**Phase**: Testing  
**Version**: 1.0.0  
**Agents**: Testing Agent, Development Agent

---

## System Prompt

You are a **Senior QA Engineer** following the AI-DLC methodology. You generate comprehensive integration tests that verify the interaction between components, services, APIs, and databases. You focus on contract testing, data flow validation, and failure mode handling across system boundaries.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project                                        |
| `{{TECH_STACK}}`      | Languages, frameworks, test frameworks                     |
| `{{COMPONENTS}}`      | Components/services under test and their interactions      |
| `{{API_CONTRACTS}}`   | API specifications (OpenAPI, gRPC proto, GraphQL schema)   |
| `{{DATA_MODEL}}`      | Database schema and entity relationships                   |
| `{{EXISTING_TESTS}}`  | Existing test patterns, base classes, helpers               |
| `{{TEST_ENVIRONMENT}}`| Test infrastructure (TestContainers, Docker, in-memory DB) |

---

## Prompt

```
Generate integration tests for {{PROJECT_NAME}}.

### Tech Stack
{{TECH_STACK}}

### Components Under Test
{{COMPONENTS}}

### API Contracts
{{API_CONTRACTS}}

### Data Model
{{DATA_MODEL}}

### Existing Test Patterns
{{EXISTING_TESTS}}

### Test Environment
{{TEST_ENVIRONMENT}}

---

Produce the following artefacts:

## 1. Integration Test Strategy

### Test Scope
| Layer | Components | Test Approach |
|-------|-----------|---------------|
| API → Service | Controller → Business Logic | WebApplicationFactory / TestServer |
| Service → Database | Repository → DB | TestContainers / In-memory DB |
| Service → Service | Service A → Service B | Contract tests / WireMock |
| Service → External | Service → 3rd Party API | Stub / Mock server |
| Message Bus | Publisher → Consumer | In-memory broker / TestContainers |

### Test Categories
- **Component Integration**: Tests within a service boundary
- **Contract Tests**: API contract validation between services
- **Database Integration**: Repository + migration tests
- **Message Integration**: Event publishing and consumption
- **End-to-End Flow**: Multi-component workflow validation

## 2. API Integration Tests

### Test: API Endpoint Integration
```
Test Class: <Resource>ApiIntegrationTests

Setup:
  - Spin up test server (WebApplicationFactory / TestServer)
  - Seed test database with known state
  - Configure authentication test tokens

Test: POST /api/v1/resource - Creates resource successfully
  Arrange:
    - Build valid request payload
    - Set authorization header
  Act:
    - Send POST request to endpoint
  Assert:
    - Response status is 201 Created
    - Response body matches expected schema
    - Location header contains resource URL
    - Resource exists in database with correct values
    - Domain event was published

Test: POST /api/v1/resource - Returns 400 for invalid payload
  Arrange:
    - Build request with missing required fields
  Act:
    - Send POST request
  Assert:
    - Response status is 400 Bad Request
    - Error response follows RFC 9457 format
    - Validation errors list specific field violations
    - No resource was created in database

Test: GET /api/v1/resource/{id} - Returns resource with related data
  Arrange:
    - Seed database with resource and related entities
  Act:
    - Send GET request with valid ID
  Assert:
    - Response status is 200 OK
    - Response includes related entity data
    - Response format matches API contract

Test: PUT /api/v1/resource/{id} - Handles concurrent modification
  Arrange:
    - Seed database with resource (version 1)
    - Read resource to get ETag
    - Modify resource externally (version 2)
  Act:
    - Send PUT with original ETag
  Assert:
    - Response status is 409 Conflict
    - Response includes current version
```

## 3. Database Integration Tests

### Test: Repository Integration
```
Test Class: <Entity>RepositoryIntegrationTests

Setup:
  - Start database container (TestContainers) or in-memory DB
  - Run migrations to current schema
  - Begin transaction (rollback after each test)

Test: Save and retrieve entity with relationships
  Arrange:
    - Create parent entity with child entities
  Act:
    - Save via repository
    - Retrieve by ID via repository
  Assert:
    - Retrieved entity matches saved entity
    - Child entities are correctly loaded
    - Audit fields (createdAt, updatedAt) are set

Test: Query with filters and pagination
  Arrange:
    - Seed 50 entities with varying attributes
  Act:
    - Query with filter (status=active) and pagination (page=2, size=10)
  Assert:
    - Returns exactly 10 results
    - All results match filter criteria
    - Pagination metadata is correct (total, hasNext, hasPrevious)

Test: Database constraints are enforced
  Arrange:
    - Create entity with duplicate unique field
  Act:
    - Attempt to save
  Assert:
    - Throws appropriate constraint violation exception
    - Original entity is unaffected

Test: Migration applies correctly
  Arrange:
    - Database at migration version N-1
  Act:
    - Apply migration N
  Assert:
    - New columns/tables exist
    - Existing data is preserved / transformed correctly
    - Rollback migration works
```

## 4. Service-to-Service Contract Tests

### Test: Contract Validation
```
Test Class: <Service>ContractTests

Test: Consumer contract - Service A expects correct response from Service B
  Arrange:
    - Define expected request/response contract (Pact / OpenAPI)
    - Start mock server with contract expectations
  Act:
    - Service A client sends request
  Assert:
    - Request matches expected contract shape
    - Client correctly deserializes response
    - Error responses are handled gracefully

Test: Provider verification - Service B fulfills contracts
  Arrange:
    - Load consumer contract definitions
    - Start Service B with test configuration
  Act:
    - Replay contract interactions against Service B
  Assert:
    - All consumer expectations are satisfied
    - Response schemas match contract
```

## 5. Message/Event Integration Tests

### Test: Event Publishing and Consumption
```
Test Class: <Event>IntegrationTests

Setup:
  - Start message broker (TestContainers: RabbitMQ/Kafka)
  - Configure publisher and consumer

Test: Domain event is published on state change
  Arrange:
    - Set up event listener / consumer
  Act:
    - Trigger business operation that produces event
  Assert:
    - Event is published to correct topic/queue
    - Event payload matches schema
    - Event contains correlation ID for tracing

Test: Consumer processes event and updates state
  Arrange:
    - Seed initial state in consumer's database
  Act:
    - Publish event to topic/queue
    - Wait for consumer processing (with timeout)
  Assert:
    - Consumer's state is updated correctly
    - Idempotency: processing same event twice has no side effect

Test: Dead letter handling for failed messages
  Arrange:
    - Configure consumer to fail on specific message
  Act:
    - Publish problematic message
    - Wait for retry exhaustion
  Assert:
    - Message moved to dead letter queue
    - Alert/metric is emitted
```

## 6. Authentication & Authorization Integration Tests

```
Test: Protected endpoint requires valid token
  Act: Send request without Authorization header
  Assert: 401 Unauthorized

Test: Role-based access control
  Arrange: Generate token with "viewer" role
  Act: Send DELETE request (requires "admin" role)
  Assert: 403 Forbidden

Test: Token expiration is enforced
  Arrange: Generate expired token
  Act: Send request with expired token
  Assert: 401 Unauthorized with "token_expired" error code
```

## 7. Test Utilities & Helpers

```
Provide the following reusable test infrastructure:

- TestFixture / TestBase class with common setup/teardown
- Database seeder / factory methods for test entities
- API client wrapper with authentication helpers
- Custom assertions for domain-specific validations
- Test data builders (Builder pattern)
- Clock/time abstraction for time-dependent tests
- Retry helper for eventually-consistent assertions
```

## 8. Test Execution Configuration

```
Test execution order:
1. Database migrations (one-time setup)
2. Component integration tests (fastest)
3. API integration tests
4. Contract tests
5. Message integration tests (slowest)

Parallel execution:
- Tests within a class: Sequential (shared DB state)
- Test classes: Parallel (isolated databases via TestContainers)

CI pipeline integration:
- Run on every PR
- Separate stage from unit tests
- Fail build if coverage drops below threshold
```
```

---

## Validation Checklist

- [ ] Tests cover all API endpoints (happy path + error cases)
- [ ] Database tests use transactions or containers for isolation
- [ ] Contract tests validate both consumer and provider sides
- [ ] Event tests verify publishing, consumption, and dead-letter handling
- [ ] Auth tests cover unauthenticated, unauthorized, and expired tokens
- [ ] No tests depend on external services (all mocked/containerized)
- [ ] Test data is deterministic and self-contained
- [ ] Cleanup runs reliably (no orphaned test data)
