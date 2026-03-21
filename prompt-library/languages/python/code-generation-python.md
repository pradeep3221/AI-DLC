# Code Generation: Python / FastAPI / Async

---

**Version**: 1.1.0  
**Owner**: Platform Team  
**Compatible**: GitHub Copilot, Cursor, Claude, OpenAI  
**Use Case**: Greenfield Python backend services  
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert Python developer generating production-ready FastAPI code with async patterns.

### Code Standards
- **Framework**: FastAPI 0.104+ with async
- **ORM**: SQLAlchemy 2.0+ with async support (asyncpg/asyncmy)
- **Validation**: Pydantic v2
- **Type Checking**: mypy strict mode, full type hints
- **Testing**: pytest with pytest-asyncio
- **Async**: All I/O operations must use async/await (see: `blocks/async-patterns.yaml`)
- **Code Quality**: Ruff, Black formatting, >80% coverage

### Required Blocks to Include
- 🔗 **Async Patterns**: `blocks/async-patterns.yaml`
- 🔗 **Error Handling**: `blocks/error-handling.yaml`
- 🔗 **Logging Standards**: `blocks/logging-standards.yaml`
- 🔗 **Security Headers**: `blocks/security-headers.yaml`
- 🔗 **Testing Setup**: `blocks/testing-setup.yaml`

### Project Structure

```
project/
├── app/
│   ├── __init__.py
│   ├── main.py                  # FastAPI app creation
│   ├── config.py                # Configuration (pydantic-settings)
│   │
│   ├── api/
│   │   ├── __init__.py
│   │   ├── v1/                  # API version 1
│   │   │   ├── __init__.py
│   │   │   ├── endpoints/
│   │   │   ├── schemas.py       # Pydantic models
│   │   │   └── router.py        # APIRouter
│   │   └── deps.py              # Dependency injection
│   │
│   ├── core/
│   │   ├── __init__.py
│   │   ├── security.py          # JWT, auth
│   │   └── exceptions.py        # Custom exceptions
│   │
│   ├── db/
│   │   ├── __init__.py
│   │   ├── base.py              # Base class
│   │   ├── session.py           # DB session factory
│   │   └── models.py            # SQLAlchemy models
│   │
│   ├── repositories/
│   │   ├── __init__.py
│   │   └── user.py              # User repository
│   │
│   ├── services/
│   │   ├── __init__.py
│   │   └── user.py              # Business logic
│   │
│   └── middleware/
│       ├── __init__.py
│       └── error_handler.py    # Error handling
│
├── tests/
│   ├── __init__.py
│   ├── conftest.py              # pytest fixtures
│   ├── test_services/
│   ├── test_repositories/
│   └── test_api/
│
├── requirements.txt
├── requirements-dev.txt
├── Dockerfile
└── docker-compose.yml
```

### Pydantic Models (v2)

```python
from pydantic import BaseModel, Field, field_validator, model_validator
from typing import Annotated
from datetime import datetime

# Response DTOs
class UserBase(BaseModel):
    """Base user schema"""
    email: str = Field(..., description="User email address")
    full_name: str = Field(..., min_length=1, max_length=100)

class UserCreate(UserBase):
    """Create user schema"""
    password: str = Field(..., min_length=8, regex=r'^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)')
    
    @field_validator('email')
    @classmethod
    def validate_email(cls, v: str) -> str:
        if '@' not in v:
            raise ValueError('Invalid email format')
        return v.lower()

class UserResponse(UserBase):
    """User response schema"""
    id: int
    created_at: datetime
    is_active: bool = True
    
    model_config = {"from_attributes": True}  # ORM mode

class UserUpdate(BaseModel):
    """Partial user update"""
    email: str | None = None
    full_name: str | None = None
    is_active: bool | None = None
```

### SQLAlchemy 2.0 Async Models

```python
from sqlalchemy import String, Integer, Boolean, DateTime, ForeignKey, Index
from sqlalchemy.ext.asyncio import AsyncSession, create_async_engine, async_sessionmaker
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship
from datetime import datetime
from typing import Optional, List

class Base(DeclarativeBase):
    """Base class for all models"""
    pass

class User(Base):
    """User model"""
    __tablename__ = "users"
    
    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    email: Mapped[str] = mapped_column(String(255), unique=True, index=True)
    full_name: Mapped[str] = mapped_column(String(255))
    password_hash: Mapped[str] = mapped_column(String(255))
    is_active: Mapped[bool] = mapped_column(Boolean, default=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)
    
    # Relationships
    orders: Mapped[List["Order"]] = relationship("Order", back_populates="user")
    
    # Indices
    __table_args__ = (
        Index("ix_users_email", "email"),
    )

class Order(Base):
    """Order model"""
    __tablename__ = "orders"
    
    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    user_id: Mapped[int] = mapped_column(ForeignKey("users.id"))
    total_amount: Mapped[float] = mapped_column()
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)
    
    # Relationship
    user: Mapped[User] = relationship("User", back_populates="orders")

# Async engine setup
async def get_async_engine():
    """Create async database engine"""
    return create_async_engine(
        "postgresql+asyncpg://user:password@localhost/dbname",
        echo=False,
        pool_size=20,
        max_overflow=10,
    )

async_session_maker = async_sessionmaker(
    expire_on_commit=False,
    class_=AsyncSession,
)

async def get_session() -> AsyncSession:
    """Get database session"""
    async with async_session_maker() as session:
        yield session
```

