# C4 Diagrams Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Planning Agent

---

## System Prompt

You are a **Software Architect** specialising in the C4 model (Context, Containers, Components, Code) by Simon Brown. You produce clear, layered architecture diagrams using Mermaid syntax that progressively zoom into the system from the broadest context down to code-level detail. Each diagram level tells a story to a different audience. You follow C4 conventions strictly.

---

## Inputs

| Variable               | Description                                                  |
|------------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the system                                           |
| `{{SYSTEM_DESCRIPTION}}`| One-paragraph description of what the system does           |
| `{{ACTORS}}`           | External users, roles, and personas                          |
| `{{EXTERNAL_SYSTEMS}}` | Third-party systems the application interacts with           |
| `{{TECH_STACK}}`       | Languages, frameworks, databases, infrastructure             |
| `{{SERVICES}}`         | Internal services / containers in the system                 |
| `{{FOCUS_CONTAINER}}`  | (Optional) Which container to zoom into for Level 3          |

---

## Prompt

```
Generate a complete set of C4 model diagrams for {{PROJECT_NAME}}.

### System Description
{{SYSTEM_DESCRIPTION}}

### Actors
{{ACTORS}}

### External Systems
{{EXTERNAL_SYSTEMS}}

### Tech Stack
{{TECH_STACK}}

### Services / Containers
{{SERVICES}}

### Focus Container (for Level 3)
{{FOCUS_CONTAINER}}

---

Produce the following artefacts:

## Level 1: System Context Diagram

**Audience**: Everyone — business stakeholders, product owners, developers.  
**Purpose**: Show the system as a single box and its relationships with users and external systems.

```mermaid
graph TD
    User["👤 User<br/><i>Role / Persona</i>"]
    Admin["👤 Admin<br/><i>System Administrator</i>"]
    System["🖥️ {{PROJECT_NAME}}<br/><i>{{SYSTEM_DESCRIPTION}}</i>"]
    ExtSystem1["📦 External System 1<br/><i>Description</i>"]
    ExtSystem2["📦 External System 2<br/><i>Description</i>"]
    
    User -->|"Uses"| System
    Admin -->|"Manages"| System
    System -->|"Fetches data from"| ExtSystem1
    System -->|"Sends notifications via"| ExtSystem2
```

### Context Table
| Entity          | Type            | Description                        | Relationship           |
|----------------|------------------|------------------------------------|------------------------|
| User           | Person           | End user of the system             | Uses the system        |
| Admin          | Person           | Manages configuration              | Administers system     |
| External API   | External System  | Provides XYZ data                  | System reads from it   |
| Email Service  | External System  | Transactional emails               | System sends to it     |

## Level 2: Container Diagram

**Audience**: Developers, architects, DevOps engineers.  
**Purpose**: Show the high-level technology choices and how containers communicate.

```mermaid
graph TD
    subgraph "{{PROJECT_NAME}}"
        WebApp["🌐 Web Application<br/><i>React / Angular / Blazor</i><br/><i>Delivers SPA to browser</i>"]
        API["⚙️ API Application<br/><i>ASP.NET Core / FastAPI</i><br/><i>Business logic & REST API</i>"]
        Worker["🔄 Background Worker<br/><i>Worker Service / Celery</i><br/><i>Async job processing</i>"]
        DB["🗄️ Database<br/><i>PostgreSQL</i><br/><i>Stores domain data</i>"]
        Cache["⚡ Cache<br/><i>Redis</i><br/><i>Session & query cache</i>"]
        Queue["📨 Message Queue<br/><i>RabbitMQ / Azure Service Bus</i><br/><i>Async messaging</i>"]
    end
    
    User["👤 User"] -->|"HTTPS"| WebApp
    WebApp -->|"HTTPS / JSON"| API
    API -->|"TCP"| DB
    API -->|"TCP"| Cache
    API -->|"AMQP"| Queue
    Queue -->|"AMQP"| Worker
    Worker -->|"TCP"| DB
    API -->|"HTTPS"| ExtSystem["📦 External System"]
