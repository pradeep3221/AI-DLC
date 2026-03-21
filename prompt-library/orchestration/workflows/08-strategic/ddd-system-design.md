# Workflow: Domain-Driven Design (DDD) System Architecture

---

**Type**: Strategic Architecture & Design  
**Duration**: 2-3 weeks (planning phase) + implementation per domain  
**Est. Prompts**: 15+  
**Output**: Well-designed bounded contexts, ubiquitous language, domain models  
**Best For**: Complex business domains, large teams, multi-service systems

---

## Overview

Domain-Driven Design is an approach to developing software for complex needs by deeply connecting the implementation to an evolving model of the core business concepts.

### Key DDD Concepts

```
Ubiquitous Language
  ↓ (Shared vocabulary between domain experts & developers)
  ↓
Bounded Contexts
  ↓ (Clear boundaries of where concepts apply)
  ↓
Aggregates & Aggregates Roots
  ↓ (Groups of entities with consistency boundaries)
  ↓
Value Objects & Entities
  ↓ (Domain concepts explicitly modeled)
  ↓
Domain Events
  ↓ (Something important happened)
  ↓
Domain & Application Services
  ↓ (Orchestration of domain logic)
  ↓
Repositories & Specifications
  ↓ (Persistence abstraction)
  ↓
Production-Ready Implementation
```

---

## Phase 1: Strategic Analysis (1 week)

### Step 1.1: Domain Exploration & Model Discovery

**Prompt**: `architecture/ddd-domain-exploration`

```yaml
You are a domain analyst performing strategic domain discovery.

Business Context:
Name: [Business/Product Name]
Problem Statement: [What business problem are we solving?]
Stakeholders: [Domain experts, product owners, technical leads]
Scope: [What's in scope? Out of scope?]

Your Task: Discover and document the business domain

1. Identify Core Domain
   What is the "crown jewel" of the business?
   What creates unique value?
   What, if done poorly, damages the business?
   
   Example (E-commerce):
   - Core: Order fulfillment (what we do uniquely well)
   - Supporting: Catalog management (necessary, not differentiating)
   - Generic: User authentication (commodity, use off-the-shelf)

2. Understand Business Processes
   For each major process:
   - What triggers it?
   - What actors involved?
   - What data flows?
   - What business rules?
   - What exceptions/edge cases?
   
   Create process maps/workflows

3. Identify Key Business Entities
   What are the main "things" in the domain?
   - Customers, Orders, Products, Inventory?
   - Policies, Claims, Underwriters?
   - Patients, Treatments, Medications?
   
   What attributes matter?
   What relationships exist?
   What behavior do they have?

4. Surface Business Rules
   "Who can do what, when, and why?"
   - Constraints (what's not allowed?)
   - Invariants (what must always be true?)
   - Computations (how are things calculated?)
   
   Example:
   - Only orders in "Pending" status can be cancelled
   - Cannot refund more than order total
   - Revenue recognized when order ships, not when ordered

5. Identify Variations & Complexity
   - Different user types? (Customer vs Seller vs Admin)
   - Different scenarios? (Happy path vs exceptions)
   - Different regions/markets? (US tax vs EU VAT)
   - Multi-languages, currencies, regulations?

6. Create Domain Glossary
   Business terms (mapped to concepts):
   - Order (business term) = Order Aggregate Root
   - Shipment (business term) = Value Object in Shipment Aggregate

Generate Domain Discovery Document:
- Executive summary (what's the domain?)
- Core domain identification
- Business process maps (3-5 key processes)
- Key entities and their relationships
- Business rules matrix (organized by entity)
- Glossary of business terms
- Complexity assessment (what's hard about this domain?)
- Recommendations for bounded context divisions
```

**Save Output**: `outputs/Week1/01-domain-discovery.md`

### Step 1.2: Identify Bounded Contexts

**Prompt**: `architecture/ddd-bounded-contexts`

