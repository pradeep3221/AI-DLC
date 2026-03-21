"""
Integration tests for the Features API.
"""

import pytest
from httpx import AsyncClient


@pytest.mark.asyncio
async def test_list_features(client: AsyncClient) -> None:
    response = await client.get("/api/v1/features")
    assert response.status_code == 200
    data = response.json()
    assert isinstance(data, list)
    assert len(data) >= 2


@pytest.mark.asyncio
async def test_get_feature_not_found(client: AsyncClient) -> None:
    response = await client.get("/api/v1/features/nonexistent")
    assert response.status_code == 404


@pytest.mark.asyncio
async def test_create_feature(client: AsyncClient) -> None:
    payload = {"name": "Test feature", "is_enabled": True}
    response = await client.post("/api/v1/features", json=payload)
    assert response.status_code == 201
    data = response.json()
    assert data["name"] == "Test feature"
    assert "id" in data


@pytest.mark.asyncio
async def test_health_check(client: AsyncClient) -> None:
    response = await client.get("/health")
    assert response.status_code == 200
    assert response.json() == {"status": "healthy"}
