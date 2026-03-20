# 🎯 AGENTS & SAGA PATTERN - Complete Guide

## What is Saga Pattern?

Saga = a sequence of operations, each with a compensation (rollback) operation.

Instead of one big transaction, you have:
- **Steps** that execute in order
- **Compensation** logic if anything fails
- **Resilience** through partial success

**For AI**: Perfect for complex workflows where each step calls an LLM.

## Visual: Single Agent as Saga

```
┌──────────────────────────────────────────────────────────┐
│              FEATURE AGENT (Feature Development)         │
└──────────────────────────────────────────────────────────┘

Input: "Create a User management API"
  │
  ▼
┌─────────────────────────────────────┐
│ STEP 1: Generate Entity Model       │
├─────────────────────────────────────┤
│ LLM Prompt: generate-entity.yaml    │
│ Context: Project standards + related│
│ Output: User.cs entity class        │
└──────────┬──────────────────────────┘
           │
           ├─ Success? ─────────┐
           │                    │ YES
           │                    ▼
           │              Continue ─────┐
           │                           │
           │ FAIL                      │
           │  └─→ Compensation        │
           │      └─→ Retry with      │
           │          better context  │
           │                           ▼
                        ┌──────────────────────────────────┐
                        │ STEP 2: Generate API Endpoints   │
                        ├──────────────────────────────────┤
                        │ LLM Prompt: generate-api.yaml    │
                        │ Context: Entity + standards      │
                        │ Output: UserController.cs        │
                        └──────────┬─────────────────────────┘
                                   │
                                   ├─ Success? ─────────┐
                                   │                    │ YES
                                   │                    ▼
                                   │              Continue ────┐
                                   │                          │
                                   │ FAIL → Compensation      │
                                   │                          │
                                   ▼                          ▼
                        ┌──────────────────────────────────┐
                        │ STEP 3: Generate Unit Tests      │
                        ├──────────────────────────────────┤
                        │ LLM Prompt: generate-tests.yaml  │
                        │ Context: Entity + API + standards│
                        │ Output: UserControllerTests.cs   │
                        └──────────┬─────────────────────────┘
                                   │
                                   ├─ Success? ─────────┐
                                   │                    │ YES
                                   │                    ▼
                                   │              Continue ────┐
                                   │                          │
                                   │ FAIL → Compensation      │
                                   │                          │
                                   ▼                          ▼
                        ┌──────────────────────────────────┐
                        │ STEP 4: Code Review              │
                        ├──────────────────────────────────┤
                        │ Check: Security, Performance     │
                        │ Output: Review Report + Fixes    │
                        └──────────┬─────────────────────────┘
                                   │
                                   ├─ Success? ─────────┐
                                   │                    │ YES
                                   │                    ▼
                                   │              Continue ────┐
                                   │                          │
                                   │ FAIL → Ask for fixes     │
                                   │                          │
                                   ▼                          ▼
                        ┌──────────────────────────────────┐
                        │ STEP 5: Optimization             │
                        ├──────────────────────────────────┤
                        │ Performance optimizations        │
                        │ Output: Optimized code ready to  │
                        │         commit                   │
                        └──────────┬─────────────────────────┘
                                   │
                                   ▼
                        ✅ COMPLETE: Ready for commit
```

## Code Implementation: Feature Agent

