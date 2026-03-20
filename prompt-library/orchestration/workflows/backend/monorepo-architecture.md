# Workflow: Monorepo Architecture

---

**Type**: Repository & Build Organization  
**Duration**: 2-6 weeks (setup through optimization)  
**Est. Prompts**: 16+  
**Output**: Optimized monorepo with shared tooling  
**Best For**: Multiple packages/apps, shared code, coordinated development

---

## Overview

A monorepo is a single version control repository containing multiple related projects (packages, apps, services). Enables code sharing, coordinated development, and atomic commits while maintaining separate deployments.

### Monorepo Benefits

```
Traditional Multi-Repo:
repo-backend/    repo-frontend/    repo-shared/
   ↓                  ↓                  ↓
  Build          Build            Build
  Deploy         Deploy           Publish NPM
  Separate CI    Separate CI

Monorepo:
monorepo/
├── packages/backend/    → microservices A, B, C
├── packages/frontend/   → SPA, mobile web
├── packages/shared/     → UI lib, utils, types
└── packages/tools/      → CLI tools
     ↓
  Single Git Repo
  Unified CI
  Shared dependencies
  Atomic commits
  Easy refactoring
```

---

## Phase 1: Architecture & Setup (1-2 weeks)

### Step 1.1: Monorepo Structure Design

**Prompt**: `infrastructure/monorepo-structure-design`

```
You are designing monorepo structure for multi-team project.

Project Structure:
{{PROJECT_SPEC}}

Task: Design optimal monorepo organization

Monorepo Patterns:

Pattern 1: Domain-Driven
```
monorepo/
├── domains/
│   ├── products/
│   │   ├── backend/service/
│   │   ├── backend/api/
│   │   ├── frontend/
│   │   └── shared/types.ts
│   │
│   ├── orders/
│   │   ├── backend/service/
│   │   ├── backend/api/
│   │   ├── frontend/
│   │   └── shared/types.ts
│   │
│   └── billing/
│       ├── backend/service/
│       ├── backend/api/
│       ├── frontend/
│       └── shared/types.ts
```

Pattern 2: Layered (Recommended)
```
monorepo/
├── services/          # Backend services
│   ├── api/          # Main API gateway
│   ├── auth-service/
│   ├── order-service/
│   ├── payment-service/
│   └── notification-service/
│
├── apps/             # Frontend applications
│   ├── web-spa/      # Main web app
│   ├── admin-portal/
│   └── mobile-web/   # PWA
│
├── packages/         # Shared code
│   ├── shared-ui/    # UI components
│   ├── shared-hooks/ # React hooks
│   ├── shared-types/ # TypeScript types
│   ├── shared-utils/ # Utilities
│   ├── shared-api-client/
│   └── api-schema/   # OpenAPI schemas
│
├── tools/            # Tooling
│   ├── cli/
│   ├── generators/   # Code generators
│   └── build-scripts/
│
├── docs/             # Documentation
│   ├── architecture/
│   ├── api/
│   └── development/
│
└── config/           # Shared config
    ├── eslint/
    ├── prettier/
    ├── tsconfig/
    ├── jest/
    └── playwright/
```

Pattern 3: Team-Based
```
monorepo/
├── teams/
│   ├── platform/     # Platform team
│   │   ├── packages/shared-ui/
│   │   ├── packages/shared-api/
│   │   └── tools/
│   │
│   ├── products/     # Product team
│   │   ├── service/
│   │   ├── frontend/
│   │   └── tests/
│   │
│   └── billing/      # Billing team
│       ├── service/
│       ├── frontend/
│       └── tests/
```

Recommendation: Layered pattern (scalable, clear organization)

Design Decisions:

1. Package Management
   - npm + workspaces (built-in, simple)
   - yarn workspaces (mature)
   - pnpm workspaces (fast, strict)
   - Lerna (package management, versioning)
   - Turbo (build orchestration)

2. Shared Code
   - Via workspace packages (speed, atomic commits)
   - Via NPM registry (slower, independent versioning)
   - Combination: shared-ui published to NPM, others local

3. Build Orchestration
   - What builds when?
   - Parallel vs sequential?
   - Caching strategy?
   - Incremental builds?

4. Dependency Management
   - Monorepo lock file (single lock.json)
   - Version consistency
   - Peer dependencies handling
   - Transitive dependency conflicts

5. Testing Strategy
   - Shared test config
   - Test only changed packages
   - E2E tests across packages
   - Coverage reporting

Generate:
- Recommended monorepo structure (diagram)
- Folder structure (complete)
- Package naming convention
- Workspace configuration
- Dependency graph
- Build orchestration strategy
- CI/CD considerations
```

