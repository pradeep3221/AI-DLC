# Changelog

All notable changes to the Prompt Library are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

#### SDLC Prompts
- **Debugging & Optimization prompt** (`sdlc/04-development/debugging.md`) — Root cause analysis, memory leak detection, performance profiling, concurrency bug analysis
- **Code Standards Review prompt** (`sdlc/04-development/code-standards-review.md`) — Automated standards enforcement with language-specific extensions

#### Project Types
- **Greenfield Project Bootstrap** (`project-types/greenfield/project-bootstrap.md`) — Discovery, scaffolding, and first feature implementation
- **Feature Enhancement** (`project-types/enhancement/feature-enhancement.md`) — Impact analysis, design, testing, and documentation for existing codebases
- **Cloud Migration Assessment** (`project-types/cloud-migration/migration-assessment.md`) — 6 Rs framework, service mapping, phased migration plans
- **Digital Transformation** (`project-types/digital-transformation/process-reimagine.md`) — Process discovery, to-be design, and implementation roadmap

#### Meta-Prompts
- **Prompt Generator** (`meta-prompts/prompt-generator.md`) — Generate new prompt templates following AI-DLC conventions
- **Prompt Improver** (`meta-prompts/prompt-improver.md`) — Analyze and optimize existing prompts with 10-dimension scoring
- **Super Prompt Orchestrator** (`meta-prompts/super-prompt.md`) — Master prompt for multi-step workflow orchestration with context management

#### AI Tool Configurations
- **GitHub Copilot instructions** (`tool-configs/copilot-instructions.md`) — Custom instructions template for `.github/copilot-instructions.md`
- **Cursor rules** (`tool-configs/.cursorrules`) — Project-level rules template for Cursor AI
- **Claude Code context** (`tool-configs/CLAUDE.md`) — Project context template for Claude Code
- **Windsurf rules** (`tool-configs/.windsurfrules`) — Rules template for Windsurf / Codeium
- **Gravity config** (`tool-configs/gravity-config.yaml`) — YAML configuration template for Gravity AI
- **Universal AI instructions** (`tool-configs/.ai-instructions.md`) — Generic instruction file for any AI tool
- **Tool configs README** (`tool-configs/README.md`) — Setup guide for all supported tools

#### Prompt Engine
- **Engine module** (`engine/`) — Core runtime with template loading, variable rendering, LLM execution, and chain orchestration
- **Models** (`engine/models.py`) — Data models: PromptTemplate, PromptResult, PromptConfig, ChainStep, ChainConfig
- **Template Engine** (`engine/template_engine.py`) — Load, render, execute, chain, validate, and search capabilities
- **Engine tests** (`engine/tests/test_engine.py`) — Comprehensive test suite for engine functionality
- **Engine README** (`engine/README.md`) — API documentation and usage examples

#### Languages
- **Go code generation** (`languages/go/code-generation-go.md`) — Idiomatic Go patterns, table-driven tests, Chi router, pgx database access

#### Documentation
- **Versioning Strategy** (`docs/VERSIONING-STRATEGY.md`) — Prompt-as-Code versioning, lifecycle management, Git workflow
- This CHANGELOG

## [1.0.0] - 2026-03-20

### Added
- Initial prompt library release
- SDLC prompts: planning (4), requirements (4), architecture (6), development (3), testing (4), review (3), DevOps (5), documentation (4), operations (3)
- Language prompts: .NET, Java, JavaScript, Python, TypeScript
- Project types: legacy modernization
- Core prompts: system prompts, context injection, error handling, quality standards
- Guardrails: coding standards, security rules, compliance rules, performance rules, output validation
- Orchestration: chain executor, chain spec, workflow framework
- Integrations: OpenAI adapter, Anthropic adapter, CLI prompt runner, GitHub Actions CI
- Agents: agent definitions
- Schemas: prompt metadata schema
- Validation: frontmatter validation script
- Tests: code generation tests, guardrail tests
- Documentation: README, user guide, contribution guide, structure guide, system overview