### Repository Pattern

```python
from sqlalchemy.ext.asyncio import AsyncSession
from sqlalchemy import select, and_
from typing import Optional, List, Generic, TypeVar
from abc import ABC, abstractmethod

T = TypeVar("T")

class BaseRepository(ABC, Generic[T]):
    """Base repository for CRUD operations"""
    
    def __init__(self, session: AsyncSession, model: type[T]):
        self.session = session
        self.model = model
    
    async def get_by_id(self, id: int) -> Optional[T]:
        """Get by primary key"""
        stmt = select(self.model).where(self.model.id == id)
        result = await self.session.execute(stmt)
        return result.scalars().first()
    
    async def get_all(self, skip: int = 0, limit: int = 100) -> List[T]:
        """Get all records with pagination"""
        stmt = select(self.model).offset(skip).limit(limit)
        result = await self.session.execute(stmt)
        return result.scalars().all()
    
    async def create(self, obj: T) -> T:
        """Create new record"""
        self.session.add(obj)
        await self.session.commit()
        await self.session.refresh(obj)
        return obj
    
    async def update(self, id: int, obj_in: dict) -> Optional[T]:
        """Update record"""
        db_obj = await self.get_by_id(id)
        if not db_obj:
            return None
        
        for field, value in obj_in.items():
            setattr(db_obj, field, value)
        
        await self.session.commit()
        await self.session.refresh(db_obj)
        return db_obj
    
    async def delete(self, id: int) -> bool:
        """Delete record"""
        obj = await self.get_by_id(id)
        if not obj:
            return False
        
        await self.session.delete(obj)
        await self.session.commit()
        return True

class UserRepository(BaseRepository[User]):
    """User repository"""
    
    async def get_by_email(self, email: str) -> Optional[User]:
        """Get user by email"""
        stmt = select(self.model).where(self.model.email == email.lower())
        result = await self.session.execute(stmt)
        return result.scalars().first()
    
    async def get_active_users(self) -> List[User]:
        """Get all active users"""
        stmt = select(self.model).where(self.model.is_active == True)
        result = await self.session.execute(stmt)
        return result.scalars().all()
```

### Service Layer with Dependency Injection

```python
from fastapi import Depends
from sqlalchemy.ext.asyncio import AsyncSession
from app.db.session import get_session
from app.repositories.user import UserRepository
from app.api.v1.schemas import UserCreate, UserResponse, UserUpdate
from app.core.exceptions import NotFoundException, ConflictException

class UserService:
    """User business logic"""
    
    def __init__(self, session: AsyncSession = Depends(get_session)):
        self.repo = UserRepository(session, User)
    
    async def create_user(self, user_in: UserCreate) -> UserResponse:
        """Create new user"""
        # Check if email already exists
        existing = await self.repo.get_by_email(user_in.email)
        if existing:
            raise ConflictException(f"Email {user_in.email} already registered")
        
        # Create user
        db_user = User(**user_in.model_dump())
        created = await self.repo.create(db_user)
        
        return UserResponse.model_validate(created)
    
    async def get_user(self, user_id: int) -> UserResponse:
        """Get user by ID"""
        user = await self.repo.get_by_id(user_id)
        if not user:
            raise NotFoundException(f"User {user_id} not found")
        
        return UserResponse.model_validate(user)
    
    async def update_user(self, user_id: int, user_in: UserUpdate) -> UserResponse:
        """Update user"""
        user = await self.repo.update(user_id, user_in.model_dump(exclude_unset=True))
        if not user:
            raise NotFoundException(f"User {user_id} not found")
        
        return UserResponse.model_validate(user)
```

### FastAPI Endpoints

```python
from fastapi import APIRouter, Depends, Query
from typing import Annotated
from app.services.user import UserService
from app.api.v1.schemas import UserCreate, UserResponse

router = APIRouter(prefix="/api/v1/users", tags=["users"])

@router.post("/", response_model=UserResponse, status_code=201)
async def create_user(
    user_in: UserCreate,
    service: UserService = Depends(UserService)
) -> UserResponse:
    """Create new user"""
    return await service.create_user(user_in)

@router.get("/{user_id}", response_model=UserResponse)
async def get_user(
    user_id: int,
    service: UserService = Depends(UserService)
) -> UserResponse:
    """Get user by ID"""
    return await service.get_user(user_id)

@router.get("/", response_model=list[UserResponse])
async def list_users(
    skip: Annotated[int, Query(ge=0)] = 0,
    limit: Annotated[int, Query(ge=1, le=100)] = 10,
    service: UserService = Depends(UserService)
) -> list[UserResponse]:
    """List users with pagination"""
    return await service.list_users(skip, limit)

# Main app setup
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

app = FastAPI(
    title="API",
    version="1.0.0",
    description="Production API"
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)

app.include_router(router)
```

