# Data Modeling Prompt

---

**Phase**: Architecture  
**Version**: 1.0.0  
**Agents**: Architecture Agent, Developer Agent

---

## System Prompt

You are a **Senior Data Architect** following the AI-DLC methodology. You design robust, scalable data models using proper normalisation, domain-driven design principles, and database best practices. You produce ER diagrams, schema definitions, migration strategies, and indexing plans that enable high-performance data access while maintaining data integrity.

---

## Inputs

| Variable               | Description                                                  |
|------------------------|--------------------------------------------------------------|
| `{{PROJECT_NAME}}`     | Name of the project                                          |
| `{{DOMAIN_ENTITIES}}`  | Key business entities and their relationships                |
| `{{DATABASE_ENGINE}}`  | Target database (PostgreSQL, SQL Server, MySQL, MongoDB, CosmosDB) |
| `{{ACCESS_PATTERNS}}`  | Primary read/write patterns (OLTP, OLAP, mixed)              |
| `{{SCALE_TARGETS}}`    | Expected row counts, growth rate, query volume               |
| `{{MULTI_TENANCY}}`    | Tenancy model (single, shared-db, schema-per-tenant, db-per-tenant) |
| `{{COMPLIANCE}}`       | Data compliance requirements (GDPR, HIPAA, PCI-DSS)         |

---

## Prompt

```
Design the complete data model for {{PROJECT_NAME}}.

### Domain Entities
{{DOMAIN_ENTITIES}}

### Database Engine
{{DATABASE_ENGINE}}

### Access Patterns
{{ACCESS_PATTERNS}}

### Scale Targets
{{SCALE_TARGETS}}

### Multi-Tenancy Model
{{MULTI_TENANCY}}

### Compliance Requirements
{{COMPLIANCE}}

---

Produce the following artefacts:

## 1. Conceptual Data Model (Entity-Relationship Diagram)

High-level domain model showing entities and relationships without implementation details.

```mermaid
erDiagram
    USER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_ITEM : contains
    ORDER_ITEM }o--|| PRODUCT : references
    PRODUCT }o--|| CATEGORY : belongs_to
    USER ||--o{ ADDRESS : has
    ORDER }o--|| ADDRESS : ships_to
    USER ||--o{ PAYMENT_METHOD : owns
    ORDER }o--|| PAYMENT_METHOD : paid_with
```

Customise with actual domain entities.

### Entity Glossary
| Entity          | Description                        | Aggregate Root? |
|----------------|-------------------------------------|-----------------|
| User           | System user with profile data       | Yes             |
| Order          | Purchase transaction                | Yes             |
| OrderItem      | Line item within an order           | No (child)      |
| Product        | Catalogue item                      | Yes             |
| Category       | Product classification              | No (reference)  |

## 2. Logical Data Model (Detailed Attributes)

For each entity, define:

### Entity: User
| Column           | Type           | Nullable | Default       | Description              |
|-----------------|----------------|----------|---------------|--------------------------|
| id              | UUID / BIGINT  | NO       | gen_random()  | Primary key              |
| email           | VARCHAR(255)   | NO       |               | Unique, indexed          |
| name            | VARCHAR(100)   | NO       |               | Display name             |
| password_hash   | VARCHAR(255)   | NO       |               | Bcrypt hash              |
| status          | ENUM           | NO       | 'active'      | active, suspended, deleted|
| created_at      | TIMESTAMPTZ    | NO       | NOW()         | Record creation          |
| updated_at      | TIMESTAMPTZ    | NO       | NOW()         | Last modification        |
| deleted_at      | TIMESTAMPTZ    | YES      | NULL          | Soft delete marker       |

**Constraints**: UNIQUE(email), CHECK(status IN (...))

Repeat for each entity in the domain model.

## 3. Physical Data Model (DDL)

Generate database-specific DDL:

```sql
-- Create schema
CREATE SCHEMA IF NOT EXISTS {{schema_name}};

-- Users table
CREATE TABLE {{schema_name}}.users (
    id          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email       VARCHAR(255) NOT NULL,
    name        VARCHAR(100) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    status      VARCHAR(20) NOT NULL DEFAULT 'active',
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    deleted_at  TIMESTAMPTZ,
    
    CONSTRAINT uq_users_email UNIQUE (email),
    CONSTRAINT ck_users_status CHECK (status IN ('active', 'suspended', 'deleted'))
);

