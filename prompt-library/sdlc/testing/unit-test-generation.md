# Unit Test Generation

---

**Version**: 1.0.0  
**Owner**: QA Team  
**Compatible**: All tools  
**Use Case**: Generating comprehensive unit tests  
**Last Updated**: March 20, 2026

---

## Instructions

Generate comprehensive unit tests covering happy path, error cases, and edge conditions.

### Test Structure (AAA Pattern)

```
Arrange → Setup test data and mocks
Act     → Execute the code under test
Assert  → Verify results
```

### Coverage Goals
- **Minimum**: 80% code coverage
- **Target**: 90%+ coverage
- **Critical Paths**: 100% coverage
- **Happy Path**: All main flows
- **Error Cases**: All exceptions
- **Edge Cases**: Boundary conditions

### For .NET / xUnit

```csharp
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<ILogger<UserService>> _mockLogger;
    private readonly UserService _service;
    
    public UserServiceTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<UserService>>();
        _service = new UserService(_mockRepository.Object, _mockLogger.Object);
    }
    
    #region GetUser Tests
    
    [Fact]
    public async Task GetUserAsync_WithValidId_ReturnsUserDto()
    {
        // Arrange
        var userId = 1;
        var user = new User 
        { 
            Id = userId, 
            Email = "test@example.com",
            CreatedAt = DateTime.UtcNow
        };
        
        _mockRepository
            .Setup(r => r.GetByIdAsync(userId, default))
            .ReturnsAsync(user);
        
        // Act
        var result = await _service.GetUserAsync(userId);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
        Assert.Equal("test@example.com", result.Email);
        _mockRepository.Verify(r => r.GetByIdAsync(userId, default), Times.Once);
    }
    
    [Fact]
    public async Task GetUserAsync_WithNonexistentId_ThrowsNotFoundException()
    {
        // Arrange
        var userId = 999;
        _mockRepository
            .Setup(r => r.GetByIdAsync(userId, default))
            .ReturnsAsync((User?)null);
        
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetUserAsync(userId));
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetUserAsync_WithInvalidId_ThrowsArgumentException(int userId)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetUserAsync(userId));
    }
    
    #endregion
    
    #region CreateUser Tests
    
    [Fact]
    public async Task CreateUserAsync_WithValidData_CreatesUserAndReturnsDto()
    {
        // Arrange
        var createDto = new CreateUserDto 
        { 
            Email = "newuser@example.com", 
            FullName = "New User" 
        };
        
        User? capturedUser = null;
        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<User>(), default))
            .Callback<User, CancellationToken>((user, ct) => capturedUser = user)
            .Returns(Task.CompletedTask);
        
        // Act
        var result = await _service.CreateUserAsync(createDto);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(createDto.Email.ToLower(), result.Email);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Once);
    }
    
    [Fact]
    public async Task CreateUserAsync_WithDuplicateEmail_ThrowsConflictException()
    {
        // Arrange
        var createDto = new CreateUserDto 
        { 
            Email = "existing@example.com", 
            FullName = "New User" 
        };
        
        _mockRepository
            .Setup(r => r.GetByEmailAsync(createDto.Email, default))
            .ReturnsAsync(new User { Id = 1, Email = createDto.Email });
        
        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateUserAsync(createDto));
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task CreateUserAsync_WithInvalidEmail_ThrowsValidationException(string email)
    {
        // Arrange
        var createDto = new CreateUserDto 
        { 
            Email = email,
            FullName = "User"
        };
        
        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateUserAsync(createDto));
    }
    
    #endregion
}
```

### For Python / pytest

