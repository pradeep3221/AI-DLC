# Workflow: Test-Driven Development (TDD) Feature

---

**Type**: Development Methodology  
**Duration**: 2-4 hours (per feature)  
**Est. Prompts**: 4-5  
**Output**: Feature with tests written first  
**Best For**: New features, complex logic, high confidence

---

## Overview

Test-Driven Development (TDD) is a methodology where tests are written **before** implementation. This ensures:
- Clear requirements (tests define expected behavior)
- High code coverage (tests guide implementation)
- Better design (tests drive architecture)
- Fewer bugs (problems caught immediately)
- Easier refactoring (tests verify correctness)

### TDD Cycle (Red-Green-Refactor)

```
1. RED: Write failing test
   ├─ Defines expected behavior
   ├─ Test fails (no implementation yet)
   └─ Clear what needs to be built

2. GREEN: Make test pass (minimally)
   ├─ Write minimal code to pass test
   ├─ No optimization yet
   └─ Focus on functionality

3. REFACTOR: Improve code quality
   ├─ Optimize & clean code
   ├─ Tests still pass
   └─ No behavior change
   
   Repeat for each requirement
```

---

## Example: Order Cancellation Feature

### Requirements

```
User Story: Cancel Order
As a Customer
I want to cancel my pending order
So that I can change my mind before payment

Acceptance Criteria:
✅ Can only cancel orders in "Pending" status
✅ Cannot cancel "Processing", "Shipped", "Delivered" orders
✅ Cancellation sets status to "Cancelled"
✅ Inventory is released back to stock
✅ Customer receives confirmation email
✅ Cancellation logged for audit
❌ Cannot cancel orders > 24 hours old (future requirement, skip for now)
❌ Refund processing (future requirement, skip for now)
```

---

## Phase 1: Test Planning (15 minutes)

### Step 1.1: Define Test Cases

**Prompt**: `sdlc/testing/tdd-test-planning`

```
You are planning unit tests for order cancellation feature.

User Story:
{{USER_STORY}}

Acceptance Criteria:
{{ACCEPTANCE_CRITERIA}}

Define test cases covering:

1. Happy Path Tests
   ✅ Cancel pending order → Status becomes "Cancelled"
   ✅ Inventory released → Available quantity increases
   ✅ Email sent → Confirmation received

2. Rejection Tests
   ❌ Cancel processing order → Exception thrown
   ❌ Cancel shipped order → Exception thrown
   ❌ Cancel unknown order → Exception thrown

3. Edge Cases
   ✅ Multiple items in order → All inventory released
   ✅ Concurrent cancellations → Only once succeeds
   ✅ Email service down → Exception, order not cancelled

4. Data Integrity
   ✅ Audit log entry created → With timestamp, user ID
   ✅ Idempotent? (Can call twice safely?) → Define behavior

Generate test specification with:
- Test case descriptions
- Inputs
- Expected outputs
- Assertions to verify
- Edge cases identified
- Mock/stub strategy
```

**Save Output**: `outputs/test-plan.md`

```markdown
# Test Plan: Order Cancellation

## Test Case 1: Cancel Pending Order Successfully
Input: Order with status="Pending"
Expected: Status changed to "Cancelled", inventory released
Assertions:
  - order.Status == "Cancelled"
  - order.CancelledAt is set to current time
  - inventoryService.Release() called once
  - emailService.SendCancellationEmail() called once
  - auditLog.Log() called once

## Test Case 2: Cannot Cancel Processing Order
Input: Order with status="Processing"
Expected: OrderCannotBeCancelled exception thrown
Assertions:
  - Exception type correct
  - Exception message descriptive
  - No changes to order
  - No inventory released
  - No email sent

## Test Case 3: Multiple Items - All Released
Input: Order with 3 different items
Expected: All 3 inventory items released
Assertions:
  - inventoryService.Release() called 3 times
  - Each item ID correct
  - Quantities correct

[More test cases...]
```

---

## Phase 2: Write Tests First (RED) (30 minutes)

### Step 2.1: Implement Test Fixtures

**Prompt**: `languages/dotnet/tdd-test-fixtures-builders`

