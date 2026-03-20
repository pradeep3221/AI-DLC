using AiDevPlatform.Core.Models;
using AiDevPlatform.Application.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AiDevPlatform.Api.Controllers;

/// <summary>
/// API entry points for AI workflows
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly IWorkflowOrchestrator _orchest orchestrator;
    private readonly IContextBuilder _contextBuilder;
    private readonly ILogger<AgentController> _logger;

    public AgentController(
        IWorkflowOrchestrator orchestrator,
        IContextBuilder contextBuilder,
        ILogger<AgentController> logger)
    {
        _orchestrator = orchestrator;
        _contextBuilder = contextBuilder;
        _logger = logger;
    }

    /// <summary>
    /// Generate a new feature
    /// </summary>
    [HttpPost("feature/generate")]
    public async Task<ActionResult<WorkflowResult>> GenerateFeature([FromBody] FeatureRequest request)
    {
        try
        {
            _logger.LogInformation("Feature generation request: {Feature}", request.Description);

            // Build context from request
            var context = await _contextBuilder.BuildAsync(request.Description, request.CurrentFile);

            // Execute feature workflow
            var result = await _orchestrator.ExecuteAsync("FeatureDevelopment", context);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Feature generation failed");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Review code
    /// </summary>
    [HttpPost("review")]
    public async Task<ActionResult<WorkflowResult>> ReviewCode([FromBody] ReviewRequest request)
    {
        try
        {
            _logger.LogInformation("Code review request for: {File}", request.FilePath);

            var context = await _contextBuilder.BuildAsync("Review this code for quality and security", request.FilePath);
            var result = await _orchestrator.ExecuteAsync("CodeReview", context);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Code review failed");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Debug and fix issues
    /// </summary>
    [HttpPost("debug")]
    public async Task<ActionResult<WorkflowResult>> DebugIssue([FromBody] DebugRequest request)
    {
        try
        {
            _logger.LogInformation("Debug request: {Issue}", request.IssueDescription);

            var context = await _contextBuilder.BuildAsync(request.IssueDescription, request.LogFile);
            var result = await _orchestrator.ExecuteAsync("BugFixing", context);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Debug operation failed");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Migration/DevOps operations
    /// </summary>
    [HttpPost("migrate")]
    public async Task<ActionResult<WorkflowResult>> Migrate([FromBody] MigrationRequest request)
    {
        try
        {
            _logger.LogInformation("Migration request: {Plan}", request.Description);

            var context = await _contextBuilder.BuildAsync(request.Description);
            var result = await _orchestrator.ExecuteAsync("Migration", context);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Migration failed");
            return BadRequest(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Prompt management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PromptController : ControllerBase
{
    private readonly IPromptRepository _promptRepository;
    private readonly IPromptValidator _promptValidator;
    private readonly ILogger<PromptController> _logger;

    public PromptController(
        IPromptRepository promptRepository,
        IPromptValidator promptValidator,
        ILogger<PromptController> logger)
    {
        _promptRepository = promptRepository;
        _promptValidator = promptValidator;
        _logger = logger;
    }

    [HttpGet("{name}")]
    public async Task<ActionResult<PromptTemplate>> GetPrompt(string name)
    {
        var prompt = await _promptRepository.GetAsync(name);
        if (prompt == null)
            return NotFound();

        return Ok(prompt);
    }

    [HttpPost]
    public async Task<ActionResult> CreatePrompt([FromBody] PromptTemplate prompt)
    {
        var validation = await _promptValidator.ValidateAsync(prompt);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        await _promptRepository.SaveAsync(prompt);
        return Created($"/api/prompt/{prompt.Name}", prompt);
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<PromptTemplate>>> ListPrompts()
    {
        var prompts = await _promptRepository.ListAsync();
        return Ok(prompts);
    }
}

/// <summary>
/// Context and knowledge base endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContextController : ControllerBase
{
    private readonly IContextBuilder _contextBuilder;
    private readonly IContextEnricher _contextEnricher;
    private readonly ILogger<ContextController> _logger;

    public ContextController(
        IContextBuilder contextBuilder,
        IContextEnricher contextEnricher,
        ILogger<ContextController> logger)
    {
        _contextBuilder = contextBuilder;
        _contextEnricher = contextEnricher;
        _logger = logger;
    }

    [HttpPost("build")]
    public async Task<ActionResult<AiContext>> BuildContext([FromBody] ContextRequest request)
    {
        var context = await _contextBuilder.BuildAsync(request.Query, request.CurrentFile);
        var enrichedContext = await _contextEnricher.EnrichAsync(context);
        return Ok(enrichedContext);
    }

    [HttpPost("enrich")]
    public async Task<ActionResult<AiContext>> EnrichContext([FromBody] AiContext context)
    {
        var enriched = await _contextEnricher.EnrichAsync(context);
        return Ok(enriched);
    }
}

// Request/Response DTOs

public class FeatureRequest
{
    public string Description { get; set; } = string.Empty;
    public string? CurrentFile { get; set; }
}

public class ReviewRequest
{
    public string FilePath { get; set; } = string.Empty;
    public string? Code { get; set; }
}

public class DebugRequest
{
    public string IssueDescription { get; set; } = string.Empty;
    public string? LogFile { get; set; }
    public string? ErrorStack { get; set; }
}

public class MigrationRequest
{
    public string Description { get; set; } = string.Empty;
    public string SourceTechnology { get; set; } = string.Empty;
    public string TargetTechnology { get; set; } = string.Empty;
}

public class ContextRequest
{
    public string Query { get; set; } = string.Empty;
    public string? CurrentFile { get; set; }
}

public class PromptTemplate
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public List<string> Variables { get; set; } = new();
    public Dictionary<string, string> Metadata { get; set; } = new();
}

// Supporting interfaces

public interface IPromptRepository
{
    Task<PromptTemplate?> GetAsync(string name);
    Task SaveAsync(PromptTemplate prompt);
    Task<List<PromptTemplate>> ListAsync();
}

public interface IPromptValidator
{
    Task<ValidationResult> ValidateAsync(PromptTemplate prompt);
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}

public interface IContextEnricher
{
    Task<AiContext> EnrichAsync(AiContext context);
}
