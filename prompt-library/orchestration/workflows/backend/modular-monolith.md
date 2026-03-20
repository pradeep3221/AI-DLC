# Workflow: Modular Monolith Architecture

---

**Type**: Architectural Pattern & Implementation  
**Duration**: 2-4 weeks (planning + initial implementation)  
**Est. Prompts**: 12+  
**Output**: Modular monolith with clear module boundaries  
**Best For**: Medium-to-large teams, complex domains, not yet cloud-native, shared database acceptable

---

## Overview

A modular monolith blends the deployment simplicity of a monolith with modularity that resembles microservices through clear boundaries, separation of concerns, and eventual independence.

### Modular Monolith vs Microservices

```
Dimension          | Monolith      | Modular Monolith | Microservices
------------------|---------------|------------------|----------------
Deployment        | Single unit   | Single unit      | Independent services
Database          | Shared        | Can share or own | Own databases
Communication     | In-process    | In-process + async | Network calls
Scaling           | Scale all     | Scale all        | Scale per service
Complexity        | Low initially | Medium           | High
Team coordination | Tight         | Medium           | Loose

Best For:
- Monolith: < 10 developers, simple domain, startup phase
- Modular Monolith: 10-50 developers, complex domain, shared infrastructure
- Microservices: > 50 developers, multiple teams, cloud-native requirements
```

### Key DDD Concepts in Modular Monolith

```
Modules (Bounded Contexts)
├─ Clear interfaces
├─ Internal complexity hidden
├─ Domain events for loose coupling
└─ Can migrate to microservice later

Each Module:
├─ Controller/REST endpoint
├─ Application Service
├─ Domain logic
├─ Repository (data access)
└─ Domain Events
```

---

## Phase 1: Architecture Planning (1 week)

### Step 1.1: Module Discovery & Design

**Prompt**: `architecture/modular-monolith-module-design`

```yaml
You are designing modular structure for monolith.

Business Context:
{{BUSINESS_CONTEXT}}

Analysis Questions:

1. Identify Natural Modules
   Which areas of code can work independently?
   Which can be developed by separate teams?
   Which have different scalability requirements?
   
   Example modules (E-commerce):
   - Sales Module (customer management, shopping, ordering)
   - Inventory Module (stock management, reservations)
   - Fulfillment Module (shipping, tracking)
   - Billing Module (invoicing, payments)
   - Analytics Module (reporting, metrics)
   - Notification Module (email, SMS, push)

2. Define Module Boundaries
   For each module:
   - What entities does it own?
   - What can other modules access? (API/events only)
   - What is internal?
   - What are dependencies on other modules?

3. Assess Coupling
   After defining modules, identify dependencies:
   - Direct calls between modules (tight coupling-avoid)
   - Event-based communication (loose coupling-prefer)
   - Shared infrastructure (database, cache, bus)

4. Design Module Organization
   Folder structure showing clear separation:
   
   Project.sln/
   ├── src/
   │   ├── Shared/ (shared across all modules)
   │   │   ├── Core/
   │   │   ├── Infrastructure/
   │   │   └── Events/
   │   │
   │   ├── Modules/
   │   │   ├── Sales/
   │   │   │   ├── Domain/
   │   │   │   ├── Application/
   │   │   │   ├── Infrastructure/
   │   │   │   ├── Controllers/
   │   │   │   └── SalesModule.cs (entry point)
   │   │   │
   │   │   ├── Inventory/
   │   │   │   ├── Domain/
   │   │   │   ├── Application/
   │   │   │   ├── Infrastructure/
   │   │   │   ├── Controllers/
   │   │   │   └── InventoryModule.cs
   │   │   │
   │   │   ├── Fulfillment/
   │   │   └── ...
   │   │
   │   └── Api/ (API gateway/router)
   │       └── Program.cs (ASP.NET Core bootstrap)
   │
   └── tests/
       ├── UnitTests/
       └── IntegrationTests/

5. Define Module Interfaces
   Each module exposes:
   - Public API (queries/commands)
   - Events it publishes
   - Dependencies it has (which modules must be loaded)

Generate Modular Architecture Design:
- List of modules (4-8 typical)
- For each module:
  * Name and responsibility
  * Entities it owns
  * Public API (operations/queries)
  * Events published
  * Dependencies on other modules
  * Database tables owned
  * Team ownership
- Dependency graph (module A depends on B, etc.)
- Communication strategy (direct calls or events?)
- Folder structure diagram
- Module entry point design
- Loading/initialization order
```