```
You are creating test fixtures for order cancellation tests.

Platform: .NET with xUnit and Moq
Pattern: Arrange-Act-Assert

Create:

1. Fixtures for test setup
   - Mock IOrderRepository
   - Mock IInventoryService
   - Mock IEmailService
   - Mock IAuditLogger
   - Real OrderService (what we're testing)

2. Test Data Builders
   - OrderBuilder for flexible test data
   - OrderItemBuilder
   - Fluent API for easy configuration
   
   Example:
   var order = new OrderBuilder()
     .WithStatus(OrderStatus.Pending)
     .WithItem(itemId: Guid.NewGuid(), quantity: 2)
     .WithItem(itemId: Guid.NewGuid(), quantity: 1)
     .Build();

3. Mock Setup Helpers
   - Default successful behavior
   - Error scenario setup
   - Verification helpers

Generate code:
- Full fixture class with setup/teardown
- Test builders with fluent API (chainable methods)
- Mock configuration for each test
- Reusable helpers

Use xUnit best practices:
- IAsyncLifetime for async setup
- Readonly fields for dependencies
- Proper disposal of resources
```

**Save Output**: `outputs/OrderCancellationTests.Fixtures.cs`

### Step 2.2: Write Tests (Still RED - All Failing)

**Prompt**: `languages/dotnet/tdd-write-failing-tests`

```
You are writing unit tests that will initially fail (RED phase).

Test Plan:
{{TEST_PLAN}}

Test Fixtures:
{{FIXTURES}}

Write xUnit tests covering all test cases.

IMPORTANT: These tests should FAIL initially because:
- OrderService.CancelOrderAsync() doesn't exist yet
- Or exists but is not implemented
- Or implementation is incomplete

Write complete, well-structured tests:

1. Each test is independent
2. Clear Arrange-Act-Assert
3. Meaningful assertions
4. Descriptive test names
5. Tests for what, not how (behavior, not implementation)

Example test:

[Fact]
public async Task CancelOrderAsync_WithPendingOrder_ChangeStatusToCancelled()
{
    // Arrange
    var orderId = Guid.NewGuid();
    var order = new OrderBuilder()
        .WithId(orderId)
        .WithStatus(OrderStatus.Pending)
        .Build();
    
    _mockOrderRepository
        .Setup(r => r.GetByIdAsync(orderId))
        .ReturnsAsync(order);
    
    // Act
    await _orderService.CancelOrderAsync(orderId);
    
    // Assert
    Assert.Equal(OrderStatus.Cancelled, order.Status);
    Assert.NotNull(order.CancelledAt);
    _mockInventoryService.Verify(
        i => i.ReleaseAsync(It.IsAny<Guid>(), It.IsAny<int>()),
        Times.Once);
    _mockEmailService.Verify(
        e => e.SendCancellationEmailAsync(orderId),
        Times.Once);
}

[Fact]
public async Task CancelOrderAsync_WithProcessingOrder_ThrowsException()
{
    // Arrange
    var order = new OrderBuilder()
        .WithStatus(OrderStatus.Processing)
        .Build();
    
    _mockOrderRepository
        .Setup(r => r.GetByIdAsync(order.Id))
        .ReturnsAsync(order);
    
    // Act & Assert
    var exception = await Assert.ThrowsAsync<OrderCannotBeCancelledException>(
        () => _orderService.CancelOrderAsync(order.Id));
    
    Assert.NotNull(exception);
    _mockInventoryService.Verify(
        i => i.ReleaseAsync(It.IsAny<Guid>(), It.IsAny<int>()),
        Times.Never);
}

[Fact]
public async Task CancelOrderAsync_WithMultipleItems_ReleaseAllInventory()
{
    // Arrange
    var item1Id = Guid.NewGuid();
    var item2Id = Guid.NewGuid();
    var order = new OrderBuilder()
        .WithStatus(OrderStatus.Pending)
        .WithItem(item1Id, 2)
        .WithItem(item2Id, 3)
        .Build();
    
    _mockOrderRepository
        .Setup(r => r.GetByIdAsync(order.Id))
        .ReturnsAsync(order);
    
    // Act
    await _orderService.CancelOrderAsync(order.Id);
    
    // Assert
    _mockInventoryService.Verify(
        i => i.ReleaseAsync(item1Id, 2),
        Times.Once);
    _mockInventoryService.Verify(
        i => i.ReleaseAsync(item2Id, 3),
        Times.Once);
}

Generate complete test file with:
- 8-10 well-written failing tests
- All test cases from test plan covered
- Good naming (should be self-documenting)
- Proper mocking
- Ready to be run (will all fail)
```