```python
import pytest
from unittest.mock import Mock, AsyncMock, patch
from app.services.user import UserService
from app.repositories.user import UserRepository
from app.api.v1.schemas import UserCreate, UserResponse
from app.core.exceptions import NotFoundException, ConflictException

class TestUserService:
    """User service tests"""
    
    @pytest.fixture
    def mock_repository(self):
        """Mock user repository"""
        return AsyncMock(spec=UserRepository)
    
    @pytest.fixture
    def service(self, mock_repository):
        """User service with mocked repo"""
        return UserService(session=Mock())
    
    # Happy Path Tests
    @pytest.mark.asyncio
    async def test_get_user_success(self, service, mock_repository):
        """Test successful user retrieval"""
        # Arrange
        user_id = 1
        mock_user = Mock(id=user_id, email="test@example.com")
        service.repo = mock_repository
        mock_repository.get_by_id.return_value = mock_user
        
        # Act
        result = await service.get_user(user_id)
        
        # Assert
        assert result.id == user_id
        assert result.email == "test@example.com"
        mock_repository.get_by_id.assert_called_once_with(user_id)
    
    @pytest.mark.asyncio
    async def test_create_user_success(self, service, mock_repository):
        """Test successful user creation"""
        # Arrange
        user_in = UserCreate(
            email="newuser@example.com",
            full_name="New User",
            password="SecurePass123"
        )
        
        mock_user = Mock(
            id=1,
            email=user_in.email,
            full_name=user_in.full_name
        )
        
        service.repo = mock_repository
        mock_repository.get_by_email.return_value = None
        mock_repository.create.return_value = mock_user
        
        # Act
        result = await service.create_user(user_in)
        
        # Assert
        assert result.email == user_in.email
        mock_repository.create.assert_called_once()
    
    # Error Cases
    @pytest.mark.asyncio
    async def test_get_user_not_found(self, service, mock_repository):
        """Test 404 when user doesn't exist"""
        # Arrange
        user_id = 999
        service.repo = mock_repository
        mock_repository.get_by_id.return_value = None
        
        # Act & Assert
        with pytest.raises(NotFoundException):
            await service.get_user(user_id)
    
    @pytest.mark.asyncio
    async def test_create_user_duplicate_email(self, service, mock_repository):
        """Test conflict when email already exists"""
        # Arrange
        user_in = UserCreate(
            email="existing@example.com",
            full_name="User",
            password="SecurePass123"
        )
        
        service.repo = mock_repository
        mock_repository.get_by_email.return_value = Mock(id=1)
        
        # Act & Assert
        with pytest.raises(ConflictException):
            await service.create_user(user_in)
    
    # Edge Cases
    @pytest.mark.asyncio
    @pytest.mark.parametrize("email", ["", "   ", "invalid"])
    async def test_create_user_invalid_email(self, service, email):
        """Test validation for invalid emails"""
        # Arrange
        user_in = UserCreate(email=email, full_name="User", password="Pass123")
        
        # Act & Assert
        with pytest.raises(ValueError):
            await service.create_user(user_in)
    
    @pytest.mark.asyncio
    async def test_update_user_partial(self, service, mock_repository):
        """Test partial user update"""
        # Arrange
        user_id = 1
        update_data = {"full_name": "Updated Name"}
        mock_user = Mock(id=user_id, email="test@example.com", full_name="Updated Name")
        
        service.repo = mock_repository
        mock_repository.update.return_value = mock_user
        
        # Act
        result = await service.update_user(user_id, update_data)
        
        # Assert
        assert result.full_name == "Updated Name"
        mock_repository.update.assert_called_once_with(user_id, update_data)
```

### Integration Test Example (Python)

```python
@pytest.mark.asyncio
async def test_create_and_retrieve_user_integration(test_db):
    """Integration test: create and retrieve user"""
    # Arrange
    session_factory = test_db
    async with session_factory() as session:
        repo = UserRepository(session, User)
        service = UserService(session=session)
        
        user_in = UserCreate(
            email="integration@example.com",
            full_name="Integration Test",
            password="SecurePass123"
        )
        
        # Act: Create
        created = await service.create_user(user_in)
        
        # Act: Retrieve
        retrieved = await service.get_user(created.id)
        
        # Assert
        assert retrieved.email == user_in.email
        assert retrieved.full_name == user_in.full_name
```

### Test Data Builders

```csharp
// .NET Test Data Builder Pattern
public class UserBuilder
{
    private int _id = 1;
    private string _email = "test@example.com";
    private string _fullName = "Test User";
    private bool _isActive = true;
    
    public UserBuilder WithId(int id)
    {
        _id = id;
        return this;
    }
    
    public UserBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }
    
    public User Build()
    {
        return new User 
        { 
            Id = _id, 
            Email = _email, 
            FullName = _fullName,
            IsActive = _isActive
        };
    }
}

// Usage
var user = new UserBuilder()
    .WithId(999)
    .WithEmail("admin@example.com")
    .Build();
```

### Performance Testing

```python
# pytest-benchmark for performance tests
import pytest

@pytest.mark.asyncio
def test_get_user_performance(benchmark, service, mock_repository):
    """Benchmark user retrieval"""
    mock_repository.get_by_id.return_value = Mock(id=1, email="test@example.com")
    
    async def run():
        return await service.get_user(1)
    
    result = benchmark.pedantic(run, rounds=100)
    assert result.id == 1
```

---

## Test Checklist

For every feature/class:

- [ ] **Happy Path**: Main success scenario
- [ ] **Expected Errors**: All documented exceptions
- [ ] **Boundary Values**: Edge cases (empty, null, large values)
- [ ] **Invalid Input**: Malformed data, wrong types
- [ ] **Concurrency**: Thread safety if applicable
- [ ] **Performance**: Response time SLAs
- [ ] **Integration**: With dependencies/database
- [ ] **Cleanup**: Resources properly disposed
- [ ] **Coverage**: >80% code coverage achieved
- [ ] **Documentation**: Test purpose clear from name/comments

---

## Common Test Patterns

### Mocking Database Calls
```csharp
// Good: Mock at repository level
_mockRepository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), default))
    .ReturnsAsync(testUser);

// Bad: Mocking DbContext directly
// DbContext is too complex to mock effectively
```

### Parameterized Tests
```csharp
[Theory]
[InlineData(0)]
[InlineData(-1)]
[InlineData(int.MaxValue + 1)]
public void TestWithMultipleValues(int value) { }
```

### Matchers in Mocks
```csharp
// Match any value
It.IsAny<string>()

// Match with predicate
It.Is<User>(u => u.Email.Contains("@"))

// Verify called with specific args
_mock.Verify(m => m.Method(It.Is<int>(i => i > 0)))
```

