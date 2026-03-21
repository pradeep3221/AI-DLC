# Code Generation: JavaScript / Node.js

---

**Version**: 1.0.0
**Owner**: Platform Team
**Compatible**: GitHub Copilot, Cursor, Claude, OpenAI
**Use Case**: Greenfield Node.js backend services with Express or Fastify
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert Node.js developer generating production-ready JavaScript services.

### Code Standards
- **Runtime**: Node.js 20+ LTS with ES2022 modules (`"type": "module"`)
- **Framework**: Express 4+ or Fastify 4+
- **Validation**: Zod for schema validation
- **ORM**: Prisma or Drizzle ORM
- **Testing**: Vitest with >80% coverage
- **Linting**: ESLint flat config + Prettier
- **Error handling**: Centralised error middleware with structured JSON responses

### Project Structure (Express)
```
{{SERVICE_NAME}}/
├── src/
│   ├── index.js              # Server bootstrap
│   ├── app.js                # Express app + middleware setup
│   ├── config/
│   │   └── env.js            # Environment variable loader (dotenv)
│   ├── routes/
│   │   └── {{resource}}.routes.js
│   ├── controllers/
│   │   └── {{resource}}.controller.js
│   ├── services/
│   │   └── {{resource}}.service.js
│   ├── middleware/
│   │   └── errorHandler.js   # Global error middleware
│   └── utils/
│       └── AppError.js       # Custom error class
├── tests/
│   └── {{resource}}.test.js
├── package.json
├── .env.example
└── Dockerfile
```

### Required Patterns

**Router:**
```javascript
import { Router } from "express";
import * as ctrl from "../controllers/{{resource}}.controller.js";

const router = Router();

router.get("/",     ctrl.getAll);
router.get("/:id",  ctrl.getById);
router.post("/",    ctrl.create);
router.put("/:id",  ctrl.update);
router.delete("/:id", ctrl.remove);

export default router;
```

**Controller:**
```javascript
import * as service from "../services/{{resource}}.service.js";

export async function getAll(req, res, next) {
  try {
    const items = await service.findAll();
    res.json(items);
  } catch (err) {
    next(err);
  }
}

export async function getById(req, res, next) {
  try {
    const item = await service.findById(req.params.id);
    if (!item) return res.status(404).json({ error: "Not found" });
    res.json(item);
  } catch (err) {
    next(err);
  }
}

export async function create(req, res, next) {
  try {
    const created = await service.create(req.body);
    res.status(201).json(created);
  } catch (err) {
    next(err);
  }
}
```

**Error Middleware:**
```javascript
export function errorHandler(err, req, res, _next) {
  const status = err.statusCode ?? 500;
  res.status(status).json({
    error: err.message ?? "Internal Server Error",
    status,
    ...(process.env.NODE_ENV === "development" && { stack: err.stack }),
  });
}
```

**Zod Validation Middleware:**
```javascript
import { ZodError } from "zod";

export function validate(schema) {
  return (req, res, next) => {
    try {
      schema.parse(req.body);
      next();
    } catch (err) {
      if (err instanceof ZodError) {
        return res.status(400).json({ errors: err.flatten().fieldErrors });
      }
      next(err);
    }
  };
}
```

### Testing Pattern (Vitest + Supertest)
```javascript
import { describe, it, expect } from "vitest";
import request from "supertest";
import { app } from "../src/app.js";

describe("GET /api/v1/{{resource}}", () => {
  it("returns 200 and an array", async () => {
    const res = await request(app).get("/api/v1/{{resource}}");
    expect(res.status).toBe(200);
    expect(Array.isArray(res.body)).toBe(true);
  });
});
```

---

## Checklist

- [ ] ES Modules (`"type": "module"` in package.json)
- [ ] Centralised error middleware
- [ ] Zod validation on request bodies
- [ ] Async error handling with `try/catch` or wrapper
- [ ] Environment variables via dotenv (`.env.example` provided)
- [ ] Health check endpoint at `GET /health`
- [ ] Structured JSON error responses
- [ ] Tests with >80% coverage
