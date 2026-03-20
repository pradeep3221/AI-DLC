# Workflow: Single Page Application (SPA) Development

---

**Type**: Frontend Architecture & Implementation  
**Duration**: 3-6 weeks (for complete SPA)  
**Est. Prompts**: 18+  
**Output**: Production-ready SPA with modern tooling  
**Best For**: Web applications, responsive UX, rich interactivity

---

## Overview

A Single Page Application (SPA) is a web application that dynamically rewrites a single webpage as the user interacts, rather than loading entire new pages from the server.

### SPA Architecture

```
┌─────────────────────────────────────────────────────┐
│                  Single HTML Page                   │
│  ┌──────────────────────────────────────────────┐  │
│  │  JavaScript Application (React/Vue/Angular)  │  │
│  │  ┌────────────────────────────────────────┐  │  │
│  │  │       State Management (Redux/etc)     │  │  │
│  │  ├────────────────────────────────────────┤  │  │
│  │  │       Component Hierarchy              │  │  │
│  │  │  ┌──────────┐  ┌──────────┐ ┌───────┐ │  │  │
│  │  │  │Component │  │Component │ │...    │ │  │  │
│  │  │  └──────────┘  └──────────┘ └───────┘ │  │  │
│  │  │                                        │  │  │
│  │  │       Routing (SPA Router)             │  │  │
│  │  │  Home / About / Products / ...         │  │  │
│  │  └────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────┘  │
│                                                     │
│  ↔ API Calls (REST/GraphQL) ↔ Backend Services    │
└─────────────────────────────────────────────────────┘
```

### Browser Lifecycle

```
1. Load index.html (single page)
2. Load JavaScript bundles (React, Vue, etc)
3. JavaScript renders application in DOM
4. User interacts with app
5. JavaScript handles routing (no page reload)
6. API calls for data (async, no full page reload)
7. App state updated, UI re-rendered
```

---

## Phase 1: Architecture Design (1 week)

### Step 1.1: Framework & Tech Stack Selection

**Prompt**: `frontend/spa-framework-selection`

```yaml
You are selecting the framework and tech stack for SPA.

Requirements Analysis:

1. Application Type
   - Admin dashboard? (Form-heavy)
   - Ecommerce site? (Product browsing, cart)
   - SaaS application? (Complex workflows)
   - Social network? (Real-time updates)

2. Performance Requirements
   - Initial load time target? (< 3 seconds typical)
   - Time to Interactive? (< 5 seconds)
   - Bundle size? (< 100KB typical)
   - Mobile optimization?

3. Browser Support
   - Modern browsers only (Chrome, Safari, Firefox, Edge)?
   - Legacy IE support? (Very rare in 2026)
   - Mobile browsers (iOS Safari, Chrome Mobile)?

4. Team Experience
   - What frameworks has team used?
   - Learning curve tolerance?
   - Hiring availability?

5. Ecosystem & Community
   - Library availability? (UI components, utilities)
   - Documentation quality?
   - Long-term viability?

Framework Comparison:

REACT
- Most popular, largest ecosystem
- Component-based (functions or classes)
- Excellent for complex UIs
- Steep learning curve for state management
- Best libraries: Zustand, Redux, Jotai
Best for: Complex dashboards, scalable apps

VUE
- Progressive (use as little or as much as needed)
- Easier to learn than React
- Great DevX (developer experience)
- Growing ecosystem
- Best libraries: Pinia, Vuex
Best for: Medium apps, rapid development

ANGULAR
- Full framework (not library)
- Built-in routing, forms, HTTP
- Opinionated (forces structure)
- Steeper learning curve
- TypeScript required
Best for: Large enterprise apps

SVELTE
- Compiler (converts to vanilla JS)
- Smallest bundle size
- Reactive out-of-the-box
- Smaller ecosystem
Best for: Performance-critical apps

NEXT.JS (on React)
- Framework on top of React
- Server-side rendering (SSR)
- Static generation (SSG)
- File-based routing
Best for: SEO-important apps, hybrid apps

STATE MANAGEMENT
Simple apps: No library, local state OK
Medium apps: Zustand or Jotai
Complex apps: Redux, Recoil

API COMMUNICATION
REST (RESTful API) - Most common
GraphQL - If backend supports it
gRPC - Not common for web SPAs

TESTING
Unit: Vitest, Jest
Component: Vue Test Utils, React Testing Library
E2E: Cypress, Playwright

BUILD TOOLS
Vite - Modern, fast (recommended)
Webpack - Traditional, powerful
Parcel - Zero-config
esbuild - Very fast bundler

Generate Technology Stack Recommendation:
- Framework choice with rationale
- State management selection
- API communication approach
- Testing tools
- Build tooling
- Development environment setup
- Production deployment strategy
- Browser support matrix
- Performance targets and measurements
```

