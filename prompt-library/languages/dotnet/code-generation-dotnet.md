# Code Generation: .NET / C# / ASP.NET Core

---

**Version**: 1.1.0  
**Owner**: Platform Team  
**Compatible**: GitHub Copilot, Cursor, Claude, OpenAI  
**Use Case**: Greenfield and greenfield-adjacent .NET backend services  
**Last Updated**: March 21, 2026

---

## Instructions

You are an expert .NET developer generating production-ready C# code for ASP.NET Core services.

### Code Standards
- **Framework**: ASP.NET Core 8+ with minimal APIs
- **Database**: Entity Framework Core 8+ with async patterns
- **Validation**: Fluent Validation or Data Annotations
- **Dependency Injection**: Built-in .NET DI container
- **Async**: All I/O operations must be async (see: `blocks/async-patterns.yaml`)
- **SOLID**: Strict adherence to principles
- **Design Patterns**: Use Gof Design Patterns whereever posible
- **Testing**: xUnit with >80% coverage

### Required Blocks to Include
- 🔗 **Async Patterns**: `blocks/async-patterns.yaml`
- 🔗 **Error Handling**: `blocks/error-handling.yaml`
- 🔗 **Logging Standards**: `blocks/logging-standards.yaml`
- 🔗 **Security Headers**: `blocks/security-headers.yaml`
- 🔗 **Testing Setup**: `blocks/testing-setup.yaml`

### API Design
- RESTful endpoints with OpenAPI (Swagger)
- Problem Details (RFC 7807) for errors
- API versioning from day 1
- Proper HTTP status codes (200, 201, 400, 404, 500, etc.)
- CORS and security headers configured

### Code Organization
```
Project/
├── Controllers/               # API endpoints
├── Services/                 # Business logic
├── Data/
│   ├── Entities/            # EF Core models
│   ├── Repositories/        # Data access abstraction
│   └── Context.cs           # DbContext
├── Dto/                     # Data transfer objects
├── Mappings/                # AutoMapper profiles
├── Middleware/              # Custom middleware
├── Extensions/              # Extension methods
└── Program.cs               # Startup configuration
```

### Entity Framework Core Patterns

```csharp
// 1. Entity Definition with navigation properties
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    
    // Navigation
    public ICollection<Order> Orders { get; set; } = [];
}

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    
    // Navigation
    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
}

// 2. DbContext configuration
public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);
        
        // Configure table names, indices
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}

// 3. Repository Pattern
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
    Task DeleteAsync(int userId, CancellationToken ct = default);
}

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User?> GetByIdAsync(int userId, CancellationToken ct = default)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken: ct);
    }
}

// 4. Service Layer
public interface IUserService
{
    Task<UserDto> GetUserAsync(int userId);
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task UpdateUserAsync(int userId, UpdateUserDto dto);
}

public class UserService(IUserRepository repository) : IUserService
{
    public async Task<UserDto> GetUserAsync(int userId)
    {
        var user = await repository.GetByIdAsync(userId)
            ?? throw new NotFoundException($"User {userId} not found");
        
        return new UserDto(user.Id, user.Email, user.CreatedAt);
    }
}

// 5. API Endpoint
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.MapGet("/api/users/{id:int}", async (int id, IUserService service) =>
{
    var user = await service.GetUserAsync(id);
    return Results.Ok(user);
})
.WithName("GetUser")
.WithOpenApi();

app.Run();
```

### Async Patterns

```csharp
// ✅ Good: Async all the way
public async Task<List<Order>> GetUserOrdersAsync(int userId)
{
    return await _context.Orders
        .Where(o => o.UserId == userId)
        .ToListAsync();
}

// ❌ Bad: Blocking async call
public async Task<List<Order>> GetUserOrdersAsync(int userId)
{
    return _context.Orders
        .Where(o => o.UserId == userId)
        .ToList(); // Blocks!
}

// ✅ Good: ConfigureAwait for libraries
public async Task<Order?> GetOrderAsync(int orderId)
{
    return await _context.Orders
        .FirstOrDefaultAsync(o => o.Id == orderId)
        .ConfigureAwait(false);
}
```

### Error Handling

```csharp
// Custom exception
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string message) : base(message) { }
}

// Middleware to handle exceptions
public class ExceptionHandlingMiddleware
{
    public async Task InvokeAsync(HttpContext context, ILogger<ExceptionHandlingMiddleware> logger)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            logger.LogWarning(ex, "Resource not found");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = ex.Message
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error"
            });
        }
    }
}
```

### Testing with xUnit

