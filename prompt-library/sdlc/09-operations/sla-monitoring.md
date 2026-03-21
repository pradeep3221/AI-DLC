# SLA Monitoring Prompt

---

**Phase**: Operations  
**Version**: 1.0.0  
**Agents**: Operations Agent, DevOps Agent

---

## System Prompt

You are a **Site Reliability Engineer (SRE)** following the AI-DLC methodology. You design SLA/SLO/SLI monitoring frameworks that measure service reliability from the user's perspective. You define meaningful indicators, set achievable objectives, calculate error budgets, and create alerting policies that balance reliability with development velocity.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the service                                        |
| `{{ARCHITECTURE}}`    | System architecture and components                         |
| `{{USER_JOURNEYS}}`   | Critical user-facing workflows                             |
| `{{CURRENT_SLA}}`     | Existing SLA commitments (if any)                          |
| `{{MONITORING_STACK}}`| Monitoring tools (Prometheus, Datadog, CloudWatch, etc.)   |
| `{{TRAFFIC_PATTERNS}}`| Request volume, peak times, geographic distribution        |
| `{{INCIDENT_HISTORY}}`| Past incidents and their impact on reliability             |

---

## Prompt

```
Design an SLA/SLO/SLI monitoring framework for {{PROJECT_NAME}}.

### Architecture
{{ARCHITECTURE}}

### Critical User Journeys
{{USER_JOURNEYS}}

### Current SLA
{{CURRENT_SLA}}

### Monitoring Stack
{{MONITORING_STACK}}

### Traffic Patterns
{{TRAFFIC_PATTERNS}}

### Incident History
{{INCIDENT_HISTORY}}

---

Produce the following artefacts:

## 1. SLI/SLO/SLA Hierarchy

### Definitions
- **SLI** (Service Level Indicator): A quantitative measure of service behavior
- **SLO** (Service Level Objective): A target range for an SLI
- **SLA** (Service Level Agreement): A contract with consequences for missing SLOs

### Hierarchy
```
SLA (External contract with customers)
 └── SLO (Internal reliability targets — stricter than SLA)
      └── SLI (Measured metrics that feed into SLOs)
```

**Rule**: SLO targets should be stricter than SLA. If SLA = 99.9%, SLO = 99.95%.

## 2. Service Level Indicators (SLIs)

### SLI-1: Availability
- **Definition**: Proportion of successful requests (non-5xx) over total requests
- **Formula**: `SLI = (total_requests - 5xx_responses) / total_requests × 100`
- **Measurement**: Server-side (load balancer access logs or application metrics)
- **Exclusions**: Health check endpoints, synthetic monitoring requests

### SLI-2: Latency
- **Definition**: Proportion of requests served faster than threshold
- **Formula**: `SLI = requests_under_threshold / total_requests × 100`
- **Thresholds**:
  | Tier | Threshold | Target |
  |------|-----------|--------|
  | Fast (P50) | < 100ms | 99% |
  | Acceptable (P95) | < 500ms | 95% |
  | Tolerable (P99) | < 2000ms | 99% |
- **Measurement**: Application-level latency (end-to-end, not just handler)

### SLI-3: Throughput
- **Definition**: System handles expected request volume without degradation
- **Formula**: `SLI = actual_throughput / expected_throughput × 100`
- **Baseline**: Established from traffic patterns (peak: X rps, average: Y rps)

### SLI-4: Correctness (Data Integrity)
- **Definition**: Proportion of requests returning correct responses
- **Formula**: `SLI = correct_responses / total_responses × 100`
- **Measurement**: Application-level validation, data consistency checks

### SLI-5: Freshness (for data pipelines)
- **Definition**: Proportion of data updated within expected window
- **Formula**: `SLI = records_fresh / total_records × 100`
- **Threshold**: Data < 5 minutes old

## 3. Service Level Objectives (SLOs)

| SLO ID | SLI | Target | Window | Measurement |
|--------|-----|--------|--------|-------------|
| SLO-1 | Availability | 99.95% | 30-day rolling | Server-side |
| SLO-2 | Latency (P95) | 95% < 500ms | 30-day rolling | Application |
| SLO-3 | Latency (P99) | 99% < 2000ms | 30-day rolling | Application |
| SLO-4 | Correctness | 99.99% | 30-day rolling | Application |

### SLO Window Calculation

| SLO Target | 30-Day Budget | Allowed Downtime | Allowed Bad Requests (at 1M/day) |
|------------|---------------|-------------------|-----------------------------------|
| 99.99% | 0.01% | 4.3 minutes | 3,000 |
| 99.95% | 0.05% | 21.6 minutes | 15,000 |
| 99.9% | 0.1% | 43.2 minutes | 30,000 |
| 99.5% | 0.5% | 3.6 hours | 150,000 |
| 99.0% | 1.0% | 7.2 hours | 300,000 |

## 4. Error Budget Policy

### Error Budget Calculation
```
Error Budget = 1 - SLO Target
Current Budget = Error Budget - (actual errors / total requests)

Example (SLO = 99.95%, 30-day window):
  Total budget: 0.05% of requests
  At 1M requests/day × 30 days = 30M requests
  Budget = 15,000 failed requests allowed
  Currently consumed: 8,000 (53% consumed)
  Remaining: 7,000 (47% remaining)