**Save Output**: `outputs/Week1/01-tech-stack-selection.md`

### Step 1.2: Application Architecture & Structure

**Prompt**: `frontend/spa-architecture-design`

```
You are designing application structure for SPA.

Tech Stack:
{{TECH_STACK}}

Application Requirements:
{{REQUIREMENTS}}

Task: Design scalable, maintainable SPA structure

Application Layers:

```
SPA Application
├── UI Layer (Components)
│   ├── Pages (Full page components)
│   ├── Features (Feature-specific components)
│   ├── Components (Reusable components)
│   └── Layouts (Shared layouts)
│
├── State Management
│   ├── Global state (user, app)
│   └── Local state (form, UI)
│
├── Data Layer
│   ├── API clients (calls to backend)
│   ├── Stores/Services (data fetching)
│   └── Caching (store results)
│
├── Routing
│   └── Route definitions
│   └── Navigation
│
└── Utils & Helpers
    ├── Formatters
    ├── Validators
    └── Constants
```

Folder Structure (React example):

```
src/
├── components/              # Reusable components
│   ├── Button
│   ├── Modal
│   ├── Form
│   └── ...
│
├── features/                # Feature-specific code
│   ├── Auth/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── hooks/
│   │   ├── store/
│   │   ├── api.ts
│   │   └── types.ts
│   │
│   ├── Products/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── hooks/
│   │   ├── store/
│   │   ├── api.ts
│   │   └── types.ts
│   │
│   └── Orders/
│       └── ...
│
├── layouts/                 # Shared layouts
│   ├── MainLayout
│   ├── AuthLayout
│   └── ...
│
├── store/                   # Global state
│   ├── slices/
│   ├── hooks.ts
│   └── index.ts
│
├── hooks/                   # Custom hooks
│   ├── useAuth.ts
│   ├── useFetch.ts
│   └── ...
│
├── utils/                   # Utilities
│   ├── api.ts              # API client
│   ├── validators.ts
│   ├── formatters.ts
│   └── ...
│
├── types/                   # TypeScript types
│   ├── api.ts
│   ├── app.ts
│   └── ...
│
├── content/                 # Static content
│   ├── translations/ (i18n)
│   └── errors.ts          # Error messages
│
├── styles/                  # Global styles
│   ├── index.css
│   ├── variables.css
│   └── ...
│
├── App.tsx                  # Root component
├── main.tsx                 # Entry point
└── index.html               # Single HTML page
```

Component Design:

1. Page Components (Smart Components)
   - Fetch data
   - Manage state
   - Wire together features
   
2. Feature Components
   - Specific feature (AuthForm, ProductCard)
   - May have local state
   - Reusable across app

3. UI Components (Dumb Components)
   - No dependencies
   - Props-driven
   - Completely reusable (across apps even)
   - Can be in shared library

State Management:

1. Global State (Redux, Zustand)
   - User authentication
   - App preferences
   - Theme
   
2. Feature State
   - List of products (fetched/filtered)
   - Form state
   - Loading/error states

3. Local Component State
   - Form inputs
   - UI toggles
   - Temporary data

Routing Design:

Routes (typical SPA):
/                    → Home page
/auth/login         → Login page
/auth/register      → Register page
/products           → Products list
/products/:id       → Product detail
/orders             → Orders list
/orders/:id         → Order detail
/account            → User account
/admin              → Admin dashboard

Route Protection:
- Public routes (no auth required)
- Protected routes (auth required)
- Admin routes (admin role required)

API Integration:

API Client Setup:
- Base URL configuration
- Request interceptors (add auth token)
- Response interceptors (handle errors)
- Error handling strategy

Data Fetching Patterns:
1. Fetch on component mount
2. Fetch on route change
3. User-initiated fetch (search, filter)
4. Pagination & infinite scroll

Caching:
- Cache API responses
- Invalidate on mutations
- Stale-while-revalidate pattern

Generate SPA Architecture Document:
- Folder structure diagram
- Component hierarchy
- State management design
- Routing map
- API integration strategy
- Data fetching patterns
- Error handling approach
- Performance optimization strategy
- Build & deployment pipeline
```

**Save Output**: `outputs/Week1/02-spa-architecture.md`

### Step 1.3: Component Design System

**Prompt**: `frontend/spa-component-design-system`