**Save Output**: `outputs/Week1/01-module-structure.md`

### Step 1.2: Module Interfaces & Contracts

**Prompt**: `architecture/modular-monolith-module-contracts`

```
You are defining interfaces and contracts between modules.

Module Structure:
{{MODULE_STRUCTURE}}

Task: Design clear module contracts

Module Interface Design:

1. Public API (Interface)
   What can other modules call?
   
   Example (Inventory Module):
   
   public interface IInventoryModule
   {
       // Queries
       Task<ProductAvailability> CheckAvailabilityAsync(ProductId id, int qty);
       Task<List<Product>> SearchProductsAsync(SearchQuery query);
       
       // Commands (usually through application services)
       Task ReserveItemsAsync(OrderId orderId, List<(ProductId id, int qty)> items);
       Task ReleaseReservationAsync(ReservationId reservationId);
   }

2. Events (Notifications)
   What events does module publish?
   
   Events Inventory publishes:
   - ItemStockLevelChanged
   - ItemOutOfStock
   - ItemReservationCancelled

3. Internal vs Public
   Internal (don't expose):
   - Repository implementations
   - Internal domain services
   - Database schema details
   
   Public (expose):
   - Query interfaces (read-only data)
   - Command services (business operations)
   - Domain events (notifications)

4. Anti-Corruption Layer (if needed)
   If consuming another module's events:
   - Translate to internal model
   - Don't let external model leak in
   - Decouple from external schema

5. Dependency Injection
   How modules depend on each other:
   
   // In Composition Root
   services.AddSalesModule();
   services.AddInventoryModule();
   
   // Sales module can inject Inventory module interface
   public class CreateOrderService
   {
       public CreateOrderService(IInventoryModule inventory)
       {
           _inventory = inventory;
       }
   }

Generate Module Interface Specification:
- For each module:
  * Public interfaces (what it exposes)
  * Key methods/operations
  * Query operations
  * Events published
  * What NOT exposed
  * Interface location (folder)
- Dependency injection strategy
- Module loading order/requirements
- Contract versioning strategy (if changes needed)
- Documentation for module contract
```

**Save Output**: `outputs/Week1/02-module-contracts.md`

### Step 1.3: Event Communication Strategy

**Prompt**: `architecture/modular-monolith-events`

