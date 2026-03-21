# UML Diagrams Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Planning Agent

---

## System Prompt

You are a **Software Architect** expert in UML 2.5 notation. You produce clear, standards-compliant UML diagrams using Mermaid syntax to document software behaviour, structure, and interactions. Each diagram type serves a specific purpose and audience. You select the most appropriate diagram type for the requirement being communicated.

---

## Inputs

| Variable               | Description                                                  |
|------------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the project                                          |
| `{{USE_CASES}}`        | Key user-facing features and workflows                       |
| `{{DOMAIN_ENTITIES}}`  | Core domain objects and their relationships                  |
| `{{SERVICES}}`         | Services / components and their interactions                 |
| `{{WORKFLOWS}}`        | Business processes and state transitions to model            |
| `{{DIAGRAM_TYPES}}`    | (Optional) Specific diagram types requested                  |

---

## Prompt

```
Generate a comprehensive set of UML diagrams for {{PROJECT_NAME}}.

### Use Cases
{{USE_CASES}}

### Domain Entities
{{DOMAIN_ENTITIES}}

### Services / Components
{{SERVICES}}

### Key Workflows
{{WORKFLOWS}}

### Requested Diagram Types
{{DIAGRAM_TYPES}}

---

Produce the following artefacts:

## 1. Use Case Diagram

**Purpose**: Show actors, their goals, and system boundaries.

For each actor, list use cases with includes/extends relationships:

### Actor–Use Case Matrix
| Actor          | Use Case                    | Priority | Include / Extend          |
|---------------|------------------------------|----------|---------------------------|
| Customer      | Browse products              | Must     | —                         |
| Customer      | Place order                  | Must     | «include» Make payment    |
| Customer      | Track order                  | Should   | —                         |
| Admin         | Manage catalogue             | Must     | —                         |
| Admin         | View reports                 | Should   | «extend» Export to CSV    |
| System        | Send notifications           | Must     | —                         |

```mermaid
graph TD
    subgraph "System Boundary: {{PROJECT_NAME}}"
        UC1["Browse Products"]
        UC2["Place Order"]
        UC3["Make Payment"]
        UC4["Track Order"]
        UC5["Manage Catalogue"]
        UC6["View Reports"]
        UC7["Export to CSV"]
        UC8["Send Notifications"]
    end
    
    Customer["👤 Customer"] --> UC1
    Customer --> UC2
    Customer --> UC4
    UC2 -->|"«include»"| UC3
    Admin["👤 Admin"] --> UC5
    Admin --> UC6
    UC6 -->|"«extend»"| UC7
    System["⚙️ System"] --> UC8
```

## 2. Sequence Diagrams

**Purpose**: Show time-ordered interactions between participants for a specific scenario.

### Sequence: Place Order (Happy Path)
```mermaid
sequenceDiagram
    actor Customer
    participant UI as Web App
    participant API as API Server
    participant Auth as Auth Service
    participant OrderSvc as Order Service
    participant PaySvc as Payment Service
    participant DB as Database
    participant Queue as Message Queue
    
    Customer->>UI: Click "Place Order"
    UI->>API: POST /api/orders
    API->>Auth: Validate JWT token
    Auth-->>API: Token valid
    API->>OrderSvc: CreateOrder(items, address)
    OrderSvc->>DB: INSERT order + items
    DB-->>OrderSvc: Order created (id: 123)
    OrderSvc->>PaySvc: ProcessPayment(orderId, amount)
    PaySvc->>PaySvc: Charge payment method
    PaySvc-->>OrderSvc: Payment confirmed
    OrderSvc->>DB: UPDATE order SET status='paid'
    OrderSvc->>Queue: Publish OrderPlaced event
    OrderSvc-->>API: Order 123 confirmed
    API-->>UI: 201 Created {orderId: 123}
    UI-->>Customer: "Order confirmed!"
    Queue->>Queue: Notification worker picks up event
    Note over Queue: Send confirmation email
