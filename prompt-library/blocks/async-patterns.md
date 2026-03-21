# Async/Await Patterns Block
# Version: 1.0.0
# Purpose: Best practices for asynchronous programming across languages
# Include in prompts with: {{include: blocks/async-patterns.yaml}}

---

## Asynchronous Programming Standards

### 1. Core Principles

- **Always mark async methods with async/await keywords**
- **Never use .Wait() or .Result** (causes deadlocks)
- **Always await async calls** 
- **Use Task<T> for I/O operations** (database, API calls, file I/O)
- **Use ValueTask<T> only for hot paths** with expected synchronous completion

### 2. C# / .NET Async Patterns

#### **Async Method Declaration**
```csharp
// ✅ CORRECT - Async method returning Task<T>
public async Task<User> GetUserByIdAsync(int userId) {
    var user = await _userRepository.FindAsync(userId);
    return user;
}

// ✅ CORRECT - Async method without return value
public async Task SendEmailAsync(string emailAddress) {
    await _emailService.SendAsync(emailAddress);
}

// ❌ WRONG - Fire and forget without await
public void NotifyUser(string userId) {
    SendEmailAsync(userId);  // Task never awaited!
}

// ✅ CORRECT - Fire and forget (if truly needed)
#pragma warning disable CS4014
_ = SendEmailAsync(userId);  // Explicitly discarded task
#pragma warning restore CS4014
```

#### **Async Method Naming**
- **Always end with "Async"**: `GetUserAsync`, `SaveAsync`, `ProcessAsync`
- Exception: Properties should NOT end with Async

#### **Exception Handling in Async**
```csharp
try {
    var result = await _service.GetDataAsync();
} catch (TaskCanceledException ex) {
    _logger.LogWarning("Operation cancelled after timeout");
    throw new OperationCanceledException("Request timed out", ex);
} catch (HttpRequestException ex) {
    _logger.LogError(ex, "API call failed");
    throw;
}

// ✅ CORRECT - Async version of cancellation
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
try {
    return await _service.GetDataAsync(cts.Token);
} catch (OperationCanceledException) {
    throw new TimeoutException("Request exceeded 30 second timeout");
}
```

#### **Multiple Async Operations**
```csharp
// ✅ CORRECT - Run in parallel
var task1 = _service1.GetDataAsync();
var task2 = _service2.GetDataAsync();
var result = await Task.WhenAll(task1, task2);

// ✅ CORRECT - Handle different completion order
var completedTask = await Task.WhenAny(task1, task2, task3);
var result = completedTask.Result;

// ✅ CORRECT - Sequential execution
var user = await _userService.GetUserAsync(userId);
var orders = await _orderService.GetUserOrdersAsync(user.Id);
```

### 3. Python Async/Await Patterns

#### **Async Function Declaration**
```python
# ✅ CORRECT - Async function with await
async def get_user_by_id(user_id: int) -> User:
    user = await user_repository.find(user_id)
    return user

# ❌ WRONG - Calling async without await
def notify_user(user_id: str):
    send_email(user_id)  # Missing await!

# ✅ CORRECT - Run async function from sync context
import asyncio
result = asyncio.run(get_user_by_id(123))
```

#### **Concurrent Execution**
```python
# ✅ CORRECT - Run multiple async operations concurrently
import asyncio

async def fetch_data():
    task1 = get_user_async(1)
    task2 = get_orders_async(1)
    
    user, orders = await asyncio.gather(task1, task2)
    return user, orders

# ✅ CORRECT - Wait for first completion
done, pending = await asyncio.wait(
    [task1, task2, task3],
    return_when=asyncio.FIRST_COMPLETED
)
```

#### **Exception Handling**
```python
try:
    result = await service.get_data()
except asyncio.TimeoutError:
    logger.warning("Operation timed out")
    raise TimeoutError("Request exceeded timeout") from None
except Exception as e:
    logger.error(f"Unexpected error: {e}", exc_info=True)
    raise

# ✅ CORRECT - Timeout context manager
import asyncio

try:
    result = await asyncio.wait_for(
        service.get_data(),
        timeout=30.0
    )
except asyncio.TimeoutError:
    logger.warning("Request timed out after 30 seconds")
```

### 4. Java Async/Reactive Patterns

