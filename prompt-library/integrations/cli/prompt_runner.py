"""
CLI Prompt Runner
Execute prompts from the library against any configured model adapter.

Usage:
    python -m integrations.cli.prompt_runner \
        --prompt-id code-gen-python-001 \
        --model claude-opus-4 \
        --input '{"user_story": "Build a REST API"}'
"""

import argparse
import json
import sys
import re
import yaml
from pathlib import Path
from typing import Any

# Add parent paths for imports
ROOT = Path(__file__).parent.parent.parent
sys.path.insert(0, str(ROOT))

from integrations.adapters.base import AdapterConfig, PromptRequest
from integrations.adapters.anthropic_adapter import AnthropicAdapter
from integrations.adapters.openai_adapter import OpenAIAdapter


ADAPTER_MAP = {
    "claude-opus-4": ("anthropic", "claude-opus-4-20250514", "ANTHROPIC_API_KEY"),
    "claude-sonnet": ("anthropic", "claude-sonnet-4-20250514", "ANTHROPIC_API_KEY"),
    "gpt-4o": ("openai", "gpt-4o", "OPENAI_API_KEY"),
    "gpt-4": ("openai", "gpt-4", "OPENAI_API_KEY"),
}


def find_prompt(prompt_id: str) -> tuple[dict[str, Any], str] | None:
    """Locate and load a prompt by ID."""
    for filepath in ROOT.rglob("*.md"):
        if filepath.name == "README.md":
            continue
        content = filepath.read_text(encoding="utf-8")
        match = re.match(r"^---\s*\n(.*?)\n---\s*\n(.*)$", content, re.DOTALL)
        if match:
            try:
                metadata = yaml.safe_load(match.group(1))
                if metadata and metadata.get("id") == prompt_id:
                    return metadata, match.group(2).strip()
            except yaml.YAMLError:
                continue
    return None


def load_system_prompt() -> str:
    """Load the default system prompt."""
    sys_prompt_path = ROOT / "core-prompts" / "system-prompts.md"
    if sys_prompt_path.exists():
        return sys_prompt_path.read_text(encoding="utf-8")
    return "You are an expert software engineer. Follow all provided guidelines precisely."


def create_adapter(model_key: str):
    """Create the appropriate adapter for a model key."""
    if model_key not in ADAPTER_MAP:
        print(f"Unknown model: {model_key}")
        print(f"Available: {', '.join(ADAPTER_MAP.keys())}")
        sys.exit(1)

    provider, model_name, api_env = ADAPTER_MAP[model_key]
    config = AdapterConfig(
        api_key_env_var=api_env,
        model_name=model_name,
    )

    if provider == "anthropic":
        return AnthropicAdapter(config)
    elif provider == "openai":
        return OpenAIAdapter(config)
    else:
        print(f"Unsupported provider: {provider}")
        sys.exit(1)


def main():
    parser = argparse.ArgumentParser(description="Execute a prompt from the library")
    parser.add_argument("--prompt-id", required=True, help="Prompt ID to execute")
    parser.add_argument("--model", required=True, help="Model key (e.g., claude-opus-4)")
    parser.add_argument("--input", default="{}", help="JSON string of input variables")
    parser.add_argument("--output", default=None, help="Output file path (optional)")
    parser.add_argument("--verbose", action="store_true", help="Show verbose output")
    args = parser.parse_args()

    # Load prompt
    result = find_prompt(args.prompt_id)
    if result is None:
        print(f"Prompt not found: {args.prompt_id}")
        sys.exit(1)

    metadata, prompt_body = result

    # Parse inputs
    try:
        inputs = json.loads(args.input)
    except json.JSONDecodeError as e:
        print(f"Invalid JSON input: {e}")
        sys.exit(1)

    # Create adapter
    adapter = create_adapter(args.model)

    # Compose prompt
    composed = adapter.compose_prompt(prompt_body, inputs)

    # Build guardrail paths
    guardrails = []
    for dep in metadata.get("depends_on", []):
        guardrail_path = ROOT / "guardrails" / f"{dep}.yaml"
        if guardrail_path.exists():
            guardrails.append(str(guardrail_path))

    # Execute
    request = PromptRequest(
        system_prompt=load_system_prompt(),
        user_prompt=composed,
        guardrail_paths=guardrails,
    )

    if args.verbose:
        print(f"\n  Prompt:  {args.prompt_id} v{metadata.get('version', '?')}")
        print(f"  Model:   {args.model}")
        print(f"  Inputs:  {inputs}")
        print(f"  Guards:  {len(guardrails)} guardrail(s)")
        print("=" * 60)

    response = adapter.execute_prompt(request)

    print(f"\n{response.response}")

    if args.verbose:
        print("\n" + "=" * 60)
        print(f"  Tokens: {response.tokens_used} | Latency: {response.latency_ms}ms")

    # Save output
    if args.output:
        output_path = Path(args.output)
        output_path.parent.mkdir(parents=True, exist_ok=True)
        output_data = {
            "prompt_id": args.prompt_id,
            "model": response.model,
            "response": response.response,
            "tokens_used": response.tokens_used,
            "latency_ms": response.latency_ms,
        }
        with open(output_path, "w", encoding="utf-8") as f:
            json.dump(output_data, f, indent=2)
        print(f"\n  Output saved to: {output_path}")


if __name__ == "__main__":
    main()
