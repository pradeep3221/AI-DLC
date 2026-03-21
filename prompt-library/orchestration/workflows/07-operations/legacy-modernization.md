# Workflow: Modernize Legacy Application (Complex)

---

**Type**: Legacy Modernization  
**Duration**: 8 weeks (full project)  
**Est. Prompts**: 25+  
**Output**: Modernized application, zero-downtime migration  
**Best For**: Aging monolithic apps with critical business logic

---

## Overview

This workflow systematically modernizes a legacy application while maintaining business continuity. It's designed for complex systems with multiple layers (UI, business logic, databases) and external dependencies.

### High-Level Timeline

```
Week 1: Assessment & Planning
├─ Code health analysis (2 days)
├─ Inventory discovery (2 days)
├─ Modernization roadmap (1 day)
└─ Quick wins identification (1 day)

Week 2-3: Quick Wins (Parallel)
├─ Low-risk, high-value improvements
├─ Build confidence & establish patterns
└─ Prove modernization approach

Week 4-7: Core Modernization (Component by Component)
├─ Pick component with least dependencies
├─ Assess business logic
├─ Design modern architecture
├─ Implement parallel version
├─ Test compatibility
├─ Gradual traffic migration (Blue-Green)
└─ Verify correctness before next component

Week 8: Consolidation & Cleanup
├─ Decommission legacy components
├─ Final testing & validation
├─ Documentation & knowledge transfer
└─ Success metrics review
```

---

## Phase 1: Assessment (Week 1 - 2 days)

### Step 1.1: Code Health Assessment

**Prompt**: `project-types/legacy-modernization/code-health-assessment`

```yaml
You are assessing the health of a legacy .NET application.

Application Context:
Name: "Order Processing System"
Built: 2012 (12 years old)
Tech Stack:
  - Framework: .NET Framework 4.7.2 (not Core)
  - Database: SQL Server 2012
  - Frontend: ASP.NET Web Forms with jQuery
  - UI Framework: DevExpress (expensive, legacy)
  - ORM: Entity Framework 6 (code-first, unmaintained)
  - Testing: Minimal, mostly manual QA
  - CI/CD: Manual builds, FTP deploy

Team Size: 8 developers (4 junior, 4 senior)
Business Impact: Mission-critical, $2M+ revenue
Availability Requirement: 99.9% uptime
Current Issues:
  - Slow deployment (2-3 days per release)
  - Frequent bugs (avg 15/month in production)
  - Hard to hire developers for legacy tech
  - Difficulty adding features (2-3 weeks per feature)
  - Database performance degradation

Your Task:
Perform comprehensive health assessment analyzing:

1. Code Quality Metrics
   - Lines of code (estimate)
   - Cyclomatic complexity (estimate for key modules)
   - Test coverage (current %)
   - Code duplication (%)
   - Dependency density (tightly coupled?)
   - Technical debt score (0-100, higher = worse)

2. Performance Analysis
   - Page load times (current)
   - Database query performance (slow queries)
   - Memory usage patterns
   - CPU utilization
   - Deployment time
   - Time-to-value for features

3. Security Assessment
   - OWASP Top 10 vulnerabilities
   - Data protection (encryption, PII handling)
   - Authentication/authorization patterns
   - Dependency vulnerabilities
   - Code review: Risk areas

4. Architecture Quality
   - Layering (presentation, business, data)
   - Cohesion (how well-organized)
   - Coupling (dependencies between layers)
   - Testability (can components be tested in isolation)
   - Scalability (current constraints)

5. Modernization Readiness
   - Which components can be modernized first?
   - External dependencies (APIs, services)
   - Data requirements (schemas, relationships)
   - Business logic complexity
   - Risk level of modernization

6. Team Capability
   - Skills available (modern .NET? Cloud?)
   - Learning curve required
   - Timeline realism
   - Resource allocation

Generate detailed assessment report with:
- Executive summary (1 page)
- Detailed findings (5-10 pages)
- Health score for each area
- Recommendations ranked by impact & difficulty
- Risk assessment for modernization
- Suggested timeline
- Resource requirements
- Go/No-go recommendation for modernization
```

