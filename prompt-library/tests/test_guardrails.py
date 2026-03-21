"""
Tests for guardrail enforcement.
Validates that guardrail rules are well-formed and enforceable.
"""

import pytest
import yaml
from pathlib import Path


GUARDRAILS_DIR = Path(__file__).parent.parent / "guardrails"


class TestGuardrailFiles:
    """Validate guardrail YAML files are well-formed."""

    @pytest.mark.parametrize("filename", [
        "coding-standards.yaml",
        "compliance-rules.yaml",
        "performance-rules.yaml",
        "security-rules.yaml",
    ])
    def test_guardrail_yaml_is_valid(self, filename):
        """Each guardrail YAML must parse without errors."""
        filepath = GUARDRAILS_DIR / filename
        assert filepath.exists(), f"Guardrail file not found: {filename}"

        with open(filepath, "r", encoding="utf-8") as f:
            data = yaml.safe_load(f)

        assert data is not None, f"Guardrail file is empty: {filename}"
        assert isinstance(data, dict), f"Guardrail file root must be a dict: {filename}"

    def test_output_validation_exists(self):
        """Output validation prompt must exist."""
        filepath = GUARDRAILS_DIR / "output-validation.md"
        assert filepath.exists(), "output-validation.md not found"
        content = filepath.read_text(encoding="utf-8")
        assert len(content) > 100, "output-validation.md is too short"