**Save Output**: `outputs/OrderCancellationTests.cs` (All tests RED - failing)

### Step 2.3: Run Tests & Verify They Fail

```
Command: dotnet test OrderCancellationTests.cs

Expected Output:
========================================
Test Run Failed
Total: 10, Passed: 0, Failed: 10
========================================

✅ All tests fail (expected, because implementation not done)
✅ Failures are for right reasons:
   - CS1061: 'OrderService' does not contain a definition for 'CancelOrderAsync'
   - Or method exists but throws NotImplementedException
✅ Tests are well-written and clear

Proceed to Phase 3: Implementation
```

---

## Phase 3: Implement to Make Tests Pass (GREEN) (45 minutes)

### Step 3.1: Implement OrderService Method

**Prompt**: `languages/dotnet/tdd-implementation-minimal`

```
You are implementing the order cancellation feature to make tests pass.

Test Requirements:
{{ALL_TESTS}}

Task: Write minimal implementation of CancelOrderAsync

Goals:
✓ Make all tests pass
✓ Fulfill acceptance criteria
✗ Do NOT over-engineer
✗ Keep simple and focused

Implementation should:

1. Check order exists
   throw OrderNotFoundException if not

2. Check status is Pending
   throw OrderCannotBeCancelledException if not

3. Release inventory
   for each OrderItem:
     await _inventoryService.ReleaseAsync(item.InventoryId, item.Quantity)

4. Update order status
   order.Status = OrderStatus.Cancelled
   order.CancelledAt = DateTime.UtcNow

5. Save to database
   await _orderRepository.UpdateAsync(order)

6. Send notification email
   await _emailService.SendCancellationEmailAsync(orderId)

7. Log for audit
   await _auditLogger.LogAsync(new CancellationAuditEntry { ... })

8. Handle errors
   - InventoryService fails? Throw, don't update order
   - EmailService fails? Log error, don't fail cancellation
   - Database fails? TransactionAbortedException

Generate method signature and body:

public async Task CancelOrderAsync(Guid orderId)
{
    // Your implementation here
    // 1. Get order
    // 2. Validate status
    // 3. Release inventory
    // 4. Update status
    // 5. Save
    // 6. Send email
    // 7. Log audit
    // 8. Handle errors appropriately
}

Code should:
- Be clear and readable
- Have XML doc comments
- Handle all error cases
- Use async/await properly
- NO performance optimization yet (that's Phase 4)
- NO fancy patterns yet (KISS principle)
```

**Save Output**: `outputs/OrderService.CancelOrderAsync.cs`

### Example Implementation (to pass tests)

```csharp
public async Task CancelOrderAsync(Guid orderId)
{
    // Get order
    var order = await _orderRepository.GetByIdAsync(orderId)
        ?? throw new OrderNotFoundException($"Order {orderId} not found");
    
    // Validate status
    if (order.Status != OrderStatus.Pending)
    {
        throw new OrderCannotBeCancelledException(
            $"Cannot cancel order in {order.Status} status");
    }
    
    // Release inventory for all items
    foreach (var item in order.Items)
    {
        await _inventoryService.ReleaseAsync(item.InventoryId, item.Quantity);
    }
    
    // Update order
    order.Status = OrderStatus.Cancelled;
    order.CancelledAt = DateTime.UtcNow;
    
    // Save
    await _orderRepository.UpdateAsync(order);
    
    // Send notification email
    try
    {
        await _emailService.SendCancellationEmailAsync(orderId);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to send cancellation email for order {orderId}", orderId);
        // Don't throw - email failure shouldn't fail order cancellation
    }
    
    // Audit log
    await _auditLogger.LogAsync(new CancellationAuditEntry
    {
        OrderId = orderId,
        CancelledAt = DateTime.UtcNow,
        CancelledBy = _currentUser.Id
    });
}
```

### Step 3.2: Run Tests & Verify They Pass

```
Command: dotnet test OrderCancellationTests.cs

Expected Output:
========================================
Test Run Passed
Total: 10, Passed: 10, Failed: 0
========================================

✅ All tests pass
✅ Implementation fulfills requirements
✅ Coverage: 100% of CancelOrderAsync method

Proceed to Phase 4: Refactoring
```

---

## Phase 4: Refactor & Clean Up (30 minutes)

