# [Project Name] - Greenfield Frontend (Blazor)

## Overview
[Brief description of the project]

**Business Objective**: [Why we're building this]
**Target Users**: [Who uses it]
**Hosting Model**: [Blazor Server / Blazor WebAssembly / Blazor United (.NET 8)]
**Success Metrics**: [How we measure success]

---

## Project Setup

### Prerequisites
- .NET 8 SDK (check with `dotnet --version`)
- Visual Studio 2022 or VS Code with C# Dev Kit
- Git

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Restore dependencies
dotnet restore

# Run the application
dotnet run --project src/[ProjectName]

# Run tests
dotnet test

# Build for production
dotnet publish -c Release
```

### Configuration

Edit `src/[ProjectName]/appsettings.Development.json`:
```json
{
  "ApiUrl": "http://localhost:5000",
  "AppName": "ProjectName",
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

---

## Project Structure

```
src/
├── [ProjectName]/
│   ├── Components/              # Blazor components
│   │   ├── Layout/              # MainLayout, NavMenu, etc.
│   │   ├── Pages/               # Routable page components
│   │   ├── Shared/              # Reusable components
│   │   └── Features/            # Feature-specific components
│   │       └── [FeatureName]/
│   │           ├── Components/
│   │           ├── Services/
│   │           └── Models/
│   ├── Services/                # Application services
│   ├── Models/                  # Shared DTOs and models
│   ├── wwwroot/                 # Static files (CSS, JS, images)
│   │   └── css/
│   ├── Program.cs               # Application entry point
│   └── [ProjectName].csproj
│
├── [ProjectName].Shared/        # Shared library (optional)
│   ├── Models/
│   └── Contracts/

tests/
├── [ProjectName].Tests/
│   ├── Unit/                    # bUnit component tests
│   └── Integration/             # Integration tests
```

---

## Architecture

### Component Organization
- **Page Components**: Routable components in `Pages/` — handle data fetching and orchestration
- **Feature Components**: Domain-specific components grouped by feature
- **Shared Components**: Reusable, generic UI components (buttons, modals, forms)
- **Layout Components**: Application shell — navigation, header, footer

### Hosting Model
[Describe the chosen hosting model and why:]
- **Blazor Server**: SignalR connection, low latency, small download — best for internal apps
- **Blazor WebAssembly**: Client-side execution, offline-capable — best for public-facing apps
- **Blazor United (.NET 8)**: Static SSR + interactive per-component — best of both worlds

### State Management
[Describe whether using Fluxor, cascading values, scoped services, etc.]

---

## Development Workflow

### Creating a New Feature

1. **Create Feature Folder**
   ```
   Components/Features/[FeatureName]/
   ├── Components/
   ├── Services/
   └── Models/
   ```

2. **Create a Component**
   ```razor
   @* Components/Features/Orders/Components/OrderCard.razor *@
   <div class="order-card">
       <h3>@Order.Name</h3>
       <p>@Order.Description</p>
   </div>

   @code {
       [Parameter, EditorRequired]
       public OrderDto Order { get; set; } = default!;
   }
   ```

3. **Create a Service**
   ```csharp
   // Components/Features/Orders/Services/OrderService.cs
   public class OrderService(HttpClient http)
   {
       public Task<List<OrderDto>> GetOrdersAsync()
           => http.GetFromJsonAsync<List<OrderDto>>("/api/orders")!;
   }
   ```

4. **Create a Page**
   ```razor
   @* Components/Pages/Orders.razor *@
   @page "/orders"
   @inject OrderService OrderService

   <PageTitle>Orders</PageTitle>

   @if (orders is null)
   {
       <p>Loading...</p>
   }
   else
   {
       @foreach (var order in orders)
       {
           <OrderCard Order="@order" />
       }
   }

   @code {
       private List<OrderDto>? orders;

       protected override async Task OnInitializedAsync()
       {
           orders = await OrderService.GetOrdersAsync();
       }
   }
   ```

5. **Write Tests**
   - bUnit component tests for UI behavior
   - Service tests with mocked HttpClient
   - Integration tests for end-to-end flows

### Code Style
- **Naming**: PascalCase for classes, methods, properties; camelCase for local variables
- **Parameters**: Use `[EditorRequired]` for mandatory parameters
- **Rendering**: Use `@rendermode` attributes for per-component interactivity (.NET 8)
- **Null Safety**: Enable nullable reference types project-wide

---

## Testing

### bUnit Component Tests
**Location**: `tests/[ProjectName].Tests/Unit/`

```csharp
using Bunit;
using Xunit;

public class OrderCardTests : TestContext
{
    [Fact]
    public void ShouldDisplayOrderName()
    {
        var order = new OrderDto { Id = "1", Name = "Test Order" };
        var cut = RenderComponent<OrderCard>(p =>
            p.Add(c => c.Order, order));

        cut.MarkupMatches(@<h3>Test Order</h3>);
    }
}
```

### Service Tests
```csharp
public class OrderServiceTests
{
    [Fact]
    public async Task GetOrders_ShouldReturnList()
    {
        var handler = new MockHttpMessageHandler(/* ... */);
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://test") };
        var service = new OrderService(http);

        var result = await service.GetOrdersAsync();

        Assert.NotEmpty(result);
    }
}
```

### Test Coverage
- Target: 80%+ coverage
- Run: `dotnet test --collect:"XPlat Code Coverage"`

---

## API Integration

### HttpClient Setup (Program.cs)
```csharp
builder.Services.AddHttpClient<OrderService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiUrl"]!);
});
```

### Typed HttpClient Service
```csharp
public class ApiClient(HttpClient http)
{
    public Task<T?> GetAsync<T>(string path)
        => http.GetFromJsonAsync<T>(path);

    public Task PostAsync<T>(string path, T data)
        => http.PostAsJsonAsync(path, data);
}
```

---

## Performance

### Targets
- First Contentful Paint (FCP): < 2.0s (WASM) / < 1.0s (Server)
- Time to Interactive: < 3.0s (WASM) / < 1.5s (Server)
- WASM download size: < 5MB (first load, cached after)

### Optimization
- Pre-rendering with static SSR (.NET 8)
- Lazy assembly loading for large WASM apps
- Virtualization with `<Virtualize>` for large lists
- Brotli/gzip compression for WASM payloads

---

## Deployment

### Build for Production
```bash
dotnet publish -c Release -o ./publish
```

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS builder
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM nginx:alpine
COPY --from=builder /app/wwwroot /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

> **Note**: For Blazor Server, deploy as a .NET app (not static files). Use `mcr.microsoft.com/dotnet/aspnet:8.0` as the runtime image.

### Environment Deployment
- Development: `dotnet run`
- Staging: `dotnet publish -c Release` → deploy to staging
- Production: Deploy to Azure App Service, Static Web Apps, or container registry

---

## Monitoring & Logging

### Error Tracking
[Describe error tracking setup — Application Insights, Sentry, etc.]

### Logging
```csharp
@inject ILogger<OrdersPage> Logger

@code {
    protected override async Task OnInitializedAsync()
    {
        Logger.LogInformation("Loading orders page");
        // ...
    }
}
```

---

## Security

### XSS Prevention
- Blazor sanitizes all rendered output by default
- Use `MarkupString` only for trusted HTML content

### Authentication
[Describe authentication method — Azure AD/MSAL, IdentityServer, etc.]
```csharp
// Program.cs
builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
});
```

### Authorization
```razor
<AuthorizeView Roles="Admin">
    <Authorized>
        <AdminPanel />
    </Authorized>
    <NotAuthorized>
        <p>Access denied.</p>
    </NotAuthorized>
</AuthorizeView>
```

---

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

> **Note**: Blazor WASM requires WebAssembly support (all modern browsers).

---

## Contributing

1. Create feature branch: `git checkout -b feature/feature-name`
2. Make changes and commit with conventional commits
3. Run tests: `dotnet test`
4. Format code: `dotnet format`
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
dotnet run --urls "https://localhost:5002"
```

### WASM Not Loading
- Check browser console for fetch errors
- Verify `_framework/blazor.webassembly.js` is served correctly
- Clear browser cache

### Hot Reload Not Working
```bash
dotnet watch run
```

---

## Resources

- [Blazor Documentation](https://learn.microsoft.com/aspnet/core/blazor/)
- [bUnit — Blazor Component Testing](https://bunit.dev)
- [MudBlazor](https://mudblazor.com/)
- [Fluent UI Blazor](https://www.fluentui-blazor.net/)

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
