# AI-DLC Framework Repository

## Overview
This repository implements the **AI-Driven Development Lifecycle (AI-DLC)** framework, a modern approach to software development that leverages AI agents as active teammates while maintaining human oversight and decision-making.

The AI-DLC framework enables organizations to deliver software faster through intelligent automation, while maintaining quality standards and human control over critical decisions.

## Core Components

### 1. **Agentic Workflow**
AI handles context retention, code generation, and test creation, acting as an active teammate rather than a passive tool. The AI agent:
- Maintains project and system context
- Generates production-ready code
- Creates comprehensive test suites
- Provides architectural guidance

### 2. **Human-in-the-Loop**
Humans retain responsibility and oversight:
- Review AI plans and proposals
- Validate code output and quality
- Make high-level architectural decisions
- Ensure safety and compliance

### 3. **Reimagined Phases**
The lifecycle features accelerated cycles:
- **Mob Elaboration**: Collaborative planning and design (2-4 hours) - See [Mob Elaboration Template](templates/mob-elaboration-template.md)
- **Bolts**: Short, intense bursts of AI-driven coding (2-4 hours) - See [Bolt Sprint Template](templates/bolt-sprint-template.md)
- Rapid feedback loops enabling fast delivery

### 4. **Contextual Awareness**
AI maintains deep understanding of:
- System architecture and design patterns
- Existing codebase and patterns
- Project requirements and constraints
- Technology choices and their implications

---

## 🚀 Quick Start - Choose Your Path

**New to AI-DLC?** Start here: [📍 NAVIGATION.md](NAVIGATION.md)

Orchestrated Workflows (fastest path):
- [Backend Architecture](prompt-library/orchestration/workflows/backend/) - Microservices, Monolith, Monorepo
- [Frontend Architecture](prompt-library/orchestration/workflows/frontend/) - SPA, Micro Frontends
- [Strategic Design](prompt-library/orchestration/workflows/strategic/) - DDD, TDD
- [Operations](prompt-library/orchestration/workflows/operations/) - Cloud Migration, Legacy Modernization

Or choose traditional path by tech stack below.

---

## Repository Structure

```
ai-dlc/
├── README.md                           # This file
├── NAVIGATION.md                       # Quick navigation guide (START HERE!)
├── SETUP-COMPLETED.md                 # Setup summary
│
├── docs/
│   ├── framework/
│   │   ├── ai-dlc-principles.md       # Framework concepts
│   │   └── patterns-and-practices.md  # Implementation patterns
│   └── guides/
│       ├── project-setup.md           # Project initialization
│       ├── ai-agent-context-brief.md  # Agent briefing
│       └── code-review-checklist.md   # QA checklist
│
├── templates/
│   ├── mob-elaboration-template.md    # Planning phase
│   └── bolt-sprint-template.md        # Development phase
│
├── prompt-library/                    # 🤖 AI Prompts & Workflows
│   ├── orchestration/
│   │   └── workflows/                 # 9 Complete orchestrated workflows
│   │       ├── backend/               # Microservices, Monolith, Monorepo
│   │       ├── frontend/              # SPA, Micro Frontends
│   │       ├── strategic/             # DDD, TDD
│   │       └── operations/            # Cloud Migration, Legacy Modernization
│   ├── core-prompts/
│   ├── languages/                     # .NET, Python, JS/TS, Java, Go
│   ├── agents/                        # 5-agent orchestration system
│   └── [prompt templates]
│
├── 01backend/                         # 📚 Backend services
│   ├── dotnet/                        # .NET technologies (ASP.NET Core)
│   │   ├── greenfield/
│   │   ├── legacy-modernization/
│   │   ├── digital-transformation/
│   │   └── cloud-migration/
│   └── python/                        # Python technologies (FastAPI/Django)
│       ├── greenfield/
│       ├── legacy-modernization/
│       ├── digital-transformation/
│       └── cloud-migration/
│
├── 02frontend/                        # 🎨 Frontend applications
│   ├── angular/                       # Angular framework
│   │   ├── greenfield/
│   │   ├── legacy-modernization/
│   │   ├── digital-transformation/
│   │   └── cloud-migration/
│   └── react/                         # React framework
│       ├── greenfield/
│       ├── legacy-modernization/
│       ├── digital-transformation/
│       └── cloud-migration/
│
├── 04integrations/                    # 🔗 System integration
│   ├── greenfield/
│   ├── legacy-modernization/
│   ├── digital-transformation/
│   └── cloud-migration/
│
├── 03mobile/                          # 📱 Mobile applications
│   └── flutter/                       # Flutter framework
│       ├── greenfield/
│       ├── legacy-modernization/
│       ├── digital-transformation/
│       └── cloud-migration/
│
├── 05data/                            # 📊 Data projects
│   ├── greenfield/
│   ├── legacy-modernization/
│   ├── digital-transformation/
│   └── cloud-migration/
│
└── shared/                            # 🔧 Shared resources
    ├── components/
    └── utilities/
```

---

## Project Types