### Step 4.1: Code Review & Refactoring

**Prompt**: `languages/dotnet/tdd-refactoring`

```
You are refactoring code while keeping all tests passing.

Current Implementation:
{{IMPLEMENTATION}}

Tests (All Passing):
{{ALL_TESTS}}

Refactoring Goals:
✓ Keep same behavior (tests must still pass)
✓ Improve code quality
✓ Extract complex logic
✓ Follow SOLID principles
✓ Better error handling
✓ Performance optimization

Refactoring Opportunities:

1. Extract inventory release logic
   Current: Loop in method
   Better: Separate method: ReleaseAllInventoryAsync()

2. Better error handling
   Current: Generic try-catch
   Better: Specific exception handling

3. Constants
   Current: Magic strings
   Better: Named constants or enums

4. Validation
   Current: Inline validation
   Better: Separate Validate method (testable)

5. Immutability
   Current: Order.CancelledAt set inline
   Better: Factory method or builder pattern

Generate refactored code:
- Same behavior
- Better structure
- All tests still pass
- No behavior changes (no new test needed)
- Documentation improved
```

**Save Output**: `outputs/OrderService.CancelOrderAsync.Refactored.cs`

### Example Refactored Implementation

```csharp
public async Task CancelOrderAsync(Guid orderId)
{
    var order = await GetAndValidateOrderForCancellation(orderId);
    
    await ReleaseOrderInventory(order);
    UpdateOrderStatus(order);
    await SaveCancellation(order);
    await NotifyCustomer(order).ConfigureAwait(false); // Fire and forget
    await AuditCancellation(order);
}

private async Task<Order> GetAndValidateOrderForCancellation(Guid orderId)
{
    var order = await _orderRepository.GetByIdAsync(orderId)
        ?? throw new OrderNotFoundException(orderId);
    
    ValidateOrderIsCancellable(order);
    return order;
}

private static void ValidateOrderIsCancellable(Order order)
{
    if (order.Status != OrderStatus.Pending)
    {
        throw new OrderCannotBeCancelledException(order.Status);
    }
}

private async Task ReleaseOrderInventory(Order order)
{
    foreach (var item in order.Items)
    {
        await _inventoryService.ReleaseAsync(item.InventoryId, item.Quantity);
    }
}

private static void UpdateOrderStatus(Order order)
{
    order.Status = OrderStatus.Cancelled;
    order.CancelledAt = DateTime.UtcNow;
}

private async Task SaveCancellation(Order order)
{
    await _orderRepository.UpdateAsync(order);
}

private async Task NotifyCustomer(Order order)
{
    try
    {
        await _emailService.SendCancellationEmailAsync(order.Id);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to send cancellation email for order {orderId}", order.Id);
    }
}

private async Task AuditCancellation(Order order)
{
    await _auditLogger.LogAsync(new CancellationAuditEntry
    {
        OrderId = order.Id,
        CancelledAt = order.CancelledAt,
        CancelledBy = _currentUser.Id
    });
}
```

### Step 4.2: Run Tests Again

```
Command: dotnet test OrderCancellationTests.cs

Expected Output:
========================================
Test Run Passed
Total: 10, Passed: 10, Failed: 0
========================================

✅ All tests still pass (no behavior changed)
✅ Code quality improved (better structure)
✅ Maintainability improved (readable, testable)

Proceed to Phase 5: Integration
```

---

## Phase 5: Integration Testing (30 minutes)

### Step 5.1: Write Integration Tests

**Prompt**: `sdlc/testing/tdd-integration-tests`

