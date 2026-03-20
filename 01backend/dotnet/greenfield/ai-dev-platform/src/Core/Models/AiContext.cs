namespace AiDevPlatform.Core.Models;

/// <summary>
/// Represents the complete context passed to AI models
/// This is the MCP (Model Context Protocol) implementation
/// </summary>
public class AiContext
{
    /// <summary>
    /// Static context: coding standards, architecture guidelines
    /// </summary>
    public StandardsContext Standards { get; set; } = new();

    /// <summary>
    /// Dynamic context: current file, related services, dependencies
    /// </summary>
    public CodeContext Code { get; set; } = new();

    /// <summary>
    /// Semantic context: vector search results, similar implementations
    /// </summary>
    public KnowledgeContext Knowledge { get; set; } = new();

    /// <summary>
    /// Memory context: short-term, session, long-term
    /// </summary>
    public MemoryContext Memory { get; set; } = new();

    /// <summary>
    /// User intent and request details
    /// </summary>
    public RequestContext Request { get; set; } = new();
}

/// <summary>
/// Static context layer - coding standards and guidelines
/// </summary>
public class StandardsContext
{
    public string Language { get; set; } = "csharp";
    public string Framework { get; set; } = "dotnet8";
    public string ArchitecturePattern { get; set; } = "CleanArchitecture";
    public List<string> CodingStandards { get; set; } = new();
    public List<string> DesignPatterns { get; set; } = new();
    public Dictionary<string, object> ProjectSettings { get; set; } = new();
}

/// <summary>
/// Dynamic context layer - current code state
/// </summary>
public class CodeContext
{
    public string CurrentFile { get; set; } = string.Empty;
    public string CurrentClass { get; set; } = string.Empty;
    public string CurrentMethod { get; set; } = string.Empty;
    public List<string> RelatedFiles { get; set; } = new();
    public List<string> Dependencies { get; set; } = new();
    public string ProjectStructure { get; set; } = string.Empty;
}

/// <summary>
/// Semantic context layer - RAG results and knowledge base
/// </summary>
public class KnowledgeContext
{
    public List<RelatedImplementation> SimilarImplementations { get; set; } = new();
    public List<string> HistoricalFixes { get; set; } = new();
    public List<string> BestPractices { get; set; } = new();
    public Dictionary<string, string> DocumentationReferences { get; set; } = new();
}

/// <summary>
/// Memory context - short-term, session, and long-term memory
/// </summary>
public class MemoryContext
{
    public string ShortTermMemory { get; set; } = string.Empty;
    public Dictionary<string, string> SessionMemory { get; set; } = new();
    public Dictionary<string, string> LongTermMemory { get; set; } = new();
}

/// <summary>
/// Request context - what the user is asking for
/// </summary>
public class RequestContext
{
    public string UserQuery { get; set; } = string.Empty;
    public string Intent { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public Dictionary<string, string> Parameters { get; set; } = new();
}

/// <summary>
/// Related implementation from knowledge base
/// </summary>
public class RelatedImplementation
{
    public string FilePath { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public double RelevanceScore { get; set; }
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Result from LLM execution
/// </summary>
public class LlmResult
{
    public string Content { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public string Model { get; set; } = string.Empty;
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Agent step execution result
/// </summary>
public class StepResult
{
    public bool Success { get; set; }
    public string Output { get; set; } = string.Empty;
    public string? Error { get; set; }
    public int RetryCount { get; set; }
    public TimeSpan ExecutionTime { get; set; }
    public LlmResult? LlmOutput { get; set; }
}

/// <summary>
/// Workflow execution result with all steps
/// </summary>
public class WorkflowResult
{
    public string WorkflowId { get; set; } = Guid.NewGuid().ToString();
    public string WorkflowName { get; set; } = string.Empty;
    public List<StepResult> Steps { get; set; } = new();
    public bool IsComplete { get; set; }
    public string FinalOutput { get; set; } = string.Empty;
    public TimeSpan TotalExecutionTime { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
}
