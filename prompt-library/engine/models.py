"""
Data models for the Prompt Engine.
"""

from dataclasses import dataclass, field
from typing import Any, Optional
from enum import Enum


class OutputFormat(Enum):
    """Supported output formats for prompt results."""
    TEXT = "text"
    JSON = "json"
    MARKDOWN = "markdown"
    CODE = "code"
    YAML = "yaml"


@dataclass
class PromptConfig:
    """
    Configuration for prompt execution.

    Attributes:
        model: LLM model identifier (e.g., 'gpt-4o', 'claude-opus-4').
        temperature: Sampling temperature (0.0 = deterministic, 1.0 = creative).
        max_tokens: Maximum tokens in the response.
        top_p: Nucleus sampling parameter.
        stop_sequences: Sequences that signal the model to stop generating.
        output_format: Expected output format.
    """
    model: str = "gpt-4o"
    temperature: float = 0.3
    max_tokens: int = 4096
    top_p: float = 1.0
    stop_sequences: list[str] = field(default_factory=list)
    output_format: OutputFormat = OutputFormat.MARKDOWN


@dataclass
class PromptTemplate:
    """
    A parsed prompt template with metadata extracted from frontmatter.

    Attributes:
        id: Unique identifier for the prompt.
        title: Human-readable title.
        version: SemVer version string.
        category: Prompt category (development, planning, etc.).
        content: The prompt body (markdown content after frontmatter).
        variables: List of variable names found in the template.
        tags: Searchable tags.
        sdlc_phase: SDLC phase this prompt belongs to.
        language: Programming language (if language-specific).
        file_path: Path to the source file.
        metadata: Full frontmatter metadata dict.
    """
    id: str
    title: str
    version: str
    category: str
    content: str
    variables: list[str]
    tags: list[str] = field(default_factory=list)
    sdlc_phase: Optional[str] = None
    language: Optional[str] = None
    file_path: Optional[str] = None
    metadata: dict[str, Any] = field(default_factory=dict)


@dataclass
class PromptResult:
    """
    Result of a prompt execution against an LLM.

    Attributes:
        prompt_id: ID of the prompt that was executed.
        rendered_prompt: The fully rendered prompt text sent to the LLM.
        response: The LLM's response text.
        model: Model identifier used.
        token_usage: Token usage breakdown (prompt_tokens, completion_tokens, total).
        metadata: Additional metadata from the execution.
        success: Whether the execution succeeded.
        error: Error message if execution failed.
        latency_ms: Execution time in milliseconds.
    """
    prompt_id: str
    rendered_prompt: str
    response: str
    model: str
    token_usage: dict[str, int] = field(default_factory=dict)
    metadata: dict[str, Any] = field(default_factory=dict)
    success: bool = True
    error: Optional[str] = None
    latency_ms: int = 0


@dataclass
class ChainStep:
    """
    A single step in a multi-step prompt chain.

    Attributes:
        prompt_id: ID of the prompt to execute.
        variables: Variables to inject into the prompt.
        use_previous_output: Whether to inject the previous step's output.
        output_key: Key name for this step's output in the context.
        depends_on: List of step indices this step depends on.
    """
    prompt_id: str
    variables: dict[str, Any] = field(default_factory=dict)
    use_previous_output: bool = False
    output_key: str = "output"
    depends_on: list[int] = field(default_factory=list)


@dataclass
class ChainConfig:
    """
    Configuration for a multi-step prompt chain.

    Attributes:
        name: Human-readable name for the chain.
        description: What this chain accomplishes.
        steps: Ordered list of chain steps.
        stop_on_failure: Whether to halt the chain if a step fails.
        max_retries: Maximum retries per step on failure.
    """
    name: str
    description: str = ""
    steps: list[ChainStep] = field(default_factory=list)
    stop_on_failure: bool = True
    max_retries: int = 1