```
You are writing integration tests for order cancellation feature.

Unit tests: ✅ All passing
Implementation: ✅ Complete and refactored

Now test the full stack:
- Real database (in-memory for tests)
- Real email service mock
- Real repository
- Real service

Create integration test suite that:

1. Uses WebApplicationFactory or test database
2. Tests end-to-end flow
3. Verifies database changes persisted
4. Verifies email sent
5. Verifies error cases

Example:

[Fact]
public async Task CancelOrder_Integration_UpdatesDatabaseAndSendsEmail()
{
    // Arrange
    using var factory = new OrderServiceWebApplicationFactory();
    using var client = factory.CreateClient();
    
    var order = await CreateTestOrder(factory);
    var request = new { orderId = order.Id };
    
    // Act
    var response = await client.PostAsJsonAsync(
        $"/api/v1/orders/{order.Id}/cancel", 
        request);
    
    // Assert
    Assert.True(response.IsSuccessStatusCode);
    
    // Verify database was updated
    var updatedOrder = await factory.GetOrderFromDatabase(order.Id);
    Assert.Equal(OrderStatus.Cancelled, updatedOrder.Status);
    Assert.NotNull(updatedOrder.CancelledAt);
    
    // Verify inventory was released
    var inventory = await factory.GetInventory();
    Assert.Greater(inventory[item1Id].Available, 0);
    
    // Verify email was sent
    var emailService = factory.GetEmailServiceMock();
    emailService.Verify(
        e => e.SendCancellationEmailAsync(order.Id),
        Times.Once);
}

Generate:
- Full integration test file
- 3-5 integration test cases
- WebApplicationFactory setup
- Database seeding helpers
- Error scenario testing
```

**Save Output**: `outputs/OrderCancellationIntegrationTests.cs`

### Step 5.2: Run All Tests

```
Command: dotnet test --logger:"console;verbosity=detailed"

Expected Output:
========================================
Test Run Passed
Unit Tests:   10 passed in 150ms
Integration Tests: 5 passed in 2.3s
Total:        15 Passed, 0 Failed
========================================

✅ All tests green
✅ Unit & integration coverage
✅ Feature ready for code review
```

---

## Summary

### What You Just Did (TDD Cycle)

**Phase 1: Plan (15 min)**
- ✅ Defined test cases from requirements
- ✅ Identified edge cases and error scenarios

**Phase 2: RED (30 min)**
- ✅ Wrote 10 failing tests
- ✅ Tests document expected behavior
- ✅ Clear requirements for implementation

**Phase 3: GREEN (45 min)**
- ✅ Implemented minimal solution
- ✅ All 10 tests pass
- ✅ Feature works correctly

**Phase 4: REFACTOR (30 min)**
- ✅ Improved code quality
- ✅ Tests still pass
- ✅ Better maintainability

**Phase 5: INTEGRATE (30 min)**
- ✅ Added integration tests
- ✅ Verified end-to-end flow
- ✅ Feature production-ready

### Results

**Code Quality**
- 100% test coverage for feature
- Clear, testable implementation
- Well-documented behavior

**Confidence**
- Tests prove correctness
- Refactoring safe (tests verify)
- Ready for production

**Maintainability**
- Tests document requirements
- Future changes verified by tests
- Regression prevented automatically

**Time Investment**
- 2.5 hours development
- 15 hours saved debugging (estimate)
- Faster feature delivery overall

---

## Benefits of TDD

| Aspect | Traditional | TDD |
|--------|-----------|-----|
| **Test Coverage** | 40-60% | 90-100% |
| **Bugs Found** | Late (production) | Early (development) |
| **Refactoring** | Risky (no tests) | Safe (tests verify) |
| **Documentation** | Outdated | Current (tests show behavior) |
| **Design** | Tangled | Clear (tests drive it) |
| **Debugging** | Hours | Minutes |

---

## When to Use TDD

✅ **Use TDD for:**
- New features with clear requirements
- Complex business logic
- Critical components (payments, auth)
- Long-term projects (many changes)
- Team wants high quality

❌ **Skip TDD for:**
- Prototypes (just explore)
- UI-heavy features (hard to test)
- One-off scripts
- Learning new technology

---

## Tips for Success

1. **Write tests first** (before code)
   - Forces clear thinking about requirements
   - Drives better design

2. **Keep tests simple**
   - One assertion per test (ideally)
   - Clear test names
   - Independent tests

3. **Run tests frequently**
   - After each test written
   - After each implementation
   - After refactoring

4. **Use test-driven workflow**
   - RED → GREEN → REFACTOR cycle
   - Don't skip any phase

5. **Maintain test suite**
   - Fix failing tests immediately
   - Delete obsolete tests
   - Keep tests relevant

---

## Workflow Complete

You've built a feature using TDD with:
- ✅ 10 unit tests (100% coverage)
- ✅ 5 integration tests (end-to-end validation)
- ✅ Clean, refactored code
- ✅ Documentation via tests
- ✅ High confidence in correctness
- ✅ Production-ready feature

Ready to merge and deploy!

---

**Questions?** Reference [sdlc/testing/](../../sdlc/testing/) for more test-related prompts.