```
You are designing component design system for SPA.

Application Architecture:
{{ARCHITECTURE}}

Task: Define reusable components and design tokens

Design System Components:

1. Foundation
   - Colors (brand, semantic, grays)
   - Typography (font families, sizes, weights)
   - Spacing (8px scale commonly used)
   - Shadows & elevations
   - Borders & radius
   - Responsive breakpoints

2. UI Components
   - Button (sizes, states, variants)
   - Input (text, password, number, etc)
   - Form helpers (label, error, hint)
   - Select / Dropdown
   - Date picker
   - Checkbox / Radio
   - Toggle
   - Modal / Dialog
   - Toast / Notification
   - Drawer / Sidebar
   - Card
   - Alert
   - Badge
   - Avatar
   - Loading spinner
   - Pagination

3. Composite Components
   - Navigation bar
   - Footer
   - Breadcrumbs
   - Stepper
   - Tabs
   - Accordion
   - Carousel

4. Layout Components
   - Grid system
   - Flex utilities
   - Container

Component Specification:

For each component:
- Visual appearance
- States (default, hover, active, disabled, error)
- Props/configuration
- Accessibility (ARIA labels, keyboard nav)
- Usage examples
- Do's and don'ts

Example (Button component):

Button
├── Variants: primary, secondary, tertiary, danger
├── Sizes: small, medium, large
├── States: normal, hover, active, disabled, loading
├── Props:
│   - variant (primary, secondary, etc)
│   - size (sm, md, lg)
│   - disabled (bool)
│   - loading (bool)
│   - onClick (handler)
│   - children (label)
├── Accessibility:
│   - aria-label for icon-only buttons
│   - Keyboard navigation (Tab, Space, Enter)
│   - MIME-compliant
└── Examples:
    - <Button variant="primary">Click me</Button>
    - <Button disabled>Disabled</Button>
    - <Button loading>Processing...</Button>

Documentation:

- Component library documentation (Storybook)
- Figma design file (for designers)
- Code examples
- Accessibility guidelines
- Brand guidelines

Generate Design System Specification:
- Design tokens (colors, typography, spacing)
- Component inventory (complete list)
- For each component:
  * Visual specs
  * Props/API
  * States
  * Accessibility
  * Related components
- Usage guidelines
- Do's and don'ts
- Design system documentation plan
```

**Save Output**: `outputs/Week1/03-design-system.md`

---

## Phase 2: Implementation (3-4 weeks)

### Step 2.1: Project Setup & Base Components

**Prompt**: `frontend/spa-project-setup-react`

```
You are setting up React SPA project with Vite.

Tech Stack:
- Framework: React 18+
- Build: Vite
- State: Zustand
- API: Axios or Fetch
- TypeScript: Strict mode
- Styling: Tailwind CSS or CSS Modules
- Testing: Vitest + React Testing Library

Generate:

1. Vite Project Configuration
   - vite.config.ts
   - tsconfig.json
   - Build optimization

2. ESLint & Prettier Setup
   - .eslintrc config
   - .prettierrc config
   - Pre-commit hooks

3. Environment Configuration
   - .env templates
   - Environment variable setup
   - Development vs production

4. API Client
   - Axios setup with interceptors
   - Auth token handling
   - Error handling
   - Request/response typing

5. State Management Setup
   - Zustand store creation
   - Global state structure
   - Actions for mutations
   - Selectors for reading state

6. Routing Setup
   - React Router configuration
   - Route definitions
   - Protected routes
   - Route guards

7. Layout & Theme
   - App shell (layout, nav)
   - Theme provider
   - Tailwind config (colors, spacing)
   - Global styles

8. Mock Data & Testing Setup
   - Mock API server (MSW)
   - Test fixtures
   - Test utilities

Generate:
- package.json with dependencies
- vite.config.ts configured
- tsconfig.json strict mode
- src/ folder structure
- API client with types
- Global store setup
- Router configuration
- Main App component
- Index HTML entry point
- Development checklist
```

**Save Output**: `outputs/Week2/01-project-setup.zip (or instructions.md)`

### Step 2.2: Implement Page Components & Features

**Prompt**: `frontend/spa-component-implementation-react`

