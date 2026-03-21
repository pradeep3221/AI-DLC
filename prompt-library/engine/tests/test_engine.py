"""
Tests for the Prompt Engine.
"""

import pytest
from pathlib import Path

from engine.models import PromptTemplate, PromptConfig, ChainStep, ChainConfig, OutputFormat
from engine.template_engine import PromptEngine, _parse_frontmatter


# ── Frontmatter Parsing ──────────────────────────────────────────────


class TestParseFrontmatter:
    """Tests for the frontmatter parser."""

    def test_parse_ai_dlc_format(self):
        content = """# My Prompt

---

**Phase**: Development
**Version**: 1.0.0
**Agents**: Coding Agent

---

## Body

This is the prompt body with {{VARIABLE}}.
"""
        metadata, body = _parse_frontmatter(content)
        assert metadata["title"] == "My Prompt"
        assert metadata["phase"] == "Development"
        assert metadata["version"] == "1.0.0"
        assert metadata["agents"] == "Coding Agent"
        assert "{{VARIABLE}}" in body

    def test_parse_yaml_format(self):
        content = """---
title: Code Generation
version: 2.0.0
category: development
tags: [python, code-gen, backend]
---

Generate code for {{TASK}}.
"""
        metadata, body = _parse_frontmatter(content)
        assert metadata["title"] == "Code Generation"
        assert metadata["version"] == "2.0.0"
        assert isinstance(metadata["tags"], list)
        assert "python" in metadata["tags"]
        assert "{{TASK}}" in body

    def test_parse_no_frontmatter(self):
        content = "Just plain text without frontmatter."
        metadata, body = _parse_frontmatter(content)
        assert metadata == {}


# ── Template Model ────────────────────────────────────────────────────


class TestPromptTemplate:
    """Tests for the PromptTemplate model."""

    def test_create_template(self):
        template = PromptTemplate(
            id="test-prompt",
            title="Test Prompt",
            version="1.0.0",
            category="testing",
            content="Hello {{NAME}}, welcome to {{PROJECT}}.",
            variables=["NAME", "PROJECT"],
        )
        assert template.id == "test-prompt"
        assert len(template.variables) == 2
        assert template.tags == []

    def test_default_values(self):
        template = PromptTemplate(
            id="t", title="T", version="1.0.0", category="c", content="body", variables=[]
        )
        assert template.tags == []
        assert template.sdlc_phase is None
        assert template.language is None
        assert template.metadata == {}


# ── Prompt Config ─────────────────────────────────────────────────────


class TestPromptConfig:
    """Tests for the PromptConfig model."""

    def test_defaults(self):
        config = PromptConfig()
        assert config.model == "gpt-4o"
        assert config.temperature == 0.3
        assert config.max_tokens == 4096
        assert config.output_format == OutputFormat.MARKDOWN

    def test_custom_config(self):
        config = PromptConfig(model="claude-opus-4", temperature=0.7, max_tokens=8192)
        assert config.model == "claude-opus-4"
        assert config.temperature == 0.7


# ── Prompt Engine ─────────────────────────────────────────────────────


class TestPromptEngine:
    """Tests for the PromptEngine core functionality."""

    @pytest.fixture
    def engine(self):
        return PromptEngine(prompts_dir=".", config=PromptConfig())

    @pytest.fixture
    def sample_template(self):
        return PromptTemplate(
            id="sample",
            title="Sample Prompt",
            version="1.0.0",
            category="testing",
            content="Generate {{LANGUAGE}} code for {{TASK}} in project {{PROJECT_NAME}}.",
            variables=["LANGUAGE", "TASK", "PROJECT_NAME"],
        )

    def test_render_all_variables(self, engine, sample_template):
        rendered = engine.render(
            sample_template,
            {"LANGUAGE": "Python", "TASK": "REST API", "PROJECT_NAME": "MyApp"},
        )
        assert "Python" in rendered
        assert "REST API" in rendered
        assert "MyApp" in rendered
        assert "{{" not in rendered

    def test_render_missing_variables_raises(self, engine, sample_template):
        with pytest.raises(ValueError, match="Unresolved variables"):
            engine.render(sample_template, {"LANGUAGE": "Python"})

    def test_render_partial(self, engine, sample_template):
        rendered = engine.render_partial(
            sample_template, {"LANGUAGE": "Python"}
        )
        assert "Python" in rendered
        assert "{{TASK}}" in rendered
        assert "{{PROJECT_NAME}}" in rendered

    def test_get_variables(self, engine, sample_template):
        variables = engine.get_variables(sample_template)
        assert set(variables) == {"LANGUAGE", "TASK", "PROJECT_NAME"}

    def test_validate_template_valid(self, engine, sample_template):
        errors = engine.validate_template(sample_template)
        assert errors == []

    def test_validate_template_missing_id(self, engine):
        template = PromptTemplate(
            id="", title="Test", version="1.0.0", category="c", content="body", variables=[]
        )
        errors = engine.validate_template(template)
        assert any("Missing prompt ID" in e for e in errors)

    def test_validate_template_bad_version(self, engine):
        template = PromptTemplate(
            id="test", title="Test", version="abc", category="c", content="body", variables=[]
        )
        errors = engine.validate_template(template)
        assert any("Invalid version" in e for e in errors)

    def test_validate_template_empty_body(self, engine):
        template = PromptTemplate(
            id="test", title="Test", version="1.0.0", category="c", content="  ", variables=[]
        )
        errors = engine.validate_template(template)
        assert any("empty" in e.lower() for e in errors)


