"""
V1 API router — aggregates all endpoint routers.
"""

from fastapi import APIRouter

from src.api.v1.endpoints.features import router as features_router

api_router = APIRouter()
api_router.include_router(features_router, prefix="/features", tags=["Features"])