```
You are designing event communication between modules.

Modules:
{{MODULES}}

Task: Design how modules communicate via events

Event Strategy:

1. When to Use Events
   Instead of direct module calls (tight coupling):
   
   AVOID: Sales module directly calls Inventory module methods
   Sales code: var result = await _inventory.ReserveAsync(...);
   Problem: Tight coupling, hard to test, hard to deploy independently
   
   PREFER: Inventory module publishes event, Sales module subscribes
   Inventory publishes: InventoryReservedEvent
   Sales subscribes: When event received, update order status
   Benefit: Loose coupling, can evolve independently

2. Event Bus / Message Broker
   In-process events (for now):
   - Use MedataR or similar
   - Subscribers notified immediately
   - Later: Replace with message bus (RabbitMQ, Azure Service Bus)
   
   Example (MediatR):
   // Inventory publishes event
   await _mediator.Publish(new InventoryReservedEvent(...));
   
   // Sales subscribes (notification handler)
   public class OrderInventoryReservedHandler : INotificationHandler<...>
   {
       public async Task Handle(InventoryReservedEvent evt, CancellationToken ct)
       {
           // Update order status
       }
   }

3. Saga Pattern (for distributed transactions)
   Multi-step process across modules:
   
   Customer places order:
   1. Sales module: CreateOrder command
      → Publishes OrderCreatedEvent
   2. Inventory module: Receives event
      → Reserves items
      → Publishes InventoryReservedEvent (success) or InventoryReservationFailed (failure)
   3. Sales module: Receives event
      → Updates order status (Confirmed or Failed)
      → Publishes OrderConfirmedEvent or OrderFailedEvent
   4. Billing module: Receives OrderConfirmedEvent
      → Processes payment
   5. Fulfillment module: Receives OrderConfirmedEvent
      → Starts shipment workflow

4. Event Schema & Versioning
   Events must be durable/versioned:
   
   v1: OrderCreatedEvent { orderId, customerId, date }
   v2: OrderCreatedEvent { orderId, customerId, date, currency }
   
   Backward compatible: v1 producers, v2 consumers OK
   Forward compatible: v2 producers, v1 consumers needs translation

5. Event Sourcing (Optional)
   Store all events as source of truth:
   - Replay events to rebuild state
   - Audit trail built-in
   - Event store is single source of truth
   
   Example:
   Order state at time T = replay OrderCreatedEvent + OrderConfirmedEvent + ...

6. Dead Letter Handling
   If module can't process event:
   - Retry (exponentially backing off)
   - Dead letter queue (for manual investigation)
   - Alerting (notify ops team)

Generate Event Communication Strategy:
- Event catalogue (all events in system)
- For each event:
  * Producer module
  * Consumer modules
  * Event schema
  * Versioning strategy
- Saga definitions (multi-step flows)
- Event bus selection
- Retry & failure handling
- Dead letter handling
- Event sourcing evaluation (use it or not?)
- Technology recommendations
```

**Save Output**: `outputs/Week1/03-event-strategy.md`

---

## Phase 2: Implementation (2-3 weeks)

### Step 2.1: Implement Module Structure

**Prompt**: `architecture/modular-monolith-project-setup`

```
You are setting up ASP.NET Core project structure for modular monolith.

Module Structure:
{{MODULE_STRUCTURE}}

Task: Generate project structure and bootstrap code

Create:

1. Project Structure (folders only)
   - Solution structure with multiple projects:
     * Project.Shared (cross-cutting)
     * Project.Modules.Sales
     * Project.Modules.Inventory
     * Project.Modules.Fulfillment
     * Project.Api (entry point)
   
   OR: Single project with clear module folders

2. Shared Infrastructure
   - Base classes (BaseEntity, ValueObject, DomainEvent)
   - Common interfaces (IRepository, IApplicationService)
   - Utilities (DateTimeProvider, IdGenerator)
   - Middleware (exception handling, logging)

3. Module Bootstrap
   For each module:
   - Module.cs (entry point)
   - AddModule extension method (for DI)
   - Module configuration
   
   Examples:
   public static class SalesModule
   {
       public static IServiceCollection AddSalesModule(
           this IServiceCollection services)
       {
           // Register all dependencies
           services.AddScoped<CreateOrderService>();
           services.AddScoped<IOrderRepository, OrderRepository>();
           // Subscribe to events
           services.AddNotificationHandler<...>();
           return services;
       }
   }

4. Composition Root (Program.cs)
   Load all modules:
   
   builder.Services
       .AddSharedInfrastructure()
       .AddSalesModule()
       .AddInventoryModule()
       .AddFulfillmentModule();

Generate:
- Solution/Project file structure
- Base classes (Entity, ValueObject, DomainEvent)
- Module entry points
- Shared infrastructure
- DI registration
- Application bootstrap code
```

**Save Output**: `outputs/Week2/01-project-setup.csproj and Program.cs`

### Step 2.2: Implement Modules

**Prompt**: `languages/dotnet/ddd-modular-monolith-implementation`