Every project category supports these project types:

### 1. **Greenfield / New Development**
Building from scratch with modern best practices:
- No legacy constraints
- Optimal tech stack selection
- Best practices from day one
- Clean, scalable design

### 2. **Legacy Modernization & Maintenance**
Upgrading existing systems:
- Incremental refactoring
- Maintaining backward compatibility
- Performance optimization
- Technical debt reduction

### 3. **Digital Transformation Projects**
Enabling new business capabilities:
- Process automation
- Data modernization
- System integration
- User experience enhancement

### 4. **Cloud Migration & Optimization**
Moving to and optimizing cloud platforms:
- Infrastructure as Code
- Auto-scaling setup
- Cost optimization
- Disaster recovery planning

---

## Available Technologies

### Backend
- **[.NET](01backend/dotnet/)** - Enterprise-scale applications with C# and ASP.NET Core
- **[Python](01backend/python/)** - Flexible APIs with FastAPI or Django

### Frontend
- **[Angular](02frontend/angular/)** - Enterprise JavaScript framework
- **[React](02frontend/react/)** - Modern library with hooks

### Mobile
- **[Flutter](03mobile/flutter/)** - Cross-platform mobile development

### Integrations
- **[Integration Projects](04integrations/)** - System-to-system communication, ETL/ELT, APIs

### Data
- **[Data Projects](05data/)** - ETL pipelines, data warehouses, analytics, ML pipelines

---

## Getting Started

### 1. Choose Your Tech Stack
Pick the technology that best fits your needs:
- Backend: [.NET](01backend/dotnet/) or [Python](01backend/python/)
- Frontend: [Angular](02frontend/angular/) or [React](02frontend/react/)
- Mobile: [Flutter](03mobile/flutter/)
- Data: [Data Projects](05data/)
- Integration: [Integrations](04integrations/)

### 2. Choose Your Project Type
Select from:
- Greenfield (new)
- Legacy Modernization
- Digital Transformation
- Cloud Migration

### 3. Navigate to Your Project folder
```bash
# Example: Python backend greenfield
cd 01backend/python/greenfield

# Example: React frontend greenfield
cd 02frontend/react/greenfield
```

### 4. Follow Framework Guidelines
1. Review [Project Setup Guide](docs/guides/project-setup.md)
2. Run [Mob Elaboration](templates/mob-elaboration-template.md) for planning
3. Execute [Bolt Sprints](templates/bolt-sprint-template.md) for development
4. Use [Code Review Checklist](docs/guides/code-review-checklist.md) for QA

---

## Workflow Phases

### Phase 1: Mob Elaboration (2-4 hours)
Collaborative planning with team and AI:
- Gather requirements
- Design architecture
- Document decisions
- Brief AI agent

**Output**: Detailed specification, architecture, context

### Phase 2: Bolt Development (2-4 hours)
AI-driven coding with human oversight:
- AI generates code
- Comprehensive testing
- Documentation
- Code ready for review

**Output**: Working code, tests, documentation

### Phase 3: Code Review
Human validation and quality gates:
- Code quality check
- Architecture alignment
- Test coverage validation
- Security verification

**Output**: Approved, production-ready code

### Phase 4: Integration & Deployment
Release to production:
- Merge to main
- Deploy
- Monitor performance
- Update documentation

---

## Supported Project Types Summary

| Framework | Greenfield | Legacy | Transformation | Cloud Migration | Guide |
|-----------|-----------|--------|-----------------|-----------------|-------|
| **.NET Backend** | ✅ | ✅ | ✅ | ✅ | [→](01backend/dotnet/) |
| **Python Backend** | ✅ | ✅ | ✅ | ✅ | [→](01backend/python/) |
| **Angular Frontend** | ✅ | ✅ | ✅ | ✅ | [→](02frontend/angular/) |
| **React Frontend** | ✅ | ✅ | ✅ | ✅ | [→](02frontend/react/) |
| **Flutter Mobile** | ✅ | ✅ | ✅ | ✅ | [→](03mobile/flutter/) |
| **Integrations** | ✅ | ✅ | ✅ | ✅ | [→](04integrations/) |
| **Data Projects** | ✅ | ✅ | ✅ | ✅ | [→](05data/) |

---

## Key Documentation

### Framework
- [AI-DLC Core Principles](docs/framework/ai-dlc-principles.md) - Understand the framework
- [Implementation Patterns](docs/framework/patterns-and-practices.md) - Best practices

### Workflows
- [Mob Elaboration Template](templates/mob-elaboration-template.md) - Planning guide
- [Bolt Sprint Template](templates/bolt-sprint-template.md) - Development guide

### Setup & Guides
- [Project Setup Guide](docs/guides/project-setup.md) - How to start projects
- [AI Agent Context Brief](docs/guides/ai-agent-context-brief.md) - Agent preparation
- [Code Review Checklist](docs/guides/code-review-checklist.md) - QA validation
- [Navigation Guide](NAVIGATION.md) - Quick reference

---

## Example Projects

