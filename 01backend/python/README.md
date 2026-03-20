# Python Backend Projects

## Overview
This directory contains Python backend projects under the AI-DLC framework. Projects are organized by type: Greenfield, Legacy Modernization, Digital Transformation, and Cloud Migration.

## Project Types

### 1. Greenfield / New Development
**Location**: `greenfield/`

Building Python applications from scratch:
- Modern Python best practices (Python 3.11+)
- Type hints and strict typing
- Async/await patterns
- Comprehensive testing
- Clean code principles
- API-first design

**Common Use Cases:**
- RESTful APIs
- Microservices
- Data processing pipelines
- Real-time applications

**Tech Stack Recommendations:**
- Framework: FastAPI or Django
- Python: 3.11+
- Testing: pytest with fixtures
- API Docs: OpenAPI/Swagger
- Package Management: Poetry or pip-tools
- Async: asyncio, aiohttp
- Database: SQLAlchemy ORM

---

### 2. Legacy Modernization & Maintenance
**Location**: `legacy-modernization/`

Incrementally improving existing Python systems:
- Modernizing to Python 3.11+
- Adding type hints to legacy code
- Refactoring to clean code
- Performance optimization
- Reducing technical debt
- Improving test coverage

**Common Use Cases:**
- Python 2 to Python 3 migration
- Upgrading frameworks (Django 1.x → 4.x, etc.)
- Adding async support
- Improving API design

**Considerations:**
- Backward compatibility
- Gradual typing adoption
- Incremental testing strategies
- Performance during modernization

---

### 3. Digital Transformation Projects
**Location**: `digital-transformation/`

Enabling new business capabilities with Python:
- Process automation using Python
- Advanced data processing
- Real-time analytics pipelines
- Integration platforms
- Workflow orchestration
- AI/ML model serving

**Common Use Cases:**
- Scheduled batch processing
- Real-time data pipelines
- Machine learning model APIs
- Business automation workflows
- PDF/document processing

**Tech Stack Recommendations:**
- Task queues: Celery, RQ
- Workflow: Apache Airflow, Prefect
- ML: FastAPI + scikit-learn/TensorFlow
- Data: Pandas, Polars, DuckDB
- Streaming: Kafka, RabbitMQ

---

### 4. Cloud Migration & Optimization
**Location**: `cloud-migration/`

Moving Python applications to cloud platforms:
- Containerization with Docker
- Serverless patterns (AWS Lambda, Azure Functions)
- Cloud-native architecture
- Auto-scaling configuration
- Cost optimization
- Infrastructure as Code

**Common Use Cases:**
- On-premises to AWS/Azure/GCP migration
- Monolith to microservices
- Performance optimization for cloud
- Serverless function implementation

**Tech Stack:**
- Containers: Docker, Kubernetes
- Cloud: AWS, Azure, GCP
- IaC: Terraform, CloudFormation, Bicep
- Monitoring: CloudWatch, Application Insights

---

## Getting Started

### For New Projects (Greenfield)

1. **Navigate** to `greenfield/` folder
2. **Follow** the project-specific README
3. **Initialize** with Python virtual environment
4. **Start** with a Mob Elaboration session

```bash
cd greenfield
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate
pip install -r requirements.txt
```

---

## Python AI-DLC Best Practices

### Code Standards
- **Type Hints**: Full type annotations (mypy strict mode)
- **Style**: PEP 8 with Black formatter
- **Linting**: Ruff for fast linting
- **Import Organization**: isort for import sorting
- **Documentation**: Docstrings with type info

### Testing Strategy
- **Unit Tests**: Core logic and functions, 80%+ coverage
- **Integration Tests**: Database and API interactions
- **End-to-End Tests**: Full workflows
- **Performance Tests**: Critical paths
- **async Testing**: Proper async/await testing with pytest-asyncio

### Architecture Patterns
- **Repository Pattern**: Data access abstraction
- **Service Layer**: Business logic separation
- **Dependency Injection**: Manual or using libraries
- **Async-first**: asyncio for I/O operations
- **Type Safety**: Strict mypy configuration

---

## Folder Structure Template