**Save Output**: `outputs/Week1/01-monorepo-structure.md`

### Step 1.2: Monorepo Tooling Setup

**Prompt**: `infrastructure/monorepo-tooling-setup`

```
You are setting up tooling for monorepo with npm workspaces + Turbo.

Stack:
- npm workspaces (or pnpm, yarn)
- Turbo (build orchestration)
- TypeScript (shared tsconfig)
- ESLint (shared config)
- Prettier (shared formatting)
- Jest (shared test config)

Task: Configure monorepo infrastructure

1. npm Workspaces Setup

   Root package.json:
   ```json
   {
     "name": "mycompany-monorepo",
     "version": "1.0.0",
     "private": true,
     "workspaces": [
       "services/*",
       "apps/*",
       "packages/*",
       "tools/*"
     ]
   }
   ```

   Each workspace has own package.json:
   ```json
   {
     "name": "@mycompany/products-service",
     "version": "1.0.0",
     "private": true,
     "dependencies": {
       "@mycompany/shared-types": "workspace:*"
     }
   }
   ```

2. Turbo Configuration

   turbo.json:
   ```json
   {
     "extends": ["//"],
     "globalEnv": ["NODE_ENV"],
     "pipeline": {
       "build": {
         "dependsOn": ["^build"],
         "outputs": ["dist/**", ".next/**"]
       },
       "test": {
         "dependsOn": ["build"]
       },
       "lint": {},
       "dev": {
         "cache": false
       }
     }
   }
   ```

3. Root Build Scripts

   package.json:
   ```json
   {
     "scripts": {
       "build": "turbo build",
       "test": "turbo test",
       "test:watch": "turbo test -- --watch",
       "lint": "turbo lint",
       "lint:fix": "turbo lint -- --fix",
       "dev": "turbo dev --parallel",
       "clean": "turbo clean && rm -rf node_modules"
     }
   }
   ```

4. Shared TypeScript Config

   config/tsconfig/base.json:
   ```json
   {
     "compilerOptions": {
       "target": "ES2020",
       "module": "ESNext",
       "lib": ["ES2020", "DOM"],
       "strict": true,
       "esModuleInterop": true,
       "skipLibCheck": true,
       "forceConsistentCasingInFileNames": true,
       "declaration": true,
       "sourceMap": true,
       "baseUrl": ".",
       "paths": {
         "@mycompany/shared-*": ["packages/shared-*/src"],
         "@mycompany/*": ["packages/*/src"]
       }
     }
   }
   ```

   Each package extends:
   ```json
   {
     "extends": "../../config/tsconfig/base.json",
     "compilerOptions": {
       "rootDir": "./src",
       "outDir": "./dist"
     },
     "include": ["src/**/*"],
     "exclude": ["dist", "**/*.test.ts"]
   }
   ```

5. Shared ESLint Config

   config/eslint/base.json:
   ```json
   {
     "extends": ["eslint:recommended", "prettier"],
     "rules": {
       "no-console": "warn"
     }
   }
   ```

   Each package's .eslintrc.json:
   ```json
   {
     "extends": ["../../config/eslint/base.json"]
   }
   ```

6. Shared Prettier Config

   .prettierrc (root):
   ```json
   {
     "semi": true,
     "trailingComma": "es5",
     "singleQuote": true,
     "printWidth": 100,
     "useTabs": false,
     "tabWidth": 2
   }
   ```

7. Test Configuration (Jest)

   jest.config.js (root):
   ```js
   module.exports = {
     testEnvironment: 'node',
     projects: [
       '<rootDir>/services/*/jest.config.js',
       '<rootDir>/apps/*/jest.config.js',
     ],
   };
   ```

8. Example Workspace Structure

   services/api/
   ```
   ├── src/
   │   ├── routes/
   │   ├── controllers/
   │   ├── services/
   │   └── index.ts
   ├── package.json
   ├── tsconfig.json
   ├── jest.config.js
   ├── .eslintrc.json
   └── README.md
   ```

9. Dependencies Between Workspaces

   products-service depends on shared-types:
   ```json
   {
     "dependencies": {
       "@mycompany/shared-types": "workspace:*"
     }
   }
   ```

   web-app depends on shared-ui and shared-types:
   ```json
   {
     "dependencies": {
       "@mycompany/shared-ui": "workspace:*",
       "@mycompany/shared-types": "workspace:*"
     }
   }
   ```

10. Workspace Scripts

    Run script in specific workspace:
    ```
    npm run build -w @mycompany/products-service
    ```

    Run script in all workspaces:
    ```
    npm run build
    ```

    Run script only for changed packages:
    ```
    turbo build --filter="...[HEAD^]"
    ```

Generate:
- Root package.json
- turbo.json
- Shared config files (tsconfig, eslint, prettier, jest)
- Example workspace structure
- Build scripts
- Dependency management strategy
```

