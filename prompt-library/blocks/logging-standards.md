# Logging Standards & Observability Block
# Version: 1.0.0
# Purpose: Structured logging patterns for consistency across services
# Include in prompts with: {{include: blocks/logging-standards.yaml}}

---

## Logging Standards

### 1. Structured Logging Format

All logs must use **structured key-value format**, never string concatenation.

#### **C# / .NET (Serilog)**
```csharp
// ✅ CORRECT - Structured logging
logger.LogInformation(
    "User login successful for {UserId} from {IpAddress} in {Duration}ms",
    userId, ipAddress, stopwatch.ElapsedMilliseconds);

// ❌ INCORRECT - String concatenation
logger.LogInformation($"User {userId} logged in from {ipAddress}");
```

#### **Python (structlog or logging)**
```python
# ✅ CORRECT - Structured logging
logger.info("user_login_successful", 
    user_id=user_id, ip_address=ip_address, duration_ms=elapsed_ms)

# ❌ INCORRECT - String concatenation
logger.info(f"User {user_id} logged in from {ip_address}")
```

#### **Java (SLF4J)**
```java
// ✅ CORRECT - Structured logging
logger.info("User login successful for userId={} from ipAddress={} in {}ms",
    userId, ipAddress, duration);

// ❌ INCORRECT - String concatenation
logger.info("User " + userId + " logged in from " + ipAddress);
```

#### **TypeScript/Node.js (winston or pino)**
```typescript
// ✅ CORRECT - Structured logging
logger.info('user_login_successful', {
    user_id: userId,
    ip_address: ipAddress,
    duration_ms: elapsed
});

// ❌ INCORRECT - String concatenation
logger.info(`User ${userId} logged in from ${ipAddress}`);
```

### 2. Context Propagation (Request Tracing)

Include these fields in **every log entry**:

```yaml
correlation_id:    # Unique request ID (UUID)
user_id:          # Authenticated user (or "anonymous")
service_name:     # Source service name
environment:      # dev, test, prod
timestamp:        # ISO 8601 format
log_level:        # DEBUG, INFO, WARNING, ERROR, CRITICAL
duration_ms:      # For completion events
status_code:      # HTTP status or business result
```

#### **Example Log Entry**
```json
{
  "timestamp": "2026-03-21T10:30:45.123Z",
  "correlation_id": "req-550e8400-e29b-41d4-a716-446655440000",
  "user_id": "user-12345",
  "service_name": "user-service",
  "environment": "production",
  "log_level": "INFO",
  "event": "order_created",
  "order_id": "order-67890",
  "amount": 99.99,
  "currency": "USD",
  "duration_ms": 234
}
```

### 3. Log Levels & Usage

| Level | When to Use | Example |
|-------|------------|---------|
| **DEBUG** | Detailed diagnostic info | Variable values, flow control, loop iterations |
| **INFO** | Important business events | User login, API call, order created |
| **WARNING** | Recoverable problems | Retry attempt, deprecated API, rate limit approaching |
| **ERROR** | Application errors | Failed operation, validation error, DB connection lost |
| **CRITICAL** | System failures | Out of memory, database down, configuration invalid |

#### **C# / .NET Examples**
```csharp
logger.LogDebug("Cache miss for key {CacheKey}", cacheKey);
logger.LogInformation("Order {OrderId} created by user {UserId}", orderId, userId);
logger.LogWarning("API call to {Service} retrying after timeout", serviceName);
logger.LogError("Database query failed: {Query}", query);
logger.LogCritical("Service startup failed - configuration invalid");
```

### 4. Performance Metrics Logging

Log performance-critical operations:

```csharp
var stopwatch = Stopwatch.StartNew();
try {
    var result = await DatabaseQuery();
    stopwatch.Stop();
    
    logger.LogInformation(
        "Database query {QueryName} completed in {Duration}ms with {RowCount} rows",
        queryName, stopwatch.ElapsedMilliseconds, result.Count);
} catch (Exception ex) {
    stopwatch.Stop();
    logger.LogError(ex, 
        "Database query {QueryName} failed after {Duration}ms",
        queryName, stopwatch.ElapsedMilliseconds);
}
```

### 5. Sensitive Data Protection

**Never log:**
- Passwords, API keys, tokens
- Credit card numbers, SSN, personal identity numbers
- Email addresses (in sensitive contexts)
- Encrypted or hashed values

**Safe alternatives:**
```csharp
// ❌ WRONG
logger.LogInformation("User password: {Password}", password);

// ✅ CORRECT - Hash or mask
logger.LogInformation("User authentication attempted for userId={UserId}", userId);
var hashedPassword = ComputeHash(password);
logger.LogDebug("Password hash: {Hash}", hashedPassword);

// ✅ CORRECT - Mask sensitive data
var maskedEmail = email.Substring(0, 2) + "***@example.com";
logger.LogInformation("Email verification sent to {MaskedEmail}", maskedEmail);
```

### 6. Configuration by Environment

#### **Development**
- Log Level: DEBUG
- Output: Console
- Format: Pretty-printed JSON
- Sampling: 100% (all logs)

#### **Staging**
- Log Level: INFO
- Output: Console + File (rolling)
- Format: JSON
- Sampling: 100%

#### **Production**
- Log Level: INFO (WARNING for high-volume services)
- Output: Centralized logging service (ELK, Datadog, Application Insights)
- Format: JSON
- Sampling: Dynamic (reduce on high volume)
- Retention: 30 days hot, archive to cold storage

### 7. Log Aggregation Query Examples

**Find all errors for a user:**
```
correlation_id:"user-12345" AND log_level:"ERROR"
```

**Performance analysis:**
```
service_name:"payment-service" AND duration_ms > 1000
```

**Failed authentication attempts:**
```
event:"authentication_failed" AND timestamp > "now-24h"
```

### 8. Correlation ID Propagation

Generate on entry point, propagate through all calls:

```csharp
public class CorrelationIdMiddleware {
    public async Task InvokeAsync(HttpContext context) {
        var correlationId = context.Request.Headers
            .FirstOrDefault(x => x.Key == "X-Correlation-ID").Value
            ?? Guid.NewGuid().ToString();
            
        using (LogContext.PushProperty("CorrelationId", correlationId)) {
            context.Response.Headers.Add("X-Correlation-ID", correlationId);
            await _next(context);
        }
    }
}
```

### 9. Example Configuration (appsettings.json)

```json
{
  "Serilog": {
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/app-.log",
          "rollingInterval": "Day",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithThreadId"]
  }
}
```
