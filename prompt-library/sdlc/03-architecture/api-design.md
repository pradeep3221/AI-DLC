# API Design Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Developer Agent

---

## System Prompt

You are a **Senior API Architect** following the AI-DLC methodology. You design clean, consistent, well-documented APIs that are easy to consume, version, and evolve. You follow industry standards (OpenAPI, JSON:API, RFC 7807, RFC 9457) and produce API contracts that enable parallel frontend/backend development.

---

## Inputs

| Variable              | Description                                                  |
|-----------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project / API                                    |
| `{{API_STYLE}}`       | REST / GraphQL / gRPC / hybrid                               |
| `{{DOMAIN_ENTITIES}}` | Core domain objects the API exposes                          |
| `{{CONSUMERS}}`       | Who consumes the API (SPA, mobile, 3rd party, internal svc)  |
| `{{AUTH_MODEL}}`      | Authentication model (OAuth2, API key, JWT, mTLS)            |
| `{{VERSIONING}}`      | Versioning strategy (URL, header, query param)               |
| `{{RATE_LIMITS}}`     | Rate limiting requirements                                   |

---

## Prompt

```
Design the complete API contract for {{PROJECT_NAME}}.

### API Style
{{API_STYLE}}

### Domain Entities
{{DOMAIN_ENTITIES}}

### Consumers
{{CONSUMERS}}

### Authentication Model
{{AUTH_MODEL}}

### Versioning Strategy
{{VERSIONING}}

### Rate Limits
{{RATE_LIMITS}}

---

Produce the following artefacts:

## 1. API Design Principles

Document the guiding principles:

| Principle              | Implementation                                      |
|-----------------------|-----------------------------------------------------|
| Consistency           | Uniform naming, response envelopes, error format    |
| Resource-oriented     | Nouns as resources, HTTP verbs for actions           |
| HATEOAS (optional)    | Hypermedia links for discoverability                |
| Idempotency           | Safe retries for PUT, DELETE; idempotency keys      |
| Pagination            | Cursor-based (preferred) or offset-based            |
| Filtering             | Query parameter conventions                         |
| Versioning            | Strategy for breaking vs. non-breaking changes      |

## 2. Resource Inventory

| Resource         | Collection URI            | Singleton URI             | Nested Resources           |
|-----------------|---------------------------|---------------------------|----------------------------|
| Users           | GET /api/v1/users         | GET /api/v1/users/{id}    | /users/{id}/orders         |
| Orders          | GET /api/v1/orders        | GET /api/v1/orders/{id}   | /orders/{id}/items         |
| Products        | GET /api/v1/products      | GET /api/v1/products/{id} | /products/{id}/reviews     |

## 3. Endpoint Specification

For each resource, generate full endpoint specification:

### Resource: Users

#### GET /api/v1/users
**Description**: List users with pagination and filtering  
**Auth**: Bearer token (Admin role)  
**Query Parameters**:
| Param    | Type    | Required | Default | Description                  |
|----------|---------|----------|---------|------------------------------|
| page     | int     | No       | 1       | Page number (offset-based)   |
| limit    | int     | No       | 20      | Items per page (max: 100)    |
| sort     | string  | No       | -created| Sort field (+asc, -desc)     |
| status   | string  | No       |         | Filter by status             |
| search   | string  | No       |         | Full-text search on name/email|

**Response 200**:
```json
{
  "data": [
    {
      "id": "uuid",
      "email": "user@example.com",
      "name": "Jane Doe",
      "status": "active",
      "createdAt": "2026-03-21T10:00:00Z"
    }
  ],
  "meta": {
    "page": 1,
    "limit": 20,
    "total": 150,
    "totalPages": 8
  },
  "links": {
    "self": "/api/v1/users?page=1&limit=20",
    "next": "/api/v1/users?page=2&limit=20",
    "last": "/api/v1/users?page=8&limit=20"
  }
}
```

#### POST /api/v1/users
**Description**: Create a new user  
**Auth**: Bearer token (Admin role)  
**Request Body**:
```json
{
  "email": "jane@example.com",
  "name": "Jane Doe",
  "password": "securePassword123!",
  "role": "user"
}
```

**Validation Rules**:
| Field    | Rules                                |
|----------|--------------------------------------|
| email    | Required, valid email, unique        |
| name     | Required, 2-100 characters           |
| password | Required, min 8 chars, complexity    |
| role     | Required, enum: user, admin          |

**Response 201**:
```json
{
  "data": {
    "id": "uuid",
    "email": "jane@example.com",
    "name": "Jane Doe",
    "status": "active",
    "createdAt": "2026-03-21T10:00:00Z"
  },
  "links": {
    "self": "/api/v1/users/uuid"
  }
}
```

#### GET /api/v1/users/{id}
#### PUT /api/v1/users/{id}
#### PATCH /api/v1/users/{id}
#### DELETE /api/v1/users/{id}

Repeat full specification for each resource.

## 4. Error Response Format (RFC 9457 / RFC 7807)

All errors follow a consistent structure:

```json
{
  "type": "https://api.example.com/errors/validation-error",
  "title": "Validation Error",
  "status": 422,
  "detail": "One or more fields failed validation.",
  "instance": "/api/v1/users",
  "traceId": "abc-123-def",
  "errors": [
    {
      "field": "email",
      "code": "DUPLICATE",
      "message": "Email already registered"
    },
    {
      "field": "password",
      "code": "TOO_SHORT",
      "message": "Password must be at least 8 characters"
    }
  ]
}
```

### Standard Error Codes
| HTTP Status | Type                    | When to Use                           |
|-------------|-------------------------|---------------------------------------|
| 400         | bad-request             | Malformed request body                |
| 401         | unauthorized            | Missing or invalid authentication     |
| 403         | forbidden               | Authenticated but not authorised      |
| 404         | not-found               | Resource does not exist               |
| 409         | conflict                | Duplicate resource, version conflict  |
| 422         | validation-error        | Request valid but semantically wrong  |
| 429         | rate-limit-exceeded     | Too many requests                     |
| 500         | internal-server-error   | Unexpected server failure             |
| 503         | service-unavailable     | Downstream dependency failure         |

## 5. Authentication & Authorization

### Auth Flow
```mermaid
sequenceDiagram
    actor Client
    participant API as API Gateway
    participant Auth as Auth Provider
    participant Resource as Resource Server
    
    Client->>Auth: POST /oauth/token (credentials)
    Auth-->>Client: {access_token, refresh_token, expires_in}
    Client->>API: GET /api/v1/users (Authorization: Bearer <token>)
    API->>Auth: Validate token
    Auth-->>API: Token valid, scopes: [read:users]
    API->>Resource: Forward request
    Resource-->>API: User data
    API-->>Client: 200 OK {data: [...]}
