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
I need to assess the health of a legacy {{SYSTEM_TYPE}} system to understand:
- Technical debt severity
- Code quality issues
- Architecture problems
- Modernization priorities

## System Information
**System Name**: {{SYSTEM_NAME}}
**Primary Language(s)**: {{LANGUAGES}}
**Main Components**: {{KEY_MODULES}}
**Team Size**: {{TEAM_SIZE}}
**Last Major Refactor**: {{LAST_REFACTOR_DATE}}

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

---

## Advanced Metrics & Formulas

### 1. Maintainability Index (MI)
**Formula**: `MI = 171 - 5.2 × ln(HV) - 0.23 × CC - 16.2 × ln(LOC) + 50 × sqrt(2.46 × CM)`

Where:
- `HV` = Halstead Volume (measure of code complexity based on operators/operands)
- `CC` = Cyclomatic Complexity
- `LOC` = Lines of Code
- `CM` = Comment percentage (Comments / Total Lines)

**Interpretation**:
- 85-100: Highly maintainable (green) ✅
- 70-84: Maintainable (yellow) ⚠️
- 50-69: Difficult to maintain (orange)
- <50: Very difficult to maintain (red) 🔴

**Per-Method Scoring Table**:
```
| Method Name | LOC | CC | HV | CM% | MI Score | Rating |
|-------------|-----|----|----|-----|----------|--------|
| ProcessOrder | 45 | 12 | 156 | 15% | 62 | Difficult |
| GetUserById | 8 | 1 | 28 | 25% | 92 | High |
```

### 2. Cognitive Complexity
**Definition**: Measures how hard code is to understand (not just decision paths)
**Scoring Rules**:
- +1: if/else, for, while, catch, switch
- +2: nested conditionals (per nesting level)
- +1: ternary operator, boolean OR/AND
- +3: recursion

**Example**:
```csharp
void ProcessOrder(Order order) {  // Base: 0
    if (order.Status == "Pending") {  // +1
        if (order.Total > 1000) {  // +2 (nested)
            if (!user.IsVerified) {  // +3 (doubly nested)
                throw new Exception();
            }
        }
    }
}  // Total: 6
```

**Thresholds**:
- 1-10: Easy to follow
- 11-20: Moderately complex
- 21-50: Complex, refactor needed
- 50+: Critical, urgent refactor

### 3. Instability Index (I)
**Formula**: `I = Ce / (Ca + Ce)`

Where:
- `Ce` = Efferent coupling (dependencies on other packages)
- `Ca` = Afferent coupling (dependencies from other packages)

**Interpretation**:
- `I = 0`: Extremely stable (depended on, no external deps)
- `I = 0.5`: Neutral zone
- `I = 1`: Extremely unstable (no dependents, many external deps)

**Per-Component Example**:
```
| Component | Ca | Ce | Instability | Status |
|-----------|----|----|-------------|--------|
| Core.Domain | 8 | 0 | 0.0 | Stable ✅ |
| Core.Services | 3 | 5 | 0.625 | Unstable |
| Infrastructure | 0 | 12 | 1.0 | Critical |
```

### 4. SQALE-Based Technical Debt Estimation
**Method**: Assign hours to remediate each category

```
| Category | Count | Hours/Item | Subtotal | Priority |
|----------|-------|------------|----------|----------|
| Design Flaws | 8 | 8 | 64 | High |
| Dead Code | 45 | 0.5 | 22.5 | Low |
| Duplications | 12 | 2 | 24 | Medium |
| Test Coverage Gaps | 200 LOC | 0.1 | 20 | High |
| Complex Methods | 15 | 4 | 60 | Critical |
| **TOTAL** | - | - | **190.5 hours** | - |

TD Cost = 190.5 hours × $150/hour = $28,575
Sprint Capacity = 160 hours/2weeks
Estimated Payoff Time = 190.5 / 160 ≈ 1.2 sprints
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

### 3.5 Dependency Analysis

#### Afferent/Efferent Coupling Metrics
**Definitions**:
- **Afferent (Ca)**: Number of classes/components that depend on target
- **Efferent (Ce)**: Number of classes/components the target depends on
- **Abs**: Abstractness (abstract classes / total classes)
- **I**: Instability = Ce / (Ca + Ce)

**Analysis Table**:
```
| Component | Ca | Ce | Abs | I | Distance | Status |
|-----------|----|----|-----|---|----------|--------|
| Domain | 12 | 1 | 0.8 | 0.08 | 0.08 | Good ✅ |
| Services | 6 | 8 | 0.3 | 0.57 | 0.07 | OK |
| Infrastructure | 2 | 10 | 0.1 | 0.83 | 0.83 | Unstable 🔴 |
```

#### Circular Dependency Detection
**Detection Strategy**:
```
1. Build dependency graph (directed)
2. Use DFS to find cycles
3. Identify minimum edge set to break cycle
4. Prioritize breaking by coupling severity
```

**Example Cycle**:
```
AuthService → UserRepository → AuthService (CYCLE!)