```csharp
public class FeatureAgent : IAgent
{
    public async Task<StepResult> ExecuteAsync(AiContext context)
    {
        var steps = new List<StepResult>();
        var currentOutput = string.Empty;

        try
        {
            // === STEP 1: Entity ===
            var entityStep = await ExecuteStepAsync(
                context: context,
                promptName: "generate-entity",
                previousOutput: ""
            );
            steps.Add(entityStep);
            
            if (!entityStep.Success)
                throw new Exception("Entity generation failed");
            
            currentOutput = entityStep.Output;
            _logger.LogInformation("✓ Entity generated");

            // === STEP 2: API ===
            var apiStep = await ExecuteStepAsync(
                context: context,
                promptName: "generate-api",
                previousOutput: currentOutput  // ← Pass previous output!
            );
            steps.Add(apiStep);
            
            if (!apiStep.Success)
                throw new Exception("API generation failed");
            
            currentOutput = apiStep.Output;
            _logger.LogInformation("✓ API endpoints generated");

            // === STEP 3: Tests ===
            var testStep = await ExecuteStepAsync(
                context: context,
                promptName: "generate-tests",
                previousOutput: currentOutput  // ← Pass previous output!
            );
            steps.Add(testStep);
            
            if (!testStep.Success)
                throw new Exception("Test generation failed");
            
            currentOutput = testStep.Output;
            _logger.LogInformation("✓ Tests generated");

            // === STEP 4: Review ===
            var reviewStep = await ExecuteStepAsync(
                context: context,
                promptName: "code-review",
                previousOutput: currentOutput
            );
            steps.Add(reviewStep);
            
            if (!reviewStep.Success)
                throw new Exception("Code review failed");
            
            currentOutput = reviewStep.Output;
            _logger.LogInformation("✓ Code reviewed");

            // === STEP 5: Optimization ===
            var optimizeStep = await ExecuteStepAsync(
                context: context,
                promptName: "optimize",
                previousOutput: currentOutput
            );
            steps.Add(optimizeStep);
            
            if (!optimizeStep.Success)
                throw new Exception("Optimization failed");
            
            currentOutput = optimizeStep.Output;
            _logger.LogInformation("✓ Code optimized");

            // ✅ SUCCESS
            return new StepResult
            {
                Success = true,
                Output = currentOutput,
                ExecutionTime = CalculateTotalTime(steps)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Feature Agent workflow failed");
            
            // === COMPENSATION (Saga Rollback) ===
            await CompensateAsync(steps);
            
            return new StepResult
            {
                Success = false,
                Error = ex.Message,
                Output = currentOutput,
                RetryCount = 1
            };
        }
    }

    private async Task<StepResult> ExecuteStepAsync(
        AiContext context,
        string promptName,
        string previousOutput)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Enrich context with previous output
            var enrichedContext = new
            {
                context,
                previousOutput,  // ← Critical for chain-of-thought
                stepNumber = stopwatch.Elapsed
            };

            var result = await _promptExecutor.ExecuteAsync(
                promptName: promptName,
                context: enrichedContext
            );

            stopwatch.Stop();

            return new StepResult
            {
                Success = true,
                Output = result.Content,
                ExecutionTime = stopwatch.Elapsed,
                LlmOutput = result
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Step {Prompt} failed", promptName);

            return new StepResult
            {
                Success = false,
                Error = ex.Message,
                Output = previousOutput,  // ← Return what we had
                ExecutionTime = stopwatch.Elapsed,
                RetryCount = 0
            };
        }
    }

    public async Task<bool> CompensateAsync(List<StepResult> failedSteps)
    {
        var failedStep = failedSteps.FirstOrDefault(s => !s.Success);
        
        if (failedStep == null)
            return true;

        _logger.LogWarning("Compensating for failed step");

        // Strategy 1: Retry with better context
        if (failedStep.RetryCount < 2)
        {
            _logger.LogInformation("Retrying with enhanced context...");
            // Retry logic
            return true;
        }

        // Strategy 2: Partial rollback
        if (failedSteps.Count > 1)
        {
            _logger.LogInformation("Rolling back to previous successful step...");
            // Keep steps up to the failure
            return true;
        }

        // Strategy 3: Give up
        _logger.LogError("Compensation exhausted. Workflow failed.");
        return false;
    }
}
```

## Multi-Agent Orchestration (Saga Orchestration)

```
┌──────────────────────────────────────────────────────────┐
│           ARCHITECTURE AGENT                              │
│  Task: Environment setup, DB design, folder structure   │
└──────────┬───────────────────────────────────────────────┘
           │ Output: Architecture decision
           │
           ▼
┌──────────────────────────────────────────────────────────┐
│           FEATURE AGENT                                   │
│  Task: Generate Entity → API → Tests                    │
│  Context: knows what architect decided ✓                │
└──────────┬───────────────────────────────────────────────┘
           │ Output: Feature code + tests
           │
           ▼
┌──────────────────────────────────────────────────────────┐
│           REVIEW AGENT                                    │
│  Task: Security check, Performance analysis             │
│  Context: knows what developer built ✓                  │
└──────────┬───────────────────────────────────────────────┘
           │ Output: Issues + feedback
           │
           ▼
┌──────────────────────────────────────────────────────────┐
│           DEVOPS AGENT                                    │
│  Task: Docker, K8s, Deployment                          │
│  Context: knows what reviewer approved ✓                │
└──────────────────────────────────────────────────────────┘
           │ Output: Deployment ready
           │
           ▼
        ✅ COMPLETE
```

## Failure Handling Examples

### Example 1: API Generation Fails

