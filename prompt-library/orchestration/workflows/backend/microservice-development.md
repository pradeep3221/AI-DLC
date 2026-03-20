# Workflow: Build a Production Microservice (Greenfield)

---

**Type**: Greenfield Development  
**Duration**: 8 hours (1 working day)  
**Est. Prompts**: 7  
**Output**: Deployable microservice with 80%+ test coverage  
**Best For**: New service, REST API, connected to shared database

---

## Overview

This workflow takes a feature request and produces a complete, tested, documented microservice ready for deployment.

### Timeline

```
10:00 AM - 11:00 AM   Phase 1: Requirements Analysis
11:00 AM - 12:00 PM   Phase 2: Technical Design
12:00 PM -  1:00 PM   Lunch / Infrastructure setup
 1:00 PM -  4:00 PM   Phase 3: Code Generation & Development
 4:00 PM -  5:00 PM   Phase 4: Testing & Quality Assurance
 5:00 PM -  6:00 PM   Phase 5: Code Review & Refinement
```

---

## Phase 1: Requirements Analysis (1 hour)

### Starting Input

```
Feature Request:
"We need an Order Management service that allows customers to create, 
view, and cancel orders. The service should integrate with our 
existing Inventory and Payment services via REST APIs. 
Orders have status tracking (Pending, Processing, Shipped, Cancelled).
Support for multiple currencies is required."

Constraints:
- Used by 50+ clients, high availability required
- Must handle 1000 req/sec
- 99.9% uptime SLA
- Audit logging required (compliance)
- Async payment processing
```

### Step 1.1: Write User Stories

**Prompt**: `requirements/write-user-story`

```
You are a business analyst writing user stories for an Order 
Management service.

Feature: Order Management Service

Requirements:
{{FEATURE_REQUEST}}

Create user stories in this format:
- Title: [Clear description]
- As a [persona]
- I want [action]
- So that [benefit]
- Acceptance Criteria:
  1. [Specific, testable criteria]
  2. [Include edge cases]
- Technical Notes: [Relevant constraints]

Write 5 core user stories covering:
1. Create order
2. View order status
3. Cancel order
4. List customer orders
5. Receive payment notification

Make criteria specific and testable.
```

**Save Output**: `outputs/01-user-stories.md`

```
# User Stories: Order Management Service

## Story 1: Create Order
As a Customer
I want to create an order with multiple items
So that I can purchase products

Acceptance Criteria:
- ✅ User provides order details (items, quantities, addresses)
- ✅ System validates item availability via Inventory service
- ✅ System reserves inventory atomically
- ✅ Order created with status=Pending
- ✅ Response includes order ID, total price, estimated delivery
- ✅ Error: Invalid item ID → 400 Bad Request
- ✅ Error: Item out of stock → 409 Conflict
- ✅ Payment processing initiated asynchronously
- ✅ Audit logged: User ID, timestamp, items, total

## Story 2: View Order Status
As a Customer
I want to check my order status anytime
So that I know when to expect delivery

Acceptance Criteria:
- ✅ Customer can view their own orders only
- ✅ Response includes status, items, tracking info
- ✅ Real-time status updates from fulfillment system
- ✅ Error: Order not found → 404 Not Found
- ✅ Error: Unauthorized access → 403 Forbidden

[Additional stories...]
```

### Step 1.2: Define Acceptance Criteria & Constraints

**Prompt**: `requirements/acceptance-criteria-and-constraints`