Breaking Options:
- Extract shared interface to third module
- Introduce event-based messaging
- Move dependency to parent component
```

#### Dependency Matrix (DSM)
```
         Domain  Services  Repos  Utils
Domain      -        -       -      -
Services    X        -       X      X
Repos       -        -       -      X
Utils       -        -       -      -

Legend: X = dependency exists
Allow only: Services→Domain, Services→Repos, Services→Utils
Forbid: Utils→*, Repos→Services (except via interface)
```

#### Mermaid Graph Example
```mermaid
graph TD
    A[Domain] --uses--> B[Services]
    B --uses--> C[Repositories]
    B --uses--> D[Infrastructure]
    C --uses--> D
    D --uses--> E[Utils]
    
    style A fill:#90EE90
    style E fill:#90EE90
    style D fill:#FFB6C6
```

### 4. Domain Mapping (Enhanced with DDD)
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

#### Technology-Specific Analysis

##### .NET Solutions (C#/VB.NET/WCF/WebForms/WPF)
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

**WCF-Specific Analysis**:
- Scan for ServiceContract/OperationContract attributes
- Identify bidirectional service dependencies
- Check for WS-* bindings (outdated)
- Catalog all data transfer objects (DTOs)
- Map service endpoints and callback patterns

**WebForms-Specific Analysis**:
- Inventory .aspx pages and code-behind classes
- Identify ViewState size issues
- Map event handler patterns
- Detect tight coupling between UI and business logic
- Find embedded SQL or file I/O in code-behind

**WPF-Specific Analysis**:
- Scan XAML for binding patterns
- Identify ViewModel separation issues
- Check for code-behind logic (should be minimal)
- Map dependency injection usage
- Inventory custom controls and behaviors

##### JavaScript/TypeScript (Angular/React/Vue)
```bash
# ESLint analysis for code quality
npm install -g eslint
eslint src/ --format json > analysis.json

# Code duplication detection
npm install -g jscpd
jscpd --reporters json src/

# Unused imports and dead code
npm install -g unimported
unimported src/

# Dependency analysis
depcruise --output-type dot src/ | dot -Tsvg -o deps.svg
```

**Framework-Specific Patterns**:
- **React**: Identify components without memo(), excessive re-renders, inline functions in JSX
- **Angular**: Check for unsubscribed observables, change detection issues, NgZone misuse
- **Vue**: Scan for watchers on computed properties, reactive reference issues

##### Java
```bash
# Code metrics with SonarQube
sonar-scanner \
  -Dsonar.projectKey=myproject \
  -Dsonar.sources=src

# Dependency analysis
mvn dependency:analyze
mvn dependency:tree

# Dead code detection
findbugs-gradle analyze
```

##### Python
```bash
# Code quality analysis
pip install pylint flake8 black
pylint src/ --json > analysis.json

# Dead code detection
pip install vulture
vulture src/

# Dependency analysis
pip install pipdeptree
pipdeptree
```

##### SQL Server / PostgreSQL / MySQL
```sql
-- Framework detection (app code calling patterns)
SELECT DISTINCT OBJECT_NAME(referencing_object_id) 
FROM sys.sql_expression_dependencies 
WHERE referenced_object_id IN (
    SELECT object_id FROM sys.objects 
    WHERE type = 'P' AND name LIKE 'sp_%'
)
```

##### Salesforce Apex
```apex
// Use IDE for static analysis:
// - Code coverage thresholds (75% minimum)
// - Complexity scoring (Cognitive Complexity)
// - Governor limit tracking
// Export via Salesforce DX:
// sfdx force:source:retrieve -u TargetOrg -m ApexClass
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

## Dead Code Detection Methods

