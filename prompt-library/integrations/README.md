# Tool Integration Layer

## Overview
The integration layer provides model-agnostic adapters that allow prompts from this library
to be executed against any supported LLM provider or IDE tool — without modifying the prompts.

## Architecture
```
integrations/
├── README.md
├── adapter-spec.yaml          # Adapter interface specification
├── adapters/
│   ├── __init__.py
│   ├── base.py                # Abstract adapter
│   ├── anthropic_adapter.py   # Claude / Anthropic
│   ├── openai_adapter.py      # GPT / OpenAI
│   └── ollama_adapter.py      # Local models via Ollama (planned)
├── cli/
│   └── prompt_runner.py       # CLI tool to execute prompts
└── ci/
    └── github-actions.yaml    # GH Actions integration
```

## Supported Platforms
| Platform | Adapter | Status |
|----------|---------|--------|
| Anthropic (Claude) | `anthropic_adapter.py` | Stable |
| OpenAI (GPT-4o) | `openai_adapter.py` | Stable |
| Azure OpenAI | `openai_adapter.py` (with base_url) | Stable |
| GitHub Copilot | via GitHub Models API | Planned |
| Ollama (Local) | `ollama_adapter.py` | Planned |

## Usage
```bash
# Run a single prompt
python -m integrations.cli.prompt_runner \
  --prompt-id code-gen-python-001 \
  --model claude-opus-4 \
  --input '{"user_story": "Create a REST API for user management"}'

# With verbose output
python -m integrations.cli.prompt_runner \
  --prompt-id code-review-001 \
  --model gpt-4o \
  --input '{"source_code": "def hello(): pass", "language": "python"}' \
  --verbose

# Save output to file
python -m integrations.cli.prompt_runner \
  --prompt-id api-docs-001 \
  --model claude-opus-4 \
  --input '{"source_code": "..."}' \
  --output results/api-docs.json
```

## Adding a New Adapter
1. Create a new file in `adapters/` inheriting from `BasePromptAdapter`
2. Implement the `execute_prompt()` method
3. Register the adapter in `cli/prompt_runner.py` ADAPTER_MAP
4. Add tests for the adapter