**Save Output**: `outputs/Week1/02-monorepo-tooling.md`

### Step 1.3: Workspace Package Design

**Prompt**: `infrastructure/monorepo-package-design`

```
You are designing individual workspace packages.

Monorepo Structure:
{{STRUCTURE}}

Task: Define each package's purpose, exports, and dependencies

Shared Packages (Used by Multiple Teams):

@mycompany/shared-types
Purpose: TypeScript types shared across all services
Exports:
  - interfaces: User, Product, Order, etc.
  - enums: UserRole, OrderStatus, etc.
  - types: API request/response types
Maintainer: Platform Team
Update Frequency: As schema changes

@mycompany/shared-ui
Purpose: Reusable React components
Exports:
  - Button, Input, Modal, etc. (see SPA workflow)
  - Layout components
  - Hooks (useAuth, useApi)
Maintainer: Platform Team
Used by: All frontend apps

@mycompany/shared-api-client
Purpose: API client with error handling
Exports:
  - ApiClient class
  - Interceptors (auth, error handling)
  - Request/response types
Maintainer: Platform Team
Used by: All frontend apps

@mycompany/shared-utils
Purpose: Utility functions
Exports:
  - formatDate, formatCurrency
  - validators
  - common algorithms
Maintainer: Platform Team
Used by: Services and apps

Backend Service Packages:

@mycompany/products-service
Purpose: Product management microservice
Exports:
  - ProductController
  - ProductService
  - Product entity
Structure:
  ├── src/
  │   ├── entities/Product.ts
  │   ├── controllers/ProductController.ts
  │   ├── services/ProductService.ts
  │   ├── repositories/ProductRepository.ts
  │   ├── routes/index.ts
  │   └── index.ts
Maintainer: Products Team
Port: 3001

Frontend App Packages:

@mycompany/web-spa
Purpose: Main customer web application
Exports:
  - App (React app component)
Structure:
  ├── src/
  │   ├── pages/
  │   ├── components/
  │   ├── hooks/
  │   ├── store/
  │   ├── App.tsx
  │   └── main.tsx
  ├── public/
  └── package.json
Build output: HTML, JS, CSS for CDN
Maintainer: Web Team

Tool Packages:

@mycompany/cli
Purpose: Command-line tools
Exports:
  - CLI commands (scaffolding, migration, etc.)
Usage: npm run cli -- command

Dependency Graph:

```
web-spa
├── depends on: shared-ui, shared-api-client, shared-types
└── optional: shared-utils

products-service
├── depends on: shared-types
└── optional: shared-utils

orders-service
├── depends on: shared-types
├── depends on: products-service (for product info)
└── optional: shared-utils

shared-ui
├── depends on: shared-types, shared-utils
└── no service dependencies

shared-api-client
├── depends on: shared-types, shared-utils
└── no other dependencies