```
You are identifying bounded contexts for the business domain.

Domain Discovery:
{{DOMAIN_DISCOVERY}}

Task: Map business areas to bounded contexts

What is a Bounded Context?
- Explicit boundary within which a model is defined and applies
- Clear interface to other contexts
- Isolated team can work on it
- Different terminology OK within context
- Each context has its own domain model/database

Identifying Contexts:

1. Look for Terminology Shifts
   Where does meaning change?
   
   Example (E-commerce):
   Sales context: "Order" = customer purchase, has status
   Fulfillment context: "Order" = work item, has warehouse location
   Billing context: "Order" = invoice line items, has tax treatment
   
   Same concept, different meanings → Different contexts

2. Look for Team Boundaries
   Which teams naturally own which areas?
   Different teams = likely different contexts
   
   Example:
   - Sales team owns: Sales & Marketing context
   - Warehouse team owns: Inventory & Fulfillment context
   - Finance team owns: Billing & Revenue context

3. Look for Technical Scalability
   Which areas scale independently?
   
   Example:
   - Catalog: Few writes, many reads → Cache heavily
   - Shopping Cart: Frequent updates, temporary → In-memory
   - Orders: Critical data → Transactional, replicated database
   
   → These become separate contexts

4. Look for Rate of Change
   Which areas change for different reasons?
   
   Example:
   - Business rules context: Changes with business strategy
   - Technical integration context: Changes with external APIs
   - → Separate so changes don't cascade

5. Map Relationships Between Contexts
   
   Upstream/Downstream:
   - Sales context (upstream) → Inventory context (downstream)
   - Inventory publishes "ItemOutOfStock" event
   - Sales context subscribes to event
   
   Conformist vs Anti-corruption:
   - If external context has poor design:
     Use anti-corruption layer to translate
   - If we trust external context:
     Conformist pattern (use their model directly)

6. Create Context Map
   Visual diagram showing:
   - All bounded contexts
   - Relationships between them (upstream/downstream)
   - Communication methods (events, APIs, RPC)
   - Team ownership
   - Database separation (each context has own DB?)

Generate Bounded Context Analysis:
- List of identified contexts (5-10 typical)
- For each context:
  * Name and purpose
  * Ownership (which team)
  * Main entities and aggregates (preview, detailed later)
  * External dependencies
  * Communication patterns
  * Rate of change (stable, medium, volatile)
- Context map diagram (ASCII or description)
- Recommendations for initial implementation order
- Integration strategy between contexts
```

**Save Output**: `outputs/Week1/02-bounded-contexts.md`

### Step 1.3: Define Ubiquitous Language

**Prompt**: `architecture/ddd-ubiquitous-language`

```
You are creating shared ubiquitous language for the domain.

Bounded Contexts:
{{BOUNDED_CONTEXTS}}

Task: Create glossary of business terms

Ubiquitous Language:
- Shared language between business & technical teams
- Precise definitions of terms
- Used in conversations, names (classes, methods, tables), docs
- Evolves as understanding improves
- Living document (updated regularly)

For Each Major Concept:

1. Term Definition
   Term: Order
   Definition: A customer's intent to purchase goods, including:
     - What items (products, quantities)
     - Where/when to deliver
     - Payment method
   Not: Invoice, Shipment, Payment (separate concepts)

2. Lifecycle / Status Values
   Order can be in states:
   - Pending (customer can still modify)
   - Confirmed (paid, inventory reserved)
   - Shipped (left warehouse)
   - Delivered (customer received)
   - Cancelled (customer cancelled or timeout)
   - Returned (customer initiated return)

3. Related Concepts
   Order relates to:
   - Customer (who's ordering)
   - OrderLine (what's in the order)
   - ShippingAddress, BillingAddress (where/how)
   - Payment (how it's paid)
   - Shipment (how it's fulfilled)

4. Key Behaviors/Operations
   Operations on Order:
   - Create (customer submits order)
   - Confirm (payment received, reserve inventory)
   - Cancel (before shipment)
   - Ship (hand off to fulfillment)
   - Return (customer initiates return)

5. Constraints/Rules
   Business rules about Order:
   - Cannot cancel after shipped
   - Cannot refund more than paid
   - Must have at least one line item
   - Currency must be supported currency
   - Shipping address must be valid

6. Examples & Counter-examples
   Examples (IS an Order):
   - Customer orders 2 books online
   - Bulk order from corporate customer
   - Return/replacement order
   
   Counter-examples (NOT an Order):
   - Shopping cart (not yet committed)
   - Request for quote (not a commitment to buy)
   - Invoice (billing concept, separate from Order)

Generate Ubiquitous Language Document:
- Alphabetized glossary (20-40 key terms)
- For each term from each context:
  * Definition
  * Lifecycle/states
  * Related concepts
  * Key behaviors
  * Constraints
  * Examples & counter-examples
- Context-specific variations (same term, different meaning)
- Living document instructions (how to evolve it)
- Glossary usage guide for naming (class names, method names, events)

This becomes the foundation for model design.
```