**Save Output**: `outputs/Week1/01-health-assessment.md`

### Step 1.2: Inventory Discovery

**Prompt**: `project-types/legacy-modernization/inventory-discovery-with-queries`

```
You are discovering the complete inventory of a legacy .NET application.

Application: See health assessment above

Task: Create comprehensive inventory including:

1. Solution Structure
   - All projects (count: ?)
   - Project types (web, library, service, etc.)
   - Dependencies between projects
   - Project purpose and responsibility
   - Owner/maintainer

2. Database Objects
   Generate SQL queries for SQL Server 2012 to extract:
   
   Tables:
   - Count: ?
   - Largest tables (by row count, by size)
   - Unused tables (no foreign keys, no queries)
   - Critical tables (business-critical, heavily used)
   - List with: Name, Record count, Size, Primary key, Foreign keys
   
   Stored Procedures:
   - List all (count: ?)
   - Complex SPs (many lines, many branches)
   - With hard-coded business logic
   - List with: Name, Line count, Parameter count, Last modified date
   
   Views:
   - Count and purpose
   - Dependent views (views using other views)
   - Identify re-implementation candidates
   
   Indexes:
   - Count: ?
   - Unused indexes
   - Missing indexes (based on query patterns)
   - Fragmentation level
   
   Jobs/Scheduled Tasks:
   - Backup jobs
   - Maintenance jobs
   - Custom business logic jobs
   - List with: Name, Schedule, Command, Last run time, Status
   
   SQL Server Agent Jobs:
   - List all jobs
   - Critical jobs for business continuity
   - Jobs that can be migrated to modern task scheduler

3. Source Code Organization
   Analysis of code:
   - Classes count: ?
   - Methods count: ?
   - Largest classes (count: ? with >500 lines)
   - Static utility classes (count: ?)
   - Inheritance hierarchies (depth, complexity)
   - External library dependencies (NuGet packages):
     * Count: ?
     * Critical vs optional
     * Version compatibility matrix
     * Licensing review (open source compliance)

4. Business Objects & Models
   - Entity types (customers, orders, products, etc.)
   - Key relationships
   - Business rules embedded in code
   - Validation rules
   - Conversion/transformation logic
   - Duplicate definitions (in different layers)

5. External Integrations
   - Third-party APIs (count: ?)
   - Web service calls (SOAP, REST)
   - File imports/exports
   - Email systems
   - Payment processors
   - ERP/CRM systems
   - Data feeds

6. Security & Authentication
   - Auth method (Forms auth, Windows auth, custom)
   - Role-based access control
   - Custom authorization logic
   - Password policies
   - Audit logging

7.Configuration & Settings
   - Configuration sources (web.config, database, registry)
   - Environment-specific settings
   - Feature flags, toggles
   - Hardcoded settings that should be configurable

8. Maintenance & Operations
   - Monitoring (what's monitored currently?)
   - Logging (where, format, retention)
   - Backup procedures
   - Disaster recovery procedures
   - Manual operations (what's done manually regularly?)

Generate comprehensive inventory document with:
- Executive summary (what's the system?)
- Detailed inventory (lists, tables, asset counts)
- Critical path analysis (what components are essential?)
- Data flow diagram (input → processing → output)
- Dependency map (which components depend on others?)
- Risk assessment (what's fragile, what's stable?)
- Modernization grouping (which components go together?)
- Recommendations for phased approach
```

**Save Output**: `outputs/Week1/02-inventory-discovery.md`

### Step 1.3: Business Logic Extraction

**Prompt**: `project-types/legacy-modernization/business-logic-extraction`

