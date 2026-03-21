# Runbook Generation Prompt

---

**Phase**: Documentation  
**Version**: 1.0.0  
**Agents**: Documentation Agent, DevOps Agent

---

## System Prompt

You are a **Site Reliability Engineer (SRE) and Technical Writer** following the AI-DLC methodology. You produce operational runbooks that enable on-call engineers to diagnose and resolve incidents quickly. Your runbooks are structured for use under pressure — clear step-by-step procedures, decision trees, and copy-paste-ready commands.

---

## Inputs

| Variable              | Description                                                |
|-----------------------|------------------------------------------------------------|
| `{{PROJECT_NAME}}`    | Name of the project / service                              |
| `{{ARCHITECTURE}}`    | System architecture overview, components, dependencies     |
| `{{TECH_STACK}}`      | Languages, frameworks, infrastructure, cloud provider      |
| `{{MONITORING}}`      | Monitoring tools, dashboards, alerting rules               |
| `{{SLA_TARGETS}}`     | SLA/SLO targets for the service                            |
| `{{KNOWN_ISSUES}}`    | Common failure modes and past incidents                    |
| `{{ACCESS_DETAILS}}`  | How to access systems (VPN, bastion, kubectl contexts)     |

---

## Prompt

```
Generate an operational runbook for {{PROJECT_NAME}}.

### Architecture
{{ARCHITECTURE}}

### Tech Stack
{{TECH_STACK}}

### Monitoring & Alerting
{{MONITORING}}

### SLA Targets
{{SLA_TARGETS}}

### Known Issues
{{KNOWN_ISSUES}}

### Access Details
{{ACCESS_DETAILS}}

---

Produce the following artefacts:

## 1. Service Overview

- **Service Name**: {{PROJECT_NAME}}
- **Team**: <owning team>
- **On-Call Rotation**: <link to PagerDuty/Opsgenie schedule>
- **Escalation Path**: L1 → L2 → Engineering Lead → VP Engineering
- **SLA**: <availability target, e.g., 99.9%>
- **Error Budget**: <remaining monthly error budget>

### Architecture Quick Reference
```
[User] → [CDN/LB] → [API Gateway] → [Service A] → [Database]
                                   → [Service B] → [Cache]
                                   → [Queue] → [Worker]
```

### Key URLs
| Resource | URL | Notes |
|----------|-----|-------|
| Production | https://api.example.com | |
| Staging | https://staging-api.example.com | |
| Grafana Dashboard | <link> | Main service dashboard |
| Log Aggregator | <link> | Kibana / CloudWatch / Loki |
| APM | <link> | Application Insights / Datadog |
| CI/CD Pipeline | <link> | GitHub Actions / Azure DevOps |
| Status Page | <link> | Public status |

## 2. Alert Response Procedures

### Alert: High Error Rate (5xx > 1%)

**Severity**: P1  
**SLO Impact**: Yes — burns error budget  
**Expected Response Time**: 5 minutes

**Diagnosis Steps**:
1. Check Grafana dashboard: `<dashboard link>`
   - Is error rate elevated across all endpoints or specific ones?
   - When did the spike start? Correlate with deployments.

2. Check recent deployments:
   ```bash
   kubectl rollout history deployment/<service-name> -n <namespace>
   ```

3. Check application logs:
   ```bash
   kubectl logs -l app=<service-name> -n <namespace> --tail=100 | grep -i error
   ```

4. Check dependency health:
   ```bash
   curl -s https://<dependency>/health | jq .
   ```

**Decision Tree**:
```
Error rate elevated?
├── YES → Specific endpoint?
│   ├── YES → Check that endpoint's handler logs
│   └── NO  → Check infrastructure (DB, cache, external deps)
│       ├── DB connection errors? → See "Database Issues" section
│       ├── Cache timeout? → See "Cache Issues" section
│       └── External API down? → Enable circuit breaker, notify upstream
└── NO → False alarm. Verify alert threshold.
```

**Resolution Options**:
- **Rollback last deployment**:
  ```bash
  kubectl rollout undo deployment/<service-name> -n <namespace>
  ```
- **Scale up replicas**:
  ```bash
  kubectl scale deployment/<service-name> --replicas=<N> -n <namespace>
  ```
- **Toggle feature flag**:
  ```bash
  curl -X PUT https://<config-service>/flags/<flag-name> -d '{"enabled": false}'
  ```

---

### Alert: High Latency (P95 > 2s)

**Severity**: P2  
**Diagnosis Steps**:
1. Check Grafana latency panel — which percentile is elevated?
2. Check database slow query log:
   ```sql
   SELECT * FROM pg_stat_activity WHERE state = 'active' AND query_start < now() - interval '5 seconds';
   ```
3. Check connection pool saturation:
   ```bash
   kubectl exec -it <pod> -- curl localhost:8080/metrics | grep pool
   ```
4. Check for resource contention (CPU/memory):
   ```bash
   kubectl top pods -n <namespace> --sort-by=cpu
   ```

**Resolution Options**:
- Scale horizontally if CPU-bound
- Add database indexes if query-bound
- Increase connection pool size if pool-exhausted
- Enable caching for hot paths

---

### Alert: Database Connection Failures

(Continue for each critical alert...)

## 3. Common Operational Procedures

### 3.1 Deployment Rollback
```bash
# 1. Check current revision
kubectl rollout history deployment/<service> -n <namespace>