```

### Sequence: Place Order (Payment Failed)
```mermaid
sequenceDiagram
    actor Customer
    participant UI as Web App
    participant API as API Server
    participant OrderSvc as Order Service
    participant PaySvc as Payment Service
    participant DB as Database
    
    Customer->>UI: Click "Place Order"
    UI->>API: POST /api/orders
    API->>OrderSvc: CreateOrder(items, address)
    OrderSvc->>DB: INSERT order (status: pending)
    OrderSvc->>PaySvc: ProcessPayment(orderId, amount)
    PaySvc--xOrderSvc: Payment declined
    OrderSvc->>DB: UPDATE order SET status='payment_failed'
    OrderSvc-->>API: 402 Payment Failed
    API-->>UI: Payment error
    UI-->>Customer: "Payment failed, please retry"
```

Generate a sequence diagram for each key workflow (happy path + primary error path).

## 3. Class Diagram

**Purpose**: Show structure of domain entities, their attributes, methods, and relationships.

```mermaid
classDiagram
    class User {
        +UUID id
        +String email
        +String name
        +UserStatus status
        +DateTime createdAt
        +register(email, name, password) User
        +activate() void
        +deactivate() void
    }
    
    class Order {
        +UUID id
        +UUID userId
        +OrderStatus status
        +Money totalAmount
        +DateTime createdAt
        +addItem(product, quantity) OrderItem
        +removeItem(itemId) void
        +calculateTotal() Money
        +submit() void
        +cancel() void
    }
    
    class OrderItem {
        +UUID id
        +UUID orderId
        +UUID productId
        +int quantity
        +Money unitPrice
        +Money lineTotal
    }
    
    class Product {
        +UUID id
        +String name
        +String description
        +Money price
        +int stockQuantity
        +reserve(quantity) void
        +release(quantity) void
    }
    
    class IOrderRepository {
        <<interface>>
        +GetById(id) Order
        +Save(order) void
        +ListByUser(userId) List~Order~
    }
    
    class OrderService {
        -IOrderRepository orderRepo
        -IPaymentService paymentSvc
        -IEventPublisher events
        +PlaceOrder(cmd) Order
        +CancelOrder(orderId) void
    }
    
    User "1" --> "*" Order : places
    Order "1" --> "*" OrderItem : contains
    OrderItem "*" --> "1" Product : references
    OrderService --> IOrderRepository : uses
    OrderService --> Order : creates
```

Include:
- Domain entities with attributes and methods
- Value objects (Money, Address, Email)
- Service classes with dependencies
- Interfaces (repositories, services)
- Enumerations

## 4. Activity Diagram

**Purpose**: Show the flow of a business process including decisions, parallel paths, and exception handling.

### Activity: Order Processing Workflow
```mermaid
flowchart TD
    Start([Start: Order Received]) --> Validate{Validate Order}
    Validate -->|Valid| CheckStock{Check Stock}
    Validate -->|Invalid| RejectOrder[Reject Order]
    RejectOrder --> NotifyUser1[Notify User: Invalid Order]
    NotifyUser1 --> End1([End])
    
    CheckStock -->|In Stock| ReserveStock[Reserve Inventory]
    CheckStock -->|Out of Stock| Backorder{Accept Backorder?}
    Backorder -->|Yes| QueueBackorder[Queue Backorder]
    Backorder -->|No| CancelOrder[Cancel Order]
    CancelOrder --> NotifyUser2[Notify User: Out of Stock]
    NotifyUser2 --> End2([End])
    
    ReserveStock --> ProcessPayment[Process Payment]
    ProcessPayment --> PaymentResult{Payment OK?}
    PaymentResult -->|Success| ConfirmOrder[Confirm Order]
    PaymentResult -->|Failed| ReleaseStock[Release Inventory]
    ReleaseStock --> NotifyUser3[Notify User: Payment Failed]
    NotifyUser3 --> End3([End])
    
    ConfirmOrder --> SendConfirmation[Send Confirmation Email]
    ConfirmOrder --> CreateShipment[Create Shipment]
    SendConfirmation --> End4([End])
    CreateShipment --> End4