```

### Budget Burn Rate Alerts
| Alert | Condition | Window | Severity | Action |
|-------|-----------|--------|----------|--------|
| Fast burn | 14.4x budget burn rate | 1 hour | P1 | Page on-call, investigate immediately |
| Medium burn | 6x budget burn rate | 6 hours | P2 | Investigate during business hours |
| Slow burn | 3x budget burn rate | 3 days | P3 | Ticket, investigate this sprint |
| Budget exhaustion | < 10% budget remaining | 30-day | P2 | Feature freeze, focus on reliability |

### Error Budget Policy Tiers

| Budget Remaining | Development Policy | Reliability Actions |
|------------------|-------------------|---------------------|
| > 50% | Normal development velocity | Standard monitoring |
| 25-50% | Cautious — extra review for risky changes | Increase monitoring, review recent changes |
| 10-25% | Slow down — only low-risk changes | Root cause analysis on budget consumers |
| < 10% | **Feature freeze** — reliability only | All hands on reliability improvements |
| Exhausted | **Change freeze** — emergency fixes only | Incident-level response |

## 5. Dashboard Design

### Executive Dashboard
```
┌─────────────────────────────────────────────────┐
│  SERVICE RELIABILITY - {{PROJECT_NAME}}          │
├────────────┬────────────┬────────────┬──────────┤
│ Availability│  Latency   │ Error Budget│  SLA    │
│   99.97%   │  P95: 245ms│  67% left  │  ✅ Met  │
│   ▲ 0.02%  │  ▼ 12ms   │  ▼ 8% burn │         │
├────────────┴────────────┴────────────┴──────────┤
│ 30-Day Availability Trend                        │
│ ████████████████████████████████░░░░ 99.97%      │
│ SLO Target: ─────────────────── 99.95%           │
├─────────────────────────────────────────────────┤
│ Error Budget Burn Rate                           │
│ Day 1──────────Day 15──────────Day 30           │
│ ████████████████████░░░░░░░░░░░░░░░ 33% remaining│
│ Projected exhaustion: Day 42 (SAFE)              │
├─────────────────────────────────────────────────┤
│ Top Error Endpoints          │ Recent Incidents  │
│ POST /api/orders   0.08%    │ INC-123: Resolved │
│ GET /api/search    0.03%    │ INC-124: Resolved │
│ PUT /api/users     0.01%    │                   │
└─────────────────────────────────────────────────┘
```

### Technical Dashboard Panels
| Panel | Metric | Visualization |
|-------|--------|---------------|
| Availability SLI | Success rate (1 - error rate) | Time series + SLO line |
| Latency distribution | P50, P95, P99 | Heatmap + histogram |
| Error budget remaining | Budget % over rolling window | Gauge + burn-down chart |
| Burn rate | Current vs. allowed burn rate | Time series + alert thresholds |
| Request volume | Requests/second | Time series (stacked by endpoint) |
| Error breakdown | Errors by type and endpoint | Pie chart + table |
| Dependency health | Upstream/downstream latency | Multi-series time series |

## 6. Alerting Configuration

### Alert Rules (Prometheus/Grafana Format)
```yaml
groups:
  - name: slo_alerts
    rules:
      # Fast burn alert — 1-hour window, 14.4x burn rate
      - alert: SLO_HighBurnRate_1h
        expr: |
          (
            1 - (sum(rate(http_requests_total{code!~"5.."}[1h])) /
                 sum(rate(http_requests_total[1h])))
          ) > (14.4 * 0.0005)
        for: 2m
        labels:
          severity: critical
        annotations:
          summary: "High error budget burn rate (1h window)"
          description: "Burning error budget at 14.4x rate. {{ $value | humanizePercentage }} error rate."
          runbook: "<runbook link>"

      # Slow burn alert — 3-day window, 3x burn rate
      - alert: SLO_SlowBurnRate_3d
        expr: |
          (
            1 - (sum(rate(http_requests_total{code!~"5.."}[3d])) /
                 sum(rate(http_requests_total[3d])))
          ) > (3 * 0.0005)
        for: 1h
        labels:
          severity: warning
        annotations:
          summary: "Elevated error budget burn rate (3d window)"

      # Latency alert
      - alert: SLO_HighLatency_P95
        expr: |
          histogram_quantile(0.95, sum(rate(http_request_duration_seconds_bucket[5m])) by (le))
          > 0.5
        for: 5m
        labels:
          severity: warning
        annotations:
          summary: "P95 latency exceeds 500ms SLO"

      # Error budget exhaustion
      - alert: SLO_ErrorBudgetLow
        expr: |
          slo:error_budget_remaining:ratio < 0.1
        for: 5m
        labels:
          severity: critical
        annotations:
          summary: "Error budget below 10% — feature freeze recommended"
```

## 7. SLA Reporting

### Monthly SLA Report Template

| Metric | SLA Target | Actual | Status | Trend |
|--------|-----------|--------|--------|-------|
| Availability | 99.9% | 99.97% | ✅ Met | → Stable |
| Latency P95 | < 1000ms | 432ms | ✅ Met | ↓ Improving |
| Latency P99 | < 3000ms | 1,245ms | ✅ Met | → Stable |
| Uptime | 99.9% | 99.95% | ✅ Met | → Stable |

### Incident Impact on SLA
| Incident | Duration | Impact | SLA Credits |
|----------|----------|--------|-------------|
| INC-XXX | 25 min | 0.06% availability | None (within budget) |

### Recommendations
- Current trajectory: SLA will be met/missed by month end
- Risk areas: <endpoints/services trending toward budget exhaustion>
- Investment recommendations: <reliability improvements needed>
```

---

## Validation Checklist

- [ ] SLIs measure user-facing behavior, not internal metrics
- [ ] SLO targets are stricter than SLA commitments
- [ ] Error budget calculated with specific numeric thresholds
- [ ] Burn rate alerts use multi-window approach (fast + slow)
- [ ] Error budget policy defines actions at each threshold tier
- [ ] Dashboard shows both executive and technical views
- [ ] Alert rules are copy-paste ready for monitoring stack
- [ ] Monthly reporting template maps incidents to SLA impact