### .NET (C# / VB.NET)
**Using Roslyn Analyzer**:
```csharp
// Identify unused methods
void UnusedMethod() { }  // Detected as unused

private string _unusedField = "value";  // Never read

public void MethodWithDeadCode() {
    int x = 5;  // Dead assignment if x never used
    if (false) {  // Unreachable code
        DoSomething();
    }
}
```

**Detection Query**:
```powershell
# Use NDepend or Roslynator
dotnet tool install -g Roslynator.CommandLine
roslynator analyze Solution.sln --verbose
```

**Output Table**:
```
| Type | Count | Severity | Examples |
|------|-------|----------|----------|
| Unused Methods | 23 | Medium | GetOldMetadata(), LegacyCalculate() |
| Unused Fields | 15 | Low | _cache, _tempBuffer |
| Unreachable Code | 8 | High | Dead branches, orphaned catch blocks |
| Unused Imports | 47 | Low | Stale using statements |
```

### JavaScript/TypeScript
**Using ESLint + Tooling**:
```bash
# Unused variables
eslint --no-eslintrc --rule "no-unused-vars: error" src/

# Dead code detection
npm install -g unimported
unimported --checkDir src/

# Unreachable code
npm install -g jscpd
jscpd --reporters json --threshold 0 src/
```

**Example Output**:
```
Unused Exports in auth.ts:
  - validatePassword() (internal use only)
  - legacyAuthCheck() (replaced by newAuthCheck)
  
Dead Code Blocks:
  - Line 456: if (browser.isIE6) { ... } // IE6 no longer supported
  - Line 890: var oldCache = {}; // Never referenced
```

### SQL Server / PostgreSQL
**Finding Unused Stored Procedures**:
```sql
-- SQL Server
SELECT 
    name AS ProcedureName,
    CAST(STATS_DATE(object_id, 0) AS DATE) AS LastExecuted
FROM sys.objects
WHERE type = 'P' 
    AND OBJECT_NAME(object_id) NOT LIKE 'sp_%temp'
    AND STATS_DATE(object_id, 0) < DATEADD(YEAR, -2, GETDATE())
ORDER BY LastExecuted;

-- PostgreSQL
SELECT 
    routine_name,
    last_executed
FROM information_schema.routines r
LEFT JOIN pg_stat_user_functions f ON r.routine_name = f.funcname
WHERE f.calls IS NULL OR f.calls = 0
ORDER BY routine_schema, routine_name;
```

**Unused Table Detection**:
```sql
-- SQL Server: Tables not accessed in 1+ year
SELECT 
    OBJECT_NAME(s.object_id) AS TableName,
    s.last_user_scan,
    s.last_user_update
FROM sys.dm_db_index_usage_stats s
WHERE database_id = DB_ID() 
    AND last_user_scan < DATEADD(YEAR, -1, GETDATE())
    AND last_user_update < DATEADD(YEAR, -1, GETDATE())
ORDER BY last_user_scan DESC;
```

**Unused Column Detection**:
```sql
-- Columns never selected or referenced in app code
-- (Requires Extended Events trace + analysis)
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo' 
    AND COLUMN_NAME NOT IN (
        SELECT DISTINCT column_name FROM traced_queries
    )
ORDER BY TABLE_NAME;
```

**Output Summary**:
```
| Artifact Type | Count | Risk Level | Estimated Hours |
|---|---|---|---|
| Unused Stored Procedures | 18 | Low | 9 (document & delete) |
| Unused Tables | 4 | Medium | 16 (archive & verify) |
| Orphaned Columns | 67 | Low | 34 (remove + test) |
| Unused Indices | 12 | Low | 6 (remove) |
| Dead Code (app) | 156 | Medium | 78 |
| **TOTAL** | **257** | - | **143 hours** |
```

---

## Performance Baselining

### Metrics to Capture Before Modernization

**Application Metrics**:
```
| Metric | Measurement | Target Post-Migration |
|--------|-------------|----------------------|
| P50 Response Time | Current: 450ms | Target: <200ms |
| P95 Response Time | Current: 2.1s | Target: <800ms |
| P99 Response Time | Current: 8.5s | Target: <2s |
| Throughput (req/s) | Current: 850 | Target: >2000 |
| Error Rate | Current: 2.3% | Target: <0.5% |
| 99.5% Uptime | Current: 95.2% | Target: >99.5% |
```