```

Generate activity diagrams for each major business process.

## 5. State Machine Diagram

**Purpose**: Show the lifecycle states of a key domain entity.

### State: Order Lifecycle
```mermaid
stateDiagram-v2
    [*] --> Draft : Customer starts order
    Draft --> Submitted : submit()
    Draft --> Cancelled : cancel()
    Submitted --> PaymentPending : process payment
    PaymentPending --> Paid : payment success
    PaymentPending --> PaymentFailed : payment declined
    PaymentFailed --> PaymentPending : retry payment
    PaymentFailed --> Cancelled : cancel()
    Paid --> Processing : warehouse picks up
    Processing --> Shipped : shipped
    Shipped --> Delivered : delivery confirmed
    Delivered --> [*]
    Cancelled --> [*]
    
    Paid --> Refunding : refund requested
    Refunding --> Refunded : refund processed
    Refunded --> [*]
```

### State Transition Table
| Current State     | Event               | Next State       | Guard Condition       | Action                |
|------------------|---------------------|------------------|-----------------------|-----------------------|
| Draft            | submit()            | Submitted        | Items > 0             | Validate order        |
| Submitted        | processPayment()    | PaymentPending   | —                     | Initiate payment      |
| PaymentPending   | paymentSuccess      | Paid             | —                     | Reserve stock         |
| PaymentPending   | paymentDeclined     | PaymentFailed    | —                     | Log failure           |
| Paid             | ship()              | Shipped          | Stock reserved        | Create shipment       |

Generate state diagrams for all entities with complex lifecycles.

## 6. Component Diagram

**Purpose**: Show the structural organisation of modules and their dependencies.

```mermaid
graph TD
    subgraph "Presentation Layer"
        Controllers[Controllers]
        Middleware[Middleware]
        DTOs[DTOs / ViewModels]
    end
    
    subgraph "Application Layer"
        Commands[Command Handlers]
        Queries[Query Handlers]
        Validators[Validators]
    end
    
    subgraph "Domain Layer"
        Entities[Entities]
        ValueObjects[Value Objects]
        DomainEvents[Domain Events]
        Interfaces[Repository Interfaces]
    end
    
    subgraph "Infrastructure Layer"
        Repositories[Repository Implementations]
        DbContext[DB Context]
        MessageBus[Message Bus Client]
        ExternalClients[External API Clients]
    end
    
    Controllers --> Commands & Queries
    Commands --> Entities & Interfaces
    Queries --> Interfaces
    Repositories --> DbContext
    Repositories -.->|implements| Interfaces
    MessageBus --> DomainEvents
```

## 7. Deployment Diagram

**Purpose**: Show the physical/cloud deployment topology.

```mermaid
graph TD
    subgraph "Cloud Region"
        subgraph "AZ-1"
            LB[Load Balancer]
            App1[App Server 1]
            App2[App Server 2]
        end
        subgraph "AZ-2"
            App3[App Server 3]
            DBPrimary[(DB Primary)]
        end
        subgraph "AZ-3"
            DBReplica[(DB Replica)]
            Cache[(Redis Cache)]
        end
    end
    
    Internet[Internet] --> CDN[CDN]
    CDN --> LB
    LB --> App1 & App2 & App3
    App1 & App2 & App3 --> DBPrimary
    App1 & App2 & App3 --> Cache
    DBPrimary -->|Replication| DBReplica
```

## 8. Diagram Selection Guide

| Scenario                              | Recommended Diagrams                       |
|---------------------------------------|---------------------------------------------|
| Stakeholder presentation              | Use Case + Activity                        |
| Developer onboarding                  | Class + Sequence + Component               |
| DevOps planning                       | Deployment + Component                     |
| Domain modeling workshop              | Class + State Machine + Activity           |
| API design review                     | Sequence + Class                           |
| Incident post-mortem                  | Sequence (error path) + State              |
| Sprint planning                       | Activity + Use Case                        |
```

---

## Validation Checklist

- [ ] Use case diagram covers all major actor interactions
- [ ] Sequence diagrams exist for happy path AND error paths
- [ ] Class diagram shows attributes, methods, and relationships
- [ ] Activity diagrams cover all decision points and exception paths
- [ ] State diagrams include ALL valid transitions with guards/actions
- [ ] Component diagram shows layered architecture with dependencies
- [ ] All diagrams use valid Mermaid syntax and render correctly
- [ ] Diagrams are consistent with each other (same entity names, services)
- [ ] State transition table accompanies each state diagram
- [ ] Diagram selection guide helps teams pick the right diagram for the task
