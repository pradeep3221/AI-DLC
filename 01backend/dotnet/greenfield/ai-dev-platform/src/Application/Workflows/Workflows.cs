using AiDevPlatform.Core.Models;
using AiDevPlatform.Application.Agents;

namespace AiDevPlatform.Application.Workflows;

/// <summary>
/// Workflow orchestrator - coordinates multiple agents
/// This is the Saga pattern orchestration layer
/// </summary>
public interface IWorkflowOrchestrator
{
    Task<WorkflowResult> ExecuteAsync(string workflowName, AiContext context);
}

public class WorkflowOrchestrator : IWorkflowOrchestrator
{
    private readonly Dictionary<string, IWorkflow> _workflows;
    private readonly ILogger<WorkflowOrchestrator> _logger;

    public WorkflowOrchestrator(ILogger<WorkflowOrchestrator> logger)
    {
        _logger = logger;
        _workflows = new Dictionary<string, IWorkflow>();
    }

    public void RegisterWorkflow(string name, IWorkflow workflow)
    {
        _workflows[name] = workflow;
    }

    public async Task<WorkflowResult> ExecuteAsync(string workflowName, AiContext context)
    {
        if (!_workflows.TryGetValue(workflowName, out var workflow))
        {
            throw new InvalidOperationException($"Workflow '{workflowName}' not found");
        }

        _logger.LogInformation("Starting workflow: {WorkflowName}", workflowName);
        return await workflow.ExecuteAsync(context);
    }
}

/// <summary>
/// Base workflow interface
/// </summary>
public interface IWorkflow
{
    string WorkflowName { get; }
    Task<WorkflowResult> ExecuteAsync(AiContext context);
}

/// <summary>
/// Feature Development Workflow
/// User Request → Model → API → Tests → Review → Optimize → Done
/// </summary>
public class FeatureWorkflow : IWorkflow
{
    public string WorkflowName => "FeatureDevelopment";

    private readonly FeatureAgent _agent;
    private readonly IContextEnricher _contextEnricher;
    private readonly ILogger<FeatureWorkflow> _logger;
    private readonly List<Func<string, Task<string>>> _validators;

    public FeatureWorkflow(
        FeatureAgent agent,
        IContextEnricher contextEnricher,
        ILogger<FeatureWorkflow> logger)
    {
        _agent = agent;
        _contextEnricher = contextEnricher;
        _logger = logger;
        _validators = new List<Func<string, Task<string>>>();
    }

    public async Task<WorkflowResult> ExecuteAsync(AiContext context)
    {
        var startTime = DateTime.UtcNow;
        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = startTime
        };

        try
        {
            _logger.LogInformation("Executing Feature Workflow");

            // Enrich context with additional information
            context = await _contextEnricher.EnrichAsync(context);

            // Execute agent
            var stepResult = await _agent.ExecuteAsync(context);
            result.Steps.Add(stepResult);

            if (stepResult.Success)
            {
                result.FinalOutput = stepResult.Output;
                result.IsComplete = true;
                _logger.LogInformation("Feature Workflow completed successfully");
            }
            else
            {
                _logger.LogError("Feature Workflow failed: {Error}", stepResult.Error);
                result.IsComplete = false;
            }

            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Feature Workflow exception");
            result.IsComplete = false;
            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
    }
}

/// <summary>
/// Code Review Workflow
/// Code → Analysis → Security Check → Performance → Report
/// </summary>
public class CodeReviewWorkflow : IWorkflow
{
    public string WorkflowName => "CodeReview";

    private readonly ReviewAgent _agent;
    private readonly IContextEnricher _contextEnricher;
    private readonly ILogger<CodeReviewWorkflow> _logger;

    public CodeReviewWorkflow(
        ReviewAgent agent,
        IContextEnricher contextEnricher,
        ILogger<CodeReviewWorkflow> logger)
    {
        _agent = agent;
        _contextEnricher = contextEnricher;
        _logger = logger;
    }

    public async Task<WorkflowResult> ExecuteAsync(AiContext context)
    {
        var startTime = DateTime.UtcNow;
        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = startTime
        };

        try
        {
            _logger.LogInformation("Executing Code Review Workflow");

            context = await _contextEnricher.EnrichAsync(context);

            var stepResult = await _agent.ExecuteAsync(context);
            result.Steps.Add(stepResult);
            result.FinalOutput = stepResult.Output;
            result.IsComplete = stepResult.Success;

            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Code Review Workflow exception");
            result.IsComplete = false;
            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
    }
}

/// <summary>
/// Debug/Bug Fix Workflow
/// Issue → Diagnosis → Root Cause → Fix → Validation → Tests
/// </summary>
public class DebugWorkflow : IWorkflow
{
    public string WorkflowName => "BugFixing";

    private readonly BugFixAgent _agent;
    private readonly IContextEnricher _contextEnricher;
    private readonly ILogger<DebugWorkflow> _logger;

    public DebugWorkflow(
        BugFixAgent agent,
        IContextEnricher contextEnricher,
        ILogger<DebugWorkflow> logger)
    {
        _agent = agent;
        _contextEnricher = contextEnricher;
        _logger = logger;
    }

    public async Task<WorkflowResult> ExecuteAsync(AiContext context)
    {
        var startTime = DateTime.UtcNow;
        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = startTime
        };

        try
        {
            _logger.LogInformation("Executing Bug Fix Workflow");

            context = await _contextEnricher.EnrichAsync(context);

            var stepResult = await _agent.ExecuteAsync(context);
            result.Steps.Add(stepResult);
            result.FinalOutput = stepResult.Output;
            result.IsComplete = stepResult.Success;

            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bug Fix Workflow exception");
            result.IsComplete = false;
            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
    }
}

/// <summary>
/// DevOps/Migration Workflow
/// Current State → Target State → Plan → Execute → Verify
/// </summary>
public class MigrationWorkflow : IWorkflow
{
    public string WorkflowName => "Migration";

    private readonly MigrationAgent _agent;
    private readonly IContextEnricher _contextEnricher;
    private readonly ILogger<MigrationWorkflow> _logger;

    public MigrationWorkflow(
        MigrationAgent agent,
        IContextEnricher contextEnricher,
        ILogger<MigrationWorkflow> logger)
    {
        _agent = agent;
        _contextEnricher = contextEnricher;
        _logger = logger;
    }

    public async Task<WorkflowResult> ExecuteAsync(AiContext context)
    {
        var startTime = DateTime.UtcNow;
        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = startTime
        };

        try
        {
            _logger.LogInformation("Executing Migration Workflow");

            context = await _contextEnricher.EnrichAsync(context);

            var stepResult = await _agent.ExecuteAsync(context);
            result.Steps.Add(stepResult);
            result.FinalOutput = stepResult.Output;
            result.IsComplete = stepResult.Success;

            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Migration Workflow exception");
            result.IsComplete = false;
            result.TotalExecutionTime = DateTime.UtcNow.Subtract(startTime);
            return result;
        }
    }
}
