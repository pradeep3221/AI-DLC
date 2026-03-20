using AiDevPlatform.Core.Models;

namespace AiDevPlatform.Application.Agents;

/// <summary>
/// Base agent interface - Saga pattern style orchestration
/// Each agent is a step in a larger workflow
/// </summary>
public interface IAgent
{
    string AgentName { get; }
    List<string> Capabilities { get; }

    /// <summary>
    /// Execute the agent's workflow
    /// </summary>
    Task<StepResult> ExecuteAsync(AiContext context);

    /// <summary>
    /// Compensation logic for rollback (Saga pattern)
    /// </summary>
    Task<bool> CompensateAsync(StepResult failedStep);
}

/// <summary>
/// Feature Development Agent
/// Orchestrates: Entity → API → Tests → Review → Optimization
/// </summary>
public class FeatureAgent : IAgent
{
    public string AgentName => "FeatureAgent";
    public List<string> Capabilities => new()
    {
        "GenerateEntity",
        "GenerateAPI",
        "GenerateTests",
        "CodeReview",
        "Optimization"
    };

    private readonly IPromptExecutor _promptExecutor;
    private readonly IContextBuilder _contextBuilder;
    private readonly ILogger<FeatureAgent> _logger;

    public FeatureAgent(
        IPromptExecutor promptExecutor,
        IContextBuilder contextBuilder,
        ILogger<FeatureAgent> logger)
    {
        _promptExecutor = promptExecutor;
        _contextBuilder = contextBuilder;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AiContext context)
    {
        _logger.LogInformation("Starting Feature Agent for query: {Query}", context.Request.UserQuery);

        var steps = new List<StepResult>();
        var currentOutput = string.Empty;

        try
        {
            // Step 1: Generate Entity Model
            _logger.LogInformation("Step 1: Generating Entity Model");
            var entityStep = await ExecuteStepAsync(context, "generate-entity", currentOutput);
            steps.Add(entityStep);
            if (!entityStep.Success) throw new Exception("Entity generation failed");
            currentOutput = entityStep.Output;

            // Step 2: Generate API Endpoints
            _logger.LogInformation("Step 2: Generating API Endpoints");
            var apiStep = await ExecuteStepAsync(context, "generate-api", currentOutput);
            steps.Add(apiStep);
            if (!apiStep.Success) throw new Exception("API generation failed");
            currentOutput = apiStep.Output;

            // Step 3: Generate Tests
            _logger.LogInformation("Step 3: Generating Tests");
            var testStep = await ExecuteStepAsync(context, "generate-tests", currentOutput);
            steps.Add(testStep);
            if (!testStep.Success) throw new Exception("Test generation failed");
            currentOutput = testStep.Output;

            // Step 4: Code Review
            _logger.LogInformation("Step 4: Performing Code Review");
            var reviewStep = await ExecuteStepAsync(context, "code-review", currentOutput);
            steps.Add(reviewStep);
            if (!reviewStep.Success) throw new Exception("Code review failed");
            currentOutput = reviewStep.Output;

            // Step 5: Optimization
            _logger.LogInformation("Step 5: Optimizing Code");
            var optimizeStep = await ExecuteStepAsync(context, "optimize", currentOutput);
            steps.Add(optimizeStep);
            if (!optimizeStep.Success) throw new Exception("Optimization failed");
            currentOutput = optimizeStep.Output;

            return new StepResult
            {
                Success = true,
                Output = currentOutput,
                ExecutionTime = TimeSpan.Zero
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Feature Agent failed");
            
            // Compensation logic (Saga rollback)
            await CompensateAsync(steps.LastOrDefault(s => !s.Success) ?? new StepResult());

            return new StepResult
            {
                Success = false,
                Error = ex.Message,
                Output = currentOutput,
                RetryCount = 1
            };
        }
    }

    private async Task<StepResult> ExecuteStepAsync(AiContext context, string prompt, string previousOutput)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var enrichedContext = new { context, previousOutput };
            var result = await _promptExecutor.ExecuteAsync(
                promptName: prompt,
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
            _logger.LogError(ex, "Step {Prompt} failed", prompt);

            return new StepResult
            {
                Success = false,
                Error = ex.Message,
                ExecutionTime = stopwatch.Elapsed,
                RetryCount = 0
            };
        }
    }

