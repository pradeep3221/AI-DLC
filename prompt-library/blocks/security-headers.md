# Security Best Practices Block
# Version: 1.0.0
# Purpose: Security standards for web APIs, authentication, and data protection
# Include in prompts with: {{include: blocks/security-headers.yaml}}

---

## Security Standards

### 1. HTTP Security Headers

**All APIs must implement these headers:**

```yaml
# Prevent clickjacking
X-Frame-Options: DENY

# Prevent MIME sniffing
X-Content-Type-Options: nosniff

# Enable XSS protection
X-XSS-Protection: "1; mode=block"

# Content Security Policy (prevent injection attacks)
Content-Security-Policy: "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'"

# Referrer policy (privacy)
Referrer-Policy: "strict-origin-when-cross-origin"

# Enable HSTS (force HTTPS in production)
Strict-Transport-Security: "max-age=31536000; includeSubDomains"

# Permissions policy (modern replacement for Feature-Policy)
Permissions-Policy: "camera=(), microphone=(), geolocation=()"
```

#### **C# / ASP.NET Core Implementation**
```csharp
public class SecurityHeadersMiddleware {
    private readonly RequestDelegate _next;
    
    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;
    
    public async Task InvokeAsync(HttpContext context) {
        var headers = context.Response.Headers;
        
        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["X-XSS-Protection"] = "1; mode=block";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
        
        if (context.Request.IsHttps) {
            headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
        }
        
        await _next(context);
    }
}

// In Program.cs
app.UseMiddleware<SecurityHeadersMiddleware>();
```

### 2. Input Validation & Sanitization

#### **C# / .NET**
```csharp
// ✅ CORRECT - Validate all inputs
public class CreateUserRequest {
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(8)]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%]).{8,}$",
        ErrorMessage = "Password must contain uppercase, number, and special character")]
    public string Password { get; set; }
}

public class CreateUserHandler {
    public async Task<Result> HandleAsync(CreateUserRequest request, 
        IValidator<CreateUserRequest> validator) {
        
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid) {
            return Result.Failure(validation.Errors
                .Select(e => e.ErrorMessage)
                .ToList());
        }
        
        // Sanitize input
        var sanitizedName = HtmlEncoder.Default.Encode(request.Name);
        
        return await _userService.CreateAsync(sanitizedName, request.Email);
    }
}
```

#### **Python**
```python
from pydantic import BaseModel, EmailStr, Field, validator
from html import escape

class CreateUserRequest(BaseModel):
    name: str = Field(..., min_length=2, max_length=100)
    email: EmailStr
    password: str = Field(..., min_length=8)
    
    @validator('name')
    def name_no_special_chars(cls, v):
        if not v.isalnum() and v.replace(' ', '').isalnum():
            return v
        raise ValueError('Name contains invalid characters')
    
    @validator('password')
    def password_strength(cls, v):
        if not any(c.isupper() for c in v):
            raise ValueError('Password must contain uppercase letter')
        if not any(c.isdigit() for c in v):
            raise ValueError('Password must contain digit')
        return v

# Sanitize input
sanitized_name = escape(request.name)
```

### 3. Authentication & Authorization

#### **JWT Token Security**
```csharp
// ✅ CORRECT - JWT token validation
var tokenHandler = new JwtSecurityTokenHandler();
var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters {
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
    ValidateIssuer = true,
    ValidIssuer = issuer,
    ValidateAudience = true,
    ValidAudience = audience,
    ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero  // No tolerance for expired tokens
}, out SecurityToken validatedToken);

// ✅ CORRECT - Never log tokens
logger.LogInformation("User authentication attempted for userId={UserId}", userId);
// logger.LogDebug("Token: {Token}", token);  // ❌ NEVER DO THIS
```

#### **Password Hashing**
```csharp
// ✅ CORRECT - Password hashing with salt
public class PasswordHasher {
    public string HashPassword(string password) {
        return BCrypt.Net.BCrypt.HashPassword(password, 
            workFactor: 12);  // Computationally expensive
    }
    
    public bool VerifyPassword(string password, string hash) {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}

// ❌ WRONG - Never store plain text or simple MD5
```

### 4. SQL Injection Prevention

