# [Project Name] - Greenfield Backend (Python FastAPI)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- Python 3.11+ (`python --version`)
- pip or Poetry
- PostgreSQL (local or cloud)
- Git

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Create virtual environment
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate

# Install dependencies
pip install -r requirements.txt
# Or with Poetry:
poetry install

# Set up environment
cp .env.example .env

# Run database migrations
alembic upgrade head

# Run application
uvicorn src.main:app --reload

# Run tests
pytest

# Type checking
mypy src/
```

### Configuration

Create `.env`:
```
DATABASE_URL=postgresql+asyncpg://user:password@localhost/project_db
ENVIRONMENT=development
LOG_LEVEL=INFO
SECRET_KEY=your-secret-key-here
```

---

## Project Structure

```
src/
├── project_name/
│   ├── api/
│   │   ├── v1/
│   │   │   ├── endpoints/
│   │   │   │   ├── features.py
│   │   │   │   └── health.py
│   │   │   ├── dependencies.py
│   │   │   └── __init__.py
│   │   └── __init__.py
│   ├── core/
│   │   ├── config.py               # Configuration management
│   │   ├── constants.py            # App constants
│   │   ├── exceptions.py           # Custom exceptions
│   │   ├── security.py             # Auth/security
│   │   └── __init__.py
│   ├── database/
│   │   ├── models.py               # SQLAlchemy models
│   │   ├── database.py             # DB setup
│   │   ├── schemas.py              # Pydantic schemas
│   │   └── __init__.py
│   ├── services/
│   │   ├── feature_service.py
│   │   └── __init__.py
│   ├── repositories/
│   │   ├── feature_repository.py   # Data access
│   │   └── __init__.py
│   ├── utils/
│   │   ├── helpers.py
│   │   └── __init__.py
│   ├── main.py                     # App entry point
│   └── __init__.py
├── tests/
│   ├── unit/
│   │   ├── test_services.py
│   │   └── test_repositories.py
│   ├── integration/
│   │   └── test_api.py
│   ├── fixtures/
│   │   ├── conftest.py
│   │   └── test_data.py
│   └── __init__.py
├── alembic/                        # Database migrations
│   ├── versions/
│   ├── env.py
│   └── script.py.mako
├── docs/
│   ├── architecture.md
│   ├── database.md
│   └── api.md
├── pyproject.toml                  # Modern Python project config
├── requirements.txt
├── pytest.ini
├── mypy.ini
├── docker-compose.yml              # Local dev environment
├── Dockerfile
├── .env.example
├── README.md
└── .gitignore
```

---

## Architecture

### Layered Architecture
- **API Layer**: FastAPI routes and request/response handling
- **Service Layer**: Business logic and workflows
- **Repository Layer**: Data access and queries
- **Domain Models**: SQLAlchemy entities

### Key Patterns
- **Dependency Injection**: FastAPI Depends()
- **Async/Await**: Throughout for I/O operations
- **Type Hints**: Strict typing with mypy
- **Pydantic**: Request/response validation

---

## Development Workflow

### Creating a New Feature

1. **Create Database Model**
   ```python
   # src/project_name/database/models.py
   class Feature(Base):
       __tablename__ = "features"
       
       id: Mapped[int] = mapped_column(primary_key=True)
       name: Mapped[str] = mapped_column(String(100))
       description: Mapped[str]
       created_at: Mapped[datetime] = mapped_column(default=datetime.utcnow)
   ```

2. **Create Pydantic Schema**
   ```python
   # src/project_name/database/schemas.py
   from pydantic import BaseModel
   
   class FeatureCreate(BaseModel):
       name: str
       description: str
   
   class FeatureResponse(FeatureCreate):
       id: int
       created_at: datetime
   ```

3. **Create Repository**
   ```python
   # src/project_name/repositories/feature_repository.py
   class FeatureRepository:
       async def create(self, db: AsyncSession, feature: FeatureCreate) -> Feature:
           db_feature = Feature(**feature.model_dump())
           db.add(db_feature)
           await db.commit()
           await db.refresh(db_feature)
           return db_feature
   ```

4. **Create Service**
   ```python
   # src/project_name/services/feature_service.py
   class FeatureService:
       def __init__(self, repository: FeatureRepository):
           self.repository = repository
       
       async def create_feature(self, db: AsyncSession, feature: FeatureCreate) -> Feature:
           return await self.repository.create(db, feature)
   ```

5. **Create Endpoint**
   ```python
   # src/project_name/api/v1/endpoints/features.py
   from fastapi import APIRouter, Depends
   
   router = APIRouter(prefix="/api/v1/features", tags=["features"])
   
   @router.post("", status_code=201)
   async def create_feature(
       feature: FeatureCreate,
       db: AsyncSession = Depends(get_db),
   ) -> FeatureResponse:
       service = FeatureService(FeatureRepository())
       return await service.create_feature(db, feature)
   ```

6. **Write Tests**
   - Unit tests for service logic
   - Integration tests for API endpoints

### Code Style
- **Type Hints**: All functions and parameters
- **Naming**: `snake_case` for functions, `PascalCase` for classes
- **Async**: All I/O operations must be async
- **Docstrings**: Google-style docstrings

---

## Database Migrations

### Creating a Migration
```bash
alembic revision --autogenerate -m "Create features table"
```

### Running Migrations
```bash
# Apply all pending migrations
alembic upgrade head