    public async Task<bool> CompensateAsync(StepResult failedStep)
    {
        _logger.LogWarning("Compensating for failed step: {Error}", failedStep.Error);

        // Compensation logic: retry with better context or partial rollback
        if (failedStep.RetryCount < 3)
        {
            _logger.LogInformation("Retrying with enhanced context...");
            failedStep.RetryCount++;
            return true;
        }

        _logger.LogError("Compensation exhausted, rolling back workflow");
        return false;
    }
}

/// <summary>
/// Code Review Agent
/// Analyzes code for correctness, performance, security
/// </summary>
public class ReviewAgent : IAgent
{
    public string AgentName => "ReviewAgent";
    public List<string> Capabilities => new()
    {
        "SecurityAnalysis",
        "PerformanceAnalysis",
        "CodeQualityCheck",
        "BestPracticesReview"
    };

    private readonly IPromptExecutor _promptExecutor;
    private readonly ILogger<ReviewAgent> _logger;

    public ReviewAgent(IPromptExecutor promptExecutor, ILogger<ReviewAgent> logger)
    {
        _promptExecutor = promptExecutor;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AiContext context)
    {
        _logger.LogInformation("Starting Code Review Agent");

        try
        {
            var result = await _promptExecutor.ExecuteAsync(
                promptName: "code-review-comprehensive",
                context: context
            );

            return new StepResult
            {
                Success = true,
                Output = result.Content,
                LlmOutput = result
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Review Agent failed");
            return new StepResult { Success = false, Error = ex.Message };
        }
    }

    public async Task<bool> CompensateAsync(StepResult failedStep)
    {
        _logger.LogWarning("Compensating review step");

        // Review compensation: fallback to basic checks
        return await Task.FromResult(true);
    }
}

/// <summary>
/// Bug Fix Agent
/// Diagnoses and fixes issues in code
/// </summary>
public class BugFixAgent : IAgent
{
    public string AgentName => "BugFixAgent";
    public List<string> Capabilities => new()
    {
        "DiagnoseBug",
        "AnalyzeLogsErrorStack",
        "ProposeFixWithTests",
        "ValidateFix"
    };

    private readonly IPromptExecutor _promptExecutor;
    private readonly ILogger<BugFixAgent> _logger;

    public BugFixAgent(IPromptExecutor promptExecutor, ILogger<BugFixAgent> logger)
    {
        _promptExecutor = promptExecutor;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AiContext context)
    {
        _logger.LogInformation("Starting Bug Fix Agent");

        try
        {
            var result = await _promptExecutor.ExecuteAsync(
                promptName: "diagnose-and-fix",
                context: context
            );

            return new StepResult
            {
                Success = true,
                Output = result.Content,
                LlmOutput = result
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bug Fix Agent failed");
            return new StepResult { Success = false, Error = ex.Message };
        }
    }

    public async Task<bool> CompensateAsync(StepResult failedStep)
    {
        _logger.LogWarning("Re-diagnosing issue with additional context");
        return await Task.FromResult(true);
    }
}

/// <summary>
/// DevOps/Migration Agent
/// Handles deployment, infrastructure, migrations
/// </summary>
public class MigrationAgent : IAgent
{
    public string AgentName => "MigrationAgent";
    public List<string> Capabilities => new()
    {
        "GenerateDockerfile",
        "GenerateKubernetesConfig",
        "MigrationPlan",
        "InfrastructureAsCode"
    };

    private readonly IPromptExecutor _promptExecutor;
    private readonly ILogger<MigrationAgent> _logger;

    public MigrationAgent(IPromptExecutor promptExecutor, ILogger<MigrationAgent> logger)
    {
        _promptExecutor = promptExecutor;
        _logger = logger;
    }

    public async Task<StepResult> ExecuteAsync(AiContext context)
    {
        _logger.LogInformation("Starting Migration Agent");

        try
        {
            var result = await _promptExecutor.ExecuteAsync(
                promptName: "migration-plan",
                context: context
            );

            return new StepResult
            {
                Success = true,
                Output = result.Content,
                LlmOutput = result
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Migration Agent failed");
            return new StepResult { Success = false, Error = ex.Message };
        }
    }

    public async Task<bool> CompensateAsync(StepResult failedStep)
    {
        _logger.LogWarning("Adjusting migration strategy");
        return await Task.FromResult(true);
    }
}

/// <summary>
/// Prompt executor - runs prompts with context
/// </summary>
public interface IPromptExecutor
{
    Task<LlmResult> ExecuteAsync(string promptName, object context);
}
