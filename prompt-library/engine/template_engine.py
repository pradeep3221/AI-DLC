"""
Core Prompt Engine — template loading, variable rendering, and LLM execution.

This module provides the main PromptEngine class that serves as the runtime
for the AI-DLC prompt library. It handles:
- Discovering and loading prompt templates from markdown files
- Rendering templates by replacing {{VARIABLES}} with values
- Executing rendered prompts against LLM adapters
- Orchestrating multi-step prompt chains with context passing
"""

import re
import time
import logging
from pathlib import Path
from typing import Any, Optional

from .models import (
    PromptTemplate,
    PromptResult,
    PromptConfig,
    ChainStep,
    ChainConfig,
)

logger = logging.getLogger(__name__)


def _parse_frontmatter(content: str) -> tuple[dict[str, Any], str] | None:
    """
    Parse markdown content with a simple key: value frontmatter block.
    
    Supports the AI-DLC format:
        # Title
        ---
        **Key**: Value
        ---
        Body content
    
    Also supports standard YAML frontmatter:
        ---
        key: value
        ---
        Body content
    """
    lines = content.split("\n")
    metadata: dict[str, Any] = {}
    body_start = 0

    # Find the title (first # heading)
    title = ""
    for i, line in enumerate(lines):
        stripped = line.strip()
        if stripped.startswith("# "):
            title = stripped[2:].strip()
            break

    # Find frontmatter between --- markers
    fence_indices: list[int] = []
    for i, line in enumerate(lines):
        if line.strip() == "---":
            fence_indices.append(i)
            if len(fence_indices) == 2:
                break

    if len(fence_indices) >= 2:
        start, end = fence_indices[0], fence_indices[1]
        body_start = end + 1

        for line in lines[start + 1 : end]:
            stripped = line.strip()
            if not stripped:
                continue

            # Handle **Key**: Value format (AI-DLC)
            bold_match = re.match(r"\*\*(.+?)\*\*:\s*(.+)", stripped)
            if bold_match:
                key = bold_match.group(1).strip().lower().replace(" ", "_")
                value = bold_match.group(2).strip()
                metadata[key] = value
                continue

            # Handle standard YAML key: value
            yaml_match = re.match(r"^(\w[\w\-]*)\s*:\s*(.+)", stripped)
            if yaml_match:
                key = yaml_match.group(1).strip().lower().replace("-", "_")
                value = yaml_match.group(2).strip()
                # Parse lists
                if value.startswith("[") and value.endswith("]"):
                    value = [v.strip().strip("'\"") for v in value[1:-1].split(",")]
                metadata[key] = value

    if title and "title" not in metadata:
        metadata["title"] = title

    body = "\n".join(lines[body_start:]).strip()
    return metadata, body