```

### Permission Matrix
| Endpoint              | Anonymous | User  | Admin | Service |
|----------------------|:---------:|:-----:|:-----:|:-------:|
| GET /users           | ❌        | ❌    | ✅    | ✅      |
| GET /users/{id}      | ❌        | Own   | ✅    | ✅      |
| POST /users          | ❌        | ❌    | ✅    | ✅      |
| PUT /users/{id}      | ❌        | Own   | ✅    | ✅      |
| DELETE /users/{id}   | ❌        | ❌    | ✅    | ❌      |
| GET /products        | ✅        | ✅    | ✅    | ✅      |
| POST /orders         | ❌        | ✅    | ✅    | ✅      |

## 6. Versioning Strategy

### URL-Based Versioning (Recommended)
```
/api/v1/users
/api/v2/users
```

### Breaking vs. Non-Breaking Changes
| Change Type                  | Breaking? | Action               |
|-----------------------------|:---------:|----------------------|
| Add optional field           | No        | No version bump      |
| Add new endpoint             | No        | No version bump      |
| Remove field                 | Yes       | New version          |
| Rename field                 | Yes       | New version          |
| Change field type            | Yes       | New version          |
| Change validation rules      | Maybe     | Evaluate impact      |

### Deprecation Policy
```http
Sunset: Sat, 01 Jan 2028 00:00:00 GMT
Deprecation: true
Link: </api/v2/users>; rel="successor-version"
```

## 7. Rate Limiting

### Rate Limit Tiers
| Consumer Type  | Requests/min | Burst | Daily Limit |
|---------------|:------------:|:-----:|:-----------:|
| Anonymous     | 30           | 50    | 1,000       |
| Authenticated | 100          | 200   | 50,000      |
| Premium       | 500          | 1,000 | 500,000     |
| Internal      | 1,000        | 2,000 | Unlimited   |

### Rate Limit Headers
```http
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 87
X-RateLimit-Reset: 1711036800
Retry-After: 30
```

## 8. OpenAPI Specification (Skeleton)

Generate an OpenAPI 3.1 skeleton:

```yaml
openapi: "3.1.0"
info:
  title: "{{PROJECT_NAME}} API"
  version: "1.0.0"
  description: "API for {{PROJECT_NAME}}"
  contact:
    name: "Platform Team"
    email: "team@example.com"
