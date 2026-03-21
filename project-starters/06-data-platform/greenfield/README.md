# Data Pipeline Starter — Greenfield

## Overview

A starter template for building data pipelines — ETL/ELT jobs, batch processing, and data transformation workflows within the AI-DLC framework.

## Architecture

```
┌────────────┐     ┌───────────────┐     ┌────────────┐     ┌──────────┐
│ Data Source │────▶│ Extract       │────▶│ Transform  │────▶│ Load     │
│ (DB, API,  │     │ (Ingest)      │     │ (Clean,    │     │ (Target  │
│  Files)    │     │               │     │  Enrich)   │     │  Store)  │
└────────────┘     └───────────────┘     └────────────┘     └──────────┘
```

## Recommended Project Structure

```
data-pipeline-starter/
├── src/
│   ├── __init__.py
│   ├── config.py                  # Pydantic Settings
│   ├── pipelines/                 # Pipeline definitions
│   │   ├── __init__.py
│   │   └── sample_pipeline.py
│   ├── extractors/                # Data source readers
│   │   ├── __init__.py
│   │   ├── database_extractor.py
│   │   ├── api_extractor.py
│   │   └── file_extractor.py
│   ├── transformers/              # Data transformation logic
│   │   ├── __init__.py
│   │   ├── cleaners.py
│   │   └── enrichers.py
│   ├── loaders/                   # Data destination writers
│   │   ├── __init__.py
│   │   ├── database_loader.py
│   │   └── file_loader.py
│   ├── models/                    # Data models / schemas
│   │   ├── __init__.py
│   │   └── records.py
│   └── shared/
│       ├── exceptions.py
│       └── logging.py
├── tests/
│   ├── extractors/
│   ├── transformers/
│   └── loaders/
├── data/
│   └── sample/                    # Sample input data for testing
├── docker-compose.yml
├── Dockerfile
├── requirements.txt
├── requirements-dev.txt
└── README.md
```

## Key Patterns

### 1. Pipeline as a Sequence of Steps

```python
from dataclasses import dataclass

@dataclass
class PipelineResult:
    extracted: int
    transformed: int
    loaded: int
    errors: int

async def run_pipeline(config: PipelineConfig) -> PipelineResult:
    records = await extractor.extract(config.source)
    cleaned = transformer.transform(records)
    result = await loader.load(cleaned, config.target)
    return PipelineResult(
        extracted=len(records),
        transformed=len(cleaned),
        loaded=result.count,
        errors=result.error_count,
    )
```

### 2. Schema Validation at Boundaries

```python
from pydantic import BaseModel

class InputRecord(BaseModel):
    id: str
    timestamp: datetime
    value: float

class OutputRecord(BaseModel):
    record_id: str
    processed_at: datetime
    normalized_value: float
```

### 3. Idempotent Loads

- Use upsert (INSERT … ON CONFLICT UPDATE) to avoid duplicates
- Track watermarks (last processed timestamp/ID)
- Support re-running without side effects

### 4. Observability

```python
import structlog

logger = structlog.get_logger()

logger.info("pipeline_completed",
    pipeline="sample",
    extracted=100,
    loaded=98,
    errors=2,
    duration_ms=1234,
)
```

## Getting Started

```bash
cd 05data-platform/greenfield/starter
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
python -m src.pipelines.sample_pipeline
```

## Environment Variables

| Variable              | Description                         | Default           |
|-----------------------|-------------------------------------|-------------------|
| `SOURCE_DATABASE_URL` | Connection string for source DB     | —                 |
| `TARGET_DATABASE_URL` | Connection string for target DB     | —                 |
| `BATCH_SIZE`          | Records per batch                   | `1000`            |
| `LOG_LEVEL`           | Logging level                       | `INFO`            |
| `DRY_RUN`             | Skip actual loading                 | `false`           |

## Testing

```bash
pytest --cov=src --cov-report=term-missing
```

Use sample data in `data/sample/` for local development.

## Related Prompts

- `prompt-library/sdlc/architecture/architecture-decision.md`
- `prompt-library/sdlc/development/bolt-sprint.md`
- `prompt-library/core-prompts/error-handling.md`
