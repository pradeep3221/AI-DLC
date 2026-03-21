# Orchestration Workflows for AI-DLC

**Version**: 1.0.0  
**Status**: Production-Ready  
**Updated**: March 21, 2026

---

## Overview

Orchestration workflows define multi-step prompt sequences that automate complex development tasks. Each workflow:

1. **Decomposes** a large task into smaller steps
2. **Chains** outputs of one step to inputs of the next
3. **Validates** outputs before proceeding
4. **Adapts** workflows based on project context

---

## Supported Workflows

### 1. Greenfield Development Workflow
**Use for**: New projects from scratch  
**Duration**: 1-2 weeks  
**Agents**: Planner → Architect → Developer → Tester → DevOps

### 2. Legacy Modernization Workflow
**Use for**: Refactoring/upgrading existing systems  
**Duration**: 2-8 weeks  
**Agents**: Analyzer → Architect → Developer → Tester → DevOps

### 3. Cloud Migration Workflow
**Use for**: Moving on-premises to cloud  
**Duration**: 4-12 weeks  
**Agents**: Assessor → Planner → Developer → DevOps

### 4. Digital Transformation Workflow
**Use for**: Business capability redesign  
**Duration**: 8-16 weeks  
**Agents**: Strategist → Architect → Developer → DevOps

---

## Workflow Definition Format (YAML)

```yaml
id: "workflow-id"
name: "Workflow Name"
description: "What this workflow does"
version: "1.0.0"
agents: ["agent1", "agent2", "agent3"]
estimated_duration: "1-2 weeks"

steps:
  1_analysis:
    name: "Analysis Phase"
    agent: "analyzer"
    prompts:
      - id: "prompt-1"
        path: "path/to/prompt.yaml"
        inputs: { param: "value" }
        required: true
    outputs:
      - analysis_report
      - risk_assessment
    conditions:
      - must_complete: ["prompt-1"]
    next_step: "2_planning"

  2_planning:
    name: "Planning Phase"
    agent: "planner"
    depends_on: ["1_analysis"]
    prompts:
      - id: "prompt-2"
        path: "path/to/prompt.yaml"
        inputs:
          analysis: "{{steps.1_analysis.output.analysis_report}}"
    outputs:
      - project_plan
      - resource_estimate
    next_step: "3_implementation"
```

---

## How Workflows Execute

```
START
  ↓
Step 1: Load context (codebase, requirements)
  ↓
Step 2: Execute first prompt with Prompt Engine
  ↓
Step 3: Validate output quality
  ↓
Step 4: Feed output to next step as input
  ↓
Step 5: Repeat until completion
  ↓
DELIVER: Consolidated results
```

---

## Variable Substitution

Workflows support dynamic variable injection:

```yaml
steps:
  generate_code:
    prompts:
      - path: "languages/dotnet/code-generation-dotnet.yaml"
        inputs:
          language: "{{project.language}}"           # From project context
          framework: "{{project.framework}}"         # From project context
          entity: "{{current_entity}}"               # From loop iteration
          analysis: "{{steps.1_analysis.output}}"    # From previous step
```

---

## Return to Library Navigation

For detailed workflow configurations, see:

- **Phase-Specific**: `orchestration/workflows/[phase]/`
- **Project-Type Specific**: `orchestration/workflows/[type]/`
- **Execution Guide**: `WORKFLOW-EXECUTION-GUIDE.md`
- **Framework Details**: `WORKFLOW-FRAMEWORK.md`

---

## Key Benefits

✅ **Automation**: Multi-step processes run without manual intervention  
✅ **Consistency**: Every project uses same workflow patterns  
✅ **Traceability**: Each step logged and auditable  
✅ **Parallelization**: Independent steps run simultaneously  
✅ **Adaptability**: Conditional logic based on results  
✅ **Learning**: Collect metrics to improve workflows
