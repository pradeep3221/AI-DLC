# Project Type Decision Matrix

Use this matrix to help teams select the correct project type for their engagement.

## Decision Flowchart

```
START
  │
  ├─ Is there an existing system? ─── NO ──→ greenfield
  │         │
  │        YES
  │         │
  ├─ Is it moving to the cloud as-is? ─── YES ──→ cloud-migration
  │         │
  │        NO
  │         │
  ├─ Is the goal to rewrite/refactor the monolith? ─── YES ──→ legacy-modernization
  │         │
  │        NO
  │         │
  ├─ Is it about new digital channels/processes? ─── YES ──→ digital-transformation
  │         │
  │        NO
  │         │
  ├─ Is it connecting multiple systems? ─── YES ──→ api-integration
  │         │
  │        NO
  │         │
  └─ Pick by primary workload:
       ├─ ML models / AI features ─────────→ ai-ml
       ├─ Data pipelines / analytics ──────→ data-platform
       ├─ Real-time events / streaming ────→ event-driven
       ├─ Device telemetry ────────────────→ iot
       ├─ Multi-tenant product ────────────→ saas-product
       ├─ Many small services ─────────────→ microservices
       └─ Power Platform / Dynamics ───────→ low-code-extension
```

## Comparison Matrix

| Criteria                        | greenfield | cloud-migration | ai-ml | microservices | legacy-mod | digital-tx | api-int | data-plat | event-driven | iot | saas | low-code |
|---------------------------------|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| New codebase                    | ✅ | ⬜ | ✅ | ✅ | ⬜ | ⬜ | ✅ | ✅ | ✅ | ✅ | ✅ | ⬜ |
| Existing system involved        | ⬜ | ✅ | ⬜ | ⬜ | ✅ | ✅ | ✅ | ⬜ | ⬜ | ⬜ | ⬜ | ✅ |
| IaC required                    | ⬜ | ✅ | ⬜ | ✅ | ⬜ | ⬜ | ⬜ | ✅ | ⬜ | ✅ | ✅ | ⬜ |
| ML/AI workloads                 | ⬜ | ⬜ | ✅ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ |
| Multi-service deployment        | ⬜ | ⬜ | ⬜ | ✅ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ |
| Data-intensive                  | ⬜ | ⬜ | ✅ | ⬜ | ⬜ | ⬜ | ⬜ | ✅ | ✅ | ✅ | ⬜ | ⬜ |
| Multi-tenant                    | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ⬜ | ✅ | ⬜ |
| Typical team size               | 3–8 | 4–10 | 3–6 | 6–20 | 5–12 | 5–15 | 3–6 | 4–8 | 4–8 | 4–10 | 5–12 | 2–5 |
| Avg. engagement length (weeks)  | 8–16 | 12–24 | 8–16 | 16–32 | 16–32 | 12–24 | 6–12 | 10–20 | 8–16 | 12–24 | 16–32 | 4–8 |

## Combining Project Types

Some engagements span multiple types. Common combinations:

| Primary Type         | Often Combined With       | Example Scenario |
|----------------------|---------------------------|------------------|
| cloud-migration      | microservices             | Re-platform a monolith into containerized services |
| ai-ml                | data-platform             | Build ML pipelines on top of a data lake |
| digital-transformation | api-integration          | New customer portal integrating legacy ERP |
| legacy-modernization | event-driven              | Replace batch jobs with event-driven processing |
| saas-product         | microservices             | Multi-tenant app with independently scaled services |
| iot                  | event-driven              | Device telemetry flowing through streaming pipelines |

When combining types, scaffold the **primary** type first, then incorporate patterns
from the secondary type's starter needs into the project.