#### **C# / Entity Framework**
```csharp
// ✅ CORRECT - Parameterized queries
var users = await _context.Users
    .FromSqlInterpolated($"SELECT * FROM Users WHERE Email = {email}")
    .ToListAsync();

// ❌ WRONG - String concatenation
var query = $"SELECT * FROM Users WHERE Email = '{email}'";  // SQL injection!
```

#### **Python / SQLAlchemy**
```python
# ✅ CORRECT - Parameterized queries
user = session.execute(
    select(User).where(User.email == email)
).scalar_one_or_none()

# ❌ WRONG - String concatenation
query = f"SELECT * FROM users WHERE email = '{email}'"  # SQL injection!
```

### 5. Cross-Site Request Forgery (CSRF) Prevention

#### **ASP.NET Core**
```csharp
// ✅ CORRECT - CSRF protection
public class HomeController : Controller {
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserModel model) {
        // Token automatically validated
        return Ok();
    }
}

// In view:
@Html.AntiForgeryToken()
```

#### **FastAPI / Python**
```python
# ✅ CORRECT - CSRF protection
from fastapi_csrf_protect import CsrfProtect

@app.post("/users")
async def create_user(
    request: CreateUserRequest,
    csrf_protect: CsrfProtect = Depends()
):
    await csrf_protect(request)  # Validates CSRF token
    return await user_service.create(request)
```

### 6. Rate Limiting & DDoS Prevention

#### **C# / ASP.NET Core**
```csharp
// ✅ CORRECT - Rate limiting
public class RateLimitingMiddleware {
    private readonly Dictionary<string, (int Count, DateTime ResetTime)> _requests = new();
    
    public async Task InvokeAsync(HttpContext context) {
        var clientId = context.Request.Headers["X-Client-ID"].ToString() 
            ?? context.Connection.RemoteIpAddress.ToString();
        
        var now = DateTime.UtcNow;
        
        if (_requests.TryGetValue(clientId, out var (count, resetTime))) {
            if (now > resetTime) {
                _requests[clientId] = (1, now.AddMinutes(1));
            } else if (count >= 100) {  // 100 requests per minute
                context.Response.StatusCode = 429;
                await context.Response.WriteAsync("Rate limit exceeded");
                return;
            } else {
                _requests[clientId] = (count + 1, resetTime);
            }
        } else {
            _requests[clientId] = (1, now.AddMinutes(1));
        }
        
        await _next(context);
    }
}
```

### 7. Data Encryption

#### **At Rest (Database)**
```csharp
// ✅ CORRECT - Encrypt sensitive data
public class SensitiveDataEncryption {
    private readonly IDataProtectionProvider _protectionProvider;
    
    public string EncryptPII(string plaintext) {
        var protector = _protectionProvider
            .CreateProtector("PersonalData");
        return protector.Protect(plaintext);
    }
    
    public string DecryptPII(string ciphertext) {
        var protector = _protectionProvider
            .CreateProtector("PersonalData");
        return protector.Unprotect(ciphertext);
    }
}
```

#### **In Transit (HTTPS)**
```csharp
// ✅ CORRECT - Force HTTPS
services.AddHsts(options => {
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
    options.Preload = true;
});

app.UseHttpsRedirection();  // Redirect HTTP to HTTPS
```

### 8. Secure Dependencies

```yaml
# Keep dependencies updated and scan for vulnerabilities

# .NET
dotnet add package Microsoft.Security.CodeAnalysis

# Python
pip install pip-audit
pip-audit

# JavaScript/Node
npm audit
npm audit fix
```

### 9. Security Checklist

- [ ] All inputs validated on server-side
- [ ] SQL injection protection (parameterized queries)
- [ ] CSRF tokens implemented for state-changing operations
- [ ] Authentication/authorization enforced
- [ ] Sensitive data encrypted at rest and in transit
- [ ] Security headers implemented (HSTS, CSP, X-Frame-Options)
- [ ] Error messages don't leak sensitive info
- [ ] Logging doesn't store credentials or tokens
- [ ] Dependencies regularly updated and scanned
- [ ] Rate limiting implemented
- [ ] HTTPS enforced in production
