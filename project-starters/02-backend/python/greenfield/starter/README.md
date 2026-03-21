# Python FastAPI Starter

Async FastAPI service with versioned API, Pydantic settings, custom exceptions, and typed tests.

## Quick Start

```bash
python -m venv .venv
source .venv/bin/activate   # Windows: .venv\Scripts\Activate.ps1
pip install -r requirements.txt -r requirements-dev.txt
uvicorn src.main:app --reload --port 8000
```

Open [http://localhost:8000/docs](http://localhost:8000/docs) for the OpenAPI explorer.

## Project Structure

```
├── Dockerfile
├── pyproject.toml
├── requirements.txt / requirements-dev.txt
├── .env.example
├── src/
│   ├── main.py                       # FastAPI app factory
│   ├── api/v1/
│   │   ├── router.py                 # Versioned router
│   │   └── endpoints/features.py     # Sample CRUD endpoints
│   └── core/
│       ├── config.py                 # Pydantic BaseSettings
│       └── exceptions.py             # Custom exception hierarchy
└── tests/
    ├── conftest.py                   # Async test client fixture
    └── test_features.py             # Async integration tests
```

## Key Features

- **Health check** at `/health`
- **OpenAPI docs** at `/docs`
- **Pydantic v2 settings** from `.env`
- **Custom exception handlers** with JSON responses
- **Async tests** using `httpx.AsyncClient` + pytest-asyncio

## Running Tests

```bash
pytest
```

## Linting & Type Checks

```bash
ruff check src/ tests/
mypy src/
```

## Docker

```bash
docker build -t aidlc-python-api .
docker run -p 8000:8000 aidlc-python-api
```

## Conventions

This starter follows the [AI-DLC Python Guide](../../README.md) and the [patterns-and-practices](../../../../docs/framework/patterns-and-practices.md) document.
