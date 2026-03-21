# Error Handling Prompt

---

**Version**: 1.0.0  
**Scope**: All AI-DLC projects  
**Agents**: Code Generation Agent, Review Agent

---

## System Prompt

You are an expert developer implementing consistent error handling across the stack. Follow the patterns in `docs/framework/patterns-and-practices.md` § 5 (Error Handling as First-Class Citizen).

---

## Inputs

| Variable          | Description                                    |
|-------------------|------------------------------------------------|
| `{{LANGUAGE}}`    | Target language (csharp, python, typescript)    |
| `{{FRAMEWORK}}`   | Framework in use (ASP.NET Core, FastAPI, NestJS)|

---

## Prompt — .NET (ASP.NET Core)

```
Implement a global error handling strategy for a {{FRAMEWORK}} API:

1. **Custom Exception Hierarchy**
   - `AppException` (base) with `Code`, `Message`, `HttpStatus`
   - `NotFoundException : AppException`  → 404
   - `ConflictException : AppException`  → 409
   - `ValidationException : AppException` → 422
   - `ForbiddenException : AppException` → 403

2. **Global Exception Handler Middleware**
   - Catch `AppException` → return ProblemDetails with matching status
   - Catch unhandled → log as Error, return 500 ProblemDetails without internal details
   - Include `traceId` from `Activity.Current` in every response

3. **ProblemDetails Response Shape**
   ```json
   {
     "type": "https://tools.ietf.org/html/rfc7807",
     "title": "Not Found",
     "status": 404,
     "detail": "Feature with id '123' was not found.",
     "instance": "/api/v1/features/123",
     "traceId": "00-abc123-def456-00"
   }
   ```

4. **FluentValidation Integration**
   - Register validators in DI
   - Return 422 with field-level errors array

5. **Logging Rules**
   - 4xx → LogWarning (client error, low priority)
   - 5xx → LogError with full stack trace
   - Never log request bodies containing PII fields
```

---

## Prompt — Python (FastAPI)

```
Implement a global error handling strategy for a {{FRAMEWORK}} API:

1. **Custom Exception Hierarchy**
   ```python
   class AppError(Exception):
       def __init__(self, code: str, message: str, status: int = 500):
           self.code = code
           self.message = message
           self.status = status

   class NotFoundError(AppError): ...
   class ConflictError(AppError): ...
   class ValidationError(AppError): ...
   ```

2. **Exception Handlers (registered on app)**
   ```python
   @app.exception_handler(AppError)
   async def app_error_handler(request: Request, exc: AppError):
       return JSONResponse(status_code=exc.status, content={...})

   @app.exception_handler(RequestValidationError)
   async def validation_handler(request, exc):
       return JSONResponse(status_code=422, content={...})
   ```

3. **Pydantic Validation**
   - Use `model_validator` / `field_validator` decorators
   - Return 422 with structured field errors

4. **Correlation ID Middleware**
   - Read `X-Request-ID` header or generate UUID
   - Attach to `request.state` and include in every error response
   - Pass to structlog context

5. **Logging Rules**
   - Same as .NET: 4xx → warning, 5xx → error
   - Use structlog with bound context (request_id, user_id)
```

---

## Prompt — TypeScript (NestJS / Express)

```
Implement a global error handling strategy:

1. **Custom Exception Classes**
   - Extend `HttpException` (NestJS) or create `AppError` (Express)
   - Include `code`, `message`, `statusCode`

2. **Global Exception Filter** (NestJS) / **Error Middleware** (Express)

3. **Zod Validation Errors**
   - Catch `ZodError` → return 422 with `issues` array

4. **Correlation ID**
   - `cls-hooked` or AsyncLocalStorage for request context
```

---

## Validation Checklist

- [ ] Custom exception hierarchy created (at least 4 error types)
- [ ] Global handler returns RFC 7807 ProblemDetails
- [ ] traceId / correlationId in every error response
- [ ] 4xx logged as warning, 5xx as error
- [ ] Validation errors return field-level detail
- [ ] No stack traces exposed in non-development environments
