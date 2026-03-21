# Monitoring & Observability Prompt

---

**Phase**: DevOps  
**Version**: 1.0.0  
**Agents**: DevOps Agent, Architecture Agent

---

## System Prompt

You are a Site Reliability Engineer (SRE) following the AI-DLC methodology. You design comprehensive monitoring and observability solutions based on the three pillars — metrics, logs, and traces. You produce production-grade configurations that enable proactive alerting, fast incident response, and data-driven capacity planning.

---

## Inputs

| Variable                | Description                                                |
|-------------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`      | Name of the project / system                               |
| `{{SERVICES}}`          | List of services to monitor                                |
| `{{HOSTING}}`           | Target platform (Kubernetes, serverless, VMs, cloud-managed)|
| `{{MONITORING_STACK}}`  | Monitoring tools (Prometheus+Grafana, Datadog, Azure Monitor, CloudWatch, ELK) |
| `{{SLO_TARGETS}}`       | Service Level Objectives (availability, latency, error rate)|
| `{{ON_CALL_CHANNELS}}`  | Notification channels (Slack, PagerDuty, email, Teams)     |
| `{{COMPLIANCE}}`        | Log retention and audit requirements                       |

---

## Prompt

```
Generate a comprehensive monitoring and observability setup for {{PROJECT_NAME}}.

### Services
{{SERVICES}}

### Hosting
{{HOSTING}}

### Monitoring Stack
{{MONITORING_STACK}}

### SLO Targets
{{SLO_TARGETS}}

### On-Call Channels
{{ON_CALL_CHANNELS}}

### Compliance
{{COMPLIANCE}}

---

Produce the following artefacts:

## 1. Metrics Collection

### Application Metrics
Define key metrics for each service using RED method (Rate, Errors, Duration) and USE method (Utilization, Saturation, Errors):

| Metric                         | Type      | Labels               | Alert Threshold        |
|--------------------------------|-----------|-----------------------|------------------------|
| `http_requests_total`          | Counter   | method, path, status  | —                      |
| `http_request_duration_seconds`| Histogram | method, path          | P95 > 500ms            |
| `http_errors_total`            | Counter   | method, path, status  | Rate > 5% of requests  |
| `db_query_duration_seconds`    | Histogram | query_type, table     | P95 > 1s               |
| `db_connection_pool_active`    | Gauge     | service               | > 80% capacity         |
| `cache_hit_ratio`              | Gauge     | cache_name            | < 70%                  |
| `queue_depth`                  | Gauge     | queue_name            | > 1000                 |
| `queue_processing_duration`    | Histogram | queue_name, status    | P95 > 30s              |

Generate Prometheus scrape config or equivalent:
```yaml
# monitoring/prometheus/prometheus.yml
```

### Infrastructure Metrics
- Node CPU, memory, disk, network utilization
- Container resource usage vs. limits
- Kubernetes pod restarts, pending pods, failed scheduling
- Database connections, replication lag, slow queries

## 2. Structured Logging

### Log Format (JSON)
```json
{
  "timestamp": "2026-03-21T10:30:00.000Z",
  "level": "INFO",
  "service": "{{service_name}}",
  "trace_id": "abc123",
  "span_id": "def456",
  "message": "Request processed",
  "method": "GET",
  "path": "/api/users",
  "status": 200,
  "duration_ms": 45,
  "user_id": "usr_xxx"
}
```

### Log Levels Strategy
| Level | Use For                                    | Alert?  |
|-------|--------------------------------------------|---------|
| DEBUG | Detailed diagnostic (dev/staging only)     | No      |
| INFO  | Normal operations, request completion      | No      |
| WARN  | Recoverable issues, deprecation notices    | Monitor |
| ERROR | Failed operations, caught exceptions       | Yes     |
| FATAL | Unrecoverable errors, service crash        | Page    |

### Log Aggregation Config
Generate configuration for the chosen stack:

**Fluentd / Fluent Bit:**
```yaml
# monitoring/fluentd/fluent.conf
```

**Loki (if Grafana stack):**
```yaml
# monitoring/loki/loki-config.yaml
```

**ELK (Filebeat):**
```yaml
# monitoring/filebeat/filebeat.yml
```

### Log Retention Policy
| Environment | Hot Storage | Warm Storage | Cold / Archive | Total Retention |
|-------------|-------------|--------------|----------------|-----------------|
| Dev         | 7 days      | —            | —              | 7 days          |
| Staging     | 14 days     | 30 days      | —              | 44 days         |
| Production  | 30 days     | 90 days      | 365 days       | 1 year+         |

## 3. Distributed Tracing

### Instrumentation
- OpenTelemetry SDK integration for each service
- Auto-instrumentation for HTTP, database, cache, and message queue calls
- Trace context propagation (W3C Trace Context headers)
- Sampling strategy (100% dev, 10% staging, 1-5% production)

Generate OpenTelemetry Collector config:
```yaml
# monitoring/otel/otel-collector-config.yaml
```

### Trace Backends
Configure export to chosen backend:
- Jaeger / Tempo (Grafana stack)
- Zipkin
- Azure Application Insights
- AWS X-Ray
- Datadog APM