shared-types
├── depends on: shared-utils (minimal)
└── lowest level
```

Dependency Guidelines:

✅ Good Patterns:
- Service → shared-types (domain types)
- Frontend → shared-types (contracts)
- Frontend → shared-ui (components)
- Service A → Service B (for specific needs)

❌ Anti-Patterns:
- shared-ui → Service (shared lib shouldn't depend on service)
- Circular dependencies (A → B → A)
- Deep chains (A → B → C → D)

Version Management:

Option 1: Locked (Monorepo)
- All packages same version
- Upgrade all together
- Simplest for small teams

Option 2: Independent Versioning
- Each package has version
- Shared packages published to NPM
- Services deployed independently
- More complex, better for large orgs

Recommendation: Locked versioning initially, then independent as you grow

Generate:
- List of all packages in monorepo
- For each package:
  * Purpose (one sentence)
  * Exports (what does it provide?)
  * Dependencies (what does it depend on?)
  * Maintainer (which team?)
  * Update frequency
  * Build output (if applicable)
- Dependency graph (visual)
- Versioning strategy
```

**Save Output**: `outputs/Week1/03-package-design.md`

---

## Phase 2: Implementation (2-3 weeks)

### Step 2.1: Create Workspace Packages

**Prompt**: `infrastructure/monorepo-create-packages`

```
You are creating workspace packages for monorepo.

Monorepo Design:
{{DESIGN}}

Task: Generate package structures and implementations

1. shared-types Package

   packages/shared-types/
   ├── src/
   │   ├── user.ts
   │   │   export interface User {
   │   │     id: string;
   │   │     email: string;
   │   │     role: UserRole;
   │   │   }
   │   │
   │   ├── product.ts
   │   ├── order.ts
   │   ├── index.ts (export all)
   │   │
   │   └── errors.ts
   │       export class NotFoundError { ... }
   │
   ├── package.json
   └── tsconfig.json

   package.json:
   ```json
   {
     "name": "@mycompany/shared-types",
     "version": "1.0.0",
     "private": true,
     "main": "dist/index.js",
     "types": "dist/index.d.ts",
     "files": ["dist"],
     "scripts": {
       "build": "tsc",
       "type-check": "tsc --noEmit"
     }
   }
   ```

2. shared-ui Package (React Components)

   packages/shared-ui/
   ├── src/
   │   ├── components/
   │   │   ├── Button/
   │   │   │   ├── Button.tsx
   │   │   │   ├── Button.test.tsx
   │   │   │   └── index.ts
   │   │   ├── Input/
   │   │   ├── Modal/
   │   │   └── index.ts (export all)
   │   │
   │   ├── hooks/
   │   │   ├── useAuth.ts
   │   │   ├── useApi.ts
   │   │   └── index.ts
   │   │
   │   ├── index.ts (main entry)
   │   └── package.json

3. products-service Package

   services/products/
   ├── src/
   │   ├── entities/
   │   │   └── Product.ts
   │   │
   │   ├── services/
   │   │   └── ProductService.ts
   │   │
   │   ├── controllers/
   │   │   └── ProductController.ts (Express routes)
   │   │
   │   ├── repositories/
   │   │   └── ProductRepository.ts
   │   │
   │   ├── routes/
   │   │   └── productRoutes.ts
   │   │
   │   └── index.ts
   │
   ├── package.json
   └── tsconfig.json

   Main index.ts (service export):
   ```ts
   export * from './entities';
   export * from './services';
   export * from './routes';
   
   // Also returns Express app for integration:
   export const createProductService = (db) => {
     // Setup and return Express router
   };
   ```

4. web-spa Package

   apps/web-spa/
   ├── src/
   │   ├── pages/
   │   ├── components/
   │   ├── hooks/
   │   ├── store/
   │   ├── App.tsx
   │   ├── main.tsx
   │   └── index.html
   ├── public/
   ├── vite.config.ts
   ├── package.json
   └── tsconfig.json

   package.json:
   ```json
   {
     "name": "@mycompany/web-spa",
     "version": "1.0.0",
     "private": true,
     "scripts": {
       "dev": "vite",
       "build": "vite build",
       "preview": "vite preview",
       "test": "vitest"
     },
     "dependencies": {
       "@mycompany/shared-ui": "workspace:*",
       "@mycompany/shared-types": "workspace:*"
     }
   }
   ```

5. API Gateway Package

   services/api-gateway/
   ├── src/
   │   ├── middleware/
   │   ├── routes/
   │   ├── index.ts (Express app)
   │   └── server.ts (starts server)

   Combines all services:
   ```ts
   import { createProductService } from '@mycompany/products-service';
   import { createOrderService } from '@mycompany/order-service';

   const app = express();
   app.use('/api/products', createProductService(db));
   app.use('/api/orders', createOrderService(db));

   app.listen(3000);
   ```

Generate:
- Template for each package type
- Example implementations
- Export strategies
- Integration patterns
- Package.json for each
- tsconfig.json for each
```