```
Step 1: Entity ✓ (Generated User.cs)
   │
   │
   ├─→ Step 2: API ✗ (Failed - "Invalid relationship")
   │           │
   │           └─→ Compensation Logic:
   │               1. Analyze entity for relationship issues
   │               2. Regenerate entity with better description
   │               3. Retry API generation with enhanced context
   │               4. Success! Move to Step 3
   │
   ├─→ Step 3: Tests ✓
   │
   ├─→ Step 4: Review ✓
   │
   └─→ Step 5: Optimize ✓

Result: ✅ COMPLETE (recovered from failure)
```

### Example 2: Tests Generation Fails

```
Step 1: Entity ✓
   │
   ├─→ Step 2: API ✓
   │
   ├─→ Step 3: Tests ✗ (Failed - "Complex async patterns")
   │           │
   │           └─→ Compensation Logic:
   │               1. Extract simpler test patterns from knowledge base
   │               2. Provide more examples in context
   │               3. Retry with focused prompt: "basic async tests only"
   │               4. Partial success - some tests generated
   │               5. Continue workflow
   │
   ├─→ Step 4: Review (marks '% test coverage: incomplete') ✓
   │
   └─→ Step 5: Optimize ✓

Result: ✅ PARTIAL (completed with known limitation)
```

## Compensation Strategies

### Strategy 1: Retry with Enhanced Context
```csharp
if (failed Step.RetryCount < 2)
{
    // Add more examples
    context.Knowledge.SimilarImplementations.AddRange(
        await _vectorDb.SearchAsync(query, similarityThreshold: 0.5)
    );
    
    // Simplify prompt
    prompt = SimplifyPromptAsync(prompt);
    
    // Retry
    return await ExecuteStepAsync(context, prompt);
}
```

### Strategy 2: Partial Rollback
```csharp
if (failedStep.StepNumber > 2)
{
    // Keep output up to step N-1
    var previousStepOutput = steps[failedStep.StepNumber - 2].Output;
    
    // Skip failed step, continue with what we have
    return await ContinueWorkflowAsync(previousStepOutput);
}
```

### Strategy 3: Alternative Path
```csharp
if (failedStep.IsAlternativePathAvailable)
{
    // Take different approach
    switch(failedStep.PromptName)
    {
        case "generate-api":
            // Try GraphQL instead of REST
            return await ExecuteStepAsync(context, "generate-graphql-api");
        
        case "generate-tests":
            // Try property-based testing
            return await ExecuteStepAsync(context, "generate-property-tests");
    }
}
```

## Testing Sagas

```csharp
[TestFixture]
public class FeatureAgentSagaTests
{
    [Test]
    public async Task ExecuteAsync_CompensatesOnStep3Failure()
    {
        // Arrange
        var agent = CreateAgentWithFailingStep(stepNumber: 3);
        var context = CreateTestContext();

        // Act
        var result = await agent.ExecuteAsync(context);

        // Assert
        Assert.That(result.Steps, Has.Count.EqualTo(5));
        Assert.That(result.Steps[2].Success, Is.False);
        Assert.That(result.Steps[3].Success, Is.True); // Compensation worked
    }

    [Test]
    public async Task CompensateAsync_RetriesUpTo2Times()
    {
        var agent = CreateAgent();
        var failedStep = new StepResult { RetryCount = 0 };
        
        var compensated = await agent.CompensateAsync(failedStep);
        
        Assert.That(compensated, Is.True);
        Assert.That(failedStep.RetryCount, Is.EqualTo(1));
    }
}
```

## Key Insights

1. **Sagas != Transactions**: Sagas accept eventual consistency, transactions don't
2. **Compensation is Key**: Every step must have a way to rollback or mitigate
3. **Context Flows**: Each step passes context to next, creating chain-of-thought
4. **Failures are Expected**: LLMs sometimes fail, saga pattern handles it gracefully
5. **Partial Success is OK**: A workflow can complete with some limitations
6. **Metrics Matter**: Track success rate, retry count, total duration per step

## Performance

| Operation | Time | Notes |
|-----------|------|-------|
| Step execution | 3-10s | Depends on LLM |
| Compensation | 2-5s | Faster than full retry |
| Full workflow | 15-50s | 5 steps × 3-10s each |
| With retries | 30-100s | May try multiple times |

## When to Use Saga Pattern

✅ Complex multi-step workflows
✅ Steps that might fail
✅ Steps that can partially fail
✅ Long-running processes
✅ Workflows with decision points

❌ Simple operations (entity generation alone)
❌ Highly transactional needs (use transactions instead)
❌ Real-time strict consistency requirements

**For AI-powered workflows: Saga pattern is ideal.**