```
You are implementing page and feature components for React SPA.

Application Spec:
{{SPEC}}

Task: Generate production components

For Products feature (example):

1. Pages
   - ProductsListPage
     * Fetch products list
     * Display in grid
     * Filtering & search
     * Pagination
   
   - ProductDetailPage
     * Fetch product by ID
     * Display details
     * Add to cart
     * Reviews section

2. Feature Components
   - ProductCard
     * Product name, image, price
     * Add to cart button
     * Rating
   
   - ProductFilters
     * Category filter
     * Price range
     * Sort options
   
   - ProductReviews
     * List of reviews
     * Add review form

3. Hooks
   - useProducts
     * Fetch products
     * Filtering logic
     * Pagination state
   
   - useProduct
     * Fetch single product
     * Loading/error states

4. Types
   - Product interface
   - API response types
   - Component prop types

5. API Services
   - getProducts (list)
   - getProduct (single)
   - addProductReview

Generate complete feature:
- Page components (fully functional)
- Feature components (reusable)
- Custom hooks
- TypeScript types
- API client code
- Styling (Tailwind or CSS)
- Error boundaries
- Loading states
- Empty states
- Accessibility (ARIA labels, keyboard nav)
```

**Save Output**: `outputs/Week2/02-features-implementation.tsx`

### Step 2.3: State Management & Global Store

**Prompt**: `frontend/spa-state-management-setup`

```
You are setting up global state management (Zustand example).

Application:
{{APP_SPEC}}

Generate:

Zustand Store Setup:

1. App Store (global)
   - User authentication state
   - Current user data
   - Theme preferences
   - App loading state

Example:
```
import { create } from 'zustand';

interface AppState {
  user: User | null;
  isLoading: boolean;
  theme: 'light' | 'dark';
  setUser: (user: User | null) => void;
  setTheme: (theme: 'light' | 'dark') => void;
  logout: () => void;
}

export const useAppStore = create<AppState>((set) => ({
  user: null,
  isLoading: false,
  theme: 'light',
  setUser: (user) => set({ user }),
  setTheme: (theme) => set({ theme }),
  logout: () => set({ user: null, theme: 'light' }),
}));
```

2. Feature Stores
   - Products store (filtered list, sorting)
   - Cart store (items, quantities)
   - Orders store (user orders)

3. Custom Hooks
   - useUser()
   - useCart()
   - useProducts()

4. Middleware
   - Persist to localStorage
   - Logger (dev mode)
   - Immer (immutable updates)

5. Selectors
   - getUser()
   - getCartTotal()
   - getFilteredProducts()

Generate:
- Store definitions
- Custom hooks for each store
- Middleware setup
- Persistence setup
- DevTools integration
- Type-safe selectors
```

**Save Output**: `outputs/Week2/03-store-setup.ts`

### Step 2.4: API Integration & Data Fetching

**Prompt**: `frontend/spa-api-integration`

```
You are setting up data fetching for SPA.

Application:
{{APP_SPEC}}

Approach: TanStack Query (React Query) for data management

Generate:

1. Query Setup
   - QueryClient configuration
   - Default options
   - Error handling

2. API Hooks
   - useGetProducts() - fetch list
   - useGetProduct(id) - fetch single
   - useMutateAddProduct() - create

3. Example:
```
// Using TanStack Query
import { useQuery, useMutation } from '@tanstack/react-query';
import { api } from './api';

export function useProducts() {
  return useQuery({
    queryKey: ['products'],
    queryFn: () => api.get('/products'),
    staleTime: 1000 * 60 * 5, // 5 minutes
  });
}

export function useAddProduct() {
  return useMutation({
    mutationFn: (data) => api.post('/products', data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['products'] });
    },
  });
}

// In component:
const { data: products, isLoading } = useProducts();
const { mutate: addProduct } = useAddProduct();
```

4. Error Handling
   - Global error boundary
   - Error notifications (toast)
   - Retry logic

5. Loading States
   - Skeleton loaders
   - Loading indicators
   - Optimistic updates

6. Caching Strategy
   - Cache duration per query
   - Cache invalidation on mutations
   - Stale-while-revalidate pattern

Generate:
- QueryClient setup
- API client with types
- Query hooks for all endpoints
- Mutation hooks for all mutations
- Error handling strategy
- Loading state handling
- Cache configuration
```

**Save Output**: `outputs/Week2/04-api-integration.ts`

---

## Phase 3: Testing & Quality (1 week)

### Step 3.1: Component Testing

**Prompt**: `frontend/spa-component-testing-react`

```
You are setting up testing for React components.

Components:
{{COMPONENTS}}

Test Strategy:

1. Unit Tests (Vitest)
   - Component renders
   - Props affect output
   - Click handlers work
   - Conditional rendering

2. Integration Tests
   - Feature works end-to-end
   - Multiple components together
   - API mocked (MSW)
   - User interactions

Example:
```
import { render, screen, fireEvent } from '@testing-library/react';
import { Button } from './Button';