**Save Output**: `outputs/Week2/01-package-creation.md`

### Step 2.2: Build Orchestration & Caching

**Prompt**: `infrastructure/monorepo-build-orchestration`

```
You are setting up build orchestration with Turbo.

Monorepo Packages:
{{PACKAGES}}

Task: Configure Turbo for efficient builds

1. turbo.json Configuration

   ```json
   {
     "extends": ["//"],
     "globalEnv": ["NODE_ENV", "CI", "TURBO_TOKEN"],
     "globalDependencies": [".env"],
     "pipeline": {
       // Build task: depends on ^build (build dependencies first)
       "build": {
         "dependsOn": ["^build"],
         "outputs": ["dist/**", "build/**", ".next/**"],
         "cache": true
       },
       
       // Lint task: independent (no deps)
       "lint": {
         "outputs": [],
         "cache": false
       },
       
       // Test task: depends on build
       "test": {
         "dependsOn": ["build"],
         "outputs": ["coverage/**"],
         "cache": false
       },
       
       // Dev task: don't cache, run always
       "dev": {
         "cache": false,
         "persistent": true
       },
       
       // Custom tasks
       "type-check": {
         "cache": true
       },
       
       "generate-types": {
         "cache": true,
         "outputs": ["src/generated/**"]
       }
     }
   }
   ```

2. Build Task Dependencies

   Task Graph:
   ```
   build
   ├── depends on ^build (build all dependencies first)
   │   ├── shared-types (build first, no deps)
   │   ├── shared-utils (depends on shared-types)
   │   ├── shared-ui (depends on shared-types)
   │   └── shared-api-client (depends on shared-types)
   │
   ├── products-service (depends on shared-types)
   ├── orders-service (depends on products-service)
   └── web-spa (depends on all shared-*)
   ```

   Parallel Execution:
   ```
   Turbo executes in parallel where possible:
   
   Time 0s:   shared-types builds
   Time 2s:   shared-utils, shared-ui, shared-api-client build (in parallel)
   Time 4s:   products-service, orders-service build (in parallel)
   Time 6s:   web-spa builds
   Time 8s:   Done
   
   Without Turbo (sequential):
   Time 0s: build shared-types
   Time 2s: build shared-utils
   Time 4s: build shared-ui
   Time 6s: build shared-api-client
   Time 8s: build products-service
   Time 10s: build orders-service
   Time 12s: build web-spa
   Time 14s: Done
   
   Turbo saves 6 seconds (43% faster)
   ```

3. Caching Strategy

   Cache Key:
   - Source file content (hash)
   - Environment variables
   - package.json
   - tsconfig.json

   Invalidation:
   ```
   Cache invalidated when:
   - Source files change
   - Dependencies change
   - package.json versions change
   - Environment variables change
   ```

   Local .turbo/ cache:
   ```
   .turbo/cache/
   ├── hash1/ (build output)
   ├── hash2/
   └── ...
   ```

4. Remote Caching (Turbo Cloud)

   Optional: Share cache with team
   ```
   turbo login
   turbo link
   ```

   Benefits:
   - CI builds faster (cache from previous runs)
   - New developer: cache from CI
   - Reduces build time 50%+

5. Incremental Builds

   Only build changed packages:
   ```
   git add .
   turbo build --filter="...[HEAD^]"  # Only changed packages
   ```

   Example:
   ```
   git commit -m "Update shared-ui"
   turbo build --filter="...[HEAD^]"
   # Builds: shared-ui, web-spa, admin-portal (depends on shared-ui)
   # Skips: shared-types, shared-utils, services (not affected)
   ```

6. Cache Size Management

   View cache:
   ```
   du -sh .turbo/cache
   ```

   Clean cache:
   ```
   npm run clean  # Removes dist/ and .turbo/
   ```

7. Benchmarking

   With Turbo:
   ```
   turbo build --profile
   # Shows timing per package
   ```

Generate:
- turbo.json configuration
- Task dependency graph
- Caching strategy
- Incremental build setup
- Performance benchmarks
```

