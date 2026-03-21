# Error Handling & Exception Management Block
# Version: 1.0.0
# Purpose: Reusable error handling patterns across all languages
# Include in prompts with: {{include: blocks/error-handling.yaml}}

---

## Key Principles

### 1. Exception Handling Strategy
- **Catch specific exceptions** before generic ones
- **Never silently swallow exceptions** (log or re-throw)
- **Use meaningful error messages** with context
- **Provide recovery mechanisms** where possible
- **Log at appropriate levels** (DEBUG, INFO, WARNING, ERROR, CRITICAL)

### 2. Error Classification

| Category | When to Use | Example |
|----------|------------|---------|
| **Validation Errors** | User input invalid | `ValueError`, `ArgumentException` |
| **Not Found** | Resource doesn't exist | `404 Not Found`, `KeyError` |
| **Conflict** | State conflict | `409 Conflict`, `Duplicate key` |
| **Rate Limit** | Too many requests | `429 Too Many Requests` |
| **Server Error** | Internal failure | `500 Internal Server Error` |
| **Timeout** | Operation exceeded time | `TimeoutException` |
| **Connection** | Network/DB connection failed | `ConnectionException` |

### 3. Language-Specific Patterns

#### **C# / .NET**
```csharp
try {
    // Protected code block
    var result = await PerformOperationAsync();
    return result;
}
catch (ArgumentNullException ex) {
    _logger.LogError(ex, "Invalid argument: {ArgumentName}", nameof(ex));
    throw new ValidationException($"Required field missing: {ex.ParamName}", ex);
}
catch (TimeoutException ex) {
    _logger.LogWarning(ex, "Operation timed out");
    throw new OperationCanceledException("Request timeout. Please retry.", ex);
}
catch (Exception ex) {
    _logger.LogCritical(ex, "Unexpected error in {MethodName}", nameof(PerformOperationAsync));
    throw new ApplicationException("An unexpected error occurred. Contact support.", ex);
}
```

#### **Python**
```python
try:
    result = perform_operation()
    return result
except ValueError as e:
    logger.error(f"Validation error: {e}", exc_info=True)
    raise ValidationError(f"Invalid input: {str(e)}") from e
except TimeoutError as e:
    logger.warning(f"Operation timeout: {e}")
    raise OperationError("Request timed out. Please retry.") from e
except Exception as e:
    logger.critical(f"Unexpected error: {e}", exc_info=True)
    raise ApplicationError("An unexpected error occurred.") from e
```

#### **Java**
```java
try {
    return performOperation();
} catch (IllegalArgumentException e) {
    logger.error("Validation error: {}", e.getMessage(), e);
    throw new ValidationException("Invalid input: " + e.getMessage(), e);
} catch (TimeoutException e) {
    logger.warn("Operation timeout: {}", e.getMessage());
    throw new OperationException("Request timed out. Please retry.", e);
} catch (Exception e) {
    logger.error("Unexpected error: {}", e.getMessage(), e);
    throw new ApplicationException("An unexpected error occurred.", e);
}
```

#### **TypeScript/Node.js**
```typescript
try {
    const result = await performOperation();
    return result;
} catch (error) {
    if (error instanceof ValidationError) {
        logger.error('Validation failed:', error);
        throw new AppError('Invalid input: ' + error.message, 400);
    }
    if (error instanceof TimeoutError) {
        logger.warn('Operation timeout:', error);
        throw new AppError('Request timed out. Please retry.', 408);
    }
    logger.error('Unexpected error:', error);
    throw new AppError('An unexpected error occurred.', 500);
}
```

### 4. Error Response Format

**REST API Standard:**
```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "The request is invalid",
    "status": 400,
    "timestamp": "2026-03-21T10:30:00Z",
    "details": {
      "field": "email",
      "issue": "Invalid email format"
    },
    "request_id": "req-12345-abcde"
  }
}
```

**GraphQL Standard:**
```graphql
{
  "errors": [
    {
      "message": "Validation error",
      "extensions": {
        "code": "VALIDATION_ERROR",
        "field": "email",
        "issue": "Invalid email format"
      }
    }
  ]
}
```

### 5. Retry Strategies

- **Transient Failures** (connection, timeout): Retry with exponential backoff (2^n seconds, max 60s)
- **Rate Limits**: Respect `Retry-After` header, implement circuit breaker
- **Non-Transient Failures** (validation, not found): Fail immediately, don't retry
- **Idempotent Operations Only**: Use idempotency keys for retries

### 6. Logging Best Practices

- Include **exception stacktrace** in logs
- Include **request context** (user ID, request ID, timestamp)
- Use **structured logging** (key-value pairs, not string interpolation)
- **Never log sensitive data** (passwords, tokens, PII)
- Use appropriate **log levels**:
  - `DEBUG`: Detailed flow, variable values
  - `INFO`: Important business events
  - `WARNING`: Recoverable errors, retry attempts
  - `ERROR`: Application errors, manual intervention needed
  - `CRITICAL`: System down, immediate action required
