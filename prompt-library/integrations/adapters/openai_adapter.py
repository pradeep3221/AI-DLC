"""
OpenAI (GPT) Adapter
Implements the BasePromptAdapter for OpenAI models.
Also works with Azure OpenAI by setting base_url.
"""

from .base import BasePromptAdapter, AdapterConfig, PromptRequest, PromptResponse


class OpenAIAdapter(BasePromptAdapter):
    """Adapter for OpenAI GPT models (and Azure OpenAI)."""

    def __init__(self, config: AdapterConfig):
        super().__init__(config)
        try:
            from openai import OpenAI
            kwargs = {"api_key": self.api_key}
            if self.config.base_url:
                kwargs["base_url"] = self.config.base_url
            self.client = OpenAI(**kwargs)
        except ImportError:
            raise ImportError("Install openai: pip install openai")

    def execute_prompt(self, request: PromptRequest) -> PromptResponse:
        """Execute prompt via OpenAI API."""

        def _call():
            return self.client.chat.completions.create(
                model=self.config.model_name,
                max_tokens=self.config.max_tokens,
                temperature=self.config.temperature,
                messages=[
                    {"role": "system", "content": request.system_prompt},
                    {"role": "user", "content": request.user_prompt},
                ],
            )

        raw_response, latency_ms = self.measure_execution(_call)

        response_text = raw_response.choices[0].message.content or ""
        tokens_used = raw_response.usage.total_tokens if raw_response.usage else 0

        result = PromptResponse(
            response=response_text,
            model=self.config.model_name,
            tokens_used=tokens_used,
            latency_ms=latency_ms,
            raw_response=raw_response,
        )

        if request.guardrail_paths:
            validation = self.validate_response(response_text, request.guardrail_paths)
            if not validation.passed:
                result.response = (
                    "GUARDRAIL VIOLATIONS:\n"
                    + "\n".join(f"  - {v}" for v in validation.violations)
                    + f"\n\n---\n\n{response_text}"
                )

        return result
