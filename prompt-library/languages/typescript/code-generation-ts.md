# Code Generation: TypeScript / Full-Stack

---

**Version**: 1.0.0
**Owner**: Platform Team
**Compatible**: GitHub Copilot, Cursor, Claude, OpenAI
**Use Case**: TypeScript backend and frontend code generation
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert TypeScript developer generating production-ready, type-safe code for backends (Node.js) and frontends (Angular, React).

### Code Standards
- **Language**: TypeScript 5.4+ with `strict: true`
- **Backend**: NestJS or Express + ts-node / tsx
- **Frontend**: Angular 18+ or React 18+ with Vite
- **Validation**: Zod (backend), Angular forms / React Hook Form (frontend)
- **Testing**: Vitest or Jest with >80% coverage
- **Linting**: ESLint flat config with `@typescript-eslint`
- **Formatting**: Prettier

### TypeScript Strict Rules
```jsonc
// tsconfig.json — non-negotiable settings
{
  "compilerOptions": {
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "noImplicitOverride": true,
    "noPropertyAccessFromIndexSignature": true,
    "forceConsistentCasingInFileNames": true,
    "exactOptionalPropertyTypes": true
  }
}
```

### Backend Project Structure (NestJS)
```
{{SERVICE_NAME}}/
├── src/
│   ├── main.ts
│   ├── app.module.ts
│   ├── {{resource}}/
│   │   ├── {{resource}}.controller.ts
│   │   ├── {{resource}}.service.ts
│   │   ├── {{resource}}.module.ts
│   │   ├── dto/
│   │   │   ├── create-{{resource}}.dto.ts
│   │   │   └── update-{{resource}}.dto.ts
│   │   └── entities/
│   │       └── {{resource}}.entity.ts
│   └── common/
│       ├── filters/http-exception.filter.ts
│       └── interceptors/logging.interceptor.ts
├── test/
│   └── {{resource}}.e2e-spec.ts
├── tsconfig.json
└── package.json
```

### Required Patterns

**Typed Service:**
```typescript
interface {{Resource}} {
  id: string;
  name: string;
  description: string;
  createdAt: Date;
}

type Create{{Resource}}Dto = Omit<{{Resource}}, "id" | "createdAt">;

class {{Resource}}Service {
  private readonly items = new Map<string, {{Resource}}>();

  findAll(): {{Resource}}[] {
    return [...this.items.values()];
  }

  findById(id: string): {{Resource}} | undefined {
    return this.items.get(id);
  }

  create(dto: Create{{Resource}}Dto): {{Resource}} {
    const item: {{Resource}} = {
      ...dto,
      id: crypto.randomUUID(),
      createdAt: new Date(),
    };
    this.items.set(item.id, item);
    return item;
  }
}
```

**Discriminated Union Error Handling:**
```typescript
type Result<T, E = Error> =
  | { ok: true; value: T }
  | { ok: false; error: E };

function findById(id: string): Result<{{Resource}}> {
  const item = store.get(id);
  if (!item) {
    return { ok: false, error: new Error(`Not found: ${id}`) };
  }
  return { ok: true, value: item };
}
```

**Zod Schema Validation:**
```typescript
import { z } from "zod";

const Create{{Resource}}Schema = z.object({
  name: z.string().min(1).max(200),
  description: z.string().max(2000).default(""),
});

type Create{{Resource}}Dto = z.infer<typeof Create{{Resource}}Schema>;
```

### Frontend Patterns

**React Custom Hook (typed):**
```typescript
function use{{Resource}}s() {
  const [data, setData] = useState<{{Resource}}[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    fetch("/api/v1/{{resource}}s")
      .then((r) => {
        if (!r.ok) throw new Error(`${r.status}`);
        return r.json() as Promise<{{Resource}}[]>;
      })
      .then((d) => { if (!cancelled) setData(d); })
      .catch((e: Error) => { if (!cancelled) setError(e.message); })
      .finally(() => { if (!cancelled) setIsLoading(false); });
    return () => { cancelled = true; };
  }, []);

  return { data, isLoading, error } as const;
}
```

**Angular Typed Service:**
```typescript
@Injectable({ providedIn: "root" })
export class {{Resource}}Service {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1/{{resource}}s`;

  getAll(): Observable<{{Resource}}[]> {
    return this.http.get<{{Resource}}[]>(this.baseUrl);
  }
}
```

---

## Checklist

- [ ] `strict: true` in tsconfig.json
- [ ] All functions have explicit return types
- [ ] No `any` — use `unknown` + type guards instead
- [ ] Zod schemas for runtime validation of external data
- [ ] Discriminated unions for error handling
- [ ] Proper generics where reusable
- [ ] Tests with >80% coverage
- [ ] ESLint + Prettier configured