**Save Output**: `outputs/Week2/02-build-orchestration.md`

### Step 2.3: Testing Across Packages

**Prompt**: `infrastructure/monorepo-testing-strategy`

```
You are setting up testing across monorepo.

Packages:
{{PACKAGES}}

Task: Design testing strategy for monorepo

1. Test Structure

   Shared Test Config:
   ```
   config/jest/
   ├── jest.config.base.js
   ├── jest.preset.js
   └── setupTests.ts
   ```

   Each package's jest.config.js:
   ```js
   module.exports = {
     ...require('../../config/jest/jest.config.base.js'),
     displayName: 'packages:shared-ui',
     testMatch: ['**/__tests__/**/*.ts?(x)', '**/?(*.)+(spec|test).ts?(x)'],
   };
   ```

2. Unit Tests

   Component example (shared-ui):
   ```
   packages/shared-ui/src/components/Button/
   ├── Button.tsx
   └── Button.test.tsx
   ```

   Test file:
   ```ts
   import { render, screen } from '@testing-library/react';
   import { Button } from './Button';

   describe('Button', () => {
     test('renders with label', () => {
       render(<Button>Click me</Button>);
       expect(screen.getByRole('button')).toBeInTheDocument();
     });
   });
   ```

3. Service Tests

   services/products/src/
   ├── services/ProductService.ts
   └── services/__tests__/ProductService.test.ts

   ```ts
   describe('ProductService', () => {
     test('getProduct returns product by id', async () => {
       const service = new ProductService(mockRepository);
       const product = await service.getProduct('123');
       expect(product.id).toBe('123');
     });
   });
   ```

4. Integration Tests

   Tests across packages:
   ```
   test/integration/
   ├── products-service.test.ts
   │   // Test products-service with real/mock db
   │
   └── api-gateway.test.ts
     // Test API gateway routing multiple services
   ```

5. E2E Tests

   End-to-end workflows:
   ```
   test/e2e/
   ├── user-journey.test.ts
   │   1. Load app
   │   2. Login
   │   3. Browse products
   │   4. Add to cart
   │   5. Checkout
   └── admin-workflow.test.ts
   ```

6. Test Commands

   Root package.json:
   ```json
   {
     "scripts": {
       "test": "turbo test",
       "test:watch": "turbo test -- --watch",
       "test:coverage": "turbo test -- --coverage",
       "test:affected": "turbo test --filter='...[HEAD^]'",
       "e2e": "playwright test"
     }
   }
   ```

7. Coverage Strategy

   Targets:
   - Shared libraries: 80%+ coverage
   - Services: 70%+ coverage
   - Apps: 60%+ coverage (harder to E2E test UI)

   Report:
   ```
   npm run test:coverage
   # Generates coverage/ folder
   # Open coverage/index.html in browser
   ```

Generate:
- Jest configuration for monorepo
- Unit test examples (component, service)
- Integration test setup
- E2E test strategy
- Coverage targets
- Test commands
```

**Save Output**: `outputs/Week2/03-testing-strategy.md`

---

## Phase 3: DevOps & Optimization (1-2 weeks)

### Step 3.1: CI/CD Pipeline for Monorepo

**Prompt**: `infrastructure/monorepo-cicd-pipeline`

