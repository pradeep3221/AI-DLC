# Prompt Testing Framework

## Overview
Automated testing for prompt quality, regression detection, and model compatibility.

## Structure
```
tests/
├── README.md
├── conftest.py                  # Shared fixtures
├── config.yaml                  # Test configuration
├── golden/                      # Golden output references
│   ├── code-gen-python-001.yaml
│   └── ...
├── evaluators/                  # Scoring modules
│   ├── __init__.py
│   ├── code_quality.py
│   ├── safety_check.py
│   ├── format_compliance.py
│   └── semantic_similarity.py
├── test_code_generation.py      # Code gen prompt tests
├── test_guardrails.py           # Guardrail enforcement tests
└── test_regression.py           # Regression suite
```

## Running Tests
```bash
# Run all tests
pytest tests/ -v

# Run with specific model
pytest tests/ -v --model=claude-opus-4

# Run only regression tests
pytest tests/ -v -m regression

# Run only unit tests (no LLM calls)
pytest tests/ -v -m unit

# Run safety checks
pytest tests/ -v -m safety
```

## Test Categories
| Marker | Purpose |
|--------|---------|
| `@pytest.mark.unit` | Single prompt validation (offline) |
| `@pytest.mark.integration` | Multi-prompt chain validation (requires LLM) |
| `@pytest.mark.regression` | Output stability checks |
| `@pytest.mark.safety` | Guardrail enforcement |
| `@pytest.mark.model_compat` | Cross-model compatibility |

## Adding New Tests
1. Create a golden output YAML in `tests/golden/` with the prompt ID
2. Add test cases with inputs, expected outputs, and format expectations
3. Write test functions using the shared fixtures (`prompt_loader`, `golden_output`)
4. Mark tests with appropriate pytest markers