```
You are a technical business analyst refining requirements.

User Stories:
{{USER_STORIES_FROM_1_1}}

Original Constraints:
{{CONSTRAINTS}}

Create detailed acceptance criteria checklist covering:

1. Functional Requirements
   - What the service must do
   - How it integrates with other services
   - Data consistency rules

2. Non-Functional Requirements
   - Performance (1000 req/sec)
   - Availability (99.9% uptime)
   - Latency (<200ms p99)
   - Data retention

3. Quality Standards
   - Test coverage (80%+ minimum)
   - Deployment strategy
   - Monitoring requirements

4. Security & Compliance
   - Authentication (bearer token)
   - Authorization (user can only see own orders)
   - Audit logging (immutable)
   - PCI compliance for payment info

5. Edge Cases
   - Concurrent order creation
   - Payment failures
   - Service unavailability (Inventory/Payment down)
   - Currency conversion edge cases

Format as checkbox list so we can track completion.
```

**Save Output**: `outputs/02-acceptance-criteria.md`

```
# Acceptance Criteria: Order Management Service

## Functional Requirements
- [ ] Create order with multiple items
- [ ] Reserve inventory atomically
- [ ] Async payment processing
- [ ] Real-time status updates
- [ ] User can only see own orders
- [ ] Support multiple currencies
[...]

## Non-Functional Requirements
- [ ] Handle 1000+ requests/second
- [ ] Response time < 200ms (p99)
- [ ] 99.9% uptime (max 43 min downtime/month)
- [ ] Support 10,000+ concurrent users
[...]

## Security
- [ ] Bearer token authentication
- [ ] Input validation for all endpoints
- [ ] SQL injection prevention
- [ ] XSS protection
- [ ] Rate limiting (prevent abuse)
- [ ] Audit logging (immutable, timestamped)
- [ ] PCI compliance for payment handling
[...]
```

### Deliverables from Phase 1

✅ User stories with clear acceptance criteria  
✅ Detailed constraints and quality standards  
✅ Integration points with other services identified

**Time Spent**: 1 hour

---

## Phase 2: Technical Design (1 hour)

### Step 2.1: Design API Specification

**Prompt**: `architecture/api-design-openapi`

```
You are a REST API architect designing an Order Management service.

User Stories:
{{USER_STORIES}}

Acceptance Criteria:
{{ACCEPTANCE_CRITERIA}}

Design OpenAPI 3.1 specification with:

1. Resource-Based Endpoints
   POST   /api/v1/orders              → Create order
   GET    /api/v1/orders/{orderId}    → Get order
   PUT    /api/v1/orders/{orderId}    → Cancel order
   GET    /api/v1/orders              → List customer's orders

2. Request/Response Models
   - OrderCreateRequest (items, shippingAddress, billingAddress, currency)
   - OrderResponse (id, status, items, totalPrice, createdAt)
   - OrderListResponse (pagination, items, totalCount)

3. Error Responses
   - 400 Bad Request: Validation failures with details
   - 404 Not Found: Order doesn't exist
   - 409 Conflict: Item out of stock
   - 500 Internal Server Error: Service error with correlation ID

4. Standards
   - Problem Details (RFC 7807) for error format
   - ISO 8601 dates
   - Proper HTTP status codes
   - API versioning (v1 in path)
   - Pagination for list endpoints (limit, offset)

5. Security
   - Bearer token in Authorization header
   - Rate limiting headers (X-RateLimit-*)
   - Correlation ID for tracing

Generate complete OpenAPI YAML matching these requirements.
Include detailed descriptions for each endpoint.
```

**Save Output**: `outputs/03-api-specification.yaml`