**Save Output**: `outputs/Week1/03-ubiquitous-language.md`

### Step 1.4: Create Domain Event Map

**Prompt**: `architecture/ddd-domain-events`

```
You are mapping domain events for event-driven architecture.

Ubiquitous Language:
{{LANGUAGE}}

Task: Identify and document domain events

What are Domain Events?
- Something important happened in the domain
- Asynchronous notifications
- Allow contexts to stay loosely coupled
- Enable temporal decoupling (producer doesn't wait for consumer)

For Each Major Aggregate/Context:

1. Identify Key Events
   "When [X happens], what's important for other parts of system?"
   
   Example (Orders context):
   - OrderCreated (new order received)
   - OrderConfirmed (payment received, inventory reserved)
   - OrderShipped (left warehouse)
   - OrderCancelled (order cancelled by customer or system)
   - OrderReturned (customer initiated return)

   NOT events:
   - OrderUpdated (too vague, what changed?)
   - OrderProcessed (ambiguous, what does processed mean?)

2. Define Event Structure
   Event name: OrderConfirmed
   Event body (what consumer needs to know):
     - orderId: Guid
     - customerId: Guid
     - orderDate: DateTime
     - totalAmount: decimal
     - currency: string
     - shippingAddress: Address
     - itemsCount: int
   
   What NOT to include:
     - Internal Order aggregate state (consumers don't care)
     - Data only needed by one context (send separately)

3. Map Event Consumers
   Who cares about each event?
   
   OrderConfirmed event consumed by:
   - Inventory context (reserve items)
   - Fulfillment context (prepare shipment)
   - Billing context (generate invoice)
   - Analytics context (track conversions)
   - Notification context (send confirmation email)

4. Event Publishing & Subscription
   Synchronous vs Asynchronous?
   - Inventory reserve: Usually synchronous (must succeed immediately)
   - Analytics/notifications: Asynchronous (can be delayed)
   
   At-least-once delivery guarantee needed?
   - Yes for financial events
   - Maybe for analytics

5. Create Event Timeline
   Timeline of events in happy path:
   
   Order Creation Workflow:
   1. Customer submits order
      → OrderCreated event
   2. Payment processed
      → OrderConfirmed event (or OrderPaymentFailed)
   3. [Fulfillment reserves inventory]
      → InventoryReserved event
   4. Shipment prepared
      → OrderReadyToShip event
   5. Handed to carrier
      → OrderShipped event
   6. In transit
      → OrderInTransit event
   7. Delivered
      → OrderDelivered event

Generate Domain Events Map:
- List of all domain events (10-20 typical)
- For each event:
  * Name (past tense)
  * Triggering aggregate
  * Event schema/payload
  * Consumers (which contexts care)
  * Publication method (sync/async)
  * Retention policy (keep forever? archive?)
- Event timeline diagrams (happy path + exception cases)
- Event sourcing considerations (if applicable)
- Recommendations for event store/bus technology
```

**Save Output**: `outputs/Week1/04-domain-events.md`

---

## Phase 2: Model Design (1 week)

### Step 2.1: Design Aggregates Per Context

**Prompt**: `architecture/ddd-aggregate-design`

