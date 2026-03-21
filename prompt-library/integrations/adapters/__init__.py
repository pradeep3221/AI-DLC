"""Model-agnostic adapter layer for prompt execution."""

from .base import BasePromptAdapter
from .anthropic_adapter import AnthropicAdapter
from .openai_adapter import OpenAIAdapter

__all__ = ["BasePromptAdapter", "AnthropicAdapter", "OpenAIAdapter"]