```yaml
openapi: 3.1.0
info:
  title: Order Management Service
  version: 1.0.0
  description: REST API for managing customer orders

tags:
  - name: Orders
    description: Order management operations

paths:
  /api/v1/orders:
    post:
      tags:
        - Orders
      summary: Create a new order
      operationId: createOrder
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/OrderCreateRequest'
      responses:
        '201':
          description: Order created successfully
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/OrderResponse'
        '400':
          description: Invalid request
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/ProblemDetails'
        '409':
          description: Item out of stock
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/ProblemDetails'
      security:
        - bearerAuth: []
      
    get:
      tags:
        - Orders
      summary: List orders for current user
      operationId: listOrders
      parameters:
        - name: limit
          in: query
          schema:
            type: integer
            default: 20
        - name: offset
          in: query
          schema:
            type: integer
            default: 0
      responses:
        '200':
          description: Orders retrieved
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/OrderListResponse'
      security:
        - bearerAuth: []

components:
  schemas:
    OrderCreateRequest:
      type: object
      required:
        - items
        - shippingAddress
        - currency
      properties:
        items:
          type: array
          items:
            $ref: '#/components/schemas/OrderItem'
        shippingAddress:
          $ref: '#/components/schemas/Address'
        billingAddress:
          $ref: '#/components/schemas/Address'
        currency:
          type: string
          enum: [USD, EUR, GBP, JPY]
          example: USD
    
    # More schemas...

  securitySchemes:
    bearerAuth:
      type: http
      scheme: bearer
      bearerFormat: JWT
```

### Step 2.2: Design Database Schema

**Prompt**: `architecture/database-design-entityframework`

```
You are a database architect designing for Entity Framework Core.

API Specification:
{{API_SPECIFICATION}}

Acceptance Criteria:
{{ACCEPTANCE_CRITERIA}}

Design normalized database schema with:

1. Entities & Relationships
   - Order (root aggregate)
   - OrderItem (composition)
   - Customer (reference)
   - Payment (child aggregate)
   - OrderStatus (enum)

2. Data Integrity
   - Foreign key constraints
   - Unique constraints (order ID is global unique)
   - Check constraints (status in Pending|Processing|Shipped|Cancelled)
   - Indexes on foreign keys and search fields

3. Performance
   - Indexes on: CustomerId, CreatedDate, Status
   - No N+1 query problems
   - Partitioning strategy for large tables (optional)

4. Audit Trail
   - CreatedAt, CreatedBy timestamp
   - UpdatedAt, UpdatedBy timestamp
   - Soft deletes (IsDeleted flag) for Orders
   - System for immutable audit log

5. Multi-Currency Support
   - Store both original currency and USD equivalent
   - Exchange rate captured at order time
   - Prevent rounding errors (use decimal not float)

Generate Entity Framework Core entities with:
- Data annotations for constraints
- Relationships properly configured
- Indexes defined
- Shadow properties for audit fields
- Comments explaining design decisions
```

**Save Output**: `outputs/04-database-schema.cs`

```csharp
// Entities for Entity Framework Core

public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    public string Currency { get; set; } = "USD";
    public decimal TotalPrice { get; set; }
    
    // Relationships
    public virtual Customer Customer { get; set; }
    public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public virtual Payment Payment { get; set; }
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
}

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid InventoryId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    
    // Relationships
    public virtual Order Order { get; set; }
}

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string ExternalId { get; set; } // Payment provider ID
    
    // Relationships
    public virtual Order Order { get; set; }
}

// DbContext Configuration
public class OrderDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.TotalPrice).HasPrecision(18, 2);
            
            // Indexes for query performance
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);
            
            // Relationships
            entity.HasMany(e => e.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        // More entity configurations...
    }
}
```

### Deliverables from Phase 2

✅ Complete OpenAPI specification with all endpoints  
✅ Database schema with relationships and indexes  
✅ Integration points with Inventory and Payment services defined

**Time Spent**: 1 hour

---

## Phase 3: Development (3 hours)

### Step 3.1: Generate Core Domain Models

**Prompt**: `languages/dotnet/code-generation-dotnet` with context