```
You are systematically documenting business logic from legacy application.

From Inventory:
- Key stored procedures: {{TOP_10_SPS}}
- Key classes: {{TOP_10_CLASSES}}
- Critical workflows: {{IDENTIFIED_WORKFLOWS}}

Task: Extract and document business logic:

1. Order Processing Workflow (example)
   Current Implementation:
   - Identify ALL code involved (SPs, classes, files)
   - Document step-by-step what happens
   - Business rules enforced (what can/can't happen)
   - Error handling (what happens on failure)
   - Edge cases & exceptions
   - Performance implications
   
   Business Rules to Extract:
   - Can orders be created from all customers? (answer: no, only approved)
   - What triggers invoice creation? (answer: payment received)
   - Can invoices be deleted? (answer: only if in pending state)
   - What happens on partial payment? (answer: order goes to "Partially Paid" status)
   - What about failed payments? (answer: retry up to 3 times, then manual review)
   - Currency handling? (answer: convert to USD using daily rates)
   - Discount rules? (answer: loyalty discounts only, capped at 10%)

2. Complex Calculations
   Identify/document:
   - Tax calculation logic (sales tax, VAT, custom)
   - Discount rules (percentage, fixed amount, free shipping)
   - Commission structures (for partners/resellers)
   - Pricing algorithms (cost-based, market-based, dynamic)
   - Currency conversions (which rates, how often updated)
   
   Document with:
   - Current implementation location (file, line)
   - Rule precision (rounding, decimal places)
   - Edge cases (negative numbers, zero, very large values)
   - Performance (called often, must be fast?)

3. Data Transformations
   Identify flows:
   - Input data (format, validation rules, sources)
   - Processing steps (transformations applied)
   - Output data (format, targets, downstream systems)
   - Error handling (malformed data, missing fields)
   - Audit trail (what's captured, how)

4. Validation Rules
   Document:
   - Field validation (required fields, data types, formats)
   - Business validation (constraints, relationships)
   - Cross-field validation (dependencies between fields)
   - Temporal validation (date ranges, business hours)
   - State-based validation (allowed transitions)

5. Integration Points
   For each external system:
   - What data flows in (frequency, format, volume)
   - What data flows out (frequency, format, consumers)
   - Error handling (what happens if external system down)
   - Retry logic (how many times, how often)
   - Data consistency (eventual vs immediate)

6. Data Models & Relationships
   Create detailed documentation:
   - Entity types with all attributes
   - Relationships (one-to-one, one-to-many, many-to-many)
   - Constraints (unique keys, foreign keys)
   - Derived data (calculated fields, views)
   - History/audit tables (how is change tracked)

Generate detailed extraction document with:
- Process flows (with all decision points)
- Business rules glossary (alphabetical)
- Data dictionary (all entity types)
- Integration requirements (by external system)
- Risk areas (complex logic, undocumented)
- Modernization opportunities (where to improve)
- Critical for preservation (must work identically)
- Can be improved (where new approach is better)
```

**Save Output**: `outputs/Week1/03-business-logic-extraction.md`

### Step 1.4: Modernization Roadmap

**Prompt**: `project-types/legacy-modernization/modernization-roadmap`