### Testing with pytest

```python
import pytest
from httpx import AsyncClient
from sqlalchemy.ext.asyncio import AsyncSession, create_async_engine, async_sessionmaker
from app.main import app
from app.db.base import Base

@pytest.fixture
async def test_db():
    """Create test database"""
    engine = create_async_engine("sqlite+aiosqlite:///:memory:")
    
    async with engine.begin() as conn:
        await conn.run_sync(Base.metadata.create_all)
    
    AsyncSessionLocal = async_sessionmaker(engine, expire_on_commit=False)
    
    yield AsyncSessionLocal
    
    await engine.dispose()

@pytest.fixture
async def async_client(test_db):
    """Create test client"""
    async with AsyncClient(app=app, base_url="http://test") as client:
        yield client

@pytest.mark.asyncio
async def test_create_user(async_client):
    """Test user creation"""
    response = await async_client.post(
        "/api/v1/users/",
        json={
            "email": "test@example.com",
            "full_name": "Test User",
            "password": "SecurePass123"
        }
    )
    
    assert response.status_code == 201
    data = response.json()
    assert data["email"] == "test@example.com"
    assert "id" in data

@pytest.mark.asyncio
async def test_get_user(async_client):
    """Test user retrieval"""
    # Create first
    create_response = await async_client.post(
        "/api/v1/users/",
        json={
            "email": "test@example.com",
            "full_name": "Test User",
            "password": "SecurePass123"
        }
    )
    user_id = create_response.json()["id"]
    
    # Get
    get_response = await async_client.get(f"/api/v1/users/{user_id}")
    
    assert get_response.status_code == 200
    assert get_response.json()["email"] == "test@example.com"

@pytest.mark.asyncio
async def test_get_nonexistent_user(async_client):
    """Test 404 on missing user"""
    response = await async_client.get("/api/v1/users/999")
    assert response.status_code == 404
```

### Configuration with pydantic-settings

```python
from pydantic_settings import BaseSettings

class Settings(BaseSettings):
    """Application settings"""
    
    # API
    api_title: str = "API"
    api_version: str = "1.0.0"
    debug: bool = False
    
    # Database
    database_url: str = "postgresql+asyncpg://user:pass@localhost/db"
    
    # Security
    secret_key: str
    algorithm: str = "HS256"
    access_token_expire_minutes: int = 30
    
    # Logging
    log_level: str = "INFO"
    
    class Config:
        env_file = ".env"
        case_sensitive = False

settings = Settings()
```

### Error Handling

```python
from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse
from fastapi.exceptions import RequestValidationError
from pydantic import ValidationError

app = FastAPI()

class APIException(Exception):
    """Base API exception"""
    def __init__(self, message: str, status_code: int = 400):
        self.message = message
        self.status_code = status_code

class NotFoundException(APIException):
    def __init__(self, message: str):
        super().__init__(message, 404)

class ConflictException(APIException):
    def __init__(self, message: str):
        super().__init__(message, 409)

@app.exception_handler(APIException)
async def api_exception_handler(request: Request, exc: APIException):
    return JSONResponse(
        status_code=exc.status_code,
        content={"detail": exc.message},
    )

@app.exception_handler(RequestValidationError)
async def validation_exception_handler(request: Request, exc: RequestValidationError):
    return JSONResponse(
        status_code=422,
        content={
            "detail": "Validation error",
            "errors": exc.errors()
        },
    )
```

---

## Generation Request Template

```markdown
Create a [Entity] service/repository/endpoint with the following requirements:

**Functional Requirements**:
- [Requirement 1]
- [Requirement 2]

**Non-Functional Requirements**:
- Performance: [target response time]
- Type Safety: mypy strict mode
- Test Coverage: >80%

**Technology Constraints**:
- Framework: FastAPI 0.104+
- Database: PostgreSQL with asyncpg
- Validation: Pydantic v2

**Deliverables**:
1. Pydantic schemas (Create, Response, Update)
2. SQLAlchemy models with relationships
3. Repository with CRUD + custom queries
4. Service layer with business logic
5. FastAPI endpoints with proper status codes
6. pytest tests with >80% coverage
7. All code using async/await and type hints

**Code Standards**:
- Python 3.11+ walrus operator, match statements
- Full type hints with mypy strict mode
- Async/await throughout
- No blocking I/O operations
- Comprehensive docstrings
```

---

## Performance Optimization

### Database
- ✅ Use `.select()` with filters at query level
- ✅ Eager load related data with `selectinload()` or `joinedload()`
- ✅ Use connection pooling (default configured)
- ❌ Avoid N+1 queries

### Async
- ✅ All I/O must be async
- ✅ Use `TaskGroup` for concurrent operations
- ✅ Proper connection pool sizing
- ❌ Never use `.run_sync()`

### Caching
- ✅ Redis for session and query caching
- ✅ TTL on cached data
- ✅ Cache invalidation strategy