```
You are an expert C# developer building an Order Management service.

OpenAPI Specification:
{{API_SPECIFICATION}}

Database Schema:
{{SCHEMA}}

Generate:

1. Domain Models (DTOs & Value Objects)
   - OrderCreateRequestDto
   - OrderResponseDto
   - OrderItemDto
   - OrderListResponseDto
   - ErrorResponseDto (Problem Details)

2. Service Classes
   - OrderService (interface + implementation)
   - Methods: CreateOrderAsync, GetOrderAsync, ListOrdersAsync, CancelOrderAsync
   - Proper error handling, logging, validation

3. Entity Models
   - Order, OrderItem, Payment entities
   - Relationships configured correctly
   - Audit properties

4. Repository Pattern
   - IOrderRepository interface
   - Implementation using EF Core
   - Async/await throughout

5. Dependency Injection Setup
   - Register in Program.cs
   - Proper lifetime management

Standards:
- C# 12, nullable reference types
- Async/await for all I/O
- Dependency Injection via constructor
- Comprehensive XML documentation
- No synchronous blocking code
- Error handling with specific exceptions
- Input validation for all public methods

Output single files for each major component.
```

**Save Outputs**:
- `outputs/Models/OrderDto.cs`
- `outputs/Models/OrderService.cs`
- `outputs/Data/OrderRepository.cs`

### Step 3.2: Generate API Controllers

**Prompt**: `languages/dotnet/code-generation-dotnet` (API endpoints)

```
You are an expert C# developer building REST API endpoints.

User Stories:
{{USER_STORIES}}

OpenAPI Specification:
{{API_SPECIFICATION}}

Domain Models Generated:
{{GENERATED_MODELS}}

Generate ASP.NET Core controller:

1. OrderController class
   - Inherits from ControllerBase
   - [ApiController] and [Route] attributes
   - Endpoints:
     POST   CreateOrderAsync
     GET    GetOrderAsync
     GET    ListOrdersAsync
     PUT    CancelOrderAsync

2. For Each Endpoint:
   - Proper HTTP status codes (200, 201, 400, 404, 409)
   - Input validation with ModelState check
   - Error responses as Problem Details
   - Correlation ID for tracing
   - Request/response logging
   - Authorization check (user can only see own orders)

3. Best Practices:
   - Inject IOrderService via constructor
   - Use async/await
   - Validate input (items exist, quantities > 0)
   - Return 201 Created for POST with Location header
   - Graceful error handling with specific messages
   - Swagger documentation via XML comments

Example structure:
```csharp
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;
    
    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    /// <summary>
    /// Create a new order
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateOrderAsync([FromBody] OrderCreateRequestDto request)
    {
        // Validation, creation logic, return appropriate status codes
        var result = await _orderService.CreateOrderAsync(request);
        return CreatedAtAction(nameof(GetOrderAsync), new { orderId = result.Id }, result);
    }
    
    // More endpoints...
}
```

Output: Complete, production-ready OrdersController.cs
```

**Save Output**: `outputs/Controllers/OrdersController.cs`

### Step 3.3: Generate Integration with External Services

**Prompt**: `architecture/service-integration-async`

```
You are designing async service integrations for Order Management.

External Services:
1. Inventory Service (REST API)
   - POST /inventory/reserve → Reserve items
   - DELETE /inventory/{reservationId} → Release reservation

2. Payment Service (REST/Queue)
   - Async payment processing via message queue
   - Status updates via webhook

Generate:

1. Integration Clients
   - IInventoryClient interface
   - IPaymentClient interface

2. Circuit Breaker Pattern
   - Graceful degradation if Inventory/Payment down
   - Exponential backoff for retries
   - Fallback behavior

3. Saga Pattern for Distributed Transaction
   - Create order → Reserve inventory → Process payment
   - Rollback if payment fails (release inventory)
   - Compensation logic

4. Error Handling
   - Timeout: 5 seconds for external calls
   - Retry: 3 times with exponential backoff
   - Fallback: Specific error messages to client

5. Async Messaging
   - Using message queue for payment processing
   - Queue event: OrderPaymentProcessingStarted
   - Subscribe to: PaymentProcessedEvent

Include Polly policies for resilience.
```

**Save Outputs**:
- `outputs/Services/InventoryIntegration.cs`
- `outputs/Services/PaymentIntegration.cs`

### Step 3.4: Setup & Configuration

