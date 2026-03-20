# Legacy Modernization: Code Health Assessment & Inventory Discovery

---

**Version**: 1.0.0  
**Owner**: Platform Architecture Team  
**Compatible**: All tools  
**Use Case**: Assessing legacy systems before modernization  
**Last Updated**: March 20, 2026

---

## Instructions

Analyze legacy systems to understand current state, identify technical debt, and plan modernization strategy.

---

## Phase 1: Code Health Assessment

### Automated Code Analysis Prompt

```markdown
# Legacy System Code Health Assessment

## Context
I need to assess the health of a legacy [SYSTEM_TYPE] system to understand:
- Technical debt severity
- Code quality issues
- Architecture problems
- Modernization priorities

## System Information
**System Name**: [Name]
**Primary Language(s)**: [Languages]
**Main Components**: [List key modules]
**Team Size**: [Current team]
**Last Major Refactor**: [Date or "Never"]

## Analysis Scope
Please scan the solution and analyze:

1. **Code Quality Metrics**
   - Average cyclomatic complexity
   - Code duplication percentage
   - Test coverage estimate
   - Dead code indicators

2. **Architecture Issues**
   - Tight coupling indicators
   - Circular dependencies
   - God classes/modules
   - Service boundaries violations

3. **Technology Stack Age**
   - Framework versions
   - End-of-life dependencies
   - Security vulnerability risk
   - Community support status

4. **Maintainability Assessment**
   - Documentation quality
   - Naming conventions consistency
   - Error handling patterns
   - Logging and observability

5. **Performance Concerns**
   - Database query efficiency
   - Bottleneck indicators
   - Scalability limitations
   - Memory leak risks

## Deliverable Format
Create a health assessment report structured as:

### Executive Summary
[1-2 paragraphs on overall system health]

### Severity Metrics
| Metric | Value | Rating |
|--------|-------|--------|
| Code Coverage | X% | Critical/High/Medium/Low |
| Avg Complexity | X | Critical/High/Medium/Low |
| Technical Debt | High/Critical | |

### Top 5 Critical Issues
[List with severity and impact]

### Recommendations
[Prioritized modernization roadmap]
```

### Key Metrics to Calculate

```markdown
## Code Health Metrics

### 1. Test Coverage
- **How to measure**: `Coverage = (Lines Tested / Total Lines) * 100`
- **Targets**: 
  - Legacy: >20% (improvement goal)
  - Target: >80% (production standard)
- **Impact**: High coverage = safer refactoring

### 2. Cyclomatic Complexity
- **Definition**: Number of decision paths
- **Measurement**: Count if/else, loops, switches
- **Thresholds**:
  - 1-10: Simple (good) ✅
  - 11-20: Complex (acceptable)
  - 21-50: Very complex (refactor needed)
  - 50+: Unmaintainable (urgent refactor)

### 3. Code Duplication
- **Target**: <3% duplication
- **Tool**: Use SonarQube, NDepend, Roslynator
- **Impact**: Every duplicate line = multiple places to fix bugs

### 4. Dependency Analysis
- **Layers**: Count how many layers depend on each other
- **Circular Dependencies**: High risk, must eliminate
- **External Deps**: Scan for unsupported/unmaintained packages

### 5. Test Pyramid
- **Unit Tests**: 70% of tests
- **Integration Tests**: 20% of tests
- **E2E Tests**: 10% of tests
- **Anti-Pattern**: Many E2E, few unit tests

### 6. Technical Debt Index
```
TD = (Number of Issues × Average Hours to Fix) / Total Development Hours

- <5%: Healthy
- 5-10%: Manageable
- 10-20%: Significant
- >20%: Critical
```
```

---

## Phase 2: Inventory Discovery

### Component Inventory Prompt

