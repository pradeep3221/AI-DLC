# Project Setup & Initialization Guide

## Getting Started with AI-DLC Projects

This guide helps you set up new projects within the AI-DLC framework.

## Step 1: Choose Your Tech Stack & Project Type

**Backend Options:**
- .NET (ASP.NET Core 8+)
- Node.js (Express, NestJS)
- Python (FastAPI, Django)

**Frontend Options:**
- Angular (Enterprise applications)
- React (Flexible applications)

**Mobile Options:**
- Flutter (Cross-platform)

**Integration Options:**
- Any of the above
- Specialized integration tools

**Project Types:**
1. **Greenfield** - New development
2. **Legacy Modernization** - Modernizing existing systems
3. **Digital Transformation** - Enabling new business capabilities
4. **Cloud Migration** - Moving to cloud platforms

## Step 2: Create Project Directory

Navigate to the appropriate framework folder:

```bash
# Example: .NET backend greenfield project
cd 01backend/dotnet/greenfield

# Create project folder
mkdir my-project
cd my-project
```

## Step 3: Initialize Project Structure

Create the standard folder structure for your tech stack (see README in each tech folder).

## Step 4: Mob Elaboration Session

Before coding, conduct a Mob Elaboration session:

1. Use the template: `/templates/mob-elaboration-template.md`
2. Gather team and stakeholders
3. Define requirements and architecture
4. Document decisions and context
5. Brief the AI agent on project context

**Duration**: 2-4 hours
**Participants**: Team, architects, domain experts, AI agent

## Step 5: First Bolt Sprint

Execute your first development sprint:

1. Use the template: `/templates/bolt-sprint-template.md`
2. AI generates code based on requirements
3. Implement features with comprehensive tests
4. Create documentation
5. Prepare for human review

**Duration**: 2-4 hours
**Deliverables**: Working code, tests, documentation

## Step 6: Review & Validation

Human team reviews the output:

- [ ] Code quality and standards
- [ ] Test coverage adequate
- [ ] Architecture alignment
- [ ] Performance acceptable
- [ ] Documentation complete

## Step 7: Iterate

Continue with additional Bolt sprints for remaining features.

---

## Project File Checklist

### Documentation Files
- [ ] README.md - Project overview
- [ ] ARCHITECTURE.md - System design
- [ ] SETUP.md - Development environment setup
- [ ] API.md - API specifications (if applicable)

### Configuration Files
- [ ] Package/dependency files (package.json, .csproj, pubspec.yaml)
- [ ] Environment configuration
- [ ] Build configuration
- [ ] Lint/formatter configuration

### Source Structure
- [ ] src/ folder with organized modules
- [ ] tests/ folder with test suites
- [ ] docs/ folder with documentation
- [ ] assets/ folder with resources

### CI/CD
- [ ] GitHub Actions workflows (if using GitHub)
- [ ] Build and test automation
- [ ] Deployment pipeline
- [ ] Quality gates

## Framework-Specific Initialization

### .NET Projects
```bash
dotnet new webapp -n ProjectName
cd ProjectName

# Add testing
dotnet new xunit -n ProjectName.Tests

# Restore packages
dotnet restore
```

### React/Angular Projects
```bash
# React with Vite
npm create vite@latest project-name -- --template react

# Angular
ng new project-name

# Install dependencies
npm install
```

### Flutter Projects
```bash
flutter create project_name
cd project_name

# Get dependencies
flutter pub get
```

## Mob Elaboration Checklist

Before starting development, ensure you've covered:

- [ ] Clear project scope and goals
- [ ] Requirements documented
- [ ] System architecture designed
- [ ] Technology decisions made
- [ ] Data model defined
- [ ] API contracts specified
- [ ] Testing strategy planned
- [ ] Performance targets set
- [ ] Security requirements identified
- [ ] Deployment strategy planned
- [ ] Team roles assigned
- [ ] AI agent briefed on context

## Development Workflow

### Day 1: Planning
1. Mob Elaboration (2-4 hours)
2. Document all decisions
3. Brief AI agent

### Days 2-N: Implementation
1. Bolt Sprint (2-4 hours)
2. Code generation and implementation
3. Testing and validation
4. Human review
5. Adjustments (if needed)
6. Merge and integrate

### Continuous
- Daily standups
- Regular code reviews
- Performance monitoring
- Documentation updates

## Best Practices

### Context Management
- Keep project documentation updated
- Maintain architecture decision log
- Document code patterns and conventions
- Provide complete system context to AI

### Code Quality
- Enforce linting and formatting
- Maintain high test coverage (80%+)
- Regular code reviews
- Performance profiling

### Communication
- Clear sprint goals
- Regular feedback loops
- Documented decisions
- Shared knowledge base

## Common Pitfalls to Avoid

1. **Insufficient context** - Provide comprehensive background to AI agent
2. **Vague requirements** - Be specific in user stories and acceptance criteria
3. **Skipping tests** - Always include test development in Bolts
4. **Poor documentation** - Document as you go
5. **Large sprints** - Keep Bolts to 2-4 hours for better iteration
6. **No code review** - Always review AI-generated code
7. **Ignoring standards** - Enforce team coding standards

## Helpful Resources

### Framework Documentation
- [AI-DLC Principles](../docs/framework/ai-dlc-principles.md)
- [Mob Elaboration Template](mob-elaboration-template.md)
- [Bolt Sprint Template](bolt-sprint-template.md)

### Tech Stack Documentation
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [React Documentation](https://react.dev)
- [Flutter Documentation](https://flutter.dev/docs)

### Additional Resources
- [Architecture Decision Records (ADRs)](http://thinkrelevant.com/blog/tech/adr/)
- [Conventional Commits](https://www.conventionalcommits.org/)
- [Code Review Guidelines](https://google.github.io/styleguide/javaguide.html#s6-naming)

---

**Ready to start a new project?** Choose your tech stack and project type, then follow this guide!