class PromptEngine:
    """
    Load prompt templates, replace variables, and execute against LLM adapters.

    Usage:
        engine = PromptEngine(prompts_dir="prompt-library/sdlc")
        
        # Load a single prompt
        template = engine.load("code-generation")
        
        # See what variables are needed
        print(engine.get_variables(template))
        
        # Render with variables
        rendered = engine.render(template, {
            "PROJECT_NAME": "MyApp",
            "TECH_STACK": "Python + FastAPI",
        })
        
        # Execute against an LLM
        result = engine.execute(rendered, adapter=my_adapter)
        print(result.response)
    """

    VARIABLE_PATTERN = re.compile(r"\{\{(\w+)\}\}")

    def __init__(self, prompts_dir: str = ".", config: Optional[PromptConfig] = None):
        """
        Initialize the Prompt Engine.

        Args:
            prompts_dir: Root directory containing prompt templates.
            config: Default execution configuration.
        """
        self.prompts_dir = Path(prompts_dir)
        self.config = config or PromptConfig()
        self._template_cache: dict[str, PromptTemplate] = {}

    # ── Loading ────────────────────────────────────────────────────────

    def load(self, prompt_id: str) -> PromptTemplate:
        """
        Load a prompt template by its ID.

        Searches recursively through the prompts directory for a markdown file
        whose frontmatter contains a matching title or id.

        Args:
            prompt_id: The unique identifier of the prompt.

        Returns:
            The parsed PromptTemplate.

        Raises:
            FileNotFoundError: If no prompt with the given ID is found.
        """
        if prompt_id in self._template_cache:
            return self._template_cache[prompt_id]

        for md_file in self.prompts_dir.rglob("*.md"):
            if md_file.name == "README.md":
                continue
            template = self._parse_template(md_file)
            if template and template.id == prompt_id:
                self._template_cache[prompt_id] = template
                return template

        raise FileNotFoundError(
            f"Prompt template '{prompt_id}' not found in {self.prompts_dir}"
        )

    def load_all(self) -> list[PromptTemplate]:
        """
        Load all prompt templates from the prompts directory.

        Returns:
            List of all discovered PromptTemplate objects.
        """
        templates: list[PromptTemplate] = []
        for md_file in self.prompts_dir.rglob("*.md"):
            if md_file.name == "README.md":
                continue
            template = self._parse_template(md_file)
            if template:
                templates.append(template)
                self._template_cache[template.id] = template
        return templates

    def search(self, **kwargs: Any) -> list[PromptTemplate]:
        """
        Search for templates matching given criteria.

        Args:
            **kwargs: Field-value pairs to match (e.g., category="development",
                      language="python", sdlc_phase="04-development").

        Returns:
            List of matching PromptTemplate objects.
        """
        all_templates = self.load_all()
        results: list[PromptTemplate] = []

        for template in all_templates:
            match = True
            for key, value in kwargs.items():
                template_value = getattr(template, key, None)
                if template_value is None:
                    template_value = template.metadata.get(key)
                if template_value is None or str(template_value).lower() != str(value).lower():
                    match = False
                    break
            if match:
                results.append(template)

        return results

    # ── Rendering ──────────────────────────────────────────────────────

    def render(self, template: PromptTemplate, variables: dict[str, Any]) -> str:
        """
        Replace {{VARIABLES}} in the template content with provided values.

        Args:
            template: The prompt template to render.
            variables: Dictionary of variable names to values.

        Returns:
            The rendered prompt string.

        Raises:
            ValueError: If unresolved variables remain after rendering.
        """
        rendered = template.content
        for var_name, var_value in variables.items():
            rendered = rendered.replace(f"{{{{{var_name}}}}}", str(var_value))

        # Check for unresolved variables
        unresolved = self.VARIABLE_PATTERN.findall(rendered)
        if unresolved:
            raise ValueError(
                f"Unresolved variables in prompt '{template.id}': {unresolved}"
            )

        return rendered

    def render_partial(
        self, template: PromptTemplate, variables: dict[str, Any]
    ) -> str:
        """
        Replace available variables, leaving unresolved ones as-is.

        Useful for multi-step rendering where not all variables are
        available at once.

        Args:
            template: The prompt template to render.
            variables: Dictionary of available variable names to values.

        Returns:
            The partially rendered prompt string.
        """
        rendered = template.content
        for var_name, var_value in variables.items():
            rendered = rendered.replace(f"{{{{{var_name}}}}}", str(var_value))
        return rendered

    def get_variables(self, template: PromptTemplate) -> list[str]:
        """
        Extract all variable names from a template.

        Args:
            template: The prompt template to inspect.

        Returns:
            Deduplicated list of variable names.
        """
        return list(set(self.VARIABLE_PATTERN.findall(template.content)))

    # ── Execution ──────────────────────────────────────────────────────

    def execute(
        self,
        rendered_prompt: str,
        adapter: Any,
        system_prompt: Optional[str] = None,
        config: Optional[PromptConfig] = None,
    ) -> PromptResult:
        """
        Execute a rendered prompt using the provided LLM adapter.

        The adapter must implement a `generate()` method that accepts:
            prompt, system_prompt, model, temperature, max_tokens
        and returns a dict with "content" and optionally "usage".

        Args:
            rendered_prompt: The fully rendered prompt text.
            adapter: An LLM adapter instance (OpenAI, Anthropic, etc.).
            system_prompt: Optional system prompt to prepend.
            config: Optional execution config (overrides engine defaults).

        Returns:
            PromptResult with the response or error details.
        """
        cfg = config or self.config
        start_time = time.time()

        try:
            response = adapter.generate(
                prompt=rendered_prompt,
                system_prompt=system_prompt,
                model=cfg.model,
                temperature=cfg.temperature,
                max_tokens=cfg.max_tokens,
            )
            elapsed_ms = int((time.time() - start_time) * 1000)

            return PromptResult(
                prompt_id="executed",
                rendered_prompt=rendered_prompt,
                response=response.get("content", ""),
                model=cfg.model,
                token_usage=response.get("usage", {}),
                success=True,
                latency_ms=elapsed_ms,
            )
        except Exception as e:
            elapsed_ms = int((time.time() - start_time) * 1000)
            logger.error("Prompt execution failed: %s", str(e))

            return PromptResult(
                prompt_id="executed",
                rendered_prompt=rendered_prompt,
                response="",
                model=cfg.model,
                success=False,
                error=str(e),
                latency_ms=elapsed_ms,
            )

    # ── Chain Execution ────────────────────────────────────────────────

    def chain(
        self,
        chain_config: ChainConfig,
        adapter: Any,
        initial_variables: Optional[dict[str, Any]] = None,
        system_prompt: Optional[str] = None,
    ) -> list[PromptResult]:
        """
        Execute a multi-step prompt chain.

        Each step can inject the previous step's output and accumulate
        context across the chain.

        Args:
            chain_config: Chain configuration with steps.
            adapter: LLM adapter instance.
            initial_variables: Variables available to all steps.
            system_prompt: Optional system prompt for all steps.

        Returns:
            List of PromptResult objects, one per step.
        """
        results: list[PromptResult] = []
        context: dict[str, str] = {}
        variables = dict(initial_variables or {})

        logger.info("Starting chain '%s' with %d steps", chain_config.name, len(chain_config.steps))

        for i, step in enumerate(chain_config.steps):
            logger.info("Executing step %d: prompt '%s'", i + 1, step.prompt_id)

            # Merge step variables with accumulated context
            step_vars = {**variables, **step.variables}

            if step.use_previous_output and results:
                last_successful = next(
                    (r for r in reversed(results) if r.success), None
                )
                if last_successful:
                    step_vars["PREVIOUS_OUTPUT"] = last_successful.response

            # Inject outputs from specific dependencies
            for dep_idx in step.depends_on:
                if dep_idx < len(results) and results[dep_idx].success:
                    dep_key = chain_config.steps[dep_idx].output_key
                    step_vars[f"STEP_{dep_idx + 1}_OUTPUT"] = results[dep_idx].response
                    step_vars[dep_key] = results[dep_idx].response

            # Load, render, and execute
            try:
                template = self.load(step.prompt_id)
                rendered = self.render_partial(template, step_vars)
                result = self.execute(rendered, adapter, system_prompt=system_prompt)
                result.prompt_id = step.prompt_id

                if result.success:
                    context[step.output_key] = result.response
                    logger.info("Step %d succeeded (%d ms)", i + 1, result.latency_ms)
                else:
                    logger.warning("Step %d failed: %s", i + 1, result.error)

                    if chain_config.stop_on_failure:
                        results.append(result)
                        logger.error("Chain halted at step %d due to failure", i + 1)
                        break

                results.append(result)

            except Exception as e:
                logger.error("Step %d error: %s", i + 1, str(e))
                result = PromptResult(
                    prompt_id=step.prompt_id,
                    rendered_prompt="",
                    response="",
                    model=self.config.model,
                    success=False,
                    error=str(e),
                )
                results.append(result)

                if chain_config.stop_on_failure:
                    break

        success_count = sum(1 for r in results if r.success)
        logger.info(
            "Chain '%s' completed: %d/%d steps succeeded",
            chain_config.name, success_count, len(chain_config.steps),
        )

        return results

    # ── Validation ─────────────────────────────────────────────────────

    def validate_template(self, template: PromptTemplate) -> list[str]:
        """
        Validate a prompt template for completeness and correctness.

        Returns:
            List of validation error messages (empty = valid).
        """
        errors: list[str] = []

        if not template.id:
            errors.append("Missing prompt ID")
        if not template.title:
            errors.append("Missing prompt title")
        if not template.version:
            errors.append("Missing version")
        elif not re.match(r"^\d+\.\d+\.\d+$", template.version):
            errors.append(f"Invalid version format: {template.version} (expected SemVer)")
        if not template.content.strip():
            errors.append("Prompt body is empty")
        if not template.variables:
            logger.info("Prompt '%s' has no variables (static prompt)", template.id)

        return errors

    def validate_all(self) -> dict[str, list[str]]:
        """
        Validate all prompts in the library.

        Returns:
            Dictionary mapping prompt IDs to their validation errors.
            Empty dict means all prompts are valid.
        """
        all_errors: dict[str, list[str]] = {}
        templates = self.load_all()

        for template in templates:
            errors = self.validate_template(template)
            if errors:
                all_errors[template.id] = errors

        return all_errors

    # ── Internal ───────────────────────────────────────────────────────

    def _parse_template(self, file_path: Path) -> Optional[PromptTemplate]:
        """Parse a markdown file into a PromptTemplate."""
        try:
            content = file_path.read_text(encoding="utf-8")
        except Exception:
            return None

        result = _parse_frontmatter(content)
        if result is None:
            return None

        metadata, body = result

        if not metadata:
            return None

        # Derive ID from title or filename
        title = metadata.get("title", "")
        prompt_id = (
            title.lower()
            .replace(" ", "-")
            .replace(":", "")
            .replace("/", "-")
            .replace(".", "-")
            .strip("-")
        )

        if not prompt_id:
            prompt_id = file_path.stem

        variables = list(set(self.VARIABLE_PATTERN.findall(body)))

        return PromptTemplate(
            id=prompt_id,
            title=title,
            version=metadata.get("version", "0.0.0"),
            category=metadata.get("phase", metadata.get("category", "")),
            content=body,
            variables=variables,
            tags=metadata.get("tags", []),
            sdlc_phase=metadata.get("phase", metadata.get("sdlc_phase")),
            language=metadata.get("language"),
            file_path=str(file_path),
            metadata=metadata,
        )