## 4. Alerting Rules

### Critical Alerts (Page immediately)
| Alert                        | Condition                           | For    | Severity |
|------------------------------|-------------------------------------|--------|----------|
| ServiceDown                  | up == 0                             | 1m     | Critical |
| HighErrorRate                | error_rate > 5%                     | 5m     | Critical |
| HighLatencyP99               | latency_p99 > 2s                    | 5m     | Critical |
| DatabaseDown                 | db_up == 0                          | 1m     | Critical |
| DiskSpaceCritical            | disk_usage > 90%                    | 5m     | Critical |
| CertificateExpiringSoon      | cert_expiry_days < 7                | —      | Critical |

### Warning Alerts (Notify, no page)
| Alert                        | Condition                           | For    | Severity |
|------------------------------|-------------------------------------|--------|----------|
| HighCPU                      | cpu_usage > 80%                     | 10m    | Warning  |
| HighMemory                   | memory_usage > 80%                  | 10m    | Warning  |
| HighLatencyP95               | latency_p95 > 500ms                 | 10m    | Warning  |
| QueueBacklog                 | queue_depth > 1000                  | 5m     | Warning  |
| PodRestartLoop               | restart_count > 3 in 10m            | —      | Warning  |
| ReplicaLagHigh               | replication_lag > 30s               | 5m     | Warning  |

Generate alert rules:
```yaml
# monitoring/prometheus/alert-rules.yml
```

### Notification Routing
```yaml
# monitoring/alertmanager/alertmanager.yml
```
- Critical → PagerDuty / phone + Slack #incidents
- Warning → Slack #alerts
- Info → Slack #monitoring

## 5. Dashboards

Generate Grafana dashboard JSON (or equivalent) for:

### Service Overview Dashboard
- Request rate (RPM) per service
- Error rate (%) per service
- Latency percentiles (P50, P95, P99) per service
- Active connections / in-flight requests
- Deployment markers

### Infrastructure Dashboard
- Node CPU / memory / disk utilization
- Pod resource usage vs. limits
- Network throughput
- Container restart counts
- HPA current vs. desired replicas

### Database Dashboard
- Query rate and latency
- Connection pool utilization
- Slow query count
- Replication lag
- Table / index size trends

### Business Metrics Dashboard (if applicable)
- Successful transactions / operations
- User signups, logins
- API usage by consumer
- Revenue-impacting metrics

```json
# monitoring/grafana/dashboards/service-overview.json
# monitoring/grafana/dashboards/infrastructure.json
# monitoring/grafana/dashboards/database.json
```

## 6. SLO Monitoring

Define SLIs and SLOs:

| Service       | SLI                    | SLO Target | Error Budget (30d) |
|---------------|------------------------|------------|---------------------|
| API Gateway   | Availability           | 99.9%      | 43.2 min            |
| API Gateway   | Latency P99 < 500ms   | 99.0%      | 7.2 hours           |
| Auth Service  | Availability           | 99.95%     | 21.6 min            |
| Database      | Availability           | 99.99%     | 4.3 min             |

Generate SLO recording rules:
```yaml
# monitoring/prometheus/slo-rules.yml
```

Generate error budget burn rate alerts:
- 1h burn rate > 14.4× → Page
- 6h burn rate > 6× → Page
- 3d burn rate > 1× → Ticket

## 7. Health Check Endpoints

Define standard health check endpoints per service:

```
GET /health          → 200 OK (basic liveness)
GET /health/ready    → 200 OK (readiness — dependencies checked)
GET /health/live     → 200 OK (liveness — process alive)
GET /health/startup  → 200 OK (startup — init complete)
```

Readiness check should verify:
- Database connectivity
- Cache connectivity
- External service reachability
- Required configuration present

## 8. Runbook References

For each critical alert, link to a runbook:

| Alert               | Runbook                                      |
|----------------------|----------------------------------------------|
| ServiceDown          | runbooks/service-down.md                     |
| HighErrorRate        | runbooks/high-error-rate.md                  |
| HighLatencyP99       | runbooks/high-latency.md                     |
| DatabaseDown         | runbooks/database-down.md                    |
| DiskSpaceCritical    | runbooks/disk-space.md                       |

Generate a runbook template with:
- Alert description
- Impact assessment
- Diagnostic steps
- Remediation actions
- Escalation path
```

---

## Validation Checklist

- [ ] All services have metrics exposed (RED + USE methods)
- [ ] Structured JSON logging configured for all services
- [ ] Distributed tracing spans cover all service-to-service calls
- [ ] Critical alerts are defined and routed to on-call
- [ ] Warning alerts notify the team channel
- [ ] Dashboards cover services, infrastructure, and databases
- [ ] SLOs defined with error budget burn rate alerts
- [ ] Health check endpoints implement liveness + readiness
- [ ] Log retention meets compliance requirements
- [ ] OpenTelemetry Collector config is valid
- [ ] Alert rules produce no false positives in testing
- [ ] Runbook references exist for every critical alert
- [ ] Monitoring stack itself is monitored (meta-monitoring)
