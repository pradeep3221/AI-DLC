# Workflow: Micro Frontends (MFE) Architecture

---

**Type**: Advanced Frontend Architecture  
**Duration**: 4-8 weeks (greenfield MFE system)  
**Est. Prompts**: 20+  
**Output**: Distributed, independently deployable frontend  
**Best For**: Large teams, independent feature teams, dynamic loading

---

## Overview

Micro Frontends extends microservices architecture to the frontend. Multiple teams develop, test, and deploy independent frontend applications that come together at runtime.

### Micro Frontend Architecture

```
┌─────────────────────────────────────────────────┐
│           Shell Application (Container)          │
│  ┌───────────────────────────────────────────┐  │
│  │    Navigation, Layout, Global State       │  │
│  │         Loads Micro Frontends             │  │
│  │  ┌──────────┐  ┌──────────┐  ┌─────────┐ │  │
│  │  │   MFE 1  │  │   MFE 2  │  │  MFE 3  │ │  │
│  │  │ Products │  │  Orders  │  │ Billing │ │  │
│  │  └──────────┘  └──────────┘  └─────────┘ │  │
│  └───────────────────────────────────────────┘  │
│                                                  │
│                Module Federation                │
│  Shared dependencies, isolated scope             │
│                                                  │
│  ↔ API Calls ↔ Shared Services ↔ Messaging    │
└─────────────────────────────────────────────────┘

Each MFE:
- Independent codebase (separate repo)
- Own build pipeline
- Deployed independently
- Versioned independently
- Own dependencies (with shared shared)
```

### Key Concepts

1. **Shell Application (Container)**
   - Boots first (entry point)
   - Loads micro frontends
   - Provides layout, navigation, global state
   - Manages routing between MFEs

2. **Micro Frontend (Remote/Federated Module)**
   - Self-contained feature set
   - Deployed independently
   - Lazy loaded by shell
   - Can be in same or different repository

3. **Module Federation (Webpack 5+)**
   - Share code at runtime (not build time)
   - Isolated scopes (no global conflicts)
   - Dynamic version selection
   - Async loading

4. **Communication Patterns**
   - Event bus (pub/sub)
   - Shared context/state
   - Props drilling
   - Router state

---

## Phase 1: Architecture Design (1-2 weeks)

### Step 1.1: Team Structure & Ownership

**Prompt**: `frontend/mfe-team-organization`

```
You are designing team organization for Micro Frontends.

Application:
{{APP_SPEC}}

Task: Define feature ownership and team structure

MFE Team Model:

Option 1: Feature Teams
Each team owns complete feature end-to-end
```
App
├── Shell Team (Infrastructure, Navigation, Auth)
├── Products Team (Product features)
├── Orders Team (Order features)
└── Billing Team (Billing features)
```

Option 2: Platform Teams
Platform team maintains shared libraries
Feature teams consume shared code
```
App
├── Platform Team
│   ├── UI Component Library
│   ├── Shared utilities
│   ├── API client
│   └── State management
├── Feature Team A
├── Feature Team B
└── Feature Team C
```

Option 3: Hybrid
Shell and infrastructure team
Feature teams with shared platform
```
App
├── Infrastructure Team (Shell, Auth, Shared)
├── Product Development Platform (UI libs, utils)
├── Feature Team A
├── Feature Team B
└── Feature Team C
```

For each team:

1. Team Name & Members
2. Owned MFEs
3. Deployment schedule
4. Communication patterns
5. Shared responsibilities

Generate:
- Team structure diagram
- For each team:
  * Team members
  * Owned MFEs
  * Deployment authority
  * Communication with other teams
- Shared ownership (who owns shell, shared libs)
- Decision-making process
- Conflict resolution
- Onboarding process
```

**Save Output**: `outputs/Week1/01-team-organization.md`

### Step 1.2: MFE Architecture & Module Federation Design