```
You are designing aggregates for each bounded context.

Ubiquitous Language:
{{LANGUAGE}}

Domain Events:
{{EVENTS}}

Task: Define aggregates, aggregate roots, entities, and value objects

What is an Aggregate?
- Boundary around related entities & value objects
- Aggregate Root: Single entity that owns the aggregate
- Ensures consistency within boundary
- One transaction = one aggregate
- Changes to aggregate are atomic

For Each Bounded Context:

1. Identify Aggregate Roots
   Usually corresponds to major entity in ubiquitous language
   
   Order context example:
   - Order (Aggregate Root)
     * OrderLine (Entity, owned by Order)
     * ShippingAddress (Value Object)
     * BillingAddress (Value Object)
     * Payment (Entity / separate aggregate?)

2. Determine Aggregate Boundaries
   Rule: Include only what must be consistent together
   
   Include in Order Aggregate:
   - OrderLine items (must be consistent with total)
   - ShippingAddress (part of order definition)
   
   Exclude from Order Aggregate:
   - Customer (separate aggregate, reference by ID)
   - Inventory (separate context, reference by ID)
   - Payment (consider separate aggregate)

3. Define Aggregate Interfaces
   Public methods (only way to modify aggregate):
   
   class Order
   {
     public static Order CreateOrder(customerId, items, address)
     public void ConfirmOrder(payment)
     public void CancelOrder(reason)
     public void ShipOrder(shipmentId)
     public void CompleteOrder()
   }
   
   NOT exposed:
   - Direct property setters
   - Internal state manipulation

4. Identify Value Objects
   No identity, immutable, often embedded in entity
   
   Order context examples:
   - Money (amount, currency)
   - Address (street, city, postal code, country)
   - OrderStatus (enum or value object)
   - ShippingAddress, BillingAddress
   
   Characteristics:
   - Immutable (once created, never changed)
   - Equality by value (two Money objects with same value are equal)
   - Compare by content, not identity

5. Identify Entities within Aggregate
   Objects with identity, mutable, owned by root
   
   Order context examples:
   - OrderLine (identity: itemId, quantity, price)
   - Owned by Order aggregate
   
   Characteristics:
   - Have identity within aggregate (but not globally unique)
   - Mutable (can modify line item quantity)
   - Cannot exist outside aggregate

6. Define Consistency Rules
   Invariants that must hold:
   
   Order aggregate invariants:
   - Order cannot be empty (≥1 line item)
   - All items must be in-stock (or configured)
   - Shipping address must be valid
   - Total amount must equal sum of line item amounts
   - Cannot transition to invalid states (e.g., Cancelled → Shipped)

Generate Aggregate Design Document:
- For each bounded context:
  * Identified aggregates (usually 2-5 per context)
  * For each aggregate:
    - Aggregate root definition
    - Entities owned by root
    - Value objects
    - Consistency rules/invariants
    - Public interface (main operations)
    - Lifecycle (creation, state transitions, deletion)
  * Relationships between aggregates (reference by ID, not embedding)
- Aggregate boundaries diagram
- Design decisions rationale
```

**Save Output**: `outputs/Week2/01-aggregate-design.md`

### Step 2.2: Design Domain Models (Code)

**Prompt**: `languages/dotnet/ddd-domain-model-dotnet`

