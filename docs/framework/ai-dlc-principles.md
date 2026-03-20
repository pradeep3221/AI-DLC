# AI-DLC Framework Principles

## Overview
The AI-Driven Development Lifecycle (AI-DLC) is a modern software development approach that positions AI as an active, intelligent teammate while maintaining essential human oversight and decision-making authority.

## Core Principles

### 1. AI as an Active Teammate
Rather than treating AI as a suggestion tool, AI-DLC positions AI agents as:
- **Code generators**: Creating production-ready code
- **Test engineers**: Writing comprehensive test suites
- **Architects**: Suggesting system designs
- **Context keepers**: Maintaining system understanding across sprints

**Key Practice**: AI works autonomously within defined scopes, with humans reviewing at checkpoints.

### 2. Human-in-the-Loop Authority
Humans remain the decision-makers for:
- **Strategic direction**: Overall project goals and priorities
- **Architectural choices**: Technology selection and system design
- **Quality gates**: Accepting or rejecting AI-generated work
- **Risk management**: Compliance, security, and safety decisions

**Key Practice**: AI proposes, humans approve. Critical decisions require human validation.

### 3. Accelerated Development Cycles
Replace traditional lengthy phases with rapid iterations:
- **Mob Elaboration**: Intensive collaborative planning (2-4 hours)
- **Bolts**: Focused coding sprints (2-4 hours)
- **Feedback loops**: Quick validation and adjustment

**Key Practice**: Move from months of planning to hours of planning, enabling faster feedback.

### 4. Contextual Awareness
AI maintains comprehensive understanding of:
- **System architecture**: Services, components, and their relationships
- **Code patterns**: Established conventions and styles
- **Business rules**: Domain-specific logic and constraints
- **Technical decisions**: Why certain choices were made
- **Project history**: Earlier decisions and their rationale

**Key Practice**: Invest upfront in providing context; it multiplies AI effectiveness.

## Implementation Model

```
┌─────────────────────────────────────────────────────┐
│          Mob Elaboration (2-4 hours)                │
│  Planning + Design + Specification with AI + Team  │
│  Output: Detailed requirements & architecture       │
└──────────────┬──────────────────────────────────────┘
               │
┌──────────────▼──────────────────────────────────────┐
│      Bolts Sprint (2-4 hours)                       │
│  AI-driven code generation with human checkpoints  │
│  Output: Working code + tests                       │
└──────────────┬──────────────────────────────────────┘
               │
┌──────────────▼──────────────────────────────────────┐
│    Human Review & Validation                        │
│  Code review, quality gates, architectural check   │
│  Output: Approved code ready for integration        │
└──────────────┬──────────────────────────────────────┘
               │
        ┌──────▼──────────┐
        │  Ready to Deploy │
        └─────────────────┘
```

## Role Definitions

### Human Roles
- **Architect**: Designs system structure, makes tech decisions
- **Product Owner**: Defines requirements and priorities
- **QA Lead**: Sets quality standards and gates
- **Domain Expert**: Provides business context

### AI Agent Roles
- **Code Generator**: Creates implementation
- **Test Engineer**: Develops test suites
- **Documentation Writer**: Creates technical documentation
- **Code Reviewer**: Suggests improvements (human validates)

## Working Agreement

### What AI Does Well
✅ Writing boilerplate and template code
✅ Generating comprehensive test suites
✅ Creating consistent documentation
✅ Refactoring code based on specifications
✅ Suggesting optimization patterns
✅ Implementing well-defined features

### What Humans Decide
✅ Feature prioritization and scope
✅ Architectural patterns and tech choices
✅ Quality standards and acceptance criteria
✅ Risk assessment and mitigation
✅ Strategic trade-offs
✅ Security and compliance policies

## Success Metrics

1. **Delivery Speed**: Time from requirement to production code
2. **Code Quality**: Test coverage, bug rates, maintainability
3. **Team Satisfaction**: Developer experience and productivity
4. **Quality of Context**: How well AI understands the system
5. **Feedback Cycle Speed**: Time from review to next iteration

## Challenges & Mitigations

| Challenge | Mitigation |
|-----------|-----------|
| AI loses context between sprints | Maintain living documentation; context handoff before each sprint |
| Over-reliance on AI | Regular human code review; architectural decisions stay human-led |
| Quality inconsistency | Clear coding standards; AI trained on team patterns |
| Scope creep | Strict Mob Elaboration pre-planning; sprint boundaries enforced |
| Security gaps | Human-led security review; compliance checkpoints |

## Getting Started

1. **Define your team roles**: Identify architects, reviewers, QA leads
2. **Set coding standards**: Document your patterns and conventions
3. **Create context documents**: Capture system architecture and decisions
4. **Plan your first Bolt**: Start with a small, well-defined feature
5. **Review & iterate**: After first sprint, refine the process

---

For implementation guides, see `/docs/guides/`.