**Prompt**: `frontend/mfe-architecture-design`

```
You are designing Micro Frontend architecture with Module Federation.

Application:
{{APP_SPEC}}

Task: Design MFE topology and federation strategy

When to Use Micro Frontends:

✅ Good Fit:
- Large application (10+ developers)
- Multiple feature teams
- Independent deployment cycles
- Different technology stacks per team (rare but possible)
- Product A, B, C all under same company
- Large SaaS with many modules

❌ Poor Fit:
- Small team (< 5 devs)
- Tight coupling between features
- Heavy shared state
- Performance critical (overhead of MFE)
- Simple applications

MFE Topology Design:

1. Define Micro Frontends (Bounded Contexts)
   Example SaaS application:

   - Shell (App Shell)
     * Navigation
     * Header/Footer
     * Layout
     * Authentication
     * Global state
     * Route to other MFEs

   - Products MFE
     * Browse products
     * Search & filter
     * Product details
     * Reviews
     * Owned by: Products Team

   - Orders MFE
     * List orders
     * Order details
     * Order tracking
     * Order history
     * Owned by: Order Fulfillment Team

   - Billing MFE
     * Invoices
     * Payment methods
     * Billing settings
     * Invoices
     * Owned by: Billing Team

   - Admin MFE
     * User management
     * System settings
     * Reporting
     * Owned by: Ops Team

   - Shared Library (NPM Package)
     * UI components
     * Hooks (useAuth, useApi)
     * Types
     * Utilities
     * Owned by: Platform Team

2. Dependencies Between MFEs

   Shell
   ├── depends on: Products, Orders, Billing, Admin
   ├── provides: Navigation, Auth, Layout
   └── shared: Auth state, API client, UI lib

   Products
   ├── depends on: Shared Library, Orders (for cart)
   ├── provides: Product browsing
   └── shared: Product interface, API

   Orders
   ├── depends on: Shared Library, Products (for current order)
   ├── provides: Order management
   └── shared: Order interface, API

3. Deployment Strategy

   Independent Deployment:
   - Shell deployed when needed (rare)
   - Each MFE deployed on its own schedule
   - Version selection at runtime
   - Enables canary deployments, A/B testing

   Version Resolution:
   - Shell loads latest version by default
   - Or specific version if testing
   - Fallback to previous version if failure

4. Routing Strategy

   Route Ownership:
   - /products/* → Products MFE
   - /orders/* → Orders MFE
   - /billing/* → Billing MFE
   - /admin/* → Admin MFE

   Navigation:
   - Shell provides navigation between MFEs
   - MFEs can link within their domain
   - Back button works across MFEs

5. Communication Strategy

   Event Bus Pattern:
   ```
   // Shared event bus
   EventBus:
   - on('products-added-to-cart', callback)
   - emit('products-added-to-cart', product)
   ```

   Shared State:
   - User authentication
   - Global app state
   - Cart (if across MFEs)

   Direct Props:
   - Limited, within shell only
   - MFEs are loosely coupled

6. Module Federation Configuration

   Shell Configuration:
   ```
   exposes: {
     // Shell exposes nothing (it's the container)
   },
   remotes: {
     'products': 'products@http://localhost:3001/remoteEntry.js',
     'orders': 'orders@http://localhost:3002/remoteEntry.js',
     'billing': 'billing@http://localhost:3003/remoteEntry.js',
   },
   shared: {
     react: { singleton: true, requiredVersion: '^18.0' },
     'react-dom': { singleton: true, requiredVersion: '^18.0' },
     zustand: { singleton: true },
     '@shared/ui': { singleton: true },
   }
   ```

   Products MFE Configuration:
   ```
   exposes: {
     './ProductsApp': './src/ProductsApp.tsx',
     './useProduct': './src/hooks/useProduct.ts',
   },
   remotes: {
     // Can load from shell or other MFEs
   },
   shared: {
     react: { singleton: true, requiredVersion: '^18.0' },
     'react-dom': { singleton: true, requiredVersion: '^18.0' },
     zustand: { singleton: true },
     '@shared/ui': { singleton: true },
   }
   ```

Generate:
- MFE topology (diagram and list)
- Ownership matrix (team → MFE)
- Dependencies (what MFE depends on what)
- Routing strategy (URL → MFE)
- Communication strategy (events, state, props)
- Module federation configuration (webpack/vite)
- Deployment strategy (who deploys when)
```

