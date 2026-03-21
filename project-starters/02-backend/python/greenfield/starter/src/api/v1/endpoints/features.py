"""
Features CRUD endpoints — replace with your domain resource.
"""

import uuid

from fastapi import APIRouter
from pydantic import BaseModel

router = APIRouter()

# ---------------------------------------------------------------------------
# Schemas (move to src/schemas/ as the project grows)
# ---------------------------------------------------------------------------


class FeatureOut(BaseModel):
    id: str
    name: str
    is_enabled: bool


class FeatureCreate(BaseModel):
    name: str
    is_enabled: bool = True


# ---------------------------------------------------------------------------
# In-memory store (replace with repository + database)
# ---------------------------------------------------------------------------
_STORE: dict[str, FeatureOut] = {
    "1": FeatureOut(id="1", name="First feature", is_enabled=True),
    "2": FeatureOut(id="2", name="Second feature", is_enabled=False),
}

# ---------------------------------------------------------------------------
# Endpoints
# ---------------------------------------------------------------------------


@router.get("", response_model=list[FeatureOut])
async def list_features() -> list[FeatureOut]:
    """Return all features."""
    return list(_STORE.values())


@router.get("/{feature_id}", response_model=FeatureOut)
async def get_feature(feature_id: str) -> FeatureOut:
    """Return a single feature by id."""
    from src.core.exceptions import NotFoundException

    feature = _STORE.get(feature_id)
    if feature is None:
        raise NotFoundException("Feature", feature_id)
    return feature


@router.post("", response_model=FeatureOut, status_code=201)
async def create_feature(body: FeatureCreate) -> FeatureOut:
    """Create a new feature."""
    new_id = str(uuid.uuid4())
    feature = FeatureOut(id=new_id, name=body.name, is_enabled=body.is_enabled)
    _STORE[new_id] = feature
    return feature