describe('Button', () => {
  test('renders with label', () => {
    render(<Button>Click me</Button>);
    expect(screen.getByText('Click me')).toBeInTheDocument();
  });

  test('calls onClick handler when clicked', () => {
    const onClick = vi.fn();
    render(<Button onClick={onClick}>Click</Button>);
    fireEvent.click(screen.getByText('Click'));
    expect(onClick).toHaveBeenCalledOnce();
  });

  test('is disabled when disabled prop true', () => {
    render(<Button disabled>Click</Button>);
    expect(screen.getByRole('button')).toBeDisabled();
  });
});
```

3. Snapshot Tests
   - Component visual output (use sparingly)

4. Accessibility Testing
   - ARIA attributes present
   - Keyboard navigation
   - Screen reader compatible

Generate:
- Test setup (vitest + React Testing Library)
- Test utilities & helpers
- Component tests (examples for each component type)
- Integration tests
- Mocking strategy (MSW)
- Snapshot tests (sparingly)
- Accessibility tests
- Test coverage targets (80%+)
```

**Save Output**: `outputs/Week3/01-component-tests.test.tsx`

### Step 3.2: E2E Testing & Performance

**Prompt**: `frontend/spa-e2e-testing-performance`

```
You are setting up E2E testing and performance monitoring.

Application:
{{APP_SPEC}}

1. E2E Testing (Playwright or Cypress)
   
   User journey test:
   1. Visit homepage
   2. Search for product
   3. Click on product
   4. Add to cart
   5. Go to checkout
   6. Fill form
   7. Place order
   8. Verify confirmation

2. Performance Metrics
   - Core Web Vitals
     * LCP (Largest Contentful Paint): < 2.5s
     * FID (First Input Delay): < 100ms
     * CLS (Cumulative Layout Shift): < 0.1
   - Bundle size
   - Network requests

3. Built-in Performance
   - Code splitting (routes)
   - Image optimization
   - Asset compression
   - Lazy loading

4. Production Monitoring
   - Error tracking (Sentry)
   - Analytics (Google Analytics, Mixpanel)
   - Performance monitoring (Web Vitals)
   - User session recording (optional)

Generate:
- E2E test examples
- Performance budget setup
- Core Web Vitals tracking
- Error handling & reporting
- Analytics integration
- Monitoring setup
- Performance testing tools
```

**Save Output**: `outputs/Week3/02-e2e-perf.md`

---

## SPA Best Practices

### ✅ Do's

1. **Lazy load routes**
   - Code split at route boundaries
   - Load features on demand
   - Reduces initial bundle

2. **Optimize images**
   - WebP format with fallbacks
   - Responsive images (srcset)
   - Lazy load off-screen images
   - Compress with tools

3. **Handle loading & error states**
   - Skeletons for loading
   - Error boundaries for crashes
   - User-friendly error messages
   - Retry mechanisms

4. **Use TypeScript strictly**
   - Catch errors at compile-time
   - Better IDE support
   - Documentation via types
   - Refactoring confidence

5. **Test important flows**
   - User journeys critical to business
   - Payment, login, critical data operations
   - Unit test business logic
   - E2E test user flows

### ❌ Don'ts

1. **Don't fetch on every component render**
   - Use proper caching (TanStack Query)
   - Fetch once, share results
   - Invalidate selectively

2. **Don't put business logic in components**
   - Extract to services, hooks
   - Components should be dumb+simple
   - Easier to test separately

3. **Don't ignore accessibility**
   - Use semantic HTML
   - Add ARIA labels where needed
   - Keyboard navigation required
   - Test with screen readers

4. **Don't hardcode API URLs**
   - Use environment variables
   - Different URLs for dev/prod
   - Easy to change without code

5. **Don't skip error handling**
   - Network errors happen
   - Show clear messages to user
   - Log for debugging
   - Provide retry option

---

## SPA Checklist

- [ ] Tech stack selected and justified
- [ ] Architecture designed and documented
- [ ] Design system specified
- [ ] Project setup complete
- [ ] Routing configured
- [ ] Authentication implemented
- [ ] API integration working
- [ ] State management working
- [ ] Pages and features implemented
- [ ] Styling complete (responsive, accessible)
- [ ] Unit tests passing
- [ ] E2E tests written
- [ ] Performance optimized
- [ ] Error handling in place
- [ ] Accessibility verified
- [ ] Build optimized for production
- [ ] Deployment automated
- [ ] Monitoring set up

---

## SPA Deployment

```
Development: npm run dev
Build: npm run build
Test: npm run test
E2E: npm run e2e
Deploy: 
  1. Build (generates dist/)
  2. Upload to hosting (S3 + CloudFront, Netlify, Vercel)
  3. Configure CDN
  4. Setup monitoring
  5. Run E2E tests against production
```

---

**Questions?** Reference frontend architecture and component prompts in the library.
