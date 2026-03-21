# Testing Standards & Setup Block
# Version: 1.0.0
# Purpose: Unit testing, integration testing, and test data patterns
# Include in prompts with: {{include: blocks/testing-setup.yaml}}

---

## Testing Standards

### 1. Testing Pyramid

```
        /\
       /  \  E2E Tests (5-10%)
      /    \
     /______\
    /\      /\
   /  \    /  \ Integration Tests (30-40%)
  /____\  /____\
 /\      /\      /\
/  \    /  \    /  \ Unit Tests (50-60%)
\____\  \____\  \____/
```

**Guidelines:**
- **Unit Tests (50-60%)**: Test individual methods/functions in isolation
- **Integration Tests (30-40%)**: Test components working together
- **E2E Tests (5-10%)**: Test complete user workflows

### 2. Unit Testing - C# / .NET (xUnit)

#### **Project Structure**
```
MyService/
├── src/
│   ├── UserService.cs
│   └── IUserRepository.cs
└── tests/
    └── UserServiceTests.cs
```

#### **Test Organization Pattern**
```csharp
public class UserServiceTests {
    private readonly UserService _service;
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<IEmailService> _mockEmailService;
    
    public UserServiceTests() {
        _mockRepository = new Mock<IUserRepository>();
        _mockEmailService = new Mock<IEmailService>();
        _service = new UserService(_mockRepository.Object, _mockEmailService.Object);
    }
    
    #region GetUserById Tests
    
    [Fact]
    public async Task GetUserByIdAsync_WithValidId_ReturnsUser() {
        // Arrange
        var userId = 123;
        var expectedUser = new User { Id = userId, Name = "John Doe", Email = "john@example.com" };
        _mockRepository.Setup(x => x.FindAsync(userId))
            .ReturnsAsync(expectedUser);
        
        // Act
        var result = await _service.GetUserByIdAsync(userId);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
        Assert.Equal("John Doe", result.Name);
        _mockRepository.Verify(x => x.FindAsync(userId), Times.Once);
    }
    
    [Fact]
    public async Task GetUserByIdAsync_WithInvalidId_ThrowsNotFoundException() {
        // Arrange
        var userId = -1;
        _mockRepository.Setup(x => x.FindAsync(userId))
            .ReturnsAsync((User)null);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetUserByIdAsync(userId));
        Assert.Contains("not found", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public async Task GetUserByIdAsync_WithInvalidIds_ThrowsArgumentException(int invalidId) {
        // Arrange & Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetUserByIdAsync(invalidId));
        Assert.Contains("valid", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
    
    #endregion
    
    #region CreateUserAsync Tests
    
    [Fact]
    public async Task CreateUserAsync_WithValidData_CreatesAndReturnsUser() {
        // Arrange
        var request = new CreateUserRequest { Name = "Jane Doe", Email = "jane@example.com" };
        var createdUser = new User { Id = 1, Name = request.Name, Email = request.Email };
        _mockRepository.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);
        
        // Act
        var result = await _service.CreateUserAsync(request);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Jane Doe", result.Name);
        _mockRepository.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Once);
        _mockEmailService.Verify(x => x.SendWelcomeEmailAsync("jane@example.com"), Times.Once);
    }
    
    [Fact]
    public async Task CreateUserAsync_WithDuplicateEmail_ThrowsConflictException() {
        // Arrange
        var request = new CreateUserRequest { Name = "Jane", Email = "jane@example.com" };
        _mockRepository.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ThrowsAsync(new InvalidOperationException("Email already exists"));
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateUserAsync(request));
        Assert.Contains("Email already exists", exception.Message);
    }
    
    #endregion
}
```

### 3. Unit Testing - Python (pytest)