```
backend/python/[project-type]/[project-name]/
├── src/
│   ├── [project_name]/
│   │   ├── api/                        # API endpoints/routes
│   │   │   ├── v1/
│   │   │   │   ├── endpoints/
│   │   │   │   └── dependencies.py
│   │   │   └── __init__.py
│   │   ├── core/                       # Core configuration
│   │   │   ├── config.py
│   │   │   ├── constants.py
│   │   │   └── exceptions.py
│   │   ├── database/                   # Database setup
│   │   │   ├── models.py
│   │   │   ├── database.py
│   │   │   └── schemas.py
│   │   ├── services/                   # Business logic
│   │   │   ├── __init__.py
│   │   │   └── [domain]_service.py
│   │   ├── repositories/               # Data access
│   │   │   ├── __init__.py
│   │   │   └── [domain]_repository.py
│   │   ├── utils/                      # Utilities
│   │   │   ├── __init__.py
│   │   │   └── helpers.py
│   │   ├── main.py                     # App entry point
│   │   └── __init__.py
│   └── __init__.py
├── tests/
│   ├── unit/
│   │   ├── test_services/
│   │   └── test_utils/
│   ├── integration/
│   │   └── test_api/
│   ├── fixtures/
│   │   └── conftest.py
│   └── __init__.py
├── docs/
│   ├── architecture.md
│   ├── database.md
│   └── api.md
├── Dockerfile
├── docker-compose.yml
├── requirements.txt
├── pyproject.toml                      # Modern Python project metadata
├── poetry.lock                         # If using Poetry
├── mypy.ini                            # Type checking config
├── pytest.ini                          # Testing config
├── .env.example
├── README.md
└── .gitignore
```

---

## Development Workflow

### Create a New Feature

1. **Create models** in `database/models.py` with SQLAlchemy
2. **Create schemas** for validation and serialization
3. **Create repository** for data access
4. **Create service** for business logic
5. **Create endpoint** in API layer
6. **Write tests** for all layers

Example flow:
```python
# models.py
class Feature(Base):
    __tablename__ = "features"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]

# schemas.py
from pydantic import BaseModel
class FeatureCreate(BaseModel):
    name: str

# repository.py
class FeatureRepository:
    async def create(self, db: Session, feature: FeatureCreate) -> Feature:
        db_feature = Feature(**feature.dict())
        db.add(db_feature)
        await db.commit()
        return db_feature

# service.py
class FeatureService:
    def __init__(self, repo: FeatureRepository):
        self.repo = repo
    
    async def create_feature(self, feature: FeatureCreate) -> Feature:
        return await self.repo.create(feature)

# endpoints.py
@router.post("/features")
async def create_feature(feature: FeatureCreate, service: FeatureService = Depends()) -> Feature:
    return await service.create_feature(feature)
```

### Code Style
- **Type Hints**: All functions and variables
- **Naming**: `snake_case` for functions/variables, `PascalCase` for classes
- **Docstrings**: Google or NumPy style
- **Async**: Use async for I/O operations

---

## Testing

### Unit Tests with pytest
**Location**: `tests/unit/`

```python
@pytest.mark.asyncio
async def test_create_feature():
    # Arrange
    feature_data = {"name": "Test Feature"}
    
    # Act
    feature = await service.create_feature(FeatureCreate(**feature_data))
    
    # Assert
    assert feature.name == "Test Feature"
    assert feature.id is not None
```

### Integration Tests
**Location**: `tests/integration/`

Test actual API endpoints with test database.

### Test Coverage
- Target: 80%+ coverage
- Run: `pytest --cov=src tests/`

---

## API Standards

### FastAPI Example
```python
from fastapi import FastAPI, Depends
from sqlalchemy.ext.asyncio import AsyncSession

app = FastAPI(title="My Project", version="1.0.0")

@app.get("/api/v1/features/{feature_id}")
async def get_feature(
    feature_id: int,
    db: AsyncSession = Depends(get_db)
) -> FeatureResponse:
    feature = await FeatureRepository(db).get_by_id(feature_id)
    return feature

@app.post("/api/v1/features", status_code=201)
async def create_feature(
    feature: FeatureCreate,
    db: AsyncSession = Depends(get_db)
) -> FeatureResponse:
    return await FeatureService(FeatureRepository(db)).create(feature)
```

---

## Database

### SQLAlchemy with Async
```python
from sqlalchemy.ext.asyncio import create_async_engine, AsyncSession
from sqlalchemy.orm import declarative_base, sessionmaker

engine = create_async_engine(
    "postgresql+asyncpg://user:pass@localhost/db",
    echo=True,
    future=True
)

async_session = sessionmaker(engine, class_=AsyncSession, expire_on_commit=False)

async def get_db() -> AsyncSession:
    async with async_session() as session:
        yield session
```

