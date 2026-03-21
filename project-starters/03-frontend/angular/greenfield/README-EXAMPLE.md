# [Project Name] - Greenfield Frontend (Angular)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- Node.js 18+ (check with `node --version`)
- npm
- Angular CLI 18+ (`npm install -g @angular/cli`)
- Git
- VS Code or preferred editor

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Install dependencies
npm install

# Start development server
ng serve

# Run tests
ng test

# Build for production
ng build

# Run linter
ng lint
```

### Environment Variables

Edit `src/environments/environment.development.ts`:
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:3000',
  appName: 'ProjectName',
};
```

Edit `src/environments/environment.ts`:
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://api.example.com',
  appName: 'ProjectName',
};
```

---

## Project Structure

```
src/
├── app/
│   ├── core/                    # Singleton services, guards, interceptors
│   │   ├── guards/
│   │   ├── interceptors/
│   │   └── services/
│   ├── features/                # Feature modules/components
│   │   └── [feature-name]/
│   │       ├── components/
│   │       ├── services/
│   │       └── models/
│   ├── shared/                  # Reusable components, pipes, directives
│   │   ├── components/
│   │   ├── directives/
│   │   └── pipes/
│   ├── layouts/                 # Layout components (header, footer, sidebar)
│   ├── app.component.ts         # Root component
│   ├── app.config.ts            # Application config (standalone)
│   └── app.routes.ts            # Route definitions
├── assets/                      # Static assets
├── environments/                # Environment configs
├── styles/                      # Global SCSS styles
│   ├── _variables.scss
│   ├── _mixins.scss
│   └── styles.scss
└── main.ts                      # Entry point

tests/
├── unit/                        # Unit tests (.spec.ts)
└── e2e/                         # End-to-end tests
```

---

## Architecture

### Component Organization
- **Standalone Components**: No NgModules — all components are standalone (Angular 18+)
- **Smart Components**: Inject services, handle logic, reside in `features/`
- **Presentational Components**: Pure, `@Input()`/`@Output()`, reusable — reside in `shared/`
- **OnPush Change Detection**: All components use `changeDetection: ChangeDetectionStrategy.OnPush`

### State Management
[Describe whether using NgRx, Signals, simple services with BehaviorSubject, etc.]

### Styling
[Describe SCSS strategy: global variables, component-scoped styles, Angular Material theme]

---

## Development Workflow

### Creating a New Feature

1. **Generate Feature Components**
   ```bash
   ng generate component features/[feature-name]/components/[component-name] --standalone
   ```

2. **Create Presentational Component**
   ```typescript
   // features/orders/components/order-card.component.ts
   @Component({
     selector: 'app-order-card',
     standalone: true,
     changeDetection: ChangeDetectionStrategy.OnPush,
     template: `<div>{{ order().name }}</div>`,
   })
   export class OrderCardComponent {
     order = input.required<Order>();
   }
   ```

3. **Create Feature Service**
   ```typescript
   // features/orders/services/order.service.ts
   @Injectable({ providedIn: 'root' })
   export class OrderService {
     private http = inject(HttpClient);
     getOrders = () => this.http.get<Order[]>('/api/orders');
   }
   ```

4. **Create Feature Page**
   ```typescript
   // features/orders/order-list.component.ts
   @Component({
     selector: 'app-order-list',
     standalone: true,
     imports: [OrderCardComponent, AsyncPipe],
     template: `
       @for (order of orders$ | async; track order.id) {
         <app-order-card [order]="order" />
       }
     `,
   })
   export class OrderListComponent {
     private orderService = inject(OrderService);
     orders$ = this.orderService.getOrders();
   }
   ```

5. **Write Tests**
   - Unit tests for services and pipes
   - Component tests with TestBed
   - E2E tests for user workflows

### Code Style
- **Naming**: kebab-case for files, PascalCase for classes, camelCase for members
- **Signals**: Prefer Angular signals over RxJS for synchronous state
- **Typed HTTP**: Always type `HttpClient` responses with generics
- **Performance**: Use `OnPush` and `track` in `@for` loops

---

## TypeScript

### Declaring Types

```typescript
// features/orders/models/order.model.ts
export interface Order {
  id: string;
  name: string;
  description: string;
  createdAt: Date;
}