**Save Output**: `outputs/Week1/02-mfe-architecture.md`

### Step 1.3: Shared Infrastructure Design

**Prompt**: `frontend/mfe-shared-infrastructure`

```
You are designing shared infrastructure for Micro Frontends.

MFE Architecture:
{{MFE_ARCHITECTURE}}

Task: Design shell, shared libraries, communication

1. Shell Application Design

   Shell Responsibilities:
   - Entry point (index.html, main.tsx)
   - Global layout (header, footer, nav, sidebar)
   - Navigation between MFEs
   - Authentication (login/logout)
   - Global state (user, app preferences)
   - Error boundaries
   - Performance monitoring
   - Analytics

   Shell Structure:
   ```
   shell/
   ├── src/
   │   ├── components/
   │   │   ├── Header.tsx
   │   │   ├── Navigation.tsx
   │   │   ├── Footer.tsx
   │   │   └── LayoutShell.tsx
   │   │
   │   ├── store/
   │   │   ├── userStore.ts
   │   │   └── appStore.ts
   │   │
   │   ├── MFELoader.tsx (loads remote MFEs)
   │   ├── Router.tsx (routes)
   │   └── App.tsx
   │
   └── vite.config.ts (with Module Federation)
   ```

   Module Federation Enable:
   - Expose: nothing (shell is container)
   - Remotes: all MFEs (products, orders, billing)
   - Expose: shared libraries (UI, hooks, state)

2. Shared UI Component Library

   Owned by: Platform Team
   Used by: All MFEs

   Purpose:
   - Consistency across all MFEs
   - Faster development
   - Accessibility built-in
   - One place to update

   Components:
   - Buttons, inputs, forms
   - Layout components
   - Cards, modals, popovers
   - Tables, lists
   - Navigation (breadcrumbs, pagination)
   - Notifications, alerts
   - Loaders, spinners
   - Etc. (see SPA workflow for full list)

   Published as:
   - NPM package (@mycompany/ui-library)
   - Version in package.json
   - Semantic versioning

3. Shared Hooks & Utilities

   Owned by: Platform Team

   Common Hooks:
   - useAuth() - current user, login, logout
   - useApi() - API client with error handling
   - useLocalStorage() - sync state with storage
   - useWindowSize() - responsive design
   - Etc.

   Utilities:
   - formatDate(), formatCurrency()
   - validators (email, phone, etc)
   - API client setup
   - Error handling
   - Type definitions

   Published as:
   - NPM package (@mycompany/hooks)
   - Or (@mycompany/utils)
   - Centralized in platform team

4. Global State Management

   Shared State:
   - User authentication (logged in, user profile)
   - App preferences (theme, language, timezone)
   - Global notifications

   Strategy:
   - Zustand for global state
   - Persist to localStorage
   - Accessible from all MFEs

   Example:
   ```
   // Shared store accessible from all MFEs
   export const useGlobalStore = create(...)
   ```

5. Authentication Strategy

   Centralized in Shell:
   - User logs into shell
   - Shell stores JWT token
   - Token provided to all MFEs
   - Token refreshed globally
   - Single logout affects all

   Token Management:
   - Store in HTTP-only cookie (more secure)
   - Or localStorage with XSS protection
   - Refresh before expiry
   - Remove on logout

6. Communication Between MFEs

   Option A: Event Bus
   ```
   // Shared event bus
   EventBus:
   emit('cart:item-added', { productId, quantity })
   on('cart:item-added', handler)
   ```

   Option B: Shared Store
   ```
   // All MFEs access same Zustand store
   useCartStore().addItem()
   ```

   Option C: Query Parameters
   ```
   // Pass data via URL
   /orders?productId=123&quantity=5
   ```

   Option D: Service Locator
   ```
   // Register services globally
   ServiceRegistry.get('CartService').addItem()
   ```

   Recommendation: Event Bus + Shared Store (balanced)

7. Error Handling & Monitoring

   Error Boundaries
   - Wrap each MFE in error boundary
   - Show fallback UI
   - Log error
   - Optionally reload MFE

   Global Error Tracking:
   - Sentry or similar
   - Track errors from all MFEs
   - Source maps for debugging
   - Alerts for critical errors

   Performance Monitoring:
   - Web Vitals
   - Bundle sizes per MFE
   - Load times
   - API response times

Generate:
- Shell architecture (detailed layout)
- Shared library design
- Authentication flow
- Global state structure
- Communication pattern design
- Error handling strategy
- Monitoring strategy
```