```
You are implementing domain models using DDD patterns in C#.

Aggregate Design:
{{AGGREGATE_DESIGN}}

Task: Generate production-ready domain model code

DDD Implementation Patterns:

1. Aggregate Root
   public class Order
   {
       // Identity
       public OrderId Id { get; private set; }
       
       // State
       private OrderStatus _status;
       private List<OrderLine> _lines;
       private ShippingAddress _shippingAddress;
       private OrderTotal _total;
       
       // Events
       private List<DomainEvent> _domainEvents = new();
       
       // Constructor (private for aggregate creation control)
       private Order() { }
       
       // Factory method (public interface)
       public static Order Create(CustomerId customerId, 
           IEnumerable<OrderLine> lines, ShippingAddress address)
       {
           var order = new Order
           {
               Id = new OrderId(Guid.NewGuid()),
               CustomerId = customerId,
               _lines = lines.ToList(),
               _shippingAddress = address,
               _status = OrderStatus.Pending
           };
           
           order.AddDomainEvent(
               new OrderCreatedEvent(order.Id, customerId, DateTime.UtcNow));
           
           return order;
       }
       
       // Business operations
       public void ConfirmOrder(Payment payment)
       {
           if (_status != OrderStatus.Pending)
               throw new InvalidOperationException("Order not pending");
           
           _status = OrderStatus.Confirmed;
           AddDomainEvent(new OrderConfirmedEvent(Id, payment));
       }
       
       public void CancelOrder()
       {
           if (_status == OrderStatus.Shipped)
               throw new InvalidOperationException("Cannot cancel shipped order");
           
           _status = OrderStatus.Cancelled;
           AddDomainEvent(new OrderCancelledEvent(Id));
       }
       
       // Domain event management
       public IReadOnlyList<DomainEvent> GetDomainEvents() => 
           _domainEvents.AsReadOnly();
       
       public void ClearDomainEvents() => _domainEvents.Clear();
       
       private void AddDomainEvent(DomainEvent @event) => 
           _domainEvents.Add(@event);
   }

2. Value Object (Immutable)
   public class Money : ValueObject
   {
       public decimal Amount { get; }
       public string Currency { get; }
       
       public Money(decimal amount, string currency)
       {
           if (amount < 0)
               throw new ArgumentException("Amount cannot be negative");
           
           Amount = amount;
           Currency = currency ?? throw new ArgumentNullException(nameof(currency));
       }
       
       public Money Add(Money other)
       {
           if (Currency != other.Currency)
               throw new InvalidOperationException("Cannot add different currencies");
           
           return new Money(Amount + other.Amount, Currency);
       }
       
       protected override IEnumerable<object> GetEqualityComponents()
       {
           yield return Amount;
           yield return Currency;
       }
   }

3. Entity (within aggregate, mutable)
   public class OrderLine
   {
       public OrderLineId Id { get; private set; }
       public ProductId ProductId { get; }
       public int Quantity { get; private set; }
       public Money Price { get; }
       
       public OrderLine(ProductId productId, int quantity, Money price)
       {
           ProductId = productId;
           Quantity = quantity;
           Price = price;
       }
       
       public void ChangeQuantity(int newQuantity)
       {
           Quantity = newQuantity;
       }
       
       public Money GetLineTotal() => 
           Price.Multiply(Quantity);
   }

4. Domain Service (coordinates aggregates)
   public class OrderConfirmationService
   {
       private readonly IOrderRepository _orderRepository;
       private readonly IInventoryService _inventoryService;
       
       public async Task ConfirmOrderAsync(OrderId orderId, Payment payment)
       {
           var order = await _orderRepository.GetByIdAsync(orderId);
           
           // Reserve inventory (external service)
           var reserved = await _inventoryService.ReserveAsync(order);
           if (!reserved)
               throw new InvalidOperationException("Inventory reservation failed");
           
           // Update aggregate
           order.ConfirmOrder(payment);
           
           // Persist change
           await _orderRepository.UpdateAsync(order);
       }
   }

5. Repository (persistence abstraction)
   public interface IOrderRepository
   {
       Task<Order> GetByIdAsync(OrderId id);
       Task AddAsync(Order order);
       Task UpdateAsync(Order order);
       Task<IEnumerable<Order>> GetByCustomerAsync(CustomerId customerId);
   }

Generate complete domain model:
- All aggregates with factory methods
- All entities within aggregates
- All value objects (with immutability)
- Factory methods for aggregate creation
- Business operations (no setters, only behaviors)
- Domain event publishing
- Repository interfaces
- Domain service orchestration

Code characteristics:
- No public parameterless constructors
- Factory methods for creation
- Private setters, public immutable properties
- Domain logic in domain model, not services
- Aggregate boundaries enforced (no external object references)
- Rich domain model (behavior, not just data)
```

**Save Output**: `outputs/Week2/02-domain-models.cs`

### Step 2.3: Design Application Services & Integration