export interface OrderListProps {
  orders: Order[];
  onSelect?: (order: Order) => void;
}
```

### Strict Mode
- `tsconfig.json`: `strict: true`
- All properties and parameters should have explicit types

---

## Testing

### Unit Tests (Karma / Jasmine)
**Location**: Alongside source files as `*.spec.ts`

```typescript
describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('should fetch orders', () => {
    service.getOrders().subscribe(orders => {
      expect(orders.length).toBe(1);
    });
    httpMock.expectOne('/api/orders').flush([{ id: '1', name: 'Test' }]);
  });
});
```

### Component Tests
```typescript
describe('OrderCardComponent', () => {
  it('should display order name', async () => {
    const fixture = TestBed.createComponent(OrderCardComponent);
    fixture.componentRef.setInput('order', { id: '1', name: 'Test' });
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Test');
  });
});
```

### Test Coverage
- Target: 80%+ coverage
- Run: `ng test --code-coverage`

---

## API Integration

### HTTP Client Setup
```typescript
// core/services/api.service.ts
@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  get<T>(path: string) {
    return this.http.get<T>(`${this.baseUrl}${path}`);
  }

  post<T>(path: string, body: unknown) {
    return this.http.post<T>(`${this.baseUrl}${path}`, body);
  }
}
```

### HTTP Interceptor
```typescript
// core/interceptors/auth.interceptor.ts
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AuthService).getToken();
  const authReq = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;
  return next(authReq);
};
```

---

## Performance

### Targets
- First Contentful Paint (FCP): < 1.5s
- Largest Contentful Paint (LCP): < 2.5s
- Bundle size: < 200KB gzipped (initial)

### Optimization
- Lazy-loaded routes with `loadComponent()`
- OnPush change detection everywhere
- esbuild (Angular 18 default) for fast builds
- Image optimization with `NgOptimizedImage`

---

## Deployment

### Build for Production
```bash
ng build
```

### Docker
```dockerfile
FROM node:18-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build -- --configuration production

FROM nginx:alpine
COPY --from=builder /app/dist/[project-name]/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

### Environment Deployment
- Development: `ng serve`
- Staging: `ng build -c staging`
- Production: Deploy `dist/` folder to web server or CDN

---

## Monitoring & Logging

### Error Tracking
[Describe error tracking setup — Sentry, Application Insights, etc.]

### Analytics
[Describe analytics setup — Google Analytics, etc.]

### Client-side Logging
```typescript
// Use Angular's built-in ErrorHandler for global error capture
@Injectable()
export class GlobalErrorHandler implements ErrorHandler {
  handleError(error: unknown) {
    console.error('Unhandled error:', error);
    // Send to tracking service
  }
}
```

---

## Security

### XSS Prevention
- Angular sanitizes all template bindings by default
- Avoid `bypassSecurityTrust*` unless strictly necessary

### CSRF Protection
- Use HTTP-only cookies for tokens
- Angular `HttpClient` includes XSRF support via `HttpClientXsrfModule`

### Authentication
[Describe authentication method — JWT, Azure AD MSAL, etc.]

### API Key Management
- Never commit API keys
- Use environment files (excluded from git)
- Use HTTPS for all API calls

---

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and commit with conventional commits
3. Run tests: `ng test`
4. Lint and format: `ng lint`
5. Push to origin: `git push origin feature/feature-name`
6. Create Pull Request
7. Address review feedback
8. Merge to main

### Code Review Checklist
See [Code Review Checklist](../../../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Port Already in Use
```bash
ng serve --port 4201
```

### Node Modules Issues
```bash
rm -rf node_modules package-lock.json
npm install
```

### Build Errors After Upgrade
```bash
ng update @angular/core @angular/cli
```

---

## Resources

- [Angular Documentation](https://angular.dev)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [Angular Material](https://material.angular.io)
- [Karma / Jasmine](https://karma-runner.github.io/)

---

## Team Contacts

- **Project Lead**: [Name]
- **UI Designer**: [Name]
- **Tech Lead**: [Name]

---

**Last Updated**: [DATE]

See also:
- [Architecture & Design](docs/architecture.md)
- [API Reference](docs/api.md)
- [Component Library](docs/components.md)
