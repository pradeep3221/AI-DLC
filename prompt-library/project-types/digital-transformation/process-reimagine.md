# Digital Transformation — Process Reimagining

---

**Version**: 1.0.0  
**Owner**: Platform Architecture Team  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Use Case**: Re-imagining business processes using modern technology  
**Last Updated**: March 21, 2026

---

## Instructions

Guide the reimagining of business processes using modern technology — automation, AI/ML, cloud-native platforms, and data-driven decision making.

---

## Phase 1: Process Discovery

### Discovery Prompt

```markdown
# Digital Transformation: Process Discovery

## Context
I'm leading a digital transformation initiative and need to analyze current business processes before redesigning them.

## Current Process
**Process Name**: {{PROCESS_NAME}}
**Business Unit**: {{BUSINESS_UNIT}}
**Current State Description**: {{CURRENT_STATE}}
**Pain Points**: {{PAIN_POINTS}}
**Stakeholders**: {{STAKEHOLDERS}}
**Volume / Scale**: {{VOLUME}} (transactions per day/week/month)
**Current Tools**: {{CURRENT_TOOLS}} (spreadsheets, legacy apps, manual steps)

## Constraints
**Budget**: {{BUDGET}}
**Timeline**: {{TIMELINE}}
**Regulatory**: {{REGULATORY_REQUIREMENTS}}
**Organizational**: {{ORG_CONSTRAINTS}}

## Deliverables

### 1. As-Is Process Map

For each step:
| Step | Actor | Action | Duration | Tool | Pain Points |
|------|-------|--------|----------|------|-------------|
| 1 | ... | ... | ... | ... | ... |

### 2. Bottleneck & Waste Analysis

| Issue Type | Location | Impact | Root Cause |
|-----------|----------|--------|------------|
| Manual handoff | Step 3->4 | 2 day delay | No integration |
| Data re-entry | Step 5 | Error-prone | Siloed systems |
| Approval bottleneck | Step 7 | 3 day wait | Single approver |

### 3. Automation Opportunity Assessment

| Opportunity | Type | Effort | Impact | Priority |
|------------|------|--------|--------|----------|
| ... | RPA / API / AI | S/M/L | High/Med/Low | P1/P2/P3 |
```

---

## Phase 2: To-Be Process Design

### Transformation Design Prompt

```markdown
# Digital Transformation: To-Be Design

## Context
Redesign the business process using modern technology.

## Current Process Summary
{{AS_IS_SUMMARY}}

## Transformation Goals
{{TRANSFORMATION_GOALS}}

## Available Technologies
{{AVAILABLE_TECH}} (cloud platform, AI services, integration tools, etc.)

## Design the Modernized Process

### 1. To-Be Process Map

Design the new process flow with technology solutions at each step.

### 2. Technology Mapping

| Process Step | Technology Solution | Service/Product | Integration |
|-------------|-------------------|-----------------|-------------|
| Digital intake | Web portal + API | Custom app | REST API |
| Auto-classification | ML model | Azure AI / AWS Comprehend | SDK |
| Processing | Workflow engine | Logic Apps / Step Functions | Events |
| Notification | Event-driven messaging | Service Bus / SNS | Pub/Sub |
| Dashboard | Real-time analytics | Power BI / QuickSight | Data pipeline |

### 3. Integration Architecture

Define how the new system connects with existing systems:
- System A <-> New Platform: {{INTEGRATION_METHOD}}
- System B <-> New Platform: {{INTEGRATION_METHOD}}
- External partners: {{EXTERNAL_INTEGRATION}}

### 4. AI/ML Opportunities

| Use Case | AI Capability | Training Data | Expected Accuracy | Business Impact |
|----------|--------------|---------------|-------------------|-----------------|
| ... | Classification / Prediction / NLP / Vision | ... | ... | ... |
```

---

## Phase 3: Implementation Roadmap

### Roadmap Prompt

```markdown
# Digital Transformation: Implementation Roadmap

## Context
Create a phased implementation plan for the digital transformation.

## Transformation Scope
{{TRANSFORMATION_SCOPE}}

## Phases

### Phase 1: Foundation (Month 1-2)
**Goal**: Establish technical foundation
- Cloud environment setup
- CI/CD pipeline
- Security baseline
- Core API framework
- Integration middleware

**Success Criteria**: Infrastructure provisioned, first API deployed

### Phase 2: Core Digitization (Month 3-5)
**Goal**: Replace manual processes with digital workflows
- Digital intake forms
- Workflow engine
- Basic automation rules
- Notification system
- User authentication

**Success Criteria**: 50% of manual steps automated

### Phase 3: Intelligence (Month 6-8)
**Goal**: Add AI/ML capabilities
- Model training on historical data
- Auto-classification deployment
- Predictive analytics
- Smart routing

**Success Criteria**: AI-driven decisions for {{AI_TARGET_PERCENTAGE}}% of cases

### Phase 4: Optimization (Month 9-12)
**Goal**: Refine, scale, and optimize
- Performance tuning
- Model retraining
- User experience improvements
- Advanced analytics dashboards
- Full legacy decommission

**Success Criteria**: Full process on new platform, {{TARGET_IMPROVEMENT}} improvement in KPIs

## Change Management

### Communication Plan
| Audience | Message | Channel | Frequency |
|----------|---------|---------|-----------|
| Executive sponsors | Progress & ROI | Monthly report | Monthly |
| End users | Training & adoption | Workshops + email | Bi-weekly |
| IT team | Technical updates | Stand-ups + wiki | Weekly |

### Training Plan
| Role | Training | Duration | Materials |
|------|----------|----------|-----------|
| ... | ... | ... | ... |

## Success Metrics (KPIs)

| KPI | Current | Target | Measurement Method |
|-----|---------|--------|--------------------|
| Processing time | {{CURRENT_TIME}} | {{TARGET_TIME}} | System telemetry |
| Error rate | {{CURRENT_ERROR_RATE}} | {{TARGET_ERROR_RATE}} | Quality audits |
| Cost per transaction | {{CURRENT_COST}} | {{TARGET_COST}} | Finance reports |
| User satisfaction | {{CURRENT_SAT}} | {{TARGET_SAT}} | NPS survey |
| Automation rate | 0% | {{TARGET_AUTOMATION}}% | Workflow metrics |
```

---

## Guardrails

- Always map current process before designing the new one
- Involve actual process users (not just managers) in discovery
- Plan for parallel running of old and new systems during transition
- Data migration and historical data preservation are non-negotiable
- Regulatory compliance must be validated at each phase
- AI/ML models require explainability for business-critical decisions
- Include rollback plans at each phase boundary
- Measure and compare KPIs before and after transformation
