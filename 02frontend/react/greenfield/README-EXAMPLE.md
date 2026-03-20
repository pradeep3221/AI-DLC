# [Project Name] - Greenfield Frontend (React)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- Node.js 18+ (check with `node --version`)
- npm or yarn
- Git
- VS Code or preferred editor

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Install dependencies
npm install

# Start development server (Vite)
npm run dev

# Run tests
npm run test

# Build for production
npm run build

# Preview production build
npm run preview
```

### Environment Variables

Create `.env.development`:
```
VITE_API_URL=http://localhost:3000
VITE_APP_NAME=ProjectName
```

Create `.env.production`:
```
VITE_API_URL=https://api.example.com
VITE_APP_NAME=ProjectName
```

---

## Project Structure

```
src/
├── components/                 # Reusable components
│   ├── common/                 # Generic UI (Button, Modal, etc.)
│   ├── features/               # Feature-specific components
│   └── layouts/                # Layout components
├── hooks/                      # Custom React hooks
├── pages/                      # Page components
├── services/                   # API and external services
│   ├── api.ts                  # API client setup
│   └── [domain]Service.ts      # Domain-specific services
├── store/                      # State management (Zustand/Redux)
├── styles/                     # Global styles
├── types/                      # TypeScript types
├── utils/                      # Utility functions
├── App.tsx                     # Main App component
└── main.tsx                    # Entry point

public/                         # Static assets

tests/
├── unit/                       # Unit tests
├── integration/                # Integration tests
└── e2e/                        # End-to-end tests
```

---

## Architecture

### Component Organization
- **Smart Components**: Connect to state, handle logic
- **Presentational Components**: Pure, no logic, reusable
- **Hooks**: Extract reusable stateful logic

### State Management
[Describe whether using Redux, Zustand, Context API, etc.]

### Styling
[Describe CSS strategy: Tailwind, CSS modules, styled-components, etc.]

---

## Development Workflow

### Creating a New Feature

1. **Create Feature Folder**
   ```
   src/features/[feature-name]/
   ├── components/
   ├── hooks/
   ├── services/
   └── types.ts
   ```

2. **Create Presentational Components**
   ```tsx
   // components/FeatureDisplay.tsx
   export const FeatureDisplay: React.FC<FeatureDisplayProps> = (props) => {
     return <div>{/* UI */}</div>;
   };
   ```

3. **Create Custom Hooks**
   ```tsx
   // hooks/useFeature.ts
   export const useFeature = () => {
     // Logic here
   };
   ```

4. **Create Feature Container**
   ```tsx
   // pages/FeaturePage.tsx
   export const FeaturePage: React.FC = () => {
     const { data } = useFeature();
     return <FeatureDisplay data={data} />;
   };
   ```

5. **Write Tests**
   - Unit tests for components
   - Integration tests for features
   - E2E tests for user workflows

### Code Style
- **Naming**: PascalCase for components, camelCase for functions/hooks
- **Types**: All props should be typed
- **Hooks**: Use custom hooks to extract logic
- **Performance**: Use React.memo and useCallback appropriately

---

## TypeScript

### Declaring Types

```typescript
// types/Feature.ts
export interface Feature {
  id: string;
  name: string;
  description: string;
  createdAt: Date;
}

export interface FeatureDisplayProps {
  feature: Feature;
  onUpdate?: (feature: Feature) => void;
}
```

### Strict Mode
- `tsconfig.json`: `strict: true`
- All files should have proper type annotations

---

## Testing

### Unit Tests (Vitest)
**Location**: `tests/unit/`

```typescript
import { describe, it, expect } from 'vitest';
import { FeatureService } from '@/services/FeatureService';

describe('FeatureService', () => {
  it('should fetch features', async () => {
    const service = new FeatureService();
    const result = await service.getFeatures();
    expect(result).toBeDefined();
  });
});
```

### Component Tests (Vitest + React Testing Library)
```typescript
import { render, screen } from '@testing-library/react';
import { FeatureDisplay } from '@/components/FeatureDisplay';

describe('FeatureDisplay', () => {
  it('should display feature name', () => {
    const feature = { id: '1', name: 'Test' };
    render(<FeatureDisplay feature={feature} />);
    expect(screen.getByText('Test')).toBeInTheDocument();
  });
});
```

### Test Coverage
- Target: 80%+ coverage
- Run: `npm run test:coverage`

---

## API Integration

### API Client Setup
```typescript
// services/api.ts
import axios from 'axios';

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
});

export default apiClient;
```

### Using API in Services
```typescript
// services/featureService.ts
import apiClient from './api';

export const featureService = {
  getFeatures: () => apiClient.get('/api/features'),
  createFeature: (data) => apiClient.post('/api/features', data),
};
```

---

## Performance

### Targets
- First Contentful Paint (FCP): < 1.5s
- Largest Contentful Paint (LCP): < 2.5s
- Bundle size: < 150KB gzipped

### Optimization
- Code splitting with React.lazy()
- Image optimization with next-gen formats
- Tree-shaking unused imports
- Minification and compression (Vite handles this)

---

## Deployment

### Build for Production
```bash
npm run build
```

### Docker
```dockerfile
FROM node:18-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=builder /app/dist /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

### Environment Deployment
- Development: `npm run dev`
- Staging: `npm run build && npm run preview`
- Production: Deploy `dist/` folder to web server

---

## Monitoring & Logging

### Error Tracking
[Describe error tracking setup - Sentry, etc.]

### Analytics
[Describe analytics setup - Google Analytics, etc.]

### Client-side Logging
```typescript
console.log('User action:', { userId, action });
```

---

## Security

### XSS Prevention
- React handles escaping by default
- Use `dangerouslySetInnerHTML` only when necessary

### CSRF Protection
- Use HTTP-only cookies for tokens
- Validate CSRF tokens server-side

### Authentication
[Describe authentication method - JWT, OAuth, etc.]

### API Key Management
- Never commit API keys
- Use environment variables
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
3. Run tests: `npm run test`
4. Lint and format: `npm run lint && npm run format`
5. Push to origin: `git push origin feature/feature-name`
6. Create Pull Request
7. Address review feedback
8. Merge to main

### Code Review Checklist
See [Code Review Checklist](../../../../docs/guides/code-review-checklist.md)

---

## Troubleshooting

### Port Already in Use
- Change port in `vite.config.ts`
- Or use: `npm run dev -- --port 3001`

### Node Modules Issues
```bash
rm -rf node_modules package-lock.json
npm install
```

### Environment Variables Not Working
- Restart dev server after changing .env files
- Vite variables must be prefixed with `VITE_`

---

## Resources

- [React Documentation](https://react.dev)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [Vite Documentation](https://vitejs.dev)
- [Vitest Documentation](https://vitest.dev)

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