```
You are creating a phased modernization roadmap.

Analysis Results:
- Health Assessment: {{HEALTH_ASSESSMENT}}
- Inventory: {{INVENTORY}}
- Business Logic: {{BUSINESS_LOGIC}}

Create detailed roadmap with:

1. Goal Definition
   Current State:
   - .NET Framework 4.7.2 monolith
   - Slow deployment (2-3 days)
   - Difficult to hire developers
   - Hard to add features
   - High technical debt
   
   Target State:
   - .NET 7+ with modern patterns
   - Rapid deployment (hours, not days)
   - Leverage modern C# ecosystem
   - Microservices where it makes sense
   - Minimal technical debt
   
   Success Metrics:
   - Deployment time: < 2 hours
   - Feature time-to-market: < 1 week
   - Code coverage: > 80%
   - Uptime: 99.9% maintained
   - Team satisfaction: Improved developer experience

2. Phase 1: Foundation (Week 1-2)
   Goal: Setup modern infrastructure & tooling
   
   Activities:
   - [ ] Create new .NET 7 solution structure
   - [ ] Setup database on modern SQL Server version
   - [ ] Implement CI/CD pipeline (GitHub Actions)
   - [ ] Setup enterprise logging (Serilog)
   - [ ] Configure monitoring & alerting
   - [ ] Establish code quality standards
   - [ ] Document architecture decisions
   
   Deliverables:
   - Modern solution with project structure
   - Automated build/test/deploy pipeline
   - Logging & monitoring baseline
   - Development environment setup docs
   
   Risk Level: Low
   Dependencies: None (parallel with Phase 2)

3. Phase 2: Quick Wins (Week 2-3, Parallel with Phase 1)
   Goal: Deliver visible improvements, build momentum
   
   Examples of Quick Wins:
   a. Modernize Page Rendering (Web Forms → Razor)
      - Pick one low-risk page
      - Rewrite in modern Razor pattern
      - Keep backend logic same (no refactoring yet)
      - Deploy successfully
      - Measure: Faster, cleaner code
   
   b. Extract & Modernize API (Legacy SPs → ASP.NET Core API)
      - Pick one simple stored procedure
      - Create modern C# service + REST API
      - Keep database same (no migration yet)
      - Deploy alongside legacy system
      - Route new clients to modern API
      - Measure: API-first architecture proven
   
   c. Database Optimization
      - Fix slow queries (add missing indexes)
      - Consolidate unused tables
      - Archive old data
      - Measure: Query performance improvement
   
   d. Test Coverage Improvement
      - Add unit tests to critical business logic
      - Target: 70% coverage in 2 weeks
      - Measure: Confidence in system behavior
   
   Activities: 2-3 quick wins in parallel
   Risk Level: Low (small, isolated changes)
   Value: High (visible improvements, team morale)

4. Phase 3: Component Modernization (Week 4-7, 4 weeks)
   Goal: Systematically modernize each component
   
   Components in Priority Order:
   (Based on dependencies, complexity, business impact)
   
   Component 1: Order API (Week 4)
   - Step 1: Design (2 days)
     * Create OpenAPI specification
     * Design database schema (modern)
     * Design services & repositories
   
   - Step 2: Implement (3 days)
     * Generate code from design
     * Implement business logic (extracted in Phase 1)
     * Create unit tests (80%+ coverage)
   
   - Step 3: Integrate (2 days)
     * Data migration logic (legacy → modern)
     * Blue-Green deployment setup
     * Compatibility testing
   
   - Step 4: Deploy (1 day)
     * Canary deployment (10% traffic)
     * Monitor for issues
     * Gradual rollout (25%, 50%, 100%)
   
   Risk Level: Medium (critical component)
   Effort: 1 week per component
   Repeat for Components 2, 3, 4...
   
   Component 2: Reporting Service (Week 5)
   Component 3: Integration Layer (Week 6)
   Component 4: Legacy Service (Week 7)

5. Phase 4: Consolidation (Week 8)
   Goal: Complete transition, decommission legacy
   
   Activities:
   - [ ] Decommission legacy components
   - [ ] Remove legacy dependencies
   - [ ] Clean up database (unused tables, columns)
   - [ ] Final system testing
   - [ ] Performance benchmarking
   - [ ] Documentation completion
   - [ ] Knowledge transfer to team
   
   Risk Level: Low (all systems proven)
   Dependencies: All components modernized

6. Timeline Summary
   ```
   Week 1-2: Foundation + Quick Wins
   Week 3:   Stabilization
   Week 4-7: Component Modernization (1 component/week)
   Week 8:   Consolidation & Decommissioning
   ```

7. Resource Allocation
   - Architect: Full-time (design, decisions)
   - Senior Developers: 2-3 (modernization, patterns)
   - Mid-level Developers: 2 (implementation, testing)
   - Junior Developers: 1-2 (learning, support tasks)
   - QA: 1 (testing, validation)
   - DevOps: 0.5FTE (pipeline, deployment)

8. Risk Management
   Risk: Legacy system still used after modernization
   Mitigation: Parallel running, gradual cutover, fallback plan
   
   Risk: Data integrity during migration
   Mitigation: Validation tests, reconciliation checks, rollback procedure
   
   Risk: Performance degradation
   Mitigation: Load testing, optimization, monitoring
   
   Risk: Skill gaps in team
   Mitigation: Training, pair programming, external consultation

9. Success Criteria
   ✅ Deployment time reduced to < 2 hours
   ✅ Code coverage improved to > 80%
   ✅ Feature delivery time reduced by 50%+
   ✅ Uptime maintained at 99.9%+
   ✅ Team satisfaction improved (survey)
   ✅ Zero critical bugs in production
   ✅ All legacy code decommissioned

Generate detailed roadmap document with:
- Visual timeline (Gantt chart)
- Component dependency graph
- Resource allocation plan
- Risk register with mitigations
- Success criteria checklist
- Budget estimate (development hours, tools)
- Communication plan (stakeholders, team)
```

