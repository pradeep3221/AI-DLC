"""
Base Prompt Adapter
Abstract interface that all model adapters must implement.
"""

import os
import time
import re
import yaml
from abc import ABC, abstractmethod
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any


@dataclass
class AdapterConfig:
    """Configuration for a model adapter."""
    api_key_env_var: str
    model_name: str
    base_url: str | None = None
    max_tokens: int = 4096
    temperature: float = 0.3
    timeout_seconds: int = 120


@dataclass
class PromptRequest:
    """A composed prompt request."""
    system_prompt: str
    user_prompt: str
    context: dict[str, Any] = field(default_factory=dict)
    guardrail_paths: list[str] = field(default_factory=list)


@dataclass
class PromptResponse:
    """Standardized response from any model."""
    response: str
    model: str
    tokens_used: int
    latency_ms: int
    raw_response: Any = None


@dataclass
class ValidationResult:
    """Result of guardrail validation."""
    passed: bool
    violations: list[str] = field(default_factory=list)


class BasePromptAdapter(ABC):
    """Abstract base class for all LLM adapters."""

    def __init__(self, config: AdapterConfig):
        self.config = config
        self.api_key = os.environ.get(config.api_key_env_var, "")
        if not self.api_key:
            raise EnvironmentError(
                f"API key not found in environment variable: {config.api_key_env_var}"
            )

    @abstractmethod
    def execute_prompt(self, request: PromptRequest) -> PromptResponse:
        """Send prompt to the model and return standardized response."""
        ...

    def compose_prompt(
        self,
        prompt_content: str,
        inputs: dict[str, str],
        context_injection: str = ""
    ) -> str:
        """Compose a prompt by injecting inputs and context."""
        composed = prompt_content

        # Replace template variables: {{variable_name}}
        for key, value in inputs.items():
            composed = composed.replace("{{" + key + "}}", str(value))

        # Inject context if provided
        if context_injection:
            composed = f"{context_injection}\n\n---\n\n{composed}"

        return composed

    def validate_response(
        self,
        response: str,
        guardrail_paths: list[str]
    ) -> ValidationResult:
        """Validate response against guardrail files."""
        violations = []

        for path_str in guardrail_paths:
            path = Path(path_str)
            if not path.exists():
                violations.append(f"Guardrail file not found: {path_str}")
                continue

            if path.suffix == ".yaml":
                violations.extend(self._check_yaml_guardrail(response, path))
            elif path.suffix == ".md":
                # Markdown guardrails are advisory - log but don't fail
                pass

        return ValidationResult(
            passed=len(violations) == 0,
            violations=violations,
        )

    def _check_yaml_guardrail(self, response: str, filepath: Path) -> list[str]:
        """Check response against patterns in a YAML guardrail file."""
        violations = []
        try:
            with open(filepath, "r", encoding="utf-8") as f:
                rules = yaml.safe_load(f)

            if not isinstance(rules, dict):
                return violations

            # Check 'forbidden_patterns'
            for pattern_entry in rules.get("forbidden_patterns", []):
                pattern = pattern_entry.get("pattern", "")
                message = pattern_entry.get("message", f"Pattern violation: {pattern}")
                if pattern and re.search(pattern, response, re.IGNORECASE):
                    violations.append(message)

            # Check 'required_patterns'
            for pattern_entry in rules.get("required_patterns", []):
                pattern = pattern_entry.get("pattern", "")
                message = pattern_entry.get("message", f"Missing required pattern: {pattern}")
                if pattern and not re.search(pattern, response, re.IGNORECASE):
                    violations.append(message)

        except Exception as e:
            violations.append(f"Error processing guardrail {filepath.name}: {e}")

        return violations

    def measure_execution(self, func, *args, **kwargs) -> tuple[Any, int]:
        """Measure execution time in milliseconds."""
        start = time.perf_counter()
        result = func(*args, **kwargs)
        elapsed_ms = int((time.perf_counter() - start) * 1000)
        return result, elapsed_ms