```markdown
# Legacy System Inventory Discovery

## Automated Discovery Tasks

### 1. Solution Structure Scan
Generate a complete inventory of:

**For [Project Name]:**

#### Projects & Assemblies
- [List all .csproj files]
  - Dependencies (NuGet packages)
  - Target framework
  - Output type (lib/exe/web)

#### Namespaces
- [Organize by domain]
  - Core business logic
  - Infrastructure/data access
  - UI/API layers
  - Utilities/helpers

#### Key Classes/Components
- [Categorize by purpose]
  - Services (business logic)
  - Repositories (data access)
  - Controllers/Handlers (entry points)
  - Models (domain entities)
  - Utilities (common functions)

### 2. Database Objects Catalog
For SQL Server / PostgreSQL:

#### Tables
```
| Table Name | Domain | Records Est. | Key Fields | Dependencies |
|------------|--------|--------------|-----------|--------------|
| Users | Auth | 1M | UserId | Orders, Sessions |
| Orders | Sales | 5M | OrderId | Users, OrderItems |
| Products | Catalog | 100K | ProductId | Orders, Inventory |
```

#### Stored Procedures
```
| SP Name | Domain | Purpose | Usage | Parameters |
|---------|--------|---------|-------|-----------|
| sp_GetUserOrders | Sales | Get orders | High | @UserId, @DateRange |
| sp_ProcessPayment | Payment | Process payment | Critical | @OrderId, @Amount |
| sp_ArchiveOrders | Reporting | Archive old orders | Weekly | @CutoffDate |
```

#### Functions
- [List all scalar/table-valued functions]
- [Identify which are performance-critical]
- [Note deprecated/unused functions]

#### Indices
- [List indices and their usage]
- [Identify unused or redundant indices]
- [Note missing indices causing slow queries]

### 3. Dependencies Mapping
```
Create matrix showing:
- Internal dependencies (assembly/namespace references)
- External dependencies (NuGet, databases, APIs)
- Configuration dependencies
- Infrastructure dependencies
```

### 4. Domain Mapping
Categorize all objects by business domain:

```markdown
## Domain Organization

### Auth Domain
- Users (table)
- Roles (table)
- UserRepository (class)
- AuthService (class)
- AuthController (class)
- StoredProc: sp_ValidateUserLogin

### Sales Domain
- Orders (table)
- OrderItems (table)
- OrderRepository
- OrderService
- OrderController
- StoredProc: sp_GetUserOrders, sp_ProcessPayment

### Reporting Domain
- ReportConfig (table)
- ReportBuilder (class)
- ReportService
- StoredProc: sp_ArchiveOrders
```

### Output: Component Inventory Document

Create Markdown document:

# [System Name] - Component Inventory

## Overview
- **Total Projects**: X
- **Total Classes**: X
- **Total Database Tables**: X
- **Total Stored Procedures**: X
- **Dependencies**: X external packages

## Projects Structure
[Export from Visual Studio/IDE]

## Key Components by Domain
[Organized by business domain]

## Database Objects Catalog
[Tables, SPs, Functions organized by domain]

## Dependency Graph
[Show critical dependencies]

## Technology Stack
- Languages: [List]
- Frameworks: [List with versions]
- Databases: [List]
- External Services: [List]

## Code Metrics Summary
- Lines of Code: X
- Estimated Test Coverage: X%
- Technical Debt Index: X%
- Cyclomatic Complexity (Avg): X
```

### Tools & Commands

#### .NET Solutions
```powershell
# Analyze .NET solution
dotnet add package NuGet.CommandLine

# Generate project report
nuget list "[SolutionPath]" -MSBuildPath "C:\Program Files\Microsoft Visual Studio\2022\*\MSBuild\Current\Bin"

# Code metrics using Roslynator
dotnet tool install -g Roslynator.CommandLine
roslynator analyze "[SolutionPath]"

# Dependency analysis
dotnet list package --outdated
dotnet list reference
```

#### SQL Server
```sql
-- Get all tables
SELECT TABLE_SCHEMA, TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_SCHEMA, TABLE_NAME;

-- Get all stored procedures with definition
SELECT ROUTINE_NAME, ROUTINE_DEFINITION
FROM INFORMATION_SCHEMA.ROUTINES
WHERE ROUTINE_TYPE = 'PROCEDURE'
ORDER BY ROUTINE_SCHEMA, ROUTINE_NAME;

-- Get all references for table
SELECT 
    OBJECT_NAME(referencing_object_id) AS ReferencingObject,
    OBJECT_NAME(referenced_object_id) AS ReferencedObject
FROM sys.sql_expression_dependencies
WHERE referenced_object_id = OBJECT_ID('[dbo].[TableName]');

-- List unused indices
SELECT 
    OBJECT_NAME(i.object_id) AS TableName,
    i.name AS IndexName,
    s.user_updates,
    s.user_seeks,
    s.user_scans,
    s.user_lookups
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s ON i.object_id = s.object_id
    AND i.index_id = s.index_id
WHERE database_id = DB_ID()
    AND OBJECTPROPERTY(i.object_id, 'IsUserTable') = 1
    AND i.index_id > 0
```

