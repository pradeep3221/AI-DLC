# Frontend Projects

## Overview
This directory contains frontend projects using Angular, Blazor, and React under the AI-DLC framework. Projects are organized by framework and project type.

## Frameworks

### Angular
**Location**: `angular/`

Enterprise-grade JavaScript framework:
- Full-featured framework out of the box
- Strong typing with TypeScript
- Dependency injection built-in
- Comprehensive testing utilities
- Opinionated structure

**Best For:**
- Large enterprise applications
- Teams with Angular expertise
- Projects requiring TypeScript enforcement
- Complex feature-rich applications

**Tech Stack:**
- Angular 18+
- TypeScript 5+
- RxJS for reactive programming
- Jasmine/Karma for testing
- Angular CLI for scaffolding

---

### Blazor
**Location**: `blazor/`

.NET WebAssembly progressive web app:
- Full C# stack (no JavaScript required)
- Component-based architecture
- PWA support with offline capability
- Shared .NET code between frontend and backend
- Strong typing with C# type system

**Best For:**
- Teams with .NET expertise
- Progressive web applications (PWA)
- Projects sharing backend/frontend code
- Enterprise .NET ecosystems

**Tech Stack:**
- .NET 8+ Blazor WebAssembly
- C# for component logic
- Razor syntax for templates
- bUnit for testing
- Installable PWA support

---

### React
**Location**: `react/`

Flexible JavaScript library:
- Lightweight and fast
- Easy to learn and adopt
- Rich ecosystem
- Functional components and hooks
- Great developer experience

**Best For:**
- SPAs and modern web apps
- Teams preferring flexibility
- Projects needing rapid iteration
- Smaller to medium-sized applications

**Tech Stack:**
- React 18+
- TypeScript for type safety
- Redux/Zustand for state management
- Vitest/Jest for testing
- Vite for build tooling

---

## Project Types

### 1. Greenfield / New Development
**Location**: `[framework]/greenfield/`

Building from scratch:
- Modern architectural patterns
- Latest best practices
- Clean component structure
- Comprehensive test coverage
- Performance-optimized

---

### 2. Legacy Modernization & Maintenance
**Location**: `[framework]/legacy-modernization/`

Updating existing applications:
- Gradual refactoring
- Incremental adoption of modern patterns
- Performance improvements
- Reducing technical debt
- Framework version upgrades

---

### 3. Digital Transformation Projects
**Location**: `[framework]/digital-transformation/`

Enabling new user experiences:
- Process automation UIs
- Real-time data dashboards
- Advanced filtering and search
- Mobile-responsive design
- Accessibility enhancements

---

### 4. Cloud Migration & Optimization
**Location**: `[framework]/cloud-migration/`

Moving to cloud platforms:
- CDN optimization
- Build optimization
- Tree-shaking unused code
- Lazy loading strategies
- Cloud hosting configuration

---

## Getting Started

### For Angular Projects
```bash
cd angular/[project-type]/
cat README.md  # Project-specific setup
```

### For Blazor Projects
```bash
cd blazor/[project-type]/
cat README.md  # Project-specific setup
```

### For React Projects
```bash
cd react/[project-type]/
cat README.md  # Project-specific setup
```

---

## Frontend AI-DLC Best Practices

### Component Architecture

#### Angular
- **Smart vs Presentational**: Separate container and presentational components
- **Services**: Use services for state management and API calls
- **Dependency Injection**: Leverage Angular's DI system
- **Lazy Loading**: Module-level code splitting

#### React
- **Custom Hooks**: Extract reusable logic into hooks
- **Component Composition**: Build from small, focused components
- **State Management**: Use Redux/Zustand for complex state
- **Code Splitting**: Dynamic imports for route-based splitting

### Code Standards
- **TypeScript**: Strict mode enabled
- **Linting**: ESLint with framework-specific rules
- **Formatting**: Prettier for consistent formatting
- **Naming**: Clear, descriptive names for components and functions
- **Comments**: Document complex logic and business rules

### Testing Strategy
- **Unit Tests**: Component logic and utilities, 80%+ coverage
- **Integration Tests**: Component interactions and API calls
- **E2E Tests**: Critical user workflows
- **Visual Tests**: Storybook for component documentation