```
You are implementing complete modules.

Module Contracts:
{{MODULE_CONTRACTS}}

Event Strategy:
{{EVENT_STRATEGY}}

Task: Generate production-ready modules

For Each Module, Implement:

1. Domain Layer
   - Aggregates, entities, value objects
   - Domain events
   - Business logic
   - No dependencies on infrastructure

2. Application Layer
   - Application services (use cases)
   - Commands & queries
   - DTOs
   - Event handlers (subscriptions)

3. Infrastructure Layer
   - Repository implementations
   - Database configuration
   - External service integration

4. Controllers/Endpoints
   - HTTP endpoints (REST)
   - Request/response models
   - Route mapping

5. Module Interface
   - Public service interfaces
   - Events it publishes
   - Module registration (DI)

Generate for Sales Module example:
- Domain models (Order aggregate, OrderLine entity, etc.)
- Value objects (Money, OrderStatus, Date range, etc.)
- Domain events (OrderCreatedEvent, OrderConfirmedEvent, etc.)
- Application services (CreateOrderService, CancelOrderService)
- Repository interface & implementation
- Controllers (OrdersController with endpoints)
- Event handlers (for events from other modules)
- Module entry point & DI setup
- Complete with error handling, logging, validation
```

**Save Output**: `outputs/Week2/02-modules-implementation.cs`

### Step 2.3: Implement Event Communication

**Prompt**: `architecture/modular-monolith-event-bus-setup`

```
You are setting up event communication between modules.

Modules:
{{MODULES}}

Event Strategy:
{{EVENT_STRATEGY}}

Task: Generate event bus and communication code

Implement:

1. Event Definitions
   Domain event base classes
   Specific events for each module

2. Event Bus/Mediator
   Setup MediatR or similar
   Dependency registration

3. Event Publishing
   From domain models (aggregates publish events)
   Event dispatcher extracts & publishes

4. Event Handlers
   For each event, implement handlers in subscriber modules
   Async handling
   Error handling & retries

5. Dead Letter Queue
   Failed events go here for investigation

Example Flow:

    Sales Order Created
         ↓
    Aggregate publishes OrderCreatedEvent
         ↓
    Application service extracts event
         ↓
    Event bus publishes to subscribers
         ↓
    Inventory handler receives:
    → Reserves items
    → Publishes InventoryReservedEvent
         ↓
    Sales handler receives:
    → Updates order status to Confirmed

Generate:
- Event definitions
- Event bus setup (MediatR configuration)
- Event dispatcher (from aggregates to bus)
- Event handlers for each module
- Serialization/deserialization
- Error handling & retries
- Dead letter queue implementation
```

**Save Output**: `outputs/Week2/03-event-communication.cs`

---

## Phase 3: Quality & Testing (1 week)

### Step 3.1: Module Integration Tests

**Prompt**: `sdlc/testing/modular-monolith-integration-tests`

```
You are writing integration tests for module interactions.

Modules:
{{MODULES}}

Events:
{{EVENTS}}

Task: Test modules working together

Integration Tests:

1. Intra-Module Tests
   - Module works in isolation
   - All use cases work

2. Inter-Module Tests
   - Module A calls Module B
   - Events published and received
   - State consistent across modules

3. Saga Tests
   - Multi-step workflows
   - Happy path + failure scenarios
   - Eventual consistency

4. Event Publishing Tests
   - Events published
   - Events consumed
   - Event handlers called
   - State updated correctly

Generate:
- Integration test fixtures
- Test database setup
- Event bus test helpers
- Scenario tests (happy path, error cases)
- Event publishing verification
- Module dependency verification
```

**Save Output**: `outputs/Week3/01-integration-tests.cs`

### Step 3.2: Deployment Strategy

**Prompt**: `sdlc/devops/modular-monolith-deployment`

