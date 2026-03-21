# Prompt Engine

> Core runtime for the AI-DLC Prompt Library — load, render, and execute prompt templates.

## Overview

The Prompt Engine provides a Python API for working with the prompt library programmatically:

- **Load** — Discover and parse prompt templates from markdown files
- **Render** — Replace `{{VARIABLES}}` with actual values
- **Execute** — Send rendered prompts to LLM adapters (OpenAI, Anthropic, etc.)
- **Chain** — Orchestrate multi-step prompt workflows with context passing
- **Validate** — Check prompt templates for correctness and completeness

## Quick Start

```python
from engine import PromptEngine

# Initialize with prompts directory
engine = PromptEngine(prompts_dir="prompt-library")

# Load a prompt by ID
template = engine.load("code-generation-prompt")

# Check what variables are needed
print(engine.get_variables(template))
# ['PROJECT_NAME', 'TECH_STACK', 'ARCHITECTURE', ...]

# Render with your project's values
rendered = engine.render(template, {
    "PROJECT_NAME": "MyApp",
    "TECH_STACK": "Python + FastAPI",
    "ARCHITECTURE": "Clean Architecture",
    "BOLT_DEFINITION": "Create user registration endpoint",
    "EXISTING_CODE": "# existing patterns...",
    "USER_STORY": "As a user, I want to register...",
    "CODING_STANDARDS": "PEP 8, type hints required",
})
```

## Executing Against an LLM

```python
from engine import PromptEngine, PromptConfig
from integrations.adapters.openai_adapter import OpenAIAdapter
from integrations.adapters.base import AdapterConfig

# Configure the adapter
adapter_config = AdapterConfig(
    api_key_env_var="OPENAI_API_KEY",
    model_name="gpt-4o",
)
adapter = OpenAIAdapter(adapter_config)

# Configure execution
engine = PromptEngine(
    prompts_dir="prompt-library",
    config=PromptConfig(model="gpt-4o", temperature=0.3),
)

# Load, render, execute
template = engine.load("code-generation-prompt")
rendered = engine.render(template, variables)
result = engine.execute(rendered, adapter, system_prompt="You are a senior engineer.")

if result.success:
    print(result.response)
    print(f"Tokens: {result.token_usage}")
    print(f"Latency: {result.latency_ms}ms")
else:
    print(f"Error: {result.error}")
```

## Multi-Step Chains

```python
from engine import PromptEngine
from engine.models import ChainConfig, ChainStep

engine = PromptEngine(prompts_dir="prompt-library")

# Define a chain: Requirements → Architecture → Code Generation
chain = ChainConfig(
    name="feature-development",
    description="End-to-end feature development workflow",
    steps=[
        ChainStep(
            prompt_id="user-story-generation",
            variables={"FEATURE": "User authentication"},
            output_key="requirements",
        ),
        ChainStep(
            prompt_id="system-design",
            use_previous_output=True,
            depends_on=[0],
            output_key="architecture",
        ),
        ChainStep(
            prompt_id="code-generation-prompt",
            use_previous_output=True,
            depends_on=[0, 1],
            output_key="code",
        ),
    ],
    stop_on_failure=True,
)

results = engine.chain(chain, adapter, initial_variables={
    "PROJECT_NAME": "MyApp",
    "TECH_STACK": "Python + FastAPI",
})

for i, result in enumerate(results):
    print(f"Step {i+1}: {'✅' if result.success else '❌'} ({result.latency_ms}ms)")
```

## Validation

```python
engine = PromptEngine(prompts_dir="prompt-library")

# Validate a single template
template = engine.load("code-generation-prompt")
errors = engine.validate_template(template)
if errors:
    for error in errors:
        print(f"  ❌ {error}")

# Validate entire library
all_errors = engine.validate_all()
if all_errors:
    for prompt_id, errors in all_errors.items():
        print(f"\n{prompt_id}:")
        for error in errors:
            print(f"  ❌ {error}")
else:
    print("✅ All prompts valid")
```

## Search

```python
engine = PromptEngine(prompts_dir="prompt-library")

# Find all development-phase prompts
dev_prompts = engine.search(category="Development")

# Find Python-specific prompts
python_prompts = engine.search(language="python")
```

## Module Structure

```
engine/
├── __init__.py           # Public API exports
├── models.py             # Data models (PromptTemplate, PromptResult, etc.)
├── template_engine.py    # Core engine: load, render, execute, chain
├── README.md             # This file
└── tests/
    └── test_engine.py    # Unit tests
```

## Running Tests

```bash
cd prompt-library
python -m pytest engine/tests/ -v
```