**Database Metrics**:
```sql
-- SQL Server baseline query
SELECT 
    OBJECT_NAME(s.object_id) AS ObjectName,
    s.user_seeks,
    s.user_scans,
    s.user_lookups,
    DATEDIFF(ms, s.last_user_seek, GETDATE()) AS MsSinceLastScan,
    s.avg_total_user_cost,
    s.avg_user_impact
FROM sys.dm_db_index_usage_stats s
WHERE database_id = DB_ID()
ORDER BY s.user_seeks + s.user_scans + s.user_lookups DESC;
```

**Infrastructure Metrics**:
```
| Resource | Baseline | Utilization |
|----------|----------|-------------|
| CPU Peak | 78% | High |
| Memory Avg | 62% | Moderate |
| Disk I/O | 450 IOPS | Stable |
| Network | 150 Mbps | Normal |
```

### Post-Migration Validation

**Performance Regression Thresholds**:
```
| Threshold | Alert Level | Action |
|-----------|-------------|--------|
| Response time increases >10% | Warning | Monitor closely |
| Response time increases >25% | Critical | Rollback or debug |
| Throughput decreases >15% | Critical | Immediate investigation |
| Error rate increases >1% | Critical | Pause production changes |
| Database queries increase >20% (same workload) | Warning | Review query plans |
```

**Alerting Templates**:
```yaml
# Application Insights Alert Rule
alerts:
  - name: "Response Time Degradation"
    condition: "avg response_time > baseline × 1.25"
    window: "5 minutes"
    action: "Page oncall engineer"
    
  - name: "Error Rate Spike"
    condition: "error_rate > 0.5%"
    window: "2 minutes"
    action: "Auto-rollback + alert"
    
  - name: "Database Connection Pool Exhaustion"
    condition: "active_connections > pool_size × 0.9"
    window: "1 minute"
    action: "Scale database tier"
```

---

## AI Guardrails & Confidence Levels

### Quality Gates & Evidence Requirements

**For Every Finding, Require**:
1. **Evidence Type** (file path, error log, metric value)
2. **Confidence Level** (HIGH/MEDIUM/LOW/UNCERTAIN)
3. **Verification Method** (automated tool, code review, performance test)
4. **Human Sign-Off** (for UNCERTAIN findings)

**Example Analysis with Guardrails**:
```markdown
## Finding: Circular Dependency Detected

**Confidence**: HIGH
**Evidence**:
  - Tool: NDepend analysis
  - Files: AuthService.cs → UserRepository.cs → AuthService.cs
  - Verified by: Visual inspection + automated cycle detection

**Impact**: Cannot refactor independently; must break cycle first
**Remediation**: Extract shared interface to third module
**Sign-Off**: ❌ Requires architect review before implementation

---

## Finding: Code Duplication in Payment Module

**Confidence**: MEDIUM
**Evidence**:
  - Tool: SonarQube (97% match on ProcessPayment methods)
  - Files: PaymentService.cs (lines 124-167), LegacyPaymentHandler.cs (lines 89-132)
  - Manual verification: Similar logic found but not identical parameters
  - Risk: Parameter differences may indicate intentional variants OR oversights

**Impact**: Maintenance burden; inconsistent bugfixes; harder to onboard
**Remediation**: Code review to confirm intention, then extract common handler
**Sign-Off**: ⚠️ UNCERTAIN - Requires domain expert confirmation

---

## Finding: Dead Code - Method Not Called

**Confidence**: LOW
**Evidence**:
  - Tool: ESLint (0 references detected)
  - Method: LegacyAuthCheck() in auth.ts
  - Caveats: Could be called dynamically, via reflection, or by external systems
  - No grep matches in codebase

**Impact**: Lower priority; safe to remove pending verification
**Remediation**: Check for dynamic invocations, ask team; likely safe to delete
**Sign-Off**: ✅ No sign-off needed (low risk)
```

### Hallucination Prevention Checklist

**Before reporting metrics**:
- [ ] Metric computed from actual code/data files (not inferred)
- [ ] Tool executed and output reviewed
- [ ] Threshold compared against industry standards (cite source)
- [ ] Exceptions documented (e.g., "3rd-party library not included")
- [ ] Confidence level justified with evidence
- [ ] Recommendation includes rollback strategy

**Red Flags (Do Not Report)**:
- ❌ "Estimated" metrics without tool verification
- ❌ Single-tool findings without cross-validation
- ❌ Recommendations missing rootcause analysis
- ❌ No evidence trail to source code/config
- ❌ HIGH confidence without running automated tools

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

## Refactoring Prioritization Matrix

### Business Impact Scoring