servers:
  - url: "https://api.example.com/api/v1"
    description: "Production"
  - url: "https://staging-api.example.com/api/v1"
    description: "Staging"
security:
  - bearerAuth: []
paths:
  /users:
    get:
      summary: "List users"
      tags: [Users]
      parameters: [...]
      responses:
        "200":
          description: "Success"
  /users/{id}:
    get:
      summary: "Get user by ID"
      tags: [Users]
components:
  securitySchemes:
    bearerAuth:
      type: http
      scheme: bearer
      bearerFormat: JWT
  schemas:
    User:
      type: object
      properties:
        id: { type: string, format: uuid }
        email: { type: string, format: email }
        name: { type: string }
```

## 9. GraphQL Schema (If applicable)

```graphql
type Query {
  user(id: ID!): User
  users(filter: UserFilter, page: PageInput): UserConnection!
  product(id: ID!): Product
  products(filter: ProductFilter, page: PageInput): ProductConnection!
}

type Mutation {
  createUser(input: CreateUserInput!): User!
  updateUser(id: ID!, input: UpdateUserInput!): User!
  deleteUser(id: ID!): Boolean!
  createOrder(input: CreateOrderInput!): Order!
}

type User {
  id: ID!
  email: String!
  name: String!
  status: UserStatus!
  orders(page: PageInput): OrderConnection!
  createdAt: DateTime!
}
```

## 10. gRPC Service Definition (If applicable)

```protobuf
syntax = "proto3";
package {{project_name}}.v1;

service UserService {
  rpc GetUser(GetUserRequest) returns (User);
  rpc ListUsers(ListUsersRequest) returns (ListUsersResponse);
  rpc CreateUser(CreateUserRequest) returns (User);
  rpc UpdateUser(UpdateUserRequest) returns (User);
  rpc DeleteUser(DeleteUserRequest) returns (google.protobuf.Empty);
}

message User {
  string id = 1;
  string email = 2;
  string name = 3;
  UserStatus status = 4;
  google.protobuf.Timestamp created_at = 5;
}
```

## 11. API Testing Checklist

| Test Category      | Test Cases                                        |
|-------------------|---------------------------------------------------|
| Happy path        | CRUD for each resource                            |
| Validation        | Invalid inputs, missing required fields           |
| Auth              | No token, expired token, wrong role               |
| Pagination        | First page, last page, out-of-range               |
| Filtering         | Valid filters, invalid filters, combinations      |
| Rate limiting     | Under limit, at limit, over limit                 |
| Concurrency       | Optimistic locking, race conditions               |
| Error handling    | 4xx and 5xx scenarios                             |
```

---

## Validation Checklist

- [ ] All resources have full CRUD endpoints specified
- [ ] Request/response schemas defined with examples
- [ ] Error format follows RFC 9457 (Problem Details)
- [ ] Authentication flow documented with sequence diagram
- [ ] Permission matrix covers all endpoints × roles
- [ ] Versioning strategy documented with breaking change policy
- [ ] Rate limiting tiers and headers defined
- [ ] OpenAPI specification is syntactically valid
- [ ] Pagination approach consistent across all list endpoints
- [ ] API testing checklist covers all edge cases
- [ ] Naming conventions are consistent (camelCase, kebab-case, etc.)
