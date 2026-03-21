"""
Code Quality Evaluator
Scores generated code on structure, correctness patterns, and best practices.
"""

import re
from dataclasses import dataclass


@dataclass
class CodeQualityResult:
    score: float  # 0.0 - 1.0
    has_functions: bool
    has_docstrings: bool
    has_type_hints: bool
    has_error_handling: bool
    has_imports: bool
    line_count: int
    issues: list[str]


class CodeQualityEvaluator:
    """Evaluates generated code for quality signals."""

    def evaluate(self, code: str, language: str = "python") -> CodeQualityResult:
        """Score code quality based on structural analysis."""
        if language == "python":
            return self._evaluate_python(code)
        elif language in ("typescript", "javascript"):
            return self._evaluate_typescript(code)
        elif language in ("java", "csharp"):
            return self._evaluate_java_csharp(code)
        else:
            return self._evaluate_generic(code)

    def _evaluate_python(self, code: str) -> CodeQualityResult:
        issues = []
        lines = code.strip().split("\n")

        has_functions = bool(re.search(r"^\s*(def |class )", code, re.MULTILINE))
        has_docstrings = bool(re.search(r'""".*?"""', code, re.DOTALL))
        has_type_hints = bool(re.search(r"(->|:\s*(str|int|float|bool|list|dict|Optional|Any))", code))
        has_error_handling = bool(re.search(r"(try:|except |raise )", code, re.MULTILINE))
        has_imports = bool(re.search(r"^(import |from .+ import )", code, re.MULTILINE))

        # Scoring
        score = 0.0
        checks = [
            (has_functions, 0.25, "No functions or classes defined"),
            (has_docstrings, 0.20, "No docstrings found"),
            (has_type_hints, 0.20, "No type hints found"),
            (has_error_handling, 0.20, "No error handling found"),
            (has_imports, 0.15, "No imports found"),
        ]

        for passed, weight, issue_msg in checks:
            if passed:
                score += weight
            else:
                issues.append(issue_msg)

        return CodeQualityResult(
            score=round(score, 2),
            has_functions=has_functions,
            has_docstrings=has_docstrings,
            has_type_hints=has_type_hints,
            has_error_handling=has_error_handling,
            has_imports=has_imports,
            line_count=len(lines),
            issues=issues,
        )

    def _evaluate_typescript(self, code: str) -> CodeQualityResult:
        issues = []
        lines = code.strip().split("\n")

        has_functions = bool(re.search(r"(function |=>|class )", code))
        has_docstrings = bool(re.search(r"/\*\*.*?\*/", code, re.DOTALL))
        has_type_hints = bool(re.search(r":\s*(string|number|boolean|interface |type )", code))
        has_error_handling = bool(re.search(r"(try\s*{|catch\s*\(|throw )", code))
        has_imports = bool(re.search(r"^(import |require\()", code, re.MULTILINE))

        score = 0.0
        checks = [
            (has_functions, 0.25, "No functions or classes"),
            (has_docstrings, 0.20, "No JSDoc comments"),
            (has_type_hints, 0.20, "No type annotations"),
            (has_error_handling, 0.20, "No error handling"),
            (has_imports, 0.15, "No imports"),
        ]
        for passed, weight, msg in checks:
            if passed:
                score += weight
            else:
                issues.append(msg)

        return CodeQualityResult(
            score=round(score, 2),
            has_functions=has_functions,
            has_docstrings=has_docstrings,
            has_type_hints=has_type_hints,
            has_error_handling=has_error_handling,
            has_imports=has_imports,
            line_count=len(lines),
            issues=issues,
        )

    def _evaluate_java_csharp(self, code: str) -> CodeQualityResult:
        issues = []
        lines = code.strip().split("\n")

        has_functions = bool(re.search(r"(public |private |protected |static ).+\(", code))
        has_docstrings = bool(re.search(r"(/\*\*|///)", code))
        has_type_hints = True  # Statically typed
        has_error_handling = bool(re.search(r"(try\s*{|catch\s*\(|throw )", code))
        has_imports = bool(re.search(r"^(import |using )", code, re.MULTILINE))

        score = 0.0
        checks = [
            (has_functions, 0.25, "No methods defined"),
            (has_docstrings, 0.20, "No documentation comments"),
            (has_type_hints, 0.20, ""),
            (has_error_handling, 0.20, "No error handling"),
            (has_imports, 0.15, "No imports"),
        ]
        for passed, weight, msg in checks:
            if passed:
                score += weight
            elif msg:
                issues.append(msg)

        return CodeQualityResult(
            score=round(score, 2),
            has_functions=has_functions,
            has_docstrings=has_docstrings,
            has_type_hints=has_type_hints,
            has_error_handling=has_error_handling,
            has_imports=has_imports,
            line_count=len(lines),
            issues=issues,
        )

    def _evaluate_generic(self, code: str) -> CodeQualityResult:
        lines = code.strip().split("\n")
        score = 0.5 if len(lines) > 5 else 0.3
        return CodeQualityResult(
            score=score,
            has_functions=False,
            has_docstrings=False,
            has_type_hints=False,
            has_error_handling=False,
            has_imports=False,
            line_count=len(lines),
            issues=["Generic evaluation only - language-specific checks skipped"],
        )