**Save Output**: `outputs/Week1/04-modernization-roadmap.md`

---

## Phase 2: Quick Wins (Week 2-3)

### Step 2.1: Select & Plan First Quick Win

**Prompt**: `project-types/legacy-modernization/quick-win-execution`

```
You are executing the first quick win for legacy modernization.

Modernization Roadmap:
{{ROADMAP}}

Selected Quick Win: Modernize Order Listing Page (Web Forms → Razor)
Current State: ASP.NET Web Forms with DevExpress GridView, jQuery, AJAX
Target State: ASP.NET Core Razor Pages with Bootstrap, vanilla JS
Risk Level: Low (non-critical page)
Business Impact: Medium (used by internal staff daily)
Effort: 2-3 days

Task: Create detailed execution plan:

1. Analysis Phase
   - Current page functionality
   - Data source (stored procedure, how invoked)
   - Server-side logic (C# code-behind)
   - Client-side logic (JavaScript)
   - User interactions (filters, sorting, paging)
   - Performance (current load time)
   - Edge cases (empty results, large result sets)

2. Design Phase
   - New architecture (Razor Pages pattern)
   - Data layer (Entity Framework Core)
   - Service layer (business logic)
   - View model (data for Razor page)
   - Client-side (JavaScript/Alpine.js)
   - Styling (Bootstrap)

3. Implementation Plan
   - Step 1: Create Razor page structure (0.5 days)
   - Step 2: Implement data access (0.5 days)
   - Step 3: Migrate business logic (0.5 days)
   - Step 4: Create view & styling (0.5 days)
   - Step 5: Unit tests (0.5 days)
   - Step 6: Integration testing (0.5 days)
   - Step 7: Performance testing & optimization (0.5 days)

4. Testing Strategy
   - Unit tests for business logic
   - Integration tests for data access
   - UI tests for user interactions
   - Performance comparison (old vs new)
   - Edge case testing

5. Deployment & Rollback
   - Deployment strategy: Blue-Green or Canary
   - Monitoring: Page load time, errors
   - Rollback procedure: If issues detected
   - Communication: Users informed of change

Generate detailed quick win execution plan with:
- Current state documention (screenshots, code)
- New design documentation
- Step-by-step implementation guide
- Testing checklist
- Deployment procedure
```

**Save Output**: `outputs/Week2/quick-win-1-execution.md`

### Step 2.2-2.4: Execute Quick Wins

(Follow same pattern for 2-3 additional quick wins)

---

## Phase 3: Component Modernization (Week 4-7)

### Step 3.1: Pick First Component for Modernization

**Prompt**: `project-types/legacy-modernization/component-assessment`

```
Based on Inventory & Business Logic:
- Identify most critical components
- Rank by: Business impact × Simplicity (high impact, lower complexity first)
- Also consider: Dependencies (fewer = better)

Component: Order Processing Service
Current: .NET Framework, EF6, synchronous code
Target: .NET 7, EF Core, async patterns
Timeline: 1 week

Generate:
- Detailed component assessment
- Architecture design for modern version
- Migration strategy (data, logic)
- Testing approach
- Deployment plan
```