### Migrations with Alembic
```bash
alembic init alembic
alembic revision --autogenerate -m "Initial migration"
alembic upgrade head
```

---

## Async/Await Patterns

### Async Dependencies
```python
async def get_db_service() -> DatabaseService:
    service = DatabaseService()
    await service.initialize()
    try:
        yield service
    finally:
        await service.close()
```

### Async Context Managers
```python
class DatabaseConnection:
    async def __aenter__(self):
        await self.connect()
        return self
    
    async def __aexit__(self, exc_type, exc_val, exc_tb):
        await self.close()
```

---

## Performance

### Targets
- API response time: < 200ms
- Database query time: < 100ms
- Throughput: 1000+ requests/second

### Optimization
- Connection pooling (SQLAlchemy pool_size)
- Query optimization with select() and joinedload()
- Async operations throughout
- Caching with Redis
- Compression (gzip)

---

## Deployment

### Docker
```dockerfile
FROM python:3.11-slim

WORKDIR /app

COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

COPY src/ .

CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8000"]
```

### Environment Variables
- `DATABASE_URL`: Database connection string
- `ENVIRONMENT`: development/staging/production
- `LOG_LEVEL`: Logging level
- `SECRET_KEY`: Application secret

---

## Tools & Technologies

| Purpose | Tool | Version |
|---------|------|---------|
| **Framework** | FastAPI or Django | Latest |
| **Python** | Python | 3.11+ |
| **Testing** | pytest | Latest |
| **Async** | asyncio | Built-in |
| **ORM** | SQLAlchemy | 2.0+ |
| **Validation** | Pydantic | v2 |
| **Type Checking** | mypy | Latest |
| **Linting** | Ruff | Latest |
| **Formatting** | Black | Latest |
| **Package Manager** | Poetry | Latest |

---

## Type Checking

### mypy Configuration
```ini
[mypy]
python_version = 3.11
warn_return_any = True
warn_unused_configs = True
disallow_untyped_defs = True
disallow_incomplete_defs = True
check_untyped_defs = True
```

### Using with FastAPI
```python
from typing import Annotated
from fastapi import Depends, FastAPI

app = FastAPI()

async def get_db() -> AsyncSession:
    async with async_session() as session:
        yield session

@app.get("/features/{feature_id}")
async def get_feature(
    feature_id: Annotated[int, Path(gt=0)],
    db: Annotated[AsyncSession, Depends(get_db)]
) -> FeatureResponse:
    ...
```

---

## Security

### CORS Configuration
```python
from fastapi.middleware.cors import CORSMiddleware

app.add_middleware(
    CORSMiddleware,
    allow_origins=config.CORS_ORIGINS,
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)
```

### Authentication
```python
from fastapi.security import HTTPBearer, HTTPAuthCredentials

security = HTTPBearer()

@app.get("/secure-endpoint")
async def secure_endpoint(credentials: HTTPAuthCredentials = Depends(security)):
    token = credentials.credentials
    # Validate token
    return {"status": "ok"}
```

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and commit
3. Run tests: `pytest`
4. Type check: `mypy src/`
5. Format: `black src/ tests/`
6. Lint: `ruff check src/ tests/`
7. Push and create PR
8. Address feedback and merge

### Code Review Checklist
See [Code Review Checklist](../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Database Connection Issues
- Verify connection string in environment
- Check database is running
- For async: ensure using `postgresql+asyncpg://` not `postgresql://`

### Type Checking Fails
```bash
# Update type stubs
mypy --install-types

# Or configure in mypy.ini
[[mypy]
warn_incomplete_stub = False
```

### Async Issues
- Always use `async def` and `await` consistently
- Don't mix sync and async operations
- Use `asyncio.run()` only for the entry point

---

## Resources

- [Python Documentation](https://docs.python.org/3/)
- [FastAPI Documentation](https://fastapi.tiangolo.com/)
- [SQLAlchemy 2.0](https://docs.sqlalchemy.org/2.0/)
- [Pydantic v2](https://docs.pydantic.dev/latest/)
- [pytest Documentation](https://docs.pytest.org/)
- [mypy Documentation](https://mypy.readthedocs.io/)

---

## Quick Links

- [Mob Elaboration Template](../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../templates/bolt-sprint-template.md)
- [Framework Principles](../../docs/framework/ai-dlc-principles.md)

---

**Ready to start?** Choose your project type above and create your first Python backend project!