```
You are designing deployment for modular monolith.

Modules:
{{MODULES}}

Task: Plan how to deploy without downtime

Deployment Strategies:

1. All-at-once
   - Simple
   - Single release date
   - Risk: All modules deployed together
   - Use for well-tested, small changes

2. Rolling deployment
   - Deploy to subset of servers first
   - Verify, then remaining servers
   - Zero-downtime
   - Require statelessness

3. Blue-Green
   - Deploy to green environment (parallel)
   - Test green fully
   - Switch traffic to green
   - Rollback via switching back to blue

4. Canary
   - Deploy to small % of servers
   - Monitor metrics
   - If good, gradually increase traffic
   - If bad, rollback immediately

Recommendation:
- Use Blue-Green for changes affecting multiple modules
- Use Rolling for module-specific changes
- Automate via CI/CD

Generate:
- Deployment checklist
- Deployment script
- Health check endpoints
- Rollback procedure
- Monitoring during deployment
- Communication plan
```

**Save Output**: `outputs/Week3/02-deployment-strategy.md`

---

## Modular Monolith Best Practices

### ✅ Do's

1. **Enforce module boundaries**
   - Use namespace/folder structure
   - Code review for boundary violations
   - Static analysis to detect coupling

2. **Keep modules independent**
   - Each module can be tested alone
   - Minimize shared state
   - Clear contracts between modules

3. **Use events for loose coupling**
   - Prefer async communication
   - Avoid direct module-to-module calls
   - Enables later migration to microservices

4. **Version APIs carefully**
   - Breaking changes should be rare
   - Deprecation period for changes
   - Support multiple API versions if needed

5. **Establish ownership**
   - One team per module (ideally)
   - Clear responsibility
   - Code review by module owners

### ❌ Don'ts

1. **Don't share domain models between modules**
   - Each module has its own model
   - Translate at boundaries
   - Prevents tight coupling

2. **Don't use shared database tables**
   - Each module owns its tables
   - Foreign keys only within module
   - Between modules: ID reference only

3. **Don't bypass the module interface**
   - Always go through public API
   - Don't access internal implementations
   - Code review enforces this

4. **Don't ignore module dependencies**
   - Keep dependency graph acyclic
   - Occasionally refactor to break cycles
   - Visualize and manage carefully

5. **Don't migrate to microservices too early**
   - Monolith is fine for many scenarios
   - Operate at monolith scale first
   - Migrate when truly needed (cost/value analysis)

---

## Monolith → Microservices Migration Path

Modular monolith is stepping stone to microservices:

```
Phase 1: Monolith (All in one deployment)
         ├─ Modules clearly separated
         ├─ Event-driven communication
         └─ Ready to split if needed

Phase 2: Separate Deployment
         ├─ Each module deployed separately
         ├─ Via gateway/API composition
         └─ Still sharing database

Phase 3: Separate Databases
         ├─ Each module owns database
         ├─ Changes via events
         ├─ Distributed transactions (Saga)
         └─ True microservices

Each phase possible without major rewrite
since boundaries already defined in monolith!
```

---

## Checklist

- [ ] Modules identified and agreed upon
- [ ] Module structure created (folder organization)
- [ ] Module interfaces defined (contracts)
- [ ] Events strategy designed
- [ ] Project setup (solution/projects created)
- [ ] Shared infrastructure implemented
- [ ] Module implementations complete
- [ ] Event bus integrated
- [ ] Integration tests passing
- [ ] Deployment automated
- [ ] Monitoring in place
- [ ] Team trained on module patterns
- [ ] Module ownership assigned
- [ ] Code review process enforces boundaries

---

## Success Metrics

After implementing modular monolith:

```
Development:
- Independent module development (teams don't block each other)
- Faster feature delivery (modules developed in parallel)
- Easier onboarding (new devs learn one module at a time)

Deployment:
- Single deployment artifact (still one monolith)
- Clear change management (which modules changed)
- Rollback confidence (module-level rollback possible)

Quality:
- Module-specific tests (test in isolation)
- Higher confidence (clear contracts)
- Easier debugging (changes isolated to modules)

Operations:
- Simpler than microservices (single instance)
- Clearer logs (module prefixes)
- Easier monitoring (per-module metrics)

Future:
- Ready to become microservices (no rewrite needed)
- Clear migration path (split at module boundaries)
- Reduced risk (boundaries already proven in monolith)
```

---

**Questions?** Reference architecture and modular design prompts in the library.