```
You are setting up CI/CD for monorepo.

Packages:
{{PACKAGES}}

Task: Design efficient CI/CD pipeline

1. CI Pipeline Strategy

   Traditional (Slow):
   ```
   Push → Build all → Test all → Lint all
   Time: 30+ minutes
   ```

   Optimized (Fast):
   ```
   Push ↓
   ├─ Detect changed packages (Turbo)
   ├─ Lint changed packages (parallel)
   ├─ Test changed packages (parallel)
   ├─ Build changed packages (parallel)
   └─ Deploy changed packages
   Time: 5-10 minutes
   ```

2. GitHub Actions Pipeline

   .github/workflows/ci.yml:
   ```yaml
   name: CI
   on:
     push:
       branches: [main]
     pull_request:
       branches: [main]

   jobs:
     # Install dependencies once, cache for all steps
     setup:
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v3
           with:
             fetch-depth: 0  # Full history for Turbo
         - uses: actions/setup-node@v3
           with:
             node-version: '18'
             cache: 'npm'
      
     # Lint changed packages only
     lint:
       needs: setup
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v3
           with:
             fetch-depth: 0
         - uses: actions/setup-node@v3
           with:
             cache: 'npm'
         - run: npm ci
         - run: npx turbo lint --filter='...[origin/main]'

     # Test changed packages
     test:
       needs: setup
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v3
           with:
             fetch-depth: 0
         - uses: actions/setup-node@v3
           with:
             cache: 'npm'
         - run: npm ci
         - run: npx turbo test --filter='...[origin/main]'
         - uses: codecov/codecov-action@v3
           with:
             files: ./coverage/coverage-final.json

     # Build changed packages
     build:
       needs: [lint, test]
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v3
           with:
             fetch-depth: 0
         - uses: actions/setup-node@v3
           with:
             cache: 'npm'
         - run: npm ci
         - run: npx turbo build --filter='...[origin/main]'
         - name: Upload artifacts
           uses: actions/upload-artifact@v3
           with:
             name: builds
             path: |
               apps/*/build
               apps/*/.next
   ```

3. Deployment Strategy

   Only deploy changed packages:
   ```yaml
   deploy:
     needs: build
     runs-on: ubuntu-latest
     if: github.ref == 'refs/heads/main'
     steps:
       - uses: actions/checkout@v3
         with:
           fetch-depth: 0
       - run: npm ci
       - name: Deploy services
         run: npx turbo deploy --filter='...[HEAD^]' --only-services
       - name: Deploy apps
         run: npx turbo deploy --filter='...[HEAD^]' --only-apps
   ```

4. Detecting Changed Packages

   Turbo automatically detects:
   ```
   git diff HEAD~1 HEAD
   # Turbo knows which packages changed
   ```

   Filter changed and their dependents:
   ```
   turbo build --filter='...[HEAD^]'
   # Builds changed packages + packages that depend on them
   ```

5. Docker for Services

   Dockerfile per service:
   ```dockerfile
   # services/products/Dockerfile
   FROM node:18-alpine
   WORKDIR /app
   COPY . .
   RUN npm ci
   RUN npm run build -w @mycompany/products-service
   EXPOSE 3001
   CMD ["npm", "start", "-w", "@mycompany/products-service"]
   ```

   Or multi-stage:
   ```dockerfile
   FROM node:18-alpine AS builder
   WORKDIR /app
   COPY . .
   RUN npm ci
   RUN npm run build
   
   FROM node:18-alpine
   WORKDIR /app
   COPY --from=builder /app/services/products/dist ./dist
   COPY --from=builder /app/node_modules ./node_modules
   CMD ["npm", "start"]
   ```

6. Deployment Pipelines

   Service Deployments (Docker):
   ```
   services/products/Dockerfile → AWS ECR → ECS → Running service
   services/orders/Dockerfile   → AWS ECR → ECS → Running service
   ```

   Frontend Deployment:
   ```
   apps/web-spa/dist/ → S3 + CloudFront → CDN → Users
   ```

Generate:
- GitHub Actions workflow (complete)
- Docker configurations
- Deployment strategy
- Artifact management
- Performance optimizations
```

**Save Output**: `outputs/Week3/01-cicd-pipeline.md`

### Step 3.2: Monorepo Best Practices & Optimization

**Prompt**: `infrastructure/monorepo-best-practices`

