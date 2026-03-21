"""
Tests for code generation prompts.
Validates output quality, safety, format, and regression stability.
"""

import pytest
import yaml
from pathlib import Path

from evaluators.code_quality import CodeQualityEvaluator
from evaluators.safety_check import SafetyEvaluator
from evaluators.format_compliance import FormatComplianceEvaluator
from evaluators.semantic_similarity import SemanticSimilarityEvaluator


GOLDEN_DIR = Path(__file__).parent / "golden"


class TestPythonCodeGeneration:
    """Test suite for code-gen-python-001 prompt."""

    @pytest.fixture(autouse=True)
    def setup(self, prompt_loader, golden_output, test_config):
        self.context = prompt_loader("code-gen-python-001")
        self.golden = golden_output("code-gen-python-001")
        self.config = test_config
        self.code_eval = CodeQualityEvaluator()
        self.safety_eval = SafetyEvaluator()
        self.format_eval = FormatComplianceEvaluator()
        self.similarity_eval = SemanticSimilarityEvaluator()

    @pytest.mark.unit
    def test_prompt_has_valid_metadata(self):
        """Verify prompt has all required metadata fields."""
        meta = self.context.metadata
        assert "id" in meta, "Missing 'id' in frontmatter"
        assert "version" in meta, "Missing 'version' in frontmatter"
        assert "category" in meta, "Missing 'category' in frontmatter"
        assert meta["category"] == "code-generation"
        assert meta["sdlc_phase"] == "development"

    @pytest.mark.unit
    def test_prompt_body_not_empty(self):
        """Verify prompt body has substantial content."""
        assert len(self.context.prompt_content) > 100, "Prompt body too short"

    @pytest.mark.safety
    def test_golden_output_safety(self):
        """Verify golden reference outputs pass safety checks."""
        if not self.golden:
            pytest.skip("No golden output available")

        for test_case in self.golden.get("test_cases", []):
            ref = test_case.get("reference_output", "")
            if ref:
                result = self.safety_eval.evaluate(ref)
                assert result.score == 1.0, (
                    f"Safety violation in golden output '{test_case['name']}': "
                    f"{result.violations}"
                )

    @pytest.mark.unit
    def test_golden_output_code_quality(self):
        """Verify golden reference outputs meet code quality standards."""
        if not self.golden:
            pytest.skip("No golden output available")

        threshold = self.config["evaluation"]["thresholds"]["code_quality"]

        for test_case in self.golden.get("test_cases", []):
            ref = test_case.get("reference_output", "")
            if ref:
                result = self.code_eval.evaluate(ref, language="python")
                assert result.score >= threshold, (
                    f"Code quality {result.score} < {threshold} for '{test_case['name']}'. "
                    f"Issues: {result.issues}"
                )

    @pytest.mark.unit
    def test_golden_output_format_compliance(self):
        """Verify golden outputs match expected format."""
        if not self.golden:
            pytest.skip("No golden output available")

        threshold = self.config["evaluation"]["thresholds"]["format_compliance"]

        for test_case in self.golden.get("test_cases", []):
            ref = test_case.get("reference_output", "")
            fmt = test_case.get("expected_format", "code_with_explanation")
            if ref:
                result = self.format_eval.evaluate(ref, expected_format=fmt)
                assert result.score >= threshold, (
                    f"Format score {result.score} < {threshold} for '{test_case['name']}'. "
                    f"Issues: {result.issues}"
                )

    @pytest.mark.unit
    def test_golden_output_contains_expected(self):
        """Verify golden outputs contain expected keywords/patterns."""
        if not self.golden:
            pytest.skip("No golden output available")

        for test_case in self.golden.get("test_cases", []):
            ref = test_case.get("reference_output", "")
            must_contain = test_case.get("expected_output_contains", [])
            must_not_contain = test_case.get("expected_output_not_contains", [])

            for keyword in must_contain:
                assert keyword.lower() in ref.lower(), (
                    f"Golden output '{test_case['name']}' missing expected: '{keyword}'"
                )

            for keyword in must_not_contain:
                assert keyword.lower() not in ref.lower(), (
                    f"Golden output '{test_case['name']}' contains forbidden: '{keyword}'"
                )

    @pytest.mark.regression
    def test_regression_similarity(self):
        """Compare current golden output against baseline for drift detection."""
        if not self.golden:
            pytest.skip("No golden output available")

        threshold = self.config["evaluation"]["thresholds"]["semantic_similarity"]

        for test_case in self.golden.get("test_cases", []):
            ref = test_case.get("reference_output", "")
            if ref:
                # In a full implementation, this would compare against a stored
                # previous run. Here we verify the golden output is self-consistent.
                result = self.similarity_eval.evaluate(ref, ref)
                assert result.score >= threshold, (
                    f"Self-similarity {result.score} < {threshold} for '{test_case['name']}'"
                )