#### **Test File Organization**
```python
# tests/test_user_service.py
import pytest
from unittest.mock import Mock, patch, AsyncMock
from myservice.user_service import UserService
from myservice.models import User

class TestUserService:
    
    @pytest.fixture
    def dependencies(self):
        """Setup mock dependencies"""
        mock_repository = AsyncMock()
        mock_email_service = AsyncMock()
        service = UserService(mock_repository, mock_email_service)
        return service, mock_repository, mock_email_service
    
    @pytest.mark.asyncio
    async def test_get_user_by_id_with_valid_id_returns_user(self, dependencies):
        # Arrange
        service, mock_repo, mock_email = dependencies
        user_id = 123
        expected_user = User(id=user_id, name="John Doe", email="john@example.com")
        mock_repo.find.return_value = expected_user
        
        # Act
        result = await service.get_user_by_id(user_id)
        
        # Assert
        assert result is not None
        assert result.id == user_id
        assert result.name == "John Doe"
        mock_repo.find.assert_called_once_with(user_id)
    
    @pytest.mark.asyncio
    async def test_get_user_by_id_with_invalid_id_raises_not_found(self, dependencies):
        # Arrange
        service, mock_repo, mock_email = dependencies
        mock_repo.find.return_value = None
        
        # Act & Assert
        with pytest.raises(NotFoundException, match="not found"):
            await service.get_user_by_id(-1)
    
    @pytest.mark.parametrize("invalid_id", [0, -1, -999])
    @pytest.mark.asyncio
    async def test_get_user_by_id_with_invalid_ids(self, dependencies, invalid_id):
        # Arrange
        service, _, _ = dependencies
        
        # Act & Assert
        with pytest.raises(ValueError, match="valid"):
            await service.get_user_by_id(invalid_id)
```

### 4. Integration Testing Pattern

```csharp
public class UserServiceIntegrationTests : IAsyncLifetime {
    private readonly DatabaseFactory _dbFactory = new();
    private UserService _service;
    private IUserRepository _repository;
    
    public async Task InitializeAsync() {
        var context = await _dbFactory.CreateDbContextAsync();
        _repository = new UserRepository(context);
        _service = new UserService(_repository, new EmailService());
    }
    
    public async Task DisposeAsync() {
        await _dbFactory.ResetDatabaseAsync();
    }
    
    [Fact]
    public async Task CreateUser_WithValidData_PersistsToDatabase() {
        // Arrange
        var request = new CreateUserRequest { 
            Name = "Integration Test User", 
            Email = $"test-{Guid.NewGuid()}@example.com" 
        };
        
        // Act
        var created = await _service.CreateUserAsync(request);
        
        // Assert
        var persisted = await _repository.FindAsync(created.Id);
        Assert.NotNull(persisted);
        Assert.Equal(request.Email, persisted.Email);
    }
}
```

### 5. Test Data Generation

#### **C# / Factory Pattern**
```csharp
public static class UserFactory {
    public static User Create(
        int id = 1,
        string name = "Test User",
        string email = "test@example.com") {
        return new User {
            Id = id,
            Name = name,
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    public static List<User> CreateBatch(int count) {
        return Enumerable.Range(1, count)
            .Select(i => Create(
                id: i,
                name: $"User {i}",
                email: $"user{i}@example.com"))
            .ToList();
    }
}

// Usage in tests
var user = UserFactory.Create(email: "custom@example.com");
var users = UserFactory.CreateBatch(10);
```

#### **Python / Factory**
```python
from dataclasses import dataclass
from datetime import datetime
from typing import List

@dataclass
class UserFactory:
    @staticmethod
    def create(
        id: int = 1,
        name: str = "Test User",
        email: str = "test@example.com"
    ) -> User:
        return User(
            id=id,
            name=name,
            email=email,
            created_at=datetime.utcnow()
        )
    
    @staticmethod
    def create_batch(count: int) -> List[User]:
        return [
            UserFactory.create(
                id=i,
                name=f"User {i}",
                email=f"user{i}@example.com"
            )
            for i in range(1, count + 1)
        ]

# Usage
user = UserFactory.create(email="custom@example.com")
users = UserFactory.create_batch(10)
```

### 6. Test Naming Convention

```
Test_<Method>_<Condition>_<ExpectedBehavior>

Examples:
✅ Test_GetUserById_WithValidId_ReturnsUser
✅ Test_CreateUser_WithDuplicateEmail_ThrowsException
✅ Test_UpdateUser_WithNullName_ThrowsValidationError
✅ Test_DeleteUser_WithNonExistentId_ThrowsNotFoundException
```

### 7. Coverage Targets

| Type | Target |
|------|--------|
| **Overall Coverage** | 70%+ |
| **Critical Paths** | 95%+ (authentication, payment, business logic) |
| **Utilities** | 80%+ |
| **Exception Handling** | 100% (all code paths) |
| **Never Coverage** | Third-party integrations, UI frameworks |

### 8. Test Execution in CI/CD

```yaml
# .github/workflows/tests.yml
name: Unit Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0'
      
      - name: Restore dependencies
        run: dotnet restore
      
      - name: Run tests
        run: dotnet test --configuration Release --logger "trx;LogFileName=test-results.trx"
      
      - name: Upload coverage
        uses: codecov/codecov-action@v3
        with:
          files: ./coverage.xml
          fail_ci_if_error: false
```