#### **CompletableFuture (Imperative)**
```java
// ✅ CORRECT - Chain async operations
CompletableFuture<User> userFuture = userService.getUserAsync(userId)
    .thenApply(user -> {
        logger.info("User retrieved: {}", user.getId());
        return user;
    })
    .exceptionally(ex -> {
        logger.error("Failed to get user", ex);
        throw new ServiceException("User retrieval failed", ex);
    });

// ✅ CORRECT - Compose async operations
CompletableFuture<Orders> ordersFuture = userFuture
    .thenCompose(user -> orderService.getUserOrdersAsync(user.getId()));

// ✅ CORRECT - Wait with timeout
try {
    User user = userFuture.get(30, TimeUnit.SECONDS);
} catch (TimeoutException e) {
    logger.warn("Request timeout after 30 seconds");
    userFuture.cancel(true);
}
```

#### **Project Reactor (Declarative)**
```java
// ✅ CORRECT - Reactive chain
Mono<User> userMono = userService.getUserAsync(userId)
    .doOnNext(user -> logger.info("User: {}", user.getId()))
    .doOnError(error -> logger.error("Failed", error))
    .onErrorMap(UserNotFoundException.class, ex -> 
        new ServiceException("User not found", ex));

// ✅ CORRECT - Block only at edge
User user = userMono.block(Duration.ofSeconds(30));
```

### 5. TypeScript/Node.js Async Patterns

#### **Async/Await**
```typescript
// ✅ CORRECT - Async function
async function getUserById(userId: number): Promise<User> {
    const user = await userRepository.find(userId);
    return user;
}

// ❌ WRONG - Not awaiting
function notifyUser(userId: string): void {
    sendEmail(userId);  // Missing await!
}

// ✅ CORRECT - Fire and forget with error handling
void async notifyUser(userId: string): Promise<void> {
    try {
        await sendEmail(userId);
    } catch (error) {
        logger.error('Email failed', error);
    }
}
```

#### **Concurrent Execution**
```typescript
// ✅ CORRECT - Run in parallel
const [user, orders] = await Promise.all([
    getUserAsync(userId),
    getOrdersAsync(userId)
]);

// ✅ CORRECT - Race condition
const firstResult = await Promise.race([
    fetchFromService1(),
    fetchFromService2()
]);

// ✅ CORRECT - Handle partial failures
const results = await Promise.allSettled([
    task1,
    task2,
    task3
]);

const successful = results
    .filter(r => r.status === 'fulfilled')
    .map(r => (r as PromiseFulfilledResult<T>).value);
```

#### **Timeout Handling**
```typescript
// ✅ CORRECT - Promise with timeout
function withTimeout<T>(
    promise: Promise<T>,
    ms: number
): Promise<T> {
    return Promise.race([
        promise,
        new Promise<T>((_, reject) =>
            setTimeout(() => reject(new TimeoutError('Request timeout')), ms)
        )
    ]);
}

// Usage:
const user = await withTimeout(getUserAsync(userId), 30000);
```

### 6. Common Anti-Patterns to Avoid

| Anti-Pattern | Problem | Fix |
|--------------|---------|-----|
| Using `.Result` | Causes deadlock | Use `await` instead |
| Fire-and-forget | Unhandled exceptions | Use `_ = task` or add error handling |
| Mixing sync/async | Logic errors | Stay consistently async |
| Not naming methods Async | Confusion about return type | Add Async suffix |
| Catching generic Exception | Hides specific errors | Catch specific exception types |
| Not using CancellationToken | Operations can't be cancelled | Accept and use CancellationToken |

### 7. Cancellation Token Pattern

```csharp
// ✅ CORRECT - Cancellation support
public async Task<Data> FetchDataAsync(CancellationToken ct = default) {
    try {
        return await _httpClient.GetAsync(url, ct);
    } catch (OperationCanceledException) {
        _logger.LogWarning("Request cancelled by caller");
        throw;
    }
}

// ✅ CORRECT - Usage with timeout
var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
try {
    var data = await FetchDataAsync(cts.Token);
} finally {
    cts.Dispose();
}
```

### 8. Performance Considerations

- **IAsyncEnumerable** for streaming large datasets
- **ValueTask<T>** only when method synchronously completes often
- **Task pooling** not needed in modern .NET
- **ConfigureAwait(false)** in library code to prevent UI context switches