**Prompt**: `sdlc/architecture/configuration-and-startup`

```
Generate ASP.NET Core setup files:

1. Program.cs
   - Service registration
   - Database configuration
   - Logging setup
   - Middleware configuration
   - API versioning
   - Authentication (bearer tokens)
   - CORS configuration

2. appsettings.json
   - Database connection string
   - External service endpoints
   - Logging configuration
   - Feature flags

3. appsettings.Development.json
   - Local development settings

Ensure:
- All services properly registered
- Async patterns throughout
- Logging configured for Production
- Error handling middleware
- Health check endpoints
```

**Save Outputs**:
- `outputs/Program.cs`
- `outputs/appsettings.json`
- `outputs/appsettings.Development.json`

### Deliverables from Phase 3

✅ Complete domain models and DTOs  
✅ Service layer with business logic  
✅ REST API controllers with proper routing  
✅ Integration with external services  
✅ Dependency injection setup  
✅ Production configuration

**Time Spent**: 3 hours  
**Code Statistics**:
- ~2,500 lines of C# code
- 12+ files created
- Fully documented with XML comments

---

## Phase 4: Testing & Quality Assurance (1 hour)

### Step 4.1: Generate Unit Tests

**Prompt**: `sdlc/testing/unit-test-generation` with context

```
You are generating comprehensive unit tests for Order Management service.

Domain Models:
{{GENERATED_MODELS}}

Service Implementation:
{{GENERATED_SERVICES}}

Generate xUnit tests with:

1. Test Structure (AAA Pattern)
   - Arrange: Setup test data and mocks
   - Act: Call the method
   - Assert: Verify results

2. Test Cases for OrderService
   Fixture and Setup per test:
   
   CreateOrderAsync Tests:
   - ✅ Valid request → Order created with status=Pending
   - ✅ Multiple items → All items added to order
   - ✅ Invalid inventory ID → 400 error
   - ✅ Out of stock override? → 409 Conflict exception
   - ✅ Null items list → ArgumentException
   - ✅ Concurrent requests → Both succeed, isolated
   
   GetOrderAsync Tests:
   - ✅ Existing order → Returns full order details
   - ✅ Non-existent order → Throws OrderNotFoundException
   - ✅ Other user's order → Throws UnauthorizedAccessException
   
   ListOrdersAsync Tests:
   - ✅ Multiple orders → Returns paginated list
   - ✅ Empty list → Returns empty with count=0
   - ✅ Pagination → Respects offset/limit
   
   CancelOrderAsync Tests:
   - ✅ Pending order → Status changed to Cancelled
   - ✅ Already shipped → Cannot cancel, throws exception
   - ✅ Triggers inventory release → Verifies repository called

3. Mocking Strategy
   - Mock IInventoryClient
   - Mock IOrderRepository
   - Mock ILogger
   - Mock IPaymentClient

4. Test Data Builders
   - OrderBuilder for flexible test data
   - OrderDtoBuilder
   - Custom fixtures

5. Code Coverage
   - Aim for 85%+ coverage
   - Focus on business logic paths
   - Include edge cases

Example test:
```csharp
public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _mockRepository;
    private readonly Mock<IInventoryClient> _mockInventory;
    private readonly OrderService _service;
    
    public OrderServiceTests()
    {
        _mockRepository = new Mock<IOrderRepository>();
        _mockInventory = new Mock<IInventoryClient>();
        _service = new OrderService(_mockRepository.Object, _mockInventory.Object);
    }
    
    [Fact]
    public async Task CreateOrderAsync_WithValidRequest_ReturnsOrderWithPendingStatus()
    {
        // Arrange
        var request = new OrderCreateRequestDto
        {
            Items = new List<OrderItemDto> 
            { 
                new() { InventoryId = Guid.NewGuid(), Quantity = 2 }
            },
            Currency = "USD"
        };
        
        _mockInventory.Setup(x => x.ReserveAsync(It.IsAny<Guid>(), It.IsAny<int>()))
            .ReturnsAsync(true);
        
        // Act
        var result = await _service.CreateOrderAsync(request);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(OrderStatus.Pending, result.Status);
        _mockRepository.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Once);
    }
}
```

Output: Complete test files with 85%+ coverage
```