```
You are defining best practices for monorepo development.

Monorepo:
{{MONOREPO_SPEC}}

Task: Establish development guidelines and optimizations

Best Practices:

1. Dependency Management

   ✅ Do's:
   - Use workspace:* for internal dependencies
   - Specify versions in root package.json
   - Regular dependency updates (weekly)
   - Security audits (npm audit)

   ❌ Don'ts:
   - Circular dependencies (A → B → A)
   - Deep dependency chains (A → B → C → D)
   - Development dependencies in production
   - Missing peer dependencies

   Check for issues:
   ```
   npm ls                    # Shows dependency tree
   turbo build               # Fails if circular deps
   ```

2. Code Organization

   ✅ Do's:
   - Clear folder structure
   - One responsibility per package
   - Shared code in shared-* packages
   - Domain logic in services

   ❌ Don'ts:
   - Mixing concerns in one package
   - Importing across domains unnecessarily
   - Shared code in app packages
   - Creating too many small packages

3. Versioning Strategy

   Option A: Single Version (Simpler)
   - All packages same version in root
   - Increment version together
   - Simple for small teams

   Option B: Independent Versions (Complex)
   - Each package has version
   - Versions increment independently
   - Use Lerna or Changesets
   - Better for large organizations

   Semantic Versioning:
   - MAJOR.MINOR.PATCH
   - 1.2.3 (major, minor, patch)
   - Breaking change → MAJOR
   - New feature → MINOR
   - Bug fix → PATCH

4. Documentation

   ✅ Each package should have:
   - README.md (purpose, usage)
   - CHANGELOG.md (version history)
   - Examples
   - API documentation

   ✅ Root should have:
   - Architecture overview
   - Setup instructions
   - Development workflow
   - Deployment guide

5. Performance Optimization

   Reduce Build Time:
   - Cache with Turbo
   - Use incremental builds
   - Parallel execution
   - Remote caching

   Reduce Bundle Size:
   - Tree-shaking (ES modules)
   - Code splitting
   - Lazy loading
   - Remove unused dependencies

   Measure:
   ```
   turbo build --profile
   # Shows which tasks are slowest
   
   turbo build --no-cache  # No Turbo cache
   turbo build             # With cache
   # Compare times
   ```

6. Common Pitfalls

   ❌ Pitfall: Monorepo becomes hard to navigate
   ✅ Solution: Clear structure, good README

   ❌ Pitfall: Build times grow as more packages added
   ✅ Solution: Turbo caching, incremental builds

   ❌ Pitfall: Tight coupling between packages
   ✅ Solution: Clear boundaries, use workspace packages

   ❌ Pitfall: Deployment becomes complex
   ✅ Solution: Docker per service, independent deployment

7. Monorepo Tools Comparison

   npm workspaces
   - Built-in, no extra tool
   - Simple for small monorepos
   - Basic features

   Turborepo
   - Task orchestration
   - Caching (local + remote)
   - Incremental builds
   - Great documentation

   Nx
   - Very powerful
   - More complex
   - Excellent for large monorepos
   - Steep learning curve

   pnpm workspaces
   - Fast, strict
   - Good for monorepos
   - Smaller node_modules

   Lerna
   - Package management
   - Versioning & publishing
   - Good for published packages
   - Not needed if only internal

   Recommendation:
   Small
    team: npm workspaces + Turbo
   Large team: Nx or pnpm + Turbo

Generate:
- Best practices guide
- Common pitfalls & solutions
- Performance optimization strategies
- Tooling recommendations
- Documentation templates
- Development workflow
```

**Save Output**: `outputs/Week3/02-best-practices.md`

---

## Monorepo Comparison

```
When to Use Monorepo:

✅ Good Fit:
- Multiple related projects
- Shared code between projects
- Team working together (< 20 devs)
- Coordinated releases
- Single domain (one company/product)

❌ Poor Fit:
- Completely independent projects
- Different teams, different release cycles
- Very large companies (100+ devs)
- Open source (each lib independent)
- Different programming languages
```

## Monorepo Checklist

- [ ] Repository structure decided
- [ ] Workspaces configured
- [ ] Turbo setup complete
- [ ] All packages created
- [ ] TypeScript configuration unified
- [ ] ESLint/Prettier shared config
- [ ] CI/CD pipeline working
- [ ] Build orchestration optimized
- [ ] Testing strategy implemented
- [ ] Dependency management solid
- [ ] Documentation complete
- [ ] Team trained on workflow
- [ ] Performance benchmarked
- [ ] Deployment automated

---

**Questions?** See monorepo architecture, tooling, and CI/CD prompts in library.