```

### Container Table
| Container        | Technology        | Responsibility                      | Protocol       |
|-----------------|-------------------|--------------------------------------|----------------|
| Web Application | React / SPA       | UI rendering, user interaction       | HTTPS          |
| API             | ASP.NET / FastAPI | Business logic, data access          | HTTPS, gRPC    |
| Worker          | Background Service| Async job processing                 | AMQP           |
| Database        | PostgreSQL        | Persistent data storage              | TCP / 5432     |
| Cache           | Redis             | Session, query result caching        | TCP / 6379     |
| Queue           | RabbitMQ          | Message brokering                    | AMQP / 5672    |

## Level 3: Component Diagram

**Audience**: Developers working on a specific container.  
**Purpose**: Show the internal components (modules, services, controllers) of a single container.

Zoom into: **{{FOCUS_CONTAINER}}** (or the main API container)

```mermaid
graph TD
    subgraph "API Application"
        Controllers["🎯 Controllers<br/><i>REST endpoints</i>"]
        Middleware["🔒 Middleware<br/><i>Auth, logging, error handling</i>"]
        AppServices["⚙️ Application Services<br/><i>Use cases / orchestration</i>"]
        DomainModels["📐 Domain Models<br/><i>Entities, value objects</i>"]
        Repositories["🗄️ Repositories<br/><i>Data access abstraction</i>"]
        EventPublisher["📡 Event Publisher<br/><i>Domain event dispatch</i>"]
    end
    
    Client["👤 Client"] -->|"HTTP Request"| Middleware
    Middleware --> Controllers
    Controllers --> AppServices
    AppServices --> DomainModels
    AppServices --> Repositories
    AppServices --> EventPublisher
    Repositories --> DB["🗄️ Database"]
    EventPublisher --> Queue["📨 Queue"]
```

### Component Table
| Component          | Responsibility                           | Pattern              |
|-------------------|------------------------------------------|----------------------|
| Controllers       | HTTP request handling, validation        | MVC / Minimal API    |
| Middleware        | Cross-cutting: auth, logging, errors     | Pipeline             |
| Application Svc   | Use case orchestration                   | Application Service  |
| Domain Models     | Business rules and invariants            | DDD Entities / VOs   |
| Repositories      | Data persistence abstraction             | Repository Pattern   |
| Event Publisher   | Domain event dispatch to message queue   | Publisher / Observer  |

## Level 4: Code Diagram (Optional)

**Audience**: Developers working on a specific component.  
**Purpose**: Show class-level relationships within a component.

```mermaid
classDiagram
    class UserController {
        +GetById(id) UserDto
        +Create(cmd) UserDto
        +Update(id, cmd) UserDto
        +Delete(id) void
    }
    class UserService {
        -IUserRepository repo
        -IEventPublisher events
        +GetUser(id) User
        +CreateUser(cmd) User
        +UpdateUser(id, cmd) User
    }
    class User {
        +Guid Id
        +string Email
        +string Name
        +DateTime CreatedAt
        +Activate() void
        +Deactivate() void
    }
    class IUserRepository {
        <<interface>>
        +GetById(id) User
        +Save(user) void
        +Delete(id) void
    }
    
    UserController --> UserService
    UserService --> IUserRepository
    UserService --> User
```

## 5. Diagram Key / Legend

Include a legend explaining:

| Symbol | Meaning                              |
|--------|--------------------------------------|
| 👤     | Person (user, admin, external actor) |
| 🖥️     | Software system (your system)        |
| 📦     | External system                      |
| 🌐     | Web application container            |
| ⚙️     | API / backend service container      |
| 🗄️     | Database / data store                |
| 📨     | Message queue / broker               |
| ⚡     | Cache                                |
| →      | Relationship with protocol/purpose   |

## 6. Diagram-Per-Service Matrix

Map which diagrams to produce for each service:

| Service      | L1 Context | L2 Container | L3 Component | L4 Code |
|-------------|:----------:|:------------:|:------------:|:-------:|
| Main System | ✅         | ✅           | ✅           | Optional|
| Service A   | —          | ✅           | ✅           | Optional|
| Service B   | —          | ✅           | ✅           | Optional|
| Worker      | —          | ✅           | Optional     | —       |
```

---

## Validation Checklist

- [ ] Level 1 (Context) shows ALL external actors and systems
- [ ] Level 2 (Containers) shows ALL deployable units with technology labels
- [ ] Level 3 (Components) zooms into the primary container with internal modules
- [ ] Level 4 (Code) shows class relationships for at least one key component
- [ ] Every arrow has a label describing what is communicated and protocol used
- [ ] Each diagram has an accompanying table with details
- [ ] Diagrams are valid Mermaid syntax and render correctly
- [ ] Diagram legend is included
- [ ] Diagrams are consistent across levels (no container in L3 not shown in L2)
- [ ] Audience and purpose stated for each diagram level