**Save Output**: `outputs/Tests/Services/OrderServiceTests.cs`

### Step 4.2: Generate Integration Tests

**Prompt**: `sdlc/testing/integration-test-generation`

```
You are generating integration tests for Order Management API.

Controllers:
{{GENERATED_CONTROLLERS}}

Acceptance Criteria:
{{ACCEPTANCE_CRITERIA}}

Generate xUnit integration tests with:

1. Test Infrastructure
   - WebApplicationFactory<Program>
   - In-memory SQLite database for tests
   - Test setup/teardown

2. API Endpoint Tests
   POST /api/v1/orders
   - ✅ Valid payload → 201 Created with Location header
   - ✅ Invalid payload → 400 Bad Request with error details
   - ✅ Out of stock → 409 Conflict
   - ✅ Unauthorized → 401 Unauthorized
   
   GET /api/v1/orders/{orderId}
   - ✅ Existing order → 200 OK with full details
   - ✅ Non-existent → 404 Not Found
   - ✅ Other user's order → 403 Forbidden
   
   GET /api/v1/orders
   - ✅ Returns paginated list → 200 OK
   - ✅ Respects limit/offset → Correct page returned
   - ✅ Unauthorized → 401 Unauthorized
   
   PUT /api/v1/orders/{orderId}
   - ✅ Valid cancellation → 200 OK, status=Cancelled
   - ✅ Already shipped → 409 Conflict

3. Database Verification
   - Verify order persisted correctly
   - Verify relationships (items, payment)
   - Verify audit fields set

4. External Service Mocking
   - Mock InventoryClient responses
   - Mock PaymentClient responses
   - Test error scenarios

5. Realistic Data
   - Use multiple customers
   - Multiple orders per customer
   - Various currencies

Output: Complete integration test file with real HTTP calls
```

**Save Output**: `outputs/Tests/Integration/OrdersControllerIntegrationTests.cs`

### Step 4.3: Code Quality Checks

**Prompt**: `sdlc/testing/code-quality-analysis`

```
You are analyzing code quality for the generated Order Management service.

Generated Code:
{{ALL_GENERATED_FILES}}

Perform analysis:

1. Code Coverage
   - Run: dotnet test /p:CollectCoverage=true /p:CoverageThreshold=80
   - Report: Coverage by file and method
   - Target: 85%+ coverage

2. Complexity Analysis
   - Cyclomatic complexity < 15 per method
   - Identify complex methods for refactoring
   - Report by file

3. Code Standards Compliance
   - StyleCop: C# naming conventions
   - EditorConfig rules applied
   - Check for:
     ✅ PascalCase for classes/methods
     ✅ _camelCase for private fields
     ✅ No public mutable fields
     ✅ No magic numbers (use constants)
     ✅ Proper XML documentation

4. Standards Violations Found
   - Provide specific line numbers
   - Suggest fixes
   - Priority: High/Medium/Low

5. Summary Report
   - Overall quality score: A-F
   - Metrics dashboard
   - Recommendations for improvement

Generate summary table with findings.
```

**Save Output**: `outputs/QUALITY-REPORT.md`

### Deliverables from Phase 4

✅ Comprehensive unit test suite (85%+ coverage)  
✅ Integration tests for API endpoints  
✅ Code quality report with metrics  
✅ All tests passing  
✅ No critical issues

**Time Spent**: 1 hour  
**Test Statistics**:
- 45+ unit tests
- 20+ integration tests
- 85% code coverage
- All tests passing

---

## Phase 5: Code Review & Refinement (1 hour)

### Step 5.1: Security Review

**Prompt**: `guardrails/security-review`