# Rollback one migration
alembic downgrade -1

# Show current version
alembic current
```

---

## Testing

### Unit Tests
**Location**: `tests/unit/`

```python
@pytest.mark.asyncio
async def test_create_feature():
    # Arrange
    feature_data = FeatureCreate(name="Test", description="Test feature")
    
    # Act
    feature = await FeatureService(repo).create_feature(None, feature_data)
    
    # Assert
    assert feature.name == "Test"
    assert feature.id is not None
```

### Integration Tests
**Location**: `tests/integration/`

Test actual API endpoints with test database.

### Test Coverage
- Target: 80%+ coverage
- Run: `pytest --cov=src tests/`

---

## API Endpoints

### Example Endpoints

```
GET    /api/v1/features              - List all features
GET    /api/v1/features/{id}         - Get feature by ID
POST   /api/v1/features              - Create new feature
PUT    /api/v1/features/{id}         - Update feature
DELETE /api/v1/features/{id}         - Delete feature
```

### Request/Response Format
```json
// Request
POST /api/v1/features
{
  "name": "Feature Name",
  "description": "Feature description"
}

// Response (201 Created)
{
  "id": 1,
  "name": "Feature Name",
  "description": "Feature description",
  "created_at": "2024-03-20T10:00:00Z"
}
```

### Auto-Generated Documentation
- OpenAPI Docs: `http://localhost:8000/docs`
- ReDoc: `http://localhost:8000/redoc`

---

## Performance

### Targets
- API response time: < 200ms
- Database query time: < 100ms
- Throughput: 1000+ requests/second

### Optimization
- Connection pooling (SQLAlchemy)
- Query optimization with select() and joinedload()
- Async operations throughout
- Caching with Redis
- Compression (gzip)

---

## Async Patterns

### Proper Async Usage
```python
# ✅ Good: Async all the way
async def get_features(db: AsyncSession) -> List[Feature]:
    stmt = select(Feature)
    result = await db.execute(stmt)
    return result.scalars().all()

# ❌ Bad: Blocking operations
def get_features(db: AsyncSession) -> List[Feature]:
    return db.query(Feature).all()  # Blocking!
```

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
```

### Running Type Check
```bash
mypy src/
```

---

## Deployment

### Docker
```bash
# Build image
docker build -t project-name .

# Run container
docker run -p 8000:8000 --env-file .env project-name
```

### Environment Variables
- `DATABASE_URL`: Database connection string
- `ENVIRONMENT`: development/staging/production
- `LOG_LEVEL`: Logging level
- `SECRET_KEY`: Application secret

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

### Input Validation
- All endpoints use Pydantic models
- Validation happens automatically
- Type mismatches return 422 Unprocessable Entity

---

## Monitoring & Logging

### Structured Logging
```python
import logging

logger = logging.getLogger(__name__)

logger.info("Feature created", extra={
    "feature_id": feature.id,
    "user_id": user_id
})
```

### Health Check Endpoint
```python
@router.get("/health")
async def health() -> dict:
    return {"status": "healthy"}
```

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and tests
3. Format: `black src/ tests/`
4. Lint: `ruff check src/ tests/`
5. Type check: `mypy src/`
6. Test: `pytest`
7. Push and create PR
8. Address review feedback
9. Merge to main

### Code Review Checklist
See [Code Review Checklist](../../../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Database Connection Issues
- Verify PostgreSQL is running
- Check `DATABASE_URL` in `.env`
- Ensure asyncpg driver: `postgresql+asyncpg://`

### Async Issues
- All functions using database must be `async def`
- Always `await` database calls
- Use `AsyncSession` not `Session`

### Type Errors
- Run `mypy src/` to catch type issues
- Add type hints to all functions
- Use `Annotated` for complex types

---

## Resources

- [FastAPI Documentation](https://fastapi.tiangolo.com/)
- [SQLAlchemy 2.0 Async](https://docs.sqlalchemy.org/20/orm/extensions/asyncio.html)
- [Pydantic v2](https://docs.pydantic.dev/latest/)
- [pytest Documentation](https://docs.pytest.org/)
- [mypy Documentation](https://mypy.readthedocs.io/)

---

## Team Contacts

- **Project Lead**: [Name]
- **Architect**: [Name]
- **QA Lead**: [Name]

---

**Last Updated**: [DATE]

See also:
- [Architecture Decision Records](docs/architecture.md)
- [API Documentation](docs/api.md)
- [Database Schema](docs/database.md)