#### PostgreSQL
```sql
-- All tables with row counts
SELECT 
    schemaname,
    tablename,
    (SELECT count(*) FROM quote_ident(schemaname).quote_ident(tablename)) AS row_count
FROM pg_tables
WHERE schemaname NOT IN ('pg_catalog', 'information_schema')
ORDER BY schemaname, tablename;

-- All stored procedures
SELECT routine_schema, routine_name, routine_definition
FROM information_schema.routines
WHERE routine_type = 'PROCEDURE'
ORDER BY routine_schema, routine_name;

-- Find unused indices
SELECT 
    schemaname,
    tablename,
    indexname,
    idx_scan
FROM pg_stat_user_indexes
WHERE idx_scan = 0
ORDER BY pg_relation_size(relid) DESC;
```

---

## Phase 3: Business Logic Extraction

### Reverse Engineering Prompt

```markdown
# Business Logic Extraction from Legacy System

## Task
Extract and document the business logic currently embedded across:
- [Component 1]
- [Component 2]
- [Database objects: SPs, Functions]
- [Configuration files]

## Extraction Process

### Step 1: Identify Business Rules
For each domain/feature:
```
## Feature: [Feature Name]

### Business Rules
- Rule 1: [Condition] → [Action]
- Rule 2: [Condition] → [Action]

### Current Implementation Locations
- Code: [Class/Method]
- Database: [StoredProc/Function]
- Configuration: [Config file]
- External: [API/Service]

### Complexity Assessment
- Complexity Score: [1-10]
- Risk of Modernization: [Low/Medium/High]
- Dependencies: [What must change together]

### Example: Order Processing
- **Rule**: Order can only be processed if:
  - User is active
  - Payment method exists
  - Inventory is available
- **Implementation**:
  - Code: OrderService.ProcessOrder()
  - SQL: sp_ProcessPayment, sp_ReserveInventory
  - Config: ApprovalRules.xml
```

### Step 2: Create Logic Map
Document each business process:

```markdown
### Order-to-Cash Process

[Flowchart or sequence]

1. Order Created
   - Code: OrderController.CreateOrder()
   - Data: Orders table INSERT
   - Validation: OrderService.ValidateOrder()

2. Payment Processing
   - Code: PaymentService.ProcessPayment()
   - Database: sp_ProcessPayment
   - External: PaymentGateway API

3. Fulfillment
   - Code: FulfillmentService.Fulfill()
   - Database: sp_ReserveInventory, sp_UpdateOrderStatus
   - Workflow: StoredProc orchestrates steps

4. Shipping
   - Code: ShippingService.CreateShipment()
   - External: ShippingProvider API
```

### Step 3: Identify Risk Areas
```
| Business Rule | Current Risk | Modernization Impact |
|---|---|---|
| Order can only be processed if user is active | High (code + DB) | Medium - refactor to service |
| Payment retry logic embedded in SP | Critical | High - move to code |
| Inventory sync across multiple tables | High | Critical - redesign schema |
```
```

---

## Phase 4: Modernization Roadmap

### Create Prioritized Roadmap

```markdown
# Modernization Roadmap

## Quick Wins (Weeks 1-4)
- [ ] Add unit tests for critical services
- [ ] Extract magic values to configuration
- [ ] Refactor god classes into services
- [ ] Document key business rules

## Phase 1: Foundation (Months 1-2)
- [ ] Create abstraction layer (Repository pattern)
- [ ] Migrate logging to structured logging
- [ ] Add application insights/monitoring
- [ ] Establish coding standards

## Phase 2: Modernization (Months 3-6)
- [ ] Refactor services to follow SOLID
- [ ] Move business logic from DB to code
- [ ] Add comprehensive test coverage
- [ ] Introduce CI/CD pipeline

## Phase 3: Architecture (Months 7-12)
- [ ] Decompose monolith into services
- [ ] Move to async patterns
- [ ] Redesign database schema
- [ ] Migrate to cloud infrastructure

## Phase 4: Optimization (Months 13+)
- [ ] Performance tuning
- [ ] Cost optimization
- [ ] Advanced caching strategies
```

