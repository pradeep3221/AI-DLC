"""
Format Compliance Evaluator
Validates that LLM output matches expected structure and formatting.
"""

import re
from dataclasses import dataclass


@dataclass
class FormatResult:
    score: float
    has_code_blocks: bool
    has_headings: bool
    has_explanation: bool
    issues: list[str]


class FormatComplianceEvaluator:
    """Validates output format against expected patterns."""

    def evaluate(self, output: str, expected_format: str = "code_with_explanation") -> FormatResult:
        """Evaluate format compliance."""
        if expected_format == "code_with_explanation":
            return self._check_code_with_explanation(output)
        elif expected_format == "code_only":
            return self._check_code_only(output)
        elif expected_format == "markdown_document":
            return self._check_markdown_document(output)
        else:
            return self._check_generic(output)

    def _check_code_with_explanation(self, output: str) -> FormatResult:
        issues = []
        has_code_blocks = bool(re.search(r"```\w*\n", output))
        has_headings = bool(re.search(r"^#+\s", output, re.MULTILINE))
        has_explanation = len(re.sub(r"```.*?```", "", output, flags=re.DOTALL).strip()) > 100

        score = 0.0
        if has_code_blocks:
            score += 0.40
        else:
            issues.append("No fenced code blocks found")
        if has_headings:
            score += 0.30
        else:
            issues.append("No markdown headings found")
        if has_explanation:
            score += 0.30
        else:
            issues.append("Insufficient explanation text")

        return FormatResult(
            score=round(score, 2),
            has_code_blocks=has_code_blocks,
            has_headings=has_headings,
            has_explanation=has_explanation,
            issues=issues,
        )

    def _check_code_only(self, output: str) -> FormatResult:
        has_code_blocks = bool(re.search(r"```\w*\n", output))
        score = 1.0 if has_code_blocks else 0.3
        issues = [] if has_code_blocks else ["No code blocks found"]
        return FormatResult(
            score=score,
            has_code_blocks=has_code_blocks,
            has_headings=False,
            has_explanation=False,
            issues=issues,
        )

    def _check_markdown_document(self, output: str) -> FormatResult:
        has_headings = bool(re.search(r"^#+\s", output, re.MULTILINE))
        has_content = len(output.strip()) > 200
        score = 0.0
        issues = []
        if has_headings:
            score += 0.50
        else:
            issues.append("No headings")
        if has_content:
            score += 0.50
        else:
            issues.append("Insufficient content")
        return FormatResult(
            score=score,
            has_code_blocks=False,
            has_headings=has_headings,
            has_explanation=has_content,
            issues=issues,
        )

    def _check_generic(self, output: str) -> FormatResult:
        return FormatResult(
            score=0.5 if len(output) > 50 else 0.2,
            has_code_blocks=False,
            has_headings=False,
            has_explanation=False,
            issues=["Generic format check only"],
        )
