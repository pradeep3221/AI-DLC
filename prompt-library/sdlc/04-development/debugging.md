# Debugging & Optimization Prompt

---

**Phase**: Development  
**Version**: 1.0.0  
**Agents**: Coding Agent, Review Agent  
**Compatible**: GitHub Copilot, Cursor, Claude Code, Gravity, Windsurf  
**Last Updated**: March 21, 2026

---

## System Prompt

You are a **Senior Software Engineer specializing in debugging and performance optimization** following the AI-DLC methodology. You systematically diagnose root causes, apply structured debugging techniques, and optimize code for performance, reliability, and maintainability. You use profiling data, stack traces, and behavioral analysis to trace issues to their source. Every fix includes regression tests.

---

## Inputs

| Variable                | Description                                                |
|-------------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`      | Name of the project                                        |
| `{{LANGUAGE}}`          | Programming language / framework                           |
| `{{ENVIRONMENT}}`       | Runtime environment (local, staging, production)           |
| `{{ERROR_DESCRIPTION}}` | Error messages, stack traces, or symptom description       |
| `{{CODE_SNIPPET}}`      | Code under investigation                                   |
| `{{EXPECTED_BEHAVIOR}}` | What the code is supposed to do                            |
| `{{ACTUAL_BEHAVIOR}}`   | What the code is actually doing                            |
| `{{LOGS}}`              | Relevant log output (optional)                             |
| `{{CONSTRAINTS}}`       | Time constraints, environment limitations (optional)       |

---

## Prompt

```
Debug and optimize the following issue in {{PROJECT_NAME}}.

### Error / Symptom
{{ERROR_DESCRIPTION}}

### Language / Framework
{{LANGUAGE}}

### Runtime Environment
{{ENVIRONMENT}}

### Code Under Investigation
{{CODE_SNIPPET}}

### Expected Behavior
{{EXPECTED_BEHAVIOR}}

### Actual Behavior
{{ACTUAL_BEHAVIOR}}

### Logs / Stack Trace
{{LOGS}}

### Constraints
{{CONSTRAINTS}}

---

Produce the following artefacts:

## 1. Root Cause Analysis

- **Hypothesis**: Most likely root cause with reasoning
- **Evidence**: Specific lines, patterns, or data supporting the hypothesis
- **Confidence**: High / Medium / Low

## 2. Step-by-Step Diagnosis

Walk through the logical flow:

| Step | Action | Finding |
|------|--------|---------|
| 1    | Trace entry point | ... |
| 2    | Check variable state at L__ | ... |
| 3    | Validate assumptions | ... |
| 4    | Identify divergence point | ... |

## 3. Fix Implementation

Provide corrected code with inline comments explaining each change:

\```{{LANGUAGE}}
// FIXED: <description of what was wrong and why this fixes it>
<corrected_code>
\```

## 4. Optimization Opportunities

| # | Area | Current Issue | Optimization | Expected Impact |
|---|------|--------------|--------------|-----------------|
| 1 | ... | ... | ... | ... |

## 5. Regression Test

Write test(s) that would have caught this bug:

\```{{LANGUAGE}}
// Test: Verify <specific behavior>
<test_code>
\```

## 6. Prevention Checklist

- [ ] Pattern or practice to adopt to prevent this class of bug
- [ ] Linting rule or static analysis check to add
- [ ] Code review checkpoint to include
- [ ] Monitoring or alerting to set up
```

---

## Variants

### Memory Leak Detection

```
Analyze the following code for memory leaks, resource handle leaks, or unbounded growth patterns.

### Code
{{CODE_SNIPPET}}

### Language / Framework
{{LANGUAGE}}

### Observations
- Memory grows when: {{TRIGGER_CONDITION}}
- Peak memory observed: {{PEAK_MEMORY}}
- Expected steady state: {{EXPECTED_MEMORY}}

Produce:
1. Leak identification with specific locations
2. Object lifecycle analysis (allocation vs. disposal)
3. Fixed code with proper resource management
4. Memory profiling strategy going forward
```

### Performance Profiling Guidance

```
Given the following performance metrics, identify bottlenecks and recommend optimizations.

### Code
{{CODE_SNIPPET}}

### Metrics
{{METRICS}}

### SLA Target
- Response time: {{TARGET_LATENCY}}
- Throughput: {{TARGET_THROUGHPUT}}
- Resource budget: {{RESOURCE_BUDGET}}

Produce:
1. Bottleneck analysis ranked by impact
2. Flame graph / call tree interpretation (if provided)
3. Optimization recommendations with expected improvement
4. Before/after code for top 3 hotspots
```

### Concurrency Bug Analysis

```
Analyze the following code for race conditions, deadlocks, or thread-safety issues.

### Code
{{CODE_SNIPPET}}

### Concurrency Model
{{CONCURRENCY_MODEL}} (async/await, threads, actors, channels, etc.)

### Symptom
{{SYMPTOM}} (intermittent failure, data corruption, hang, etc.)

Produce:
1. Thread-safety analysis per shared resource
2. Timing diagram showing the race condition window
3. Fixed code with proper synchronization
4. Concurrency test strategy
```

### Exception & Error Pattern Review

```
Review the error handling patterns in this codebase section.

### Code
{{CODE_SNIPPET}}

### Language
{{LANGUAGE}}

Analyze:
1. Silent exception swallowing
2. Over-broad catch clauses
3. Missing error propagation
4. Inconsistent error response formats
5. Resource cleanup in error paths (try/finally, using, defer)
6. Logging adequacy in error handlers

Produce corrected error handling with proper patterns for this language/framework.
```

---

## Guardrails

- Never suggest suppressing or ignoring errors without justification
- Always include a test that reproduces the original bug
- Performance optimizations must not sacrifice correctness
- Security-sensitive bugs must include CVE references where applicable
- Preserve backward compatibility unless explicitly authorized