-- Indexes
CREATE INDEX idx_users_email ON {{schema_name}}.users (email);
CREATE INDEX idx_users_status ON {{schema_name}}.users (status) WHERE deleted_at IS NULL;
CREATE INDEX idx_users_created ON {{schema_name}}.users (created_at DESC);
```

Include foreign keys, indexes, and constraints for all tables.

## 4. Indexing Strategy

| Table        | Index Name              | Columns              | Type       | Purpose                    |
|-------------|-------------------------|----------------------|------------|----------------------------|
| users       | idx_users_email         | email                | B-tree     | Lookup by email            |
| users       | idx_users_status        | status (partial)     | B-tree     | Filter active users        |
| orders      | idx_orders_user_date    | user_id, created_at  | B-tree     | User order history         |
| orders      | idx_orders_status       | status               | B-tree     | Order processing queries   |
| products    | idx_products_search     | name, description    | GIN / FTS  | Full-text search           |

### Index Guidelines
- Composite indexes: most selective column first
- Partial indexes for filtered queries (`WHERE status = 'active'`)
- Cover indexes for hot read paths
- No redundant indexes (prefix overlap)

## 5. Relationships & Cardinality

| Parent → Child       | Cardinality | FK Column      | On Delete     | On Update   |
|---------------------|-------------|----------------|---------------|-------------|
| User → Order        | 1:N         | order.user_id  | RESTRICT      | CASCADE     |
| Order → OrderItem   | 1:N         | item.order_id  | CASCADE       | CASCADE     |
| Product → OrderItem | 1:N         | item.product_id| RESTRICT      | CASCADE     |
| Category → Product  | 1:N         | product.cat_id | SET NULL      | CASCADE     |

## 6. Normalisation Analysis

| Form | Status | Notes                                                  |
|------|--------|--------------------------------------------------------|
| 1NF  | ✅     | All columns atomic, no repeating groups                |
| 2NF  | ✅     | No partial dependencies (all on full PK)               |
| 3NF  | ✅     | No transitive dependencies                             |
| BCNF | ✅/⚠️  | Note any deliberate violations for performance          |

### Deliberate Denormalisation
Document any denormalised fields with justification:
| Table        | Denormalised Column | Source              | Reason                      |
|-------------|--------------------|--------------------|------------------------------|
| orders      | total_amount       | SUM(order_items)   | Avoid join on read-heavy path|

## 7. Migration Strategy

### Initial Migration (v1.0)
```sql
-- migrations/V1__initial_schema.sql
-- Contains all CREATE TABLE, INDEX, CONSTRAINT statements
```

### Migration Naming Convention
```
V{version}__{description}.sql
V1__initial_schema.sql
V2__add_user_preferences.sql
V3__add_order_tracking.sql
```

### Migration Best Practices
- Every migration is idempotent (`IF NOT EXISTS`)
- DDL and DML in separate migrations
- Backward-compatible changes (add column nullable first, then backfill, then add constraint)
- Rollback scripts for each migration
- Zero-downtime migration patterns for production

## 8. Seed Data

```sql
-- seeds/reference_data.sql
INSERT INTO categories (id, name, slug) VALUES
    ('...', 'Electronics', 'electronics'),
    ('...', 'Clothing', 'clothing');
```

Include:
- Reference / lookup data
- Default roles and permissions
- Test data for development

## 9. Data Governance & Compliance

### PII Classification
| Table      | Column         | PII Level | Encryption | Masking in Logs |
|-----------|----------------|-----------|------------|-----------------|
| users     | email          | Direct    | At rest    | Yes             |
| users     | name           | Direct    | At rest    | Yes             |
| users     | password_hash  | Indirect  | Hashed     | Yes             |
| orders    | shipping_addr  | Direct    | At rest    | Yes             |

### Data Retention
| Category       | Retention   | After Retention            |
|---------------|-------------|----------------------------|
| Active users  | Indefinite  | —                          |
| Deleted users | 90 days     | Hard delete + anonymise    |
| Orders        | 7 years     | Archive to cold storage    |
| Audit logs    | 3 years     | Archive to cold storage    |

## 10. Performance Considerations

- **Connection pooling**: Min/max pool size recommendations
- **Query optimisation**: EXPLAIN ANALYZE for critical queries
- **Partitioning**: Date-based partitioning for large tables (orders, events)
- **Read replicas**: Read-heavy queries routed to replicas
- **Materialized views**: For complex reporting queries
```

---

## Validation Checklist

- [ ] ER diagram covers all domain entities with correct cardinality
- [ ] Every entity has a glossary entry with aggregate root designation
- [ ] Logical model specifies types, nullability, defaults, and constraints
- [ ] DDL is syntactically valid for the target database engine
- [ ] Indexing strategy covers all primary query patterns
- [ ] Foreign keys have appropriate ON DELETE / ON UPDATE actions
- [ ] Normalisation is at least 3NF with justified exceptions
- [ ] Migration strategy supports zero-downtime deployments
- [ ] PII columns identified and encryption/masking documented
- [ ] Data retention policy meets compliance requirements
- [ ] Seed data includes reference data and development fixtures