# ── Execution ─────────────────────────────────────────────────────────


class MockAdapter:
    """Mock LLM adapter for testing."""

    def __init__(self, response: str = "Mock response", fail: bool = False):
        self.response = response
        self.fail = fail
        self.last_prompt = None
        self.call_count = 0

    def generate(self, prompt, system_prompt=None, model=None, temperature=None, max_tokens=None):
        self.last_prompt = prompt
        self.call_count += 1
        if self.fail:
            raise RuntimeError("Mock adapter failure")
        return {"content": self.response, "usage": {"prompt_tokens": 100, "completion_tokens": 50}}


class TestPromptExecution:
    """Tests for prompt execution against adapters."""

    def test_execute_success(self):
        engine = PromptEngine()
        adapter = MockAdapter(response="Generated code here")
        result = engine.execute("Generate Python code", adapter)

        assert result.success is True
        assert result.response == "Generated code here"
        assert result.token_usage["prompt_tokens"] == 100
        assert result.latency_ms >= 0

    def test_execute_failure(self):
        engine = PromptEngine()
        adapter = MockAdapter(fail=True)
        result = engine.execute("Generate code", adapter)

        assert result.success is False
        assert "Mock adapter failure" in result.error

    def test_execute_with_system_prompt(self):
        engine = PromptEngine()
        adapter = MockAdapter()
        engine.execute("task", adapter, system_prompt="You are an expert.")
        # Adapter received the call (no exception)
        assert adapter.call_count == 1


# ── Chain Execution ───────────────────────────────────────────────────


class TestChainExecution:
    """Tests for multi-step chain execution."""

    def test_simple_chain(self, tmp_path):
        # Create temp prompt files
        prompt1 = tmp_path / "step1.md"
        prompt1.write_text("""# Step One

---

**Phase**: Planning
**Version**: 1.0.0

---

Plan the {{TASK}}.
""")
        prompt2 = tmp_path / "step2.md"
        prompt2.write_text("""# Step Two

---

**Phase**: Development
**Version**: 1.0.0

---

Implement based on: {{PREVIOUS_OUTPUT}}
""")

        engine = PromptEngine(prompts_dir=str(tmp_path))
        adapter = MockAdapter(response="Plan complete")

        chain = ChainConfig(
            name="test-chain",
            steps=[
                ChainStep(prompt_id="step-one", variables={"TASK": "API design"}),
                ChainStep(prompt_id="step-two", use_previous_output=True),
            ],
        )

        results = engine.chain(chain, adapter)
        assert len(results) == 2
        assert all(r.success for r in results)
        assert adapter.call_count == 2

    def test_chain_stops_on_failure(self, tmp_path):
        prompt1 = tmp_path / "fail.md"
        prompt1.write_text("""# Fail Step

---

**Phase**: Test
**Version**: 1.0.0

---

This will fail: {{X}}.
""")

        engine = PromptEngine(prompts_dir=str(tmp_path))
        adapter = MockAdapter(fail=True)

        chain = ChainConfig(
            name="fail-chain",
            stop_on_failure=True,
            steps=[
                ChainStep(prompt_id="fail-step", variables={"X": "test"}),
                ChainStep(prompt_id="fail-step", variables={"X": "test2"}),
            ],
        )

        results = engine.chain(chain, adapter)
        assert len(results) == 1  # Stopped after first failure
        assert results[0].success is False
