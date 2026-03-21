What's missing:

A complete end-to-end sample analysis report showing all sections populated with realistic data
Comprehensive report templates for different scenarios (e.g., .NET legacy, Angular SPA, microservices)
Example outputs combining findings from all analysis types
Executive summary language examples for different severity levels
Real-world findings demonstrating how to present code health issues to stakeholders






Structure & Organization
Aspect	code-health-assessment.md	Inventory Phase (5 files)
Format	Single monolithic document	Modular prompt library (5 separate files)
Version	1.0.0	3.1.0 – 3.3.0 (more mature)
Phases	4 phases in one file	Split across Phase 0 (inventory + code health) and Phase 1 (discovery)
Cross-references	None	Rich cross-linking between documents + references to orchestration, SQL instructions
AI Guardrails	None	Explicit anti-hallucination rules, confidence levels, evidence requirements
Content Coverage Comparison
1. Code Health Assessment
Topic	code-health-assessment.md	Inventory Phase (phase0-code-health.md)
Cyclomatic Complexity	Basic thresholds (1-10, 11-20, 21-50, 50+)	Same thresholds + per-method capture table with lines, params, nesting
Cognitive Complexity	Not covered	Detailed scoring rules, nesting penalties, examples
Code Duplication	Mentioned briefly (<3% target)	Covered under dead code + technical debt estimation
Dependency Analysis	Basic (layers, circular deps, external)	Much deeper: Afferent/Efferent coupling, Instability index, Mermaid graphs, circular cycle detection with breaking strategies, class-level dependency analysis
Dead Code Detection	Not covered	Extensive: .NET, JS/TS, SQL detection methods with queries, output formats, summary tables
Maintainability Index	Not covered	Full MI formula (Halstead Volume + CC + LOC), thresholds, per-component scoring
Technical Debt Estimation	Simple formula (Issues × Hours) / Dev Hours	SQALE-based estimation with per-category hours and cost calculations
Refactoring Prioritization	Not covered	Full matrix: Business impact scoring (weighted criteria), priority formula, buckets (Critical/High/Medium/Low), quick wins identification, phased refactoring sequence
Test Coverage	Basic formula + targets	Covered under missing tests remediation
2. Inventory & Assessment
Topic	code-health-assessment.md	Inventory Phase (phase0-inventory.md)
Component Inventory	Lists projects, namespaces, key classes	Same scope + AI guardrail requiring file verification before listing
Technology Matrix	Not covered as separate concern	Dedicated section mapping UI, services, data, messaging, auth technologies with modernization paths
Dependency Mapping	Basic list format	Structured with dependency graphs (Mermaid/ASCII), matrices, shared resources table, coupling levels
Domain Model	Not covered	Full DDD modeling: entities, value objects, aggregates, relationships, domain events, workflows
Bounded Contexts	Not covered	3-6 contexts with DDD patterns (Customer/Supplier, ACL, Shared Kernel), data ownership matrix
Performance Baselining	Basic "bottleneck indicators" mention	Comprehensive: Response time percentiles (p50/p95/p99), throughput, SP execution baselines with SQL queries, resource utilization, error metrics, post-migration comparison thresholds, alerting templates
Database Catalog	Tables, SPs, functions, indices with basic tables	Same scope but with SQL queries provided
3. Business Logic / Domain Discovery
Topic	code-health-assessment.md	Inventory Phase (phase1-discovery-*)
Scope	Generic "reverse engineering" for any system	Technology-specific extraction for 12+ platforms
Technologies Covered	Generic mention of code, DB, config	WCF, WebForms, WPF, VB.NET, Console/Worker, JS/TS, Java, Python, PHP, iOS/Swift, Salesforce Apex, Ruby, Angular, PowerShell
SP Business Rules	Listed as part of logic map	Deep extraction: Pattern matching table, per-SP documentation template, confidence levels with defined criteria (HIGH/MEDIUM/LOW/UNCERTAIN), mandatory cross-reference validation with tests/docs
Use Case Extraction	Basic flowchart (Order-to-Cash example)	Formal use case template with actor, trigger, preconditions, steps, postconditions
Risk Assessment	Simple table (rule, risk, impact)	Per-rule confidence levels with evidence requirements, human sign-off gates for UNCERTAIN rules
Database Semantics	Not covered	Table classification (Core/Reference/Audit/Junction/Staging), column semantic analysis
Event Flows	Not covered	Triggers, notifications, scheduled jobs, audit logging, cache invalidation inventory
Integration Points	Not covered	External system inventory with protocol, auth, rate limits, migration impact
Configuration Extraction	Not covered	Config files, hard-coded constants, feature flags, secrets inventory for Key Vault migration
UI Behavior	Not covered	Screen inventory, user journeys, form behaviors, navigation maps
Shared Libraries	Not covered	Extension methods, utility classes with business logic
Middleware/Pipeline	Not covered	HTTP modules, message inspectors, MediatR behaviors
Error Handling	Mentioned generically	Custom exception inventory, error code systems, recovery patterns
Workflows/State Machines	Not covered	State definitions, transition rules, approval routing, escalation rules
Third-Party Customizations	Not covered	EF interceptors, custom attributes, auth handlers
4. Modernization Roadmap
Topic	code-health-assessment.md	Inventory Phase
Roadmap	4-phase timeline (Quick Wins → Foundation → Modernization → Architecture)	Refactoring sequence embedded in phase0-code-health.md (4 phases with specific tasks), plus references to later Phase 2-4 documents (not included in folder)
Key Differentiators
Inventory Phase is significantly more advanced in:

Rigor — AI guardrails prevent fabricated metrics; every claim needs evidence
Depth — 28+ numbered prompts vs. 4 generic phases
Specificity — Technology-specific extraction patterns with actual code examples for 12+ platforms
Formulas — Maintainability Index, Instability (Ce/(Ca+Ce)), SQALE debt estimation, weighted priority scoring
Traceability — Confidence levels (HIGH/MEDIUM/LOW/UNCERTAIN) with mandatory human sign-off for uncertain rules
Tooling — SQL DMV queries, Roslyn analyzers, ESLint patterns, extended events
Post-migration — Performance comparison thresholds, regression alerts, baseline validation
code-health-assessment.md is better for:

Quick overview — Single-file, easy to hand to someone unfamiliar with the process
Simplicity — Fewer prerequisites, lower barrier to entry
Generic applicability — Not tied to a specific toolchain or prompt library
Modernization Roadmap — Cleaner standalone timeline with checkboxes
Recommendation
The Inventory Phase library is a production-grade evolution of code-health-assessment.md. The single-file document covers ~30% of what the modular library addresses. If you're using the Inventory Phase prompts, code-health-assessment.md is largely redundant — its unique contribution is the standalone modernization roadmap (Phase 4) which the Inventory Phase defers to later documents.