**Prompt**: `architecture/ddd-application-services`

```
You are designing application services to orchestrate domain logic.

Domain Models:
{{DOMAIN_MODELS}}

Task: Design application service layer

Application Services:
- Orchestrate domain aggregates
- Coordinate with repositories & services
- Handle persistence transactions
- Publish domain events
- Translate between domain models & DTOs
- Handle use cases (user stories)

For Each Use Case:

1. Identify Input (Command/Query)
   CreateOrderCommand
   {
       CustomerId customerId,
       List<OrderLineRequest> lines,
       AddressRequest shippingAddress
   }

2. Orchestration Steps

   class CreateOrderService
   {
       public async Task<OrderResponse> ExecuteAsync(CreateOrderCommand cmd)
       {
           // 1. Load aggregate from repository
           // 2. Call factory method to create aggregate
           // 3. Verify consistency
           // 4. Add to repository
           // 5. Publish domain events
           // 6. Return response (DTO, not aggregate)
       }
   }

3. Transaction Boundaries
   - One service call = one transaction
   - One aggregate modification per transaction (ideally)
   - If multiple aggregates, use domain events for eventual consistency

4. Event Publishing
   - Extract domain events from aggregates
   - Publish to event bus/message queue
   - Clear events after publishing
   - Handle failure scenarios

5. Error Handling
   - Domain exceptions (OrderCannotBeCancelled) → 409 Conflict
   - Application exceptions (OrderNotFound) → 404 NotFound
   - Infrastructure exceptions (DatabaseDown) → 500 Error

Generate Application Service Design:
- For each use case:
  * Command/Query definition
  * Service orchestration flow
  * Step-by-step execution
  * Error scenarios
  * Domain event publishing
- File structure (where services live)
- Dependency injection setup
- Transaction management
- Event publishing architecture
```

**Save Output**: `outputs/Week2/03-application-services.md`

---

## Phase 3: Integration & Implementation (1 week)

### Step 3.1: Design Context Integration

**Prompt**: `architecture/ddd-context-integration`

```
You are designing how bounded contexts communicate.

Bounded Contexts:
{{BOUNDED_CONTEXTS}}

Domain Events:
{{DOMAIN_EVENTS}}

Task: Design inter-context communication

Communication Patterns:

1. Event-Driven (Asynchronous)
   - Least coupling
   - Delayed consistency OK
   - Event sourcing friendly
   
   Example:
   Order context publishes: OrderConfirmedEvent
   Inventory context subscribes: Reserves items when event arrives

2. API/RPC (Synchronous)
   - Tighter coupling
   - Immediate consistency required
   - Fallback/retry needed if upstream down
   
   Example:
   Order context calls Inventory API: CheckAvailability()
   Waits for response, fails if unavailable

3. Shared Database (NOT RECOMMENDED for DDD)
   - Tight coupling
   - Hard to scale independently
   - Only for monolith scenario
   - Each context still has schema ownership

4. Anti-Corruption Layer
   When consuming from poorly designed context:
   - Translate external model to internal model
   - Hide external complexity
   - Protect against external changes
   
   Example:
   External "Customer" has 50 properties
   Our "Customer" reference has 3 properties
   ACL translates between them

Design for Each Context Pair:

1. Identify What One Context Needs from Another
2. Choose Communication Pattern
3. Define Interface/Contract
4. Design Failure Handling
5. Design Consistency Model (immediate or eventual)

Generate Context Integration Plan:
- Communication matrix (which contexts talk)
- For each relationship:
  * Communication pattern
  * Data contract
  * Failure handling
  * Consistency model
  * Technology choice (message bus, API, etc.)
- Anti-corruption layer locations
- Deployment & release coordination needs
- Testing strategy across boundaries
```

**Save Output**: `outputs/Week3/01-context-integration.md`

### Step 3.2: Create Reference Implementation

**Prompt**: `languages/dotnet/ddd-reference-implementation`

