namespace AiDevPlatform.Infrastructure.LLM;

/// <summary>
/// Configuration for LLM providers (OpenAI, Azure OpenAI, etc.)
/// </summary>
public class LlmConfig
{
    public const string SectionName = "LlmConfig";

    /// <summary>
    /// LLM provider type: "openai", "azure", "ollama", "anthropic"
    /// </summary>
    public string Provider { get; set; } = "openai";

    /// <summary>
    /// API key for the LLM provider
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Model name (gpt-4, gpt-3.5-turbo, gpt-4-turbo, etc.)
    /// </summary>
    public string Model { get; set; } = "gpt-4";

    /// <summary>
    /// Deployment name (Azure only)
    /// </summary>
    public string? DeploymentName { get; set; }

    /// <summary>
    /// Endpoint URL (Azure: https://{resource}.openai.azure.com/)
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// Organization ID (OpenAI only)
    /// </summary>
    public string? OrganizationId { get; set; }

    /// <summary>
    /// API version (Azure only, e.g., "2024-02-15-preview")
    /// </summary>
    public string? ApiVersion { get; set; }

    /// <summary>
    /// Maximum tokens in response
    /// </summary>
    public int MaxTokens { get; set; } = 4000;

    /// <summary>
    /// Temperature for sampling (0-2): lower = deterministic, higher = creative
    /// </summary>
    public double Temperature { get; set; } = 0.7;

    /// <summary>
    /// Top P for nucleus sampling (0-1)
    /// </summary>
    public double TopP { get; set; } = 0.9;

    /// <summary>
    /// Request timeout in seconds
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Retry attempts for failed requests
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Enable request/response caching
    /// </summary>
    public bool EnableCaching { get; set; } = true;

    /// <summary>
    /// Cache duration in seconds (0 = no cache)
    /// </summary>
    public int CacheDurationSeconds { get; set; } = 3600;
}

/// <summary>
/// Result from LLM prompt execution
/// </summary>
public class LlmResponse
{
    public string Content { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int TotalTokens => InputTokens + OutputTokens;
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan Duration { get; set; }
    public bool IsCached { get; set; }
    public List<string> Warnings { get; set; } = new();
}

/// <summary>
/// Prompt execution request
/// </summary>
public class LlmRequest
{
    public string SystemPrompt { get; set; } = string.Empty;
    public string UserPrompt { get; set; } = string.Empty;
    public Dictionary<string, object> Context { get; set; } = new();
    public int? MaxTokens { get; set; }
    public double? Temperature { get; set; }
    public List<string> StopSequences { get; set; } = new();
    public string? CacheKey { get; set; }
}