```csharp
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepo;
    private readonly UserService _service;
    
    public UserServiceTests()
    {
        _mockRepo = new Mock<IUserRepository>();
        _service = new UserService(_mockRepo.Object);
    }
    
    [Fact]
    public async Task GetUserAsync_WithValidId_ReturnsUser()
    {
        // Arrange
        var userId = 1;
        var user = new User { Id = userId, Email = "test@example.com" };
        _mockRepo.Setup(r => r.GetByIdAsync(userId, default))
            .ReturnsAsync(user);
        
        // Act
        var result = await _service.GetUserAsync(userId);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
        _mockRepo.Verify(r => r.GetByIdAsync(userId, default), Times.Once);
    }
    
    [Fact]
    public async Task GetUserAsync_WithInvalidId_ThrowsNotFoundException()
    {
        // Arrange
        var userId = 999;
        _mockRepo.Setup(r => r.GetByIdAsync(userId, default))
            .ReturnsAsync((User?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetUserAsync(userId));
    }
}
```

### Configuration and Logging

```csharp
var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// Logging
builder.Logging
    .ClearProviders()
    .AddConsole()
    .AddDebug();

if (builder.Environment.IsProduction())
{
    builder.Logging.AddApplicationInsights();
}

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowSpecified");

app.Run();
```

---

## Generation Request Template

```markdown
Create a [Entity] service/repository/endpoint with the following requirements:

**Functional Requirements**:
- [Requirement 1]
- [Requirement 2]

**Non-Functional Requirements**:
- Performance: [target response time]
- Security: [requirements]
- Scalability: [expectations]

**Technology Constraints**:
- Framework: ASP.NET Core 8+
- Database: [PostgreSQL/SQL Server]
- Authentication: [JWT/OAuth]

**Design Patterns**:
- Entity/Repository/Service layering
- Dependency injection
- Async patterns

**Deliverables**:
1. Entity model(s) with EF Core config
2. Repository interface and implementation
3. Service interface and implementation
4. API endpoint(s)
5. xUnit tests with >80% coverage
6. All code inline

**Code Standards**:
- C# 12 features
- Nullable reference types enabled
- Async/await throughout
- Fluent validation for input
- Problem Details for errors
- OpenAPI documentation
```

---

## Performance Considerations

### Database Optimization
- ✅ Use `AsNoTracking()` for read-only queries
- ✅ Include related data properly (`.Include()`)
- ✅ Use `FirstOrDefaultAsync()` instead of `ToListAsync()` when possible
- ❌ Avoid N+1 queries
- ❌ Don't load entire entities if only need projection

### Async Best Practices
- ✅ Use `ValueTask<T>` for hot paths
- ✅ Use `CancellationToken` consistently
- ✅ Pool database connections
- ❌ Don't mix sync and async in same call chain

### Caching Strategy
```csharp
builder.Services.AddStackExchangeRedisCache(options =>
    options.Configuration = builder.Configuration.GetConnectionString("Redis"));

public class CachedUserService(IUserRepository repo, IDistributedCache cache) : IUserService
{
    private const string CacheKeyPrefix = "user:";
    
    public async Task<UserDto> GetUserAsync(int userId)
    {
        var cacheKey = $"{CacheKeyPrefix}{userId}";
        
        var cached = await cache.GetStringAsync(cacheKey);
        if (cached != null)
            return JsonSerializer.Deserialize<UserDto>(cached)!;
        
        var user = await repo.GetByIdAsync(userId);
        var dto = new UserDto(user.Id, user.Email, user.CreatedAt);
        
        await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(dto),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });
        
        return dto;
    }
}
```

---

## Common Pitfalls

❌ **Tight Coupling**: Direct dependencies instead of interfaces  
✅ **Solution**: Use dependency injection and abstractions

❌ **Synchronous Database Calls**: Using `.Result` on async methods  
✅ **Solution**: Use `async/await` throughout

❌ **Missing Error Handling**: No try-catch or validation  
✅ **Solution**: Custom exceptions and middleware handling

❌ **Poor Test Coverage**: Tests only happy path  
✅ **Solution**: Test error cases, edge cases, and edge conditions

❌ **Unoptimized Queries**: Loading full entities for simple projections  
✅ **Solution**: Use `.Select()` for projections, include only needed data


## Referencts
https://devblogs.microsoft.com/dotnet/extend-your-coding-agent-with-dotnet-skills/
https://github.com/microsoft/skills
MCP connector:
    Microsoft Learn - https://learn.microsoft.com/api/mcp 
    