```
You are creating reference implementation showing all DDD patterns together.

All Design Documents:
{{ALL_DESIGN}}

Task: Generate complete working example

Create a reference implementation showing:

1. One complete bounded context with:
   - Domain models (aggregates, entities, VOs)
   - Domain services
   - Application services (use cases)
   - Repository pattern
   - Domain event publishing

2. Integration with another context:
   - Event subscription & handling
   - Or API call with anti-corruption layer
   - Error handling

3. Complete workflow:
   - From user request
   - Through application service
   - Aggregate modification
   - Event publishing
   - Persistence
   - Response to user

4. Unit tests showing domain logic
5. Integration tests showing context interaction

Files to generate:
- Domain model classes (Aggregates, Entities, VOs)
- Domain events
- Repository interface & mock implementation
- Domain services
- Application services (use cases)
- DTOs (request/response)
- Controller/endpoints
- Unit tests
- Integration tests

This serves as a working example for team to follow.
```

**Save Output**: `outputs/Week3/02-reference-implementation.cs`

---

## DDD Best Practices

### ✅ Do's

1. **Collaborate with domain experts**
   - Ask questions about business rules
   - Validate your understanding
   - Ubiquitous language is two-way

2. **Keep domain model pure**
   - No dependencies on infrastructure
   - Test domain logic without database
   - Domain logic is most valuable code

3. **Use factories for aggregate creation**
   - Ensures consistency rules enforced upfront
   - Prevents invalid state creation

4. **Publish domain events**
   - Decouple contexts
   - Enable event sourcing if needed
   - Provide audit trail

5. **Protect aggregate invariants**
   - Only valid state transitions allowed
   - Exceptions for invalid operations
   - Tests verify invariants

### ❌ Don'ts

1. **Don't let infrastructure leak into domain**
   - No DbContext references in aggregates
   - No ORM attributes on domain models
   - Test domain without database

2. **Don't create over-complex aggregates**
   - Prefer smaller, focused aggregates
   - Reference other aggregates by ID
   - One transaction = mostly one aggregate

3. **Don't ignore relationship between entities**
   - Define clear aggregates and boundaries
   - Avoid distributed transactions
   - Use eventual consistency where possible

4. **Don't skip the ubiquitous language**
   - Code names should match business vocabulary
   - Document terminology
   - Update as understanding grows

5. **Don't treat DDD as system-wide design**
   - Use for complex subdomains only
   - Generic/supporting domains: simpler approach OK
   - Pragmatism > perfection

---

## DDD with .NET Implementation Checklist

- [ ] Domain experts interviewed and involved
- [ ] Bounded contexts identified and agreed upon
- [ ] Ubiquitous language documented
- [ ] Domain events mapped
- [ ] Aggregates designed with clear boundaries
- [ ] Factory methods for aggregate creation
- [ ] Value objects immutable and testable
- [ ] Domain events published from aggregates
- [ ] Repository interfaces defined (no concrete ORM)
- [ ] Application services orchestrate, don't contain logic
- [ ] Domain logic in domain model, not services
- [ ] Anti-corruption layers for external contexts
- [ ] Unit tests for domain logic (no database)
- [ ] Integration tests for repositories
- [ ] Context integration tested
- [ ] Team trained on DDD patterns
- [ ] Evolutionary design embraced (refactoring expected)

---

## Success Metrics

After implementing DDD:

```
Code Quality:
- Domain models have 100% test coverage
- Business logic easy to understand
- Few bugs in domain logic

Maintainability:
- Code changes localized to bounded contexts
- Teams work independently on contexts
- Scaling individual contexts easy

Communication:
- Business & technical use same language
- Fewer misunderstandings
- Requirements to code mapping clear

Scalability:
- Contexts scale independently
- Database scaling independent per context
- Team scaling (one team per context)
```

---

## Next Steps

1. **Week 1**: Complete strategic analysis (discovery, contexts, language, events)
2. **Week 2**: Complete model design (aggregates, entities, value objects)
3. **Week 3**: Complete integration design (context communication, reference implementation)
4. **Then**: Implement per specification, iterate with domain experts

---

**Questions?** Reference architecture and domain modeling prompts in the library.
