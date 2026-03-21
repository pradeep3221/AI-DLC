"""
Anthropic (Claude) Adapter
Implements the BasePromptAdapter for Anthropic's Claude models.
"""

from .base import BasePromptAdapter, AdapterConfig, PromptRequest, PromptResponse


class AnthropicAdapter(BasePromptAdapter):
    """Adapter for Anthropic Claude models."""

    def __init__(self, config: AdapterConfig):
        super().__init__(config)
        try:
            import anthropic
            self.client = anthropic.Anthropic(api_key=self.api_key)
        except ImportError:
            raise ImportError("Install anthropic: pip install anthropic")

    def execute_prompt(self, request: PromptRequest) -> PromptResponse:
        """Execute prompt via Anthropic API."""

        def _call():
            return self.client.messages.create(
                model=self.config.model_name,
                max_tokens=self.config.max_tokens,
                system=request.system_prompt,
                messages=[
                    {"role": "user", "content": request.user_prompt}
                ],
                temperature=self.config.temperature,
            )

        raw_response, latency_ms = self.measure_execution(_call)

        response_text = ""
        if raw_response.content:
            response_text = raw_response.content[0].text

        tokens_used = (
            raw_response.usage.input_tokens + raw_response.usage.output_tokens
        )

        result = PromptResponse(
            response=response_text,
            model=self.config.model_name,
            tokens_used=tokens_used,
            latency_ms=latency_ms,
            raw_response=raw_response,
        )

        # Validate against guardrails if provided
        if request.guardrail_paths:
            validation = self.validate_response(response_text, request.guardrail_paths)
            if not validation.passed:
                result.response = (
                    "GUARDRAIL VIOLATIONS:\n"
                    + "\n".join(f"  - {v}" for v in validation.violations)
                    + f"\n\n---\n\n{response_text}"
                )

        return result