```
You are a security reviewer analyzing the Order Management service.

Generated Code:
{{ALL_GENERATED_FILES}}

Review against OWASP Top 10:

1. Injection (SQL, NoSQL, LDAP)
   - Check: SQL queries through EF Core (parameterized)
   - Check: Input validation present
   - Risk Level: {{ASSESSMENT}}

2. Broken Authentication
   - Check: Bearer token validation
   - Check: User identity properly verified
   - Risk Level: {{ASSESSMENT}}

3. Sensitive Data Exposure
   - Check: No credentials in code
   - Check: No PII in logs
   - Check: HTTPS enforced
   - Risk Level: {{ASSESSMENT}}

4. XML External Entities (XXE)
   - Check: XML parsing disabled
   - Risk Level: Low (not applicable)

5. Broken Access Control
   - Check: User can only see own orders
   - Check: Authorization on all endpoints
   - Risk Level: {{ASSESSMENT}}

6. Security Misconfiguration
   - Check: CORS configuration
   - Check: Security headers
   - Check: Error messages don't leak info
   - Risk Level: {{ASSESSMENT}}

7. XSS Prevention
   - Check: All output encoded
   - Check: JSON responses safe
   - Risk Level: {{ASSESSMENT}}

8. Insecure Deserialization
   - Check: JSON deserialization safe
   - Risk Level: {{ASSESSMENT}}

9. Using Components with Known Vulnerabilities
   - Check: NuGet dependencies scanned
   - Report: Any high-risk packages
   - Risk Level: {{ASSESSMENT}}

10. Insufficient Logging & Monitoring
    - Check: Audit trail captured
    - Check: Failed attempts logged
    - Check: Alerts configured
    - Risk Level: {{ASSESSMENT}}

Generate report with:
- ✅ Passed items
- ⚠️  Warnings (fix before release)
- ❌ Critical issues (fix immediately)
- Specific line references
- Recommended fixes
```

**Save Output**: `outputs/SECURITY-REVIEW.md`

### Step 5.2: Performance Review

**Prompt**: `sdlc/testing/performance-optimization`

```
You are a performance engineer optimizing the Order Management service.

Database Schema:
{{SCHEMA}}

API Implementation:
{{GENERATED_CODE}}

Analyze & optimize:

1. Database Queries
   - N+1 query problems? (Include eagerly when listing orders)
   - Missing indexes? (CreatedAt, CustomerId, Status)
   - Unnecessary full table scans?
   - Recommendations: Specific SQL optimizations

2. API Endpoint Performance
   - GetOrder endpoint: Acceptable (<200ms p99)
   - ListOrders endpoint: With pagination efficiency
   - CreateOrder endpoint: Async processing time
   - Recommendations: Query optimization, caching strategy

3. Memory Usage
   - Large object allocations
   - Disposal patterns
   - Streaming large responses
   - Recommendations: Use IAsyncEnumerable for large lists

4. Caching Opportunities
   - Cache customer data: 5-minute TTL
   - Cache order status: 1-minute TTL
   - Cache inventory availability: Real-time
   - Implementation: Redis recommended

5. Configuration Optimizations
   - Connection pooling: Min 5, Max 20 connections
   - Batch processing: Group inventory reserves
   - Timeout settings: Inventory API 5s, Payment API 10s

6. Benchmarking Recommendations
   - Load test: 1000 req/sec
   - Stress test: Identify breaking point
   - Endurance test: 24-hour stability
   - Tools: Apache JMeter, NBomber.NET

Generate optimization recommendations ranked by impact.
```

**Save Output**: `outputs/PERFORMANCE-REVIEW.md`

### Step 5.3: Final Code Review Summary

**Prompt**: `sdlc/testing/code-review-checklist`

