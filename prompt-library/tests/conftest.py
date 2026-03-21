"""
Shared fixtures and configuration for prompt testing.
"""

import os
import re
import pytest
import yaml
from pathlib import Path
from typing import Any
from dataclasses import dataclass, field


TESTS_DIR = Path(__file__).parent
ROOT_DIR = TESTS_DIR.parent
CONFIG_PATH = TESTS_DIR / "config.yaml"
GOLDEN_DIR = TESTS_DIR / "golden"


@dataclass
class PromptTestContext:
    """Context for a prompt test execution."""
    prompt_id: str
    prompt_content: str
    metadata: dict[str, Any]
    model: str
    inputs: dict[str, str] = field(default_factory=dict)
    response: str | None = None
    scores: dict[str, float] = field(default_factory=dict)


def load_config() -> dict:
    """Load test configuration."""
    with open(CONFIG_PATH, "r", encoding="utf-8") as f:
        return yaml.safe_load(f)


def extract_prompt_content(filepath: Path) -> tuple[dict, str]:
    """Extract frontmatter and body from a prompt file."""
    content = filepath.read_text(encoding="utf-8")
    match = re.match(r"^---\s*\n(.*?)\n---\s*\n(.*)$", content, re.DOTALL)
    if match:
        metadata = yaml.safe_load(match.group(1)) or {}
        body = match.group(2).strip()
    else:
        metadata = {}
        body = content.strip()
    return metadata, body


def find_prompt_file(prompt_id: str) -> Path | None:
    """Find a prompt file by its ID across the library."""
    for filepath in ROOT_DIR.rglob("*.md"):
        if filepath.name == "README.md":
            continue
        try:
            metadata, _ = extract_prompt_content(filepath)
            if metadata.get("id") == prompt_id:
                return filepath
        except Exception:
            continue
    return None


@pytest.fixture(scope="session")
def test_config() -> dict:
    """Provide test configuration."""
    return load_config()


@pytest.fixture(scope="session")
def model_name(request, test_config) -> str:
    """Get model name from CLI or config."""
    return request.config.getoption(
        "--model",
        default=test_config["test_settings"]["default_model"]
    )


@pytest.fixture
def prompt_loader():
    """Factory fixture to load a prompt by ID."""
    def _load(prompt_id: str) -> PromptTestContext:
        filepath = find_prompt_file(prompt_id)
        if filepath is None:
            pytest.skip(f"Prompt '{prompt_id}' not found")
        metadata, body = extract_prompt_content(filepath)
        return PromptTestContext(
            prompt_id=prompt_id,
            prompt_content=body,
            metadata=metadata,
            model=""
        )
    return _load


@pytest.fixture
def golden_output():
    """Factory fixture to load golden output for a prompt."""
    def _load(prompt_id: str) -> dict | None:
        golden_file = GOLDEN_DIR / f"{prompt_id}.yaml"
        if not golden_file.exists():
            return None
        with open(golden_file, "r", encoding="utf-8") as f:
            return yaml.safe_load(f)
    return _load


def pytest_addoption(parser):
    """Add custom CLI options for prompt testing."""
    parser.addoption(
        "--model",
        action="store",
        default=None,
        help="LLM model to test against"
    )
    parser.addoption(
        "--prompt-coverage",
        action="store_true",
        default=False,
        help="Generate prompt test coverage report"
    )