See real-world examples of how to structure projects:
- [.NET Greenfield Example](01backend/dotnet/greenfield/README-EXAMPLE.md)
- [Python Greenfield Example](01backend/python/greenfield/README-EXAMPLE.md)
- [React Greenfield Example](02frontend/react/greenfield/README-EXAMPLE.md)
- [Flutter Greenfield Example](03mobile/flutter/greenfield/README-EXAMPLE.md)
- [Data Greenfield Example](05data/greenfield/README-EXAMPLE.md)

---

## Building a Team Around AI-DLC

### Roles
- **Architect**: Designs system structure, makes tech decisions
- **Product Owner**: Defines requirements and priorities
- **QA Lead**: Sets quality standards and validates output
- **Domain Expert**: Provides business context
- **AI Agent**: Generates code, tests, documentation

### Team Workflow
1. **Planning Session**: Architects, PO, Domain Expert, AI
2. **Development Sprint**: AI Agent (primary), Human (review/guidance)
3. **Code Review**: QA Lead, Architects
4. **Deployment**: DevOps, QA
5. **Monitoring**: Ops, QA

---

## Success Metrics

Measure the effectiveness of AI-DLC in your projects:

### Delivery
- Time to feature completion
- Sprint cycle time
- Code review cycles needed
- Deployment frequency

### Quality
- Test coverage percentage
- Bug escape rate
- Code review findings
- Performance metrics

### Team
- Developer satisfaction
- Code review efficiency
- Domain knowledge retention
- Knowledge sharing

---

## Best Practices for Implementation

### Start Small
Begin with a greenfield project in a single tech stack before expanding.

### Document Decisions
Keep architecture decision records and maintain context documentation.

### Code Review Rigorously
Use the code review checklist consistently to maintain standards.

### Train AI Agent
Invest time in providing comprehensive context to AI agents.

### Iterate & Improve
Adjust phases and processes based on team feedback.

### Monitor & Measure
Track metrics to understand framework effectiveness.

---

## Resources

### Documentation
- [Framework Principles](docs/framework/)
- [Implementation Guides](docs/guides/)
- [Workflow Templates](templates/)

### Technology Guides
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Python Documentation](https://docs.python.org/)
- [Angular Documentation](https://angular.io/docs)
- [React Documentation](https://react.dev)
- [Flutter Documentation](https://flutter.dev/docs)

### External References
- [Enterprise Integration Patterns](https://www.enterpriseintegrationpatterns.com/)
- [Software Architecture](https://www.microsoft.com/en-us/research/publication/ppl/)
- [Data Engineering](https://www.fundamentals.data.org/)

---

## Contributing & Improvements

### Adding New Examples
If you create successful projects, share examples by:
1. Creating a `README-EXAMPLE.md` in the appropriate folder
2. Following the structure of existing examples
3. Including real-world setup and configuration
4. Documenting decisions and patterns used

### Improving Documentation
- Point out unclear sections
- Share what worked for your team
- Update templates based on experience
- Help others learn from your projects

---

## Support

### Questions About the Framework?
See [AI-DLC Principles](docs/framework/ai-dlc-principles.md)

### How Do I Start a New Project?
See [Project Setup Guide](docs/guides/project-setup.md)

### Need Navigation Help?
See [Navigation Guide](NAVIGATION.md)

### What's an Example Project Look Like?
See [Example Projects](#example-projects) above

---

## Quick Start Commands

```bash
# Navigate to your tech stack
cd 01backend/dotnet/greenfield    # .NET greenfield
cd 01backend/python/greenfield     # Python greenfield  
cd 02frontend/react/greenfield     # React greenfield
cd 02frontend/angular/greenfield   # Angular greenfield
cd 03mobile/flutter/greenfield     # Flutter greenfield
cd 05data/greenfield               # Data greenfield
cd 04integrations/greenfield       # Integration greenfield

# Follow the project-specific README
cat README.md

# Refer to framework templates
cd ../../templates/
cat mob-elaboration-template.md    # For planning
cat bolt-sprint-template.md        # For development
```

---

## License & Contributing

This framework is designed to be adopted and customized by organizations. Modify as needed for your team's workflow and preferences.

---

## Acknowledgments

The AI-DLC Framework synthesizes modern software development best practices with AI-assisted development, creating accelerated cycles while maintaining human oversight and code quality.

---

## Status

✅ **Framework**: Complete and ready for use
✅ **Documentation**: Comprehensive coverage
✅ **Examples**: Real-world examples included
✅ **Templates**: Ready-to-use workflow templates

**Last Updated**: March 2026

---

**Ready to get started?** [→ Project Setup Guide](docs/guides/project-setup.md)

Or explore by technology:
- [Backend (.NET & Python)](01backend/)
- [Frontend (Angular & React)](02frontend/)
- [Mobile (Flutter)](03mobile/)
- [Data Projects](05data/)
- [Integrations](04integrations/)

Or start with **[Orchestrated Workflows](prompt-library/orchestration/workflows/)** for fastest implementation with AI assistance.