**Criteria** (weights):
```
Priority Score = (
    (Technical Debt Impact × 0.3) +
    (User Impact × 0.25) +
    (Implementation Effort × -0.2) +
    (Risk Level × -0.1) +
    (Dependencies × -0.15)
) / 5

Range: -5 (lowest) to +5 (highest)
```

**Detailed Scoring Table**:
```
| Refactoring Task | TD Impact | User Impact | Effort | Risk | Deps | Score | Priority |
|---|---|---|---|---|---|---|---|
| Extract Auth to Service | 4/5 | 4/5 | 3 days | Medium | High | 3.2 | Critical |
| Fix Circular Deps | 5/5 | 0/5 | 5 days | High | Medium | 2.1 | High |
| Add Test Coverage | 4/5 | 1/5 | 10 days | Low | Low | 2.8 | High |
| Remove Dead Code | 2/5 | 0/5 | 2 days | Low | None | 1.6 | Medium |
| Refactor God Class | 5/5 | 2/5 | 8 days | High | Medium | 2.4 | High |
| Upgrade Logging | 2/5 | 0/5 | 3 days | Low | Medium | 1.1 | Low |
| Move SP Logic to Code | 4/5 | 3/5 | 6 days | Medium | High | 2.7 | High |
| Rename for Clarity | 1/5 | 1/5 | 4 days | Low | None | 0.4 | Backlog |
```

### Priority Buckets

**Critical (Score 3.0+)**
- Extract business logic from database
- Break circular dependencies  
- Separate auth concerns
- Fix architecture violations
- **Effort**: 10-20 story points each
- **Timeline**: Weeks 1-6

**High (Score 2.0-2.9)**
- Add test coverage to risky code
- Refactor god classes
- Extract shared services
- Fix dependency coupling
- **Effort**: 5-15 story points
- **Timeline**: Weeks 5-12

**Medium (Score 1.0-1.9)**
- Remove dead code
- Standardize error handling
- Migrate to structured logging
- Extract magic values
- **Effort**: 2-8 story points
- **Timeline**: Weeks 10+

**Low/Backlog (Score <1.0)**
- Cosmetic refactoring (rename)
- Minor dependency updates
- Documentation cleanup
- **Effort**: 1-2 story points
- **Timeline**: Idle time / polish phase

### Quick Wins Identification

**Criteria**:
- Can complete in <3 days
- High visibility improvement
- No risky dependencies
- Builds morale/momentum

**Fast Wins Checklist**:
```
✅ Remove 20+ LOC of dead code → 4 hours
✅ Extract 3 magic numbers to config → 2 hours
✅ Add XML comments to public APIs → 6 hours
✅ Create first unit tests for critical method → 4 hours
✅ Consolidate 5 duplicate methods → 3 hours
✅ Add logging to error handlers → 3 hours
✅ Configure SonarQube baseline → 2 hours

Total Week 1: 24 hours (~3 sprint days)
Value: Team sees progress, runaway builds confidence
```

### Phased Refactoring Sequence

**Phase 0 - Quick Foundation (Weeks 1-2)**
```
[Quick Wins]
  ↓
[Establish CI/CD baseline]
  ↓
[Configure quality gates]
  ↓
[Create testing strategy]
```

**Phase 1 - Structural Foundation (Weeks 3-6)**
```
[Break Circular Dependencies]
  ↓
[Extract Shared Interfaces]
  ↓
[Introduce Repository Pattern]
  ↓
[Establish Layering Rules]
```

**Phase 2A - Business Logic Migration (Weeks 7-14)**
```
[Identify Critical SPs]
  ↓
[Extract to Services]
  ↓
[Add Test Layer]
  ↓
[Validate Behavior Equivalence]
```

**Phase 2B - Test Coverage (Parallel)**
```
[Target: 60% Coverage]
  ↓
[Unit Test Risky Methods]
  ↓
[Integration Tests for Workflows]
  ↓
[E2E Tests for User Scenarios]
```

**Phase 3 - Modernization (Weeks 15-26)**
```
[Refactor God Classes]
  ↓
[Implement SOLID Principles]
  ↓
[Upgrade Framework Versions]
  ↓
[Introduce Async Patterns]
```

**Phase 4 - Scale & Optimize (Weeks 27+)**
```
[Performance Tuning]
  ↓
[Cloud Migration]
  ↓
[Microservices Decomposition]
  ↓
[Continuous Optimization]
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