### Performance Targets
- **Core Web Vitals**: LCP < 2.5s, FID < 100ms, CLS < 0.1
- **Bundle Size**: Keep main bundle under 150KB gzipped
- **Time to Interactive**: < 3 seconds on 4G
- **First Paint**: < 2 seconds

---

## Folder Structure Template

### Angular Project
```
frontend/angular/[project-type]/[project-name]/
├── src/
│   ├── app/
│   │   ├── core/                   # Singleton services, guards
│   │   ├── shared/                 # Shared components, pipes, directives
│   │   ├── features/               # Feature modules
│   │   │   ├── feature-a/
│   │   │   │   ├── components/
│   │   │   │   ├── services/
│   │   │   │   ├── models/
│   │   │   │   └── feature-a.module.ts
│   │   │   └── feature-b/
│   │   ├── app.component.ts
│   │   └── app.module.ts
│   ├── assets/                     # Static files
│   ├── styles/                     # Global styles
│   ├── environment/                # Environment configs
│   ├── main.ts
│   └── index.html
├── tests/
│   ├── unit/
│   ├── integration/
│   └── e2e/
├── docs/
│   ├── architecture.md
│   ├── component-guidelines.md
│   └── api-integration.md
├── angular.json
├── tsconfig.json
├── package.json
└── README.md
```

### React Project
```
frontend/react/[project-type]/[project-name]/
├── src/
│   ├── components/                 # Reusable components
│   │   ├── common/                 # Generic UI components
│   │   ├── features/               # Feature-specific components
│   │   └── layouts/                # Layout components
│   ├── hooks/                      # Custom React hooks
│   ├── pages/                      # Page components
│   ├── services/                   # API and external services
│   ├── store/                      # State management (Redux/Zustand)
│   ├── utils/                      # Utility functions
│   ├── styles/                     # Global styles
│   ├── types/                      # TypeScript types
│   ├── App.tsx
│   └── main.tsx
├── tests/
│   ├── unit/
│   ├── integration/
│   └── e2e/
├── docs/
│   ├── architecture.md
│   ├── component-guidelines.md
│   └── state-management.md
├── vite.config.ts
├── tsconfig.json
├── package.json
└── README.md
```

---

## Workflow for Mob Elaboration

**Focus Areas:**
- UI/UX design and user flows
- Component breakdown
- State management strategy
- API integration points
- Responsive design requirements
- Accessibility standards
- Performance targets

**Outputs:**
- Wireframes or design mockups
- Component inventory
- Data flow diagram
- API contract documentation

---

## Workflow for Bolt Sprints

**Deliverables:**
- Implemented components
- Component tests (unit)
- Integration with backend APIs
- Responsive design verified
- Accessibility compliance
- Performance optimized

---

## AI-DLC Code Review Focus

- Component composition and reusability
- Proper use of hooks (React) or RxJS (Angular)
- Test coverage and effectiveness
- Performance: bundle size, render times
- Accessibility: WCAG compliance
- Type safety: proper TypeScript usage
- Code readability and maintainability

---

## Tools & Technologies

| Aspect | Angular | React |
|--------|---------|-------|
| **Framework** | Angular 18+ | React 18+ |
| **Language** | TypeScript | TypeScript |
| **Testing** | Jasmine/Karma | Vitest/Jest |
| **Linting** | ESLint | ESLint |
| **Formatting** | Prettier | Prettier |
| **Build** | Angular CLI | Vite |
| **State** | NgRx/RxJS | Redux/Zustand |
| **UI Testing** | Cypress/Protractor | Cypress/Playwright |

---

## Performance Optimization

### Angular
- Ahead-of-Time (AOT) compilation
- Tree-shaking unused code
- Route-based lazy loading
- change detection strategies
- OnPush change detection

### React
- Code splitting with React.lazy()
- Memoization with React.memo
- useMemo and useCallback hooks
- Image optimization
- Bundle analysis tools

---

## Resources

- **Angular**: [angular.io](https://angular.io)
- **React**: [react.dev](https://react.dev)
- **TypeScript**: [typescriptlang.org](https://www.typescriptlang.org)
- **Web.dev**: [web.dev](https://web.dev) - Performance best practices

---

## Quick Links

- [Mob Elaboration Template](../../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../../templates/bolt-sprint-template.md)
- [Framework Principles](../../docs/framework/ai-dlc-principles.md)

---

**Ready to start?** Choose your framework and project type above!
