# Integration Starter — Greenfield

## Overview

A starter template for building integration services that connect systems via HTTP APIs, message queues, or event streams.

## Architecture

```
┌────────────┐     ┌──────────────────┐     ┌────────────┐
│ Source      │────▶│ Integration Svc  │────▶│ Target     │
│ System     │     │  (this starter)  │     │ System     │
└────────────┘     └──────┬───────────┘     └────────────┘
                          │
                   ┌──────▼───────┐
                   │ Message Bus  │
                   │ (optional)   │
                   └──────────────┘
```

## Recommended Project Structure

```
integration-starter/
├── src/
│   ├── main.py                  # FastAPI or standalone entrypoint
│   ├── config.py                # Pydantic Settings (env vars)
│   ├── connectors/              # Adapters for external systems
│   │   ├── __init__.py
│   │   ├── source_connector.py  # Read from source system
│   │   └── target_connector.py  # Write to target system
│   ├── transformers/            # Data mapping / transformation
│   │   ├── __init__.py
│   │   └── payload_mapper.py
│   ├── handlers/                # Orchestration / workflow
│   │   ├── __init__.py
│   │   └── sync_handler.py
│   └── shared/
│       ├── exceptions.py
│       ├── retry.py             # Retry/circuit-breaker logic
│       └── logging.py           # Structured logging
├── tests/
│   ├── connectors/
│   ├── transformers/
│   └── handlers/
├── docker-compose.yml           # Local dev (API + message broker)
├── Dockerfile
├── requirements.txt
├── requirements-dev.txt
└── README.md
```

## Key Patterns

### 1. Connector Pattern
Wrap each external system in an adapter class:
```python
class SourceConnector:
    async def fetch_records(self, since: datetime) -> list[SourceRecord]:
        ...

class TargetConnector:
    async def push_records(self, records: list[TargetRecord]) -> PushResult:
        ...
```

### 2. Transformer Pattern
Keep data mapping in dedicated, testable functions:
```python
def map_source_to_target(source: SourceRecord) -> TargetRecord:
    return TargetRecord(
        id=str(source.external_id),
        name=source.full_name,
        ...
    )
```

### 3. Retry & Circuit Breaker
Use `tenacity` or similar for resilient external calls:
```python
from tenacity import retry, stop_after_attempt, wait_exponential

@retry(stop=stop_after_attempt(3), wait=wait_exponential(min=1, max=10))
async def call_external_api():
    ...
```

### 4. Dead-Letter Queue
Messages that fail after retries go to a DLQ for manual inspection.

## Getting Started

```bash
cd project-starters/05-integration-platform/greenfield/starter
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
# Configure .env from .env.example
uvicorn src.main:app --reload --port 8100
```

## Environment Variables

| Variable            | Description                     | Default           |
|---------------------|---------------------------------|-------------------|
| `SOURCE_API_URL`    | URL of the source system        | —                 |
| `TARGET_API_URL`    | URL of the target system        | —                 |
| `MESSAGE_BROKER_URL`| AMQP / Kafka broker URL         | `amqp://localhost`|
| `RETRY_MAX_ATTEMPTS`| Max retries for external calls  | `3`               |
| `LOG_LEVEL`         | Logging level                   | `INFO`            |

## Testing

```bash
pytest --cov=src --cov-report=term-missing
```

## Related Prompts

- `prompt-library/sdlc/architecture/architecture-decision.md`
- `prompt-library/sdlc/development/bolt-sprint.md`
- `prompt-library/core-prompts/error-handling.md`