```
Generate final code review checklist for Order Management service:

## Functional Correctness
- [ ] All user stories implemented
- [ ] All acceptance criteria met
- [ ] Edge cases handled
- [ ] Error messages clear and helpful

## Code Quality
- [ ] Follows coding standards (dotnet/coding-standards.yaml)
- [ ] No code smells or anti-patterns
- [ ] DRY principle followed
- [ ] Proper abstraction levels
- [ ] XML documentation complete

## Testing
- [ ] Unit test coverage >= 85%
- [ ] Integration tests passing
- [ ] Edge cases tested
- [ ] Error scenarios tested
- [ ] Performance benchmarks acceptable

## Performance
- [ ] No N+1 queries
- [ ] Indexes present
- [ ] Async/await used correctly
- [ ] Memory leaks avoided
- [ ] Load testing passed

## Security
- [ ] No SQL injection vulnerabilities
- [ ] Input validation present
- [ ] Authorization enforced
- [ ] No sensitive data in logs
- [ ] OWASP Top 10 review passed

## Deployment Readiness
- [ ] Configuration externalized
- [ ] Logging configured
- [ ] Health checks implemented
- [ ] Database migrations tested
- [ ] Deployment checklist complete

## Documentation
- [ ] API documentation (OpenAPI) complete
- [ ] Code comments explain "why" not "what"
- [ ] Architecture decisions documented
- [ ] Deployment procedures documented
- [ ] Troubleshooting guide created

Generate detailed findings from reviews above.
Provide go/no-go recommendation for deployment.
```

**Save Output**: `outputs/CODE-REVIEW-CHECKLIST.md`

### Deliverables from Phase 5

✅ Security review completed, no critical issues  
✅ Performance optimized, meets 1000 req/sec target  
✅ Code review checklist passed  
✅ Production-ready code approved  
✅ Complete documentation

**Time Spent**: 1 hour

---

## Deployment & Monitoring

### Pre-Deployment Checklist

```
Infrastructure:
- [ ] Database created and migrations applied
- [ ] Secrets configured (API keys, connection strings)
- [ ] Service endpoints accessible (Inventory, Payment)
- [ ] Monitoring & alerts configured
- [ ] CI/CD pipeline ready

Code:
- [ ] All tests passing
- [ ] Code review approved
- [ ] Security review passed
- [ ] Performance benchmarks met
- [ ] Documentation complete

Release:
- [ ] Release notes prepared
- [ ] Rollback procedure documented
- [ ] Communication to stakeholders
- [ ] Deploy in non-production first
```

### Monitoring Setup

```
Key Metrics:
- Orders created per minute
- Average order processing time
- Failed order creation attempts (reasons)
- Payment success rate
- Inventory reserve success rate
- API latency (p50, p95, p99)
- Error rates by endpoint
- Database connection pool usage
- Memory usage trends

Alerts:
- Error rate > 1%
- API latency p99 > 500ms
- Database connection pool exhausted
- Payment service unavailable
- Out of memory condition
- Failed deployments
```

---

## Summary

You've now built a **production-ready microservice** with:

✅ **Requirements**: Clear user stories, acceptance criteria  
✅ **Design**: OpenAPI spec, database schema, service integrations  
✅ **Code**: 2,500+ lines of clean, tested C#  
✅ **Tests**: 85%+ coverage, unit + integration tests  
✅ **Quality**: Security passed, performance optimized, documented  
✅ **Ready**: Can deploy to production

### Total Time: 8 hours
### Total Output: 
- 12+ production C# files
- 65+ test cases
- 3 quality review reports
- Complete API documentation
- Deployment-ready application

This workflow can be repeated for each new microservice in your architecture!

---

## Next Steps

1. **Deploy** this microservice following pre-deployment checklist
2. **Monitor** using the metrics defined above
3. **Iterate** based on real-world usage and feedback
4. **Build next** microservice using same workflow

---

**Questions or Issues?** See [orchestration/WORKFLOW-FRAMEWORK.md](../WORKFLOW-FRAMEWORK.md#troubleshooting) for guidance.