**Save Output**: `outputs/Week1/03-shared-infrastructure.md`

---

## Phase 2: Implementation (2-4 weeks)

### Step 2.1: Shell Application Setup

**Prompt**: `frontend/mfe-shell-setup-webpack5`

```
You are setting up Shell application with Module Federation.

Stack:
- React 18
- Vite with Webpack 5 (or @vitejs/plugin-react)
- Module Federation Plugin
- Zustand global store
- React Router v6

Task: Generate shell application boilerplate

1. Shell Structure
   ```
   shell/
   ├── src/
   │   ├── components/
   │   │   ├── Header.tsx
   │   │   ├── Sidebar.tsx
   │   │   ├── LayoutShell.tsx (main layout)
   │   │   └── ErrorBoundary.tsx
   │   │
   │   ├── mfe/
   │   │   ├── MFELoader.tsx (dynamic loader)
   │   │   ├── MFERouter.tsx (routing to MFEs)
   │   │   └── useRemoteApp.ts (hook to load MFEs)
   │   │
   │   ├── store/
   │   │   ├── userStore.ts (auth, user data)
   │   │   └── appStore.ts (theme, preferences)
   │   │
   │   ├── hooks/
   │   │   ├── useAuth.ts
   │   │   └── useApi.ts
   │   │
   │   ├── App.tsx (main app component)
   │   ├── main.tsx (entry)
   │   └── index.html
   │
   ├── vite.config.ts (with Module Federation)
   └── package.json
   ```

2. Vite Module Federation Plugin
   
   // vite.config.ts
   ```
   import federation from '@originjs/vite-plugin-federation';

   export default {
     plugins: [
       federation({
         name: 'shell',
         filename: 'remoteEntry.js',
         // Shell doesn't expose anything, it's the container
         exposes: {},
         // Shell loads all MFEs
         remotes: {
           products: 'products@http://localhost:3001/remoteEntry.js',
           orders: 'orders@http://localhost:3002/remoteEntry.js',
           billing: 'billing@http://localhost:3003/remoteEntry.js',
         },
         // Shared dependencies
         shared: ['react', 'react-dom', 'zustand', '@shared/ui'],
       }),
     ],
   };
   ```

3. MFELoader Component
   
   ```tsx
   // Dynamically load and render remote MFE
   import React, { Suspense } from 'react';

   const MFELoader = ({ scope, module, fallback }) => {
     const [Component, setComponent] = React.useState(null);

     React.useEffect(() => {
       import(scope).then((container) => {
         container.init(__webpack_share_scopes__.default);
         import(`${scope}/${module}`).then((mod) => {
           setComponent(mod.default);
         });
       });
     }, [scope, module]);

     return Component ? (
       <Suspense fallback={fallback || <Loading />}>
         <Component />
       </Suspense>
     ) : (
       <Loading />
     );
   };
   ```

4. Global Store Setup
   
   ```tsx
   // store/userStore.ts
   import { create } from 'zustand';
   import { persist } from 'zustand/middleware';

   interface User {
     id: string;
     email: string;
     name: string;
   }

   interface UserStore {
     user: User | null;
     setUser: (user: User | null) => void;
     logout: () => void;
   }

   export const useUserStore = create<UserStore>()(
     persist(
       (set) => ({
         user: null,
         setUser: (user) => set({ user }),
         logout: () => set({ user: null }),
       }),
       { name: 'user-store' }
     )
   );
   ```

5. Global Provider Component
   
   ```tsx
   // Wrap app with providers
   <Provider store={userStore}>
     <ErrorBoundary>
       <App />
     </ErrorBoundary>
   </Provider>
   ```

6. Routing Between MFEs
   
   ```tsx
   // Router.tsx
   const router = createBrowserRouter([
     {
       path: '/',
       element: <LayoutShell />,
       children: [
         {
           path: 'products/*',
           element: <MFELoader scope="products" module="./ProductsApp" />,
         },
         {
           path: 'orders/*',
           element: <MFELoader scope="orders" module="./OrdersApp" />,
         },
         // ... other MFEs
       ],
     },
   ]);
   ```

Generate:
- vite.config.ts configured
- Shell entry point
- MFELoader component
- Global store setup
- Layout shell (header, nav, footer)
- Routing configuration
- Error boundary
- Development checklist
```