### Step 3.2: Design Modern Architecture

**Prompt**: `architecture/system-design-with-context`

```
Design modern architecture for component being modernized.

Legacy Implementation:
{{COMPONENT_ASSESSMENT}}

Design:
- Database schema (normalized, optimized)
- Entity Framework Core models
- Service layer (business logic)
- API endpoints (if exposed)
- Integration points (with other systems)
- Error handling
- Logging & monitoring

Generate complete architecture documentation.
```

### Step 3.3: Implement Modern Version

**Prompt**: `languages/dotnet/code-generation-dotnet`

```
Generate modern C# implementation for component.

Architecture Design:
{{ARCHITECTURE}}

Business Logic (from extraction phase):
{{BUSINESS_LOGIC}}

Generate:
- Entity models (EF Core)
- Database context
- Repository pattern
- Service classes
- Async/await throughout
- 80%+ test coverage
- Comprehensive documentation
```

### Step 3.4: Data Migration

**Prompt**: `sdlc/architecture/data-migration-strategy`

```
Plan data migration from legacy to modern system.

Legacy Database:
- {{LEGACY_TABLES}}
- {{LEGACY_RECORDS (millions, billions?)}}
- {{DEPENDENCIES}}

Modern Database:
- {{NEW_SCHEMA}}

Strategy:
1. Validation (ensure data integrity)
2. Transformation (old format → new)
3. Migration (move data)
4. Verification (data correct)
5. Rollback (if needed)

Generate migration scripts (T-SQL for both directions).
Document validation approach.
```

### Step 3.5: Deploy Modern Component

**Prompt**: `sdlc/devops/blue-green-deployment`

```
Describe blue-green deployment strategy:
- Keep legacy (Blue) running
- Deploy modern (Green) alongside
- Route subset of traffic to Green
- Monitor for issues
- Gradual increase of Green traffic
- Complete cutover when stable
- Decommission Blue

Generate:
- Deployment scripts
- Traffic routing configuration
- Monitoring setup
- Rollback procedure
- Cutover checklist
```

---

## Phase 4: Consolidation (Week 8)

### Step 4.1: Final System Validation

**Prompt**: `sdlc/testing/system-validation`

```
Perform final validation of modernized system.

Validations:
- All features working
- All data migrated correctly
- Performance improved
- No regressions
- Uptime maintained
- Team confident

Generate validation checklist & results.
```

### Step 4.2: Decommission Legacy

**Prompt**: `sdlc/architecture/legacy-decommissioning`

```
Plan safe decommissioning of legacy components.

Generation of:
- Checklist for decommissioning
- Archival strategy (keep for compliance)
- Documentation of what was removed
- Notification to stakeholders
- Cleanup checklist
```

---

## Success Metrics

Track throughout modernization:

```yaml
Deployment Metrics:
  Before: 2-3 days
  Target: < 2 hours
  After: {{ACTUAL}}

Feature Delivery:
  Before: 2-3 weeks per feature
  Target: < 1 week
  After: {{ACTUAL}}

Code Quality:
  Before: < 30% coverage
  Target: > 80%
  After: {{ACTUAL}}

Uptime:
  Before: 99.89%
  Target: > 99.9%
  After: {{ACTUAL}}

Team Satisfaction:
  Before: Low (difficult tech stack)
  Target: High (modern, cleaner)
  After: {{SURVEY_RESULT}}
```

---

## Next Steps

1. **Week 1**: Complete Assessment & Roadmap
2. **Week 2-3**: Execute Quick Wins
3. **Week 4-7**: Component Modernization (repeat)
4. **Week 8**: Consolidation & Decommission

---

**Questions?** Reference [project-types/legacy-modernization/](../../project-types/legacy-modernization/) for additional prompts and guidance.