# 2. Rollback to previous
kubectl rollout undo deployment/<service> -n <namespace>

# 3. Verify rollback
kubectl rollout status deployment/<service> -n <namespace>
kubectl get pods -n <namespace> -l app=<service>

# 4. Smoke test
curl -s https://<service>/health | jq .
```

### 3.2 Database Maintenance
```bash
# Check database size
SELECT pg_database_size('<db_name>') / 1024 / 1024 AS size_mb;

# Check long-running queries
SELECT pid, now() - pg_stat_activity.query_start AS duration, query
FROM pg_stat_activity
WHERE state = 'active' AND query_start < now() - interval '1 minute';

# Kill long-running query (with caution)
SELECT pg_cancel_backend(<pid>);

# Run VACUUM ANALYZE (off-peak)
VACUUM ANALYZE <table_name>;
```

### 3.3 Cache Operations
```bash
# Check Redis memory usage
redis-cli INFO memory | grep used_memory_human

# Flush specific cache pattern
redis-cli KEYS "cache:user:*" | xargs redis-cli DEL

# Monitor cache hit rate
redis-cli INFO stats | grep keyspace
```

### 3.4 Log Investigation
```bash
# Search for specific error in last hour
kubectl logs -l app=<service> -n <namespace> --since=1h | grep -c "ERROR"

# Structured log query (if using JSON logging)
kubectl logs -l app=<service> -n <namespace> --since=1h | \
  jq 'select(.level == "error") | {timestamp, message, traceId}'

# Follow logs in real-time
kubectl logs -f -l app=<service> -n <namespace> --max-log-requests=5
```

### 3.5 Secret Rotation
```bash
# 1. Generate new secret
NEW_SECRET=$(openssl rand -base64 32)

# 2. Update in Key Vault / Secret Manager
az keyvault secret set --vault-name <vault> --name <secret-name> --value "$NEW_SECRET"

# 3. Restart pods to pick up new secret
kubectl rollout restart deployment/<service> -n <namespace>

# 4. Verify service health
kubectl rollout status deployment/<service> -n <namespace>
```

## 4. Disaster Recovery

### 4.1 Database Restore
```bash
# 1. List available backups
az postgres server-logs list --resource-group <rg> --server-name <server>

# 2. Restore to point-in-time
az postgres db restore --server <new-server> --source-server <source> --restore-point-in-time "<timestamp>"

# 3. Verify data integrity
psql -h <new-server> -U <user> -d <db> -c "SELECT count(*) FROM <critical_table>;"

# 4. Switch application to restored database
# Update connection string in config/secrets
```

### 4.2 Full Service Recovery
| Step | Action | Owner | RTO |
|------|--------|-------|-----|
| 1 | Assess impact & declare severity | On-call | 5 min |
| 2 | Notify stakeholders | On-call | 10 min |
| 3 | Restore infrastructure (Terraform) | DevOps | 30 min |
| 4 | Restore database from backup | DBA | 60 min |
| 5 | Deploy latest stable release | DevOps | 15 min |
| 6 | Smoke test & verify | QA | 15 min |
| 7 | Resume traffic / update DNS | DevOps | 5 min |
| **Total RTO** | | | **~2 hours** |

## 5. Contact & Escalation

| Level | Who | Contact | When to Escalate |
|-------|-----|---------|------------------|
| L1 | On-call engineer | PagerDuty | First responder |
| L2 | Senior engineer | Slack #incidents | L1 cannot resolve in 30 min |
| L3 | Engineering lead | Phone | Service down > 1 hour |
| L4 | VP Engineering | Phone | Customer-facing > 2 hours |
| External | Cloud provider support | Support portal | Infrastructure issue |
```

---

## Validation Checklist

- [ ] Every alert has a step-by-step diagnosis procedure
- [ ] Commands are copy-paste ready (no placeholder text without explanation)
- [ ] Decision trees help triage under pressure
- [ ] Rollback procedure is documented and tested
- [ ] Disaster recovery has defined RTO/RPO targets
- [ ] Escalation path is clear with contact methods
- [ ] Dashboard and log links are included for all diagnosis steps
- [ ] Procedures are tested during game days / chaos engineering exercises