**Save Output**: `outputs/Week2/01-shell-setup.tsx`

### Step 2.2: Implement Micro Frontend (Products Example)

**Prompt**: `frontend/mfe-micro-frontend-implementation`

```
You are implementing a Micro Frontend (Products example).

Shell Architecture:
{{SHELL_ARCHITECTURE}}

Task: Generate products MFE with Module Federation

1. Products MFE Structure
   ```
   products-mfe/
   ├── src/
   │   ├── components/
   │   │   ├── ProductList.tsx
   │   │   ├── ProductCard.tsx
   │   │   └── ProductDetail.tsx
   │   │
   │   ├── pages/
   │   │   ├── ProductsListPage.tsx
   │   │   └── ProductDetailPage.tsx
   │   │
   │   ├── hooks/
   │   │   ├── useProducts.ts
   │   │   └── useProduct.ts
   │   │
   │   ├── api/
   │   │   └── productApi.ts
   │   │
   │   ├── store/
   │   │   └── productStore.ts (local to this MFE)
   │   │
   │   ├── ProductsApp.tsx (entry point for MFE)
   │   ├── Router.tsx (internal MFE routing)
   │   └── main.tsx (dev entry point)
   │
   ├── vite.config.ts (Module Federation)
   └── package.json
   ```

2. Module Federation Config

   // vite.config.ts
   ```
   plugins: [
     federation({
       name: 'products',
       filename: 'remoteEntry.js',
       // What this MFE exposes
       exposes: {
         './ProductsApp': './src/ProductsApp.tsx',
         './useProduct': './src/hooks/useProduct.ts',
       },
       // What this MFE might load
       remotes: {
         // Can load from other MFEs or shell
       },
       // Shared dependencies
       shared: ['react', 'react-dom', 'zustand', '@shared/ui'],
     }),
   ]
   ```

3. ProductsApp Entry Point

   ```tsx
   // ProductsApp.tsx
   import { BrowserRouter, Routes, Route } from 'react-router-dom';
   import ProductsListPage from './pages/ProductsListPage';
   import ProductDetailPage from './pages/ProductDetailPage';

   export const ProductsApp = () => {
     return (
       <BrowserRouter basename="/products">
         <Routes>
           <Route path="/" element={<ProductsListPage />} />
           <Route path=":id" element={<ProductDetailPage />} />
         </Routes>
       </BrowserRouter>
     );
   };

   export default ProductsApp;
   ```

4. Internal Routing

   MFE has own routes:
   /products → ProductsListPage
   /products/123 → ProductDetailPage

   Shell handles routing to MFE:
   /products/* → Load products MFE

   Shell Router:
   ```
   /products/* → <MFELoader scope="products" ... />
   ```

   Products MFE Router:
   ```
   / → ProductsListPage
   /:id → ProductDetailPage
   ```

5. Shared State Access

   ```tsx
   // useUserStore (from shell) accessible from products MFE
   import { useUserStore } from '@shell/store';

   export const ProductsListPage = () => {
     const user = useUserStore((state) => state.user);
     // Can access shell's user state
   };
   ```

6. Communication with Shell

   ```tsx
   // Emit event to shell
   window.eventBus.emit('add-to-cart', { productId, quantity });

   // Or use shared store
   import { useCartStore } from '@shell/store';
   ```

Generate:
- Vite config with Module Federation
- ProductsApp entry component
- Internal routing
- API hooks
- Store setup
- Component implementation
- Module federation interface
```

**Save Output**: `outputs/Week2/02-mfe-products.tsx`

### Step 2.3: Communication & Shared State

**Prompt**: `frontend/mfe-communication-patterns`

```
You are setting up communication between MFEs.

MFE Architecture:
{{MFE_ARCHITECTURE}}

Task: Implement event bus and shared state

1. Event Bus Pattern (Recommended)

   Shared event bus:
   ```tsx
   // lib/eventBus.ts
   type Listener<T> = (data: T) => void;

   class EventBus {
     private listeners: Record<string, Listener<any>[]> = {};

     emit<T>(event: string, data: T) {
       this.listeners[event]?.forEach((listener) => listener(data));
     }

     on<T>(event: string, listener: Listener<T>) {
       if (!this.listeners[event]) {
         this.listeners[event] = [];
       }
       this.listeners[event].push(listener);
       // Return unsubscribe function
       return () => {
         this.listeners[event] = this.listeners[event].filter(
           (l) => l !== listener
         );
       };
     }
   }

   export const eventBus = new EventBus();
   ```

   Usage:
   ```tsx
   // In Products MFE
   eventBus.emit('product:added-to-cart', { productId: 123 });

   // In Cart MFE (or Shell)
   eventBus.on('product:added-to-cart', (data) => {
     console.log('Product added:', data);
   });
   ```

2. Shared Store Pattern

   ```tsx
   // @shared/store/cartStore.ts
   export const useCartStore = create((set) => ({
     items: [],
     addItem: (product) => {
       set((state) => ({
         items: [...state.items, product],
       }));
     },
   }));
   ```

   Access from any MFE:
   ```tsx
   import { useCartStore } from '@shared/store';

   // In Products MFE
   const addProduct = () => {
     useCartStore.getState().addItem(product);
   };
   ```

3. Event Bus + Store Combo

   Best approach: Event bus for notifications, store for state

   ```tsx
   // In Products MFE
   const handleAddToCart = (product) => {
     useCartStore.getState().addItem(product);
     eventBus.emit('notification', {
       type: 'success',
       message: 'Added to cart!',
     });
   };

   // In Shell (listens for notifications)
   useEffect(() => {
     eventBus.on('notification', (notif) => {
       showToast(notif.message);
     });
   }, []);
   ```

4. Shared Services

   Centralized business logic:
   ```
   @shared/services/
   ├── AuthService.ts
   ├── CartService.ts
   ├── OrderService.ts
   └── ApiService.ts
   ```

   Access from MFEs:
   ```tsx
   import { CartService } from '@shared/services';

   CartService.addItem(product); // All MFEs see same cart
   ```

5. Avoiding Over-Coupling

   ✅ Good Patterns:
   - Communicate through events
   - Use shared store for critical state only
   - Each MFE owns its domain state
   - Shell owns global state (user, theme)

   ❌ Anti-Patterns:
   - Too much shared state (tight coupling)
   - MFE directly modifying another MFE's state
   - Bidirectional dependencies between MFEs
   - Assume specific versions of other MFEs

Generate:
- Event bus implementation
- Shared store structure
- Communication protocols
- Service layer design
- Type definitions for events
- Error handling for async events
- Testing strategies
```

**Save Output**: `outputs/Week2/03-mfe-communication.ts`

---

## Phase 3: Deployment & Operations (1-2 weeks)

### Step 3.1: Build & Deployment Pipeline

**Prompt**: `frontend/mfe-deployment-pipeline`

```
You are setting up CI/CD for Micro Frontends.

MFE Architecture:
{{MFE_ARCHITECTURE}}

Task: Design independent deployment pipelines

1. Repository Structure Options

   Option A: Monorepo
   ```
   mfe-mono/
   ├── packages/
   │   ├── shell/
   │   ├── products-mfe/
   │   ├── orders-mfe/
   │   ├── billing-mfe/
   │   └── shared-ui/
   ├── package.json
   └── pnpm-workspace.yaml
   ```

   Option B: Multiple Repos
   ```
   shell-repo/
   products-mfe-repo/
   orders-mfe-repo/
   billing-mfe-repo/
   shared-ui-repo/
   ```

   Recommendation: Monorepo for small/medium, multiple repos for large organizations

2. Build Pipeline per MFE

   Each MFE has independent pipeline:

   Shell:
   ```
   1. Install dependencies
   2. Run tests
   3. Build (generates dist/)
   4. Pushes remoteEntry.js to CDN
   5. Deploy shell HTML to production
   6. Smoke test
   ```

   Products MFE:
   ```
   1. Install dependencies
   2. Run tests
   3. Build (generates dist/)
   4. Pushes remoteEntry.js to CDN
   5. URL: https://cdn.example.com/products/remoteEntry.js
   6. Smoke test
   ```

   Parallel deployments:
   - Shell deploys
   - Products MFE deploys  
   - Orders MFE deploys
   - All simultaneously (no dependencies)

3. Version Management

   Shell loads latest by default:
   ```
   remotes: {
     products: 'products@https://cdn.example.com/products/remoteEntry.js',
   }
   ```

   Or specific version:
   ```
   remotes: {
     products: 'products@https://cdn.example.com/products/v1.2.3/remoteEntry.js',
   }
   ```

4. Shared Library Publishing

   @shared/ui published to NPM:
   ```
   npm publish
   ```

   All MFEs depend on NPM version:
   ```json
   {
     "dependencies": {
       "@shared/ui": "^1.0.0"
     }
   }
   ```

5. Testing Before Deployment

   Each MFE:
   - Unit tests
   - Integration tests
   - Component tests
   - E2E tests (own flows)

   Load Testing:
   - Can each MFE handle expected load?
   - Module Federation overhead?

6. Monitoring & Rollback

   Production Monitoring:
   - Which MFE version is running?
   - Errors per MFE?
   - Load times per MFE?
   - API calls working?

   Rollback Strategy:
   - Keep previous versions on CDN
   - Quick rollback to previous version
   - Monitor for errors before full rollout

Generate:
- CI/CD pipeline for each MFE
- Build scripts
- Deployment checklist
- Monitoring strategy
- Rollback procedures
- Version management
```

**Save Output**: `outputs/Week3/01-deployment.md`

### Step 3.2: Performance & Testing

**Prompt**: `frontend/mfe-performance-testing`

```
You are optimizing performance for Micro Frontends.

MFE Architecture:
{{MFE_ARCHITECTURE}}

Task: Ensure good performance despite MFE overhead

1. Module Federation Overhead

   Costs:
   - remoteEntry.js network request (loaded by shell)
   - Loading remote MFE code (async)
   - Shared dependency negotiation

   Typical: 50-100ms additional per MFE load

2. Performance Optimizations

   Pre-loading:
   ```tsx
   // Preload MFE when user hovers on nav link
   <Link
     to="/products"
     onMouseEnter={() => preloadMFE('products')}
   >
     Products
   </Link>
   ```

   Code Splitting:
   - Each MFE is separate chunk
   - Load only what user sees
   - Lazy load routes within MFE

   Shared Dependencies:
   - React, ReactDOM shared (singleton)
   - UI library shared
   - Reduces duplicate code
   - ~30-50KB savings per MFE

3. Bundle Analysis

   Per MFE:
   ```
   npm run build:analyze
   # Shows what's included
   # Find opportunities to share
   ```

4. Core Web Vitals

   Track per MFE:
   - LCP (Largest Contentful Paint)
   - FID (First Input Delay)
   - CLS (Cumulative Layout Shift)

   Set budgets:
   - LCP: < 2.5s
   - FID: < 100ms
   - CLS: < 0.1

5. E2E Testing

   Key user journeys:
   - Navigate between MFEs
   - Add product to cart (communication between MFEs)
   - Checkout with multiple MFEs
   - Error recovery

Generate:
- Performance testing scripts
- Bundle analysis setup
- Web Vitals monitoring
- E2E test examples
- Load testing strategy
```

**Save Output**: `outputs/Week3/02-mfe-performance.md`

---

## MFE Best Practices

### ✅ Do's

1. **Define Clear Boundaries**
   - Each MFE owns one business domain
   - Clear contracts between MFEs
   - No tight coupling

2. **Plan Communication**
   - Decide event bus, store, or props
   - Document published events
   - Establish conventions

3. **Share Strategically**
   - Share UI library (consistency)
   - Share auth service
   - Share HTTP client
   - Limit other shared code

4. **Version Independence**
   - MFEs version independently
   - Shell loads any version
   - No forced upgrades

5. **Test Integration**
   - Test MFE loads correctly
   - Test communication between MFEs
   - Test error scenarios

### ❌ Don'ts

1. **Don't Over-Share Dependencies**
   - Only share what's necessary
   - Too much sharing defeats MFE benefits
   - Shared updates block all MFEs

2. **Don't Create Circular Dependencies**
   - Shell → MFE OK
   - MFE → MFE events OK
   - MFE → Shell directly = NO

3. **Don't Neglect Error Handling**
   - What if MFE fails to load?
   - What if shared service unavailable?
   - Graceful degradation needed

4. **Don't Ignore Performance**
   - MFE overhead adds up
   - Each MFE affects bundle size
   - Monitor regularly

5. **Don't Forget Documentation**
   - How to load this MFE?
   - What events does it publish?
   - What dependencies shared?

---

## MFE Checklist

- [ ] MFE topology decided
- [ ] Team ownership clear
- [ ] Communication pattern chosen
- [ ] Shell application built
- [ ] Module federation configured
- [ ] Shared libraries published
- [ ] First MFE implemented
- [ ] Second MFE implemented
- [ ] Communication tested
- [ ] Error handling in place
- [ ] Performance monitored
- [ ] E2E tests passing
- [ ] CI/CD pipelines set up
- [ ] Production deployment tested
- [ ] Monitoring/alerts configured
- [ ] Team trained on MFE approach

---

## MFE vs Other Architectures

```
Comparison

                   Monolith   SPA    Micro+FE   Microservices
Team Size          Small      Med    Large      Large
Deployment         Coupled    Single Indepdnt   Indepdnt
Tech Freedom       Low        Med    High       V.High
Complexity         Low        Med    High       V.High
Performance        Good       Good   V.Good     Needs work
Startup Cost       Low        Med    High       V.High
```

---

**Questions?** See MFE architecture and deployment prompts in library.
