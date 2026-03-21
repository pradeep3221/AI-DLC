"""
Prompt Engine — Load, render, and execute prompt templates.

The Prompt Engine is the core runtime for the AI-DLC prompt library.
It provides:
- Template loading from markdown files with frontmatter metadata
- Variable rendering with {{placeholder}} substitution
- Multi-step chain execution with context passing
- LLM adapter integration for prompt execution
- Validation of prompt templates and outputs

Usage:
    from engine import PromptEngine
    
    engine = PromptEngine(prompts_dir="prompt-library")
    template = engine.load("code-generation")
    rendered = engine.render(template, {"TECH_STACK": "Python", "PROJECT_NAME": "MyApp"})
    result = engine.execute(rendered, adapter=my_adapter)
"""

from .template_engine import PromptEngine
from .models import PromptTemplate, PromptResult, PromptConfig, OutputFormat

__all__ = [
    "PromptEngine",
    "PromptTemplate",
    "PromptResult",
    "PromptConfig",
    "OutputFormat",
]
