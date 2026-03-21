# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for Python FastAPI
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-python-starter .
# Run:     docker run -p 8000:8000 ai-dlc-python-starter
# ---------------------------------------------------------------------------

FROM python:3.12-slim AS base

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

WORKDIR /app

# ---------------------------------------------------------------------------
FROM base AS builder

COPY requirements.txt .
RUN pip install --no-cache-dir --prefix=/install -r requirements.txt

# ---------------------------------------------------------------------------
FROM base AS runtime

# Non-root user
RUN adduser --disabled-password --gecos "" appuser

COPY --from=builder /install /usr/local
COPY src/ src/

USER appuser

EXPOSE 8000

HEALTHCHECK --interval=30s --timeout=3s \
    CMD python -c "import urllib.request; urllib.request.urlopen('http://localhost:8000/health')" || exit 1

CMD ["uvicorn", "src.main:app", "--host", "0.0.0.0", "--port", "8000"]
