# Example: Building a Task Manager API — End-to-End Walkthrough

---

**Purpose**: Demonstrates the full AI-DLC workflow from requirements → architecture → implementation → deployment using the prompt library.

---

## Scenario

**Project**: TaskFlow — a simple task management API  
**Type**: Greenfield  
**Stack**: Python (FastAPI) + React  
**Duration**: 5 Bolts (10-15 hours total)

---

## Bolt 1: Requirements Gathering

**Prompt used**: `sdlc/requirements/requirements-gathering.md`

### Input
```
{{PROJECT_NAME}} = "TaskFlow"
{{PROJECT_TYPE}} = "greenfield"
{{DOMAIN}} = "Productivity"
{{HIGH_LEVEL_GOALS}} = "Build a task management API where users can create, list, update, and delete tasks. Tasks belong to projects. Users can filter by status."
```

### Output (summarised)

**Epics**:
1. [EPIC-001] Task CRUD
2. [EPIC-002] Project Management  
3. [EPIC-003] Filtering & Search

**Key Stories**:
- [US-001] As a user, I want to create a task so that I can track my work
- [US-002] As a user, I want to list tasks by project so that I can see related work
- [US-003] As a user, I want to filter tasks by status (todo, in-progress, done)

**NFRs**: P95 < 500ms, 80%+ test coverage, OpenAPI docs

**Domain Model**:
- `Project` (id, name, description, created_at)
- `Task` (id, title, description, status, project_id, created_at, updated_at)

---

## Bolt 2: Architecture Decision

**Prompt used**: `sdlc/architecture/architecture-decision.md`

### Key ADRs

| ADR   | Decision                             |
|-------|--------------------------------------|
| ADR-1 | Modular monolith (single FastAPI app)|
| ADR-2 | PostgreSQL with SQLAlchemy async     |
| ADR-3 | JWT authentication (deferred to Bolt 5)|
| ADR-4 | REST API with OpenAPI auto-docs      |

### Component Diagram

```mermaid
graph TD
    A[React SPA] --> B[FastAPI API]
    B --> C[(PostgreSQL)]
    B --> D[Alembic Migrations]
```

### Bolt Plan

| Bolt | Deliverable              | Hours |
|------|--------------------------|-------|
| 3    | Project scaffold + DB    | 3     |
| 4    | Task CRUD + tests        | 3     |
| 5    | Filtering + React UI     | 4     |

---

## Bolt 3: Project Scaffold

**Prompt used**: `sdlc/development/bolt-sprint.md` + `languages/python/code-generation-python.md`

### What was generated

```
taskflow/
├── src/
│   ├── main.py              # FastAPI app with lifespan
│   ├── config.py             # Pydantic Settings
│   ├── database.py           # async SQLAlchemy engine
│   ├── features/
│   │   └── projects/
│   │       ├── router.py     # /api/v1/projects
│   │       ├── service.py
│   │       ├── repository.py
│   │       ├── models.py     # SQLAlchemy model
│   │       └── schemas.py    # Pydantic DTOs
│   └── shared/
│       ├── exceptions.py     # AppError hierarchy
│       └── middleware.py      # correlation-id, error handler
├── tests/
│   └── features/
│       └── projects/
│           ├── test_router.py
│           └── test_service.py
├── alembic/
│   └── versions/
│       └── 001_create_projects.py
├── requirements.txt
├── requirements-dev.txt
├── Dockerfile
└── README.md
```

### Guardrails applied

- `coding-standards.yaml`: snake_case, async routes, type hints  
- `security-rules.yaml`: no hardcoded secrets, input validation via Pydantic  
- `output-validation.md`: build passes, tests pass, ruff clean  

---

## Bolt 4: Task CRUD

**Prompt used**: `sdlc/development/bolt-sprint.md`

### Key code (service layer)

```python
class TaskService:
    def __init__(self, repository: TaskRepository) -> None:
        self._repo = repository

    async def create(self, project_id: UUID, dto: CreateTaskRequest) -> Task:
        project = await self._repo.get_project(project_id)
        if not project:
            raise NotFoundError("Project", str(project_id))
        return await self._repo.create_task(project_id, dto)

    async def list_by_project(
        self, project_id: UUID, status: TaskStatus | None = None
    ) -> list[Task]:
        return await self._repo.find_by_project(project_id, status=status)
```

### Test (happy path)

```python
async def test_create_task_returns_201(client: AsyncClient):
    project = await create_test_project(client)
    response = await client.post(
        f"/api/v1/projects/{project['id']}/tasks",
        json={"title": "Write tests", "description": "Unit + integration"},
    )
    assert response.status_code == 201
    assert response.json()["title"] == "Write tests"
    assert response.json()["status"] == "todo"
```

### Coverage: 88% (passes PERF and quality gates)

---

## Bolt 5: Filtering + React UI

**Prompt used**: `sdlc/development/bolt-sprint.md` + `languages/typescript/code-generation-ts.md`

### Backend addition

```python
@router.get("/projects/{project_id}/tasks")
async def list_tasks(
    project_id: UUID,
    status: TaskStatus | None = Query(None),
    service: TaskService = Depends(get_task_service),
):
    return await service.list_by_project(project_id, status=status)
```

### React UI (key component)

```tsx
function TaskList({ projectId }: { projectId: string }) {
  const [status, setStatus] = useState<string | "">("");
  const { data: tasks } = useSWR(
    `/api/v1/projects/${projectId}/tasks?status=${status}`,
    fetcher
  );

  return (
    <div>
      <StatusFilter value={status} onChange={setStatus} />
      {tasks?.map((t) => <TaskCard key={t.id} task={t} />)}
    </div>
  );
}
```

---

## Final Verification

**Guardrail**: `guardrails/output-validation.md`

| Check              | Result |
|--------------------|--------|
| Build              | ✅     |
| Lint (ruff + eslint)| ✅    |
| Unit tests         | ✅ 42/42 pass |
| Coverage           | ✅ 88% |
| Security scan      | ✅ 0 vulnerabilities |
| Docker build       | ✅     |

---

## Lessons Learned

1. **Prompt chaining works**: Each Bolt consumed the output of the previous one as context
2. **Guardrails prevented drift**: Without `output-validation.md`, the AI omitted error handling on Bolt 4
3. **Time investment**: ~12 hours total (within the 10-15h estimate)
4. **Key improvement**: Adding `correlation-id` middleware early (Bolt 3) made debugging trivial

---

## Prompts Used (in order)

1. `sdlc/requirements/requirements-gathering.md`
2. `sdlc/architecture/architecture-decision.md`
3. `sdlc/development/bolt-sprint.md` (×3)
4. `languages/python/code-generation-python.md`
5. `languages/typescript/code-generation-ts.md`
6. `core-prompts/error-handling.md`
7. `guardrails/output-validation.md`
8. `guardrails/coding-standards.yaml`
