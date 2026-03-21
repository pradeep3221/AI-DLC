namespace PromptEngine.Core.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// Represents a prompt definition with metadata for execution
/// </summary>
public class PromptDefinition
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0.0";

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    [JsonPropertyName("parameters")]
    public List<PromptParameter> Parameters { get; set; } = [];

    [JsonPropertyName("includes")]
    public List<string> Includes { get; set; } = [];

    [JsonPropertyName("template")]
    public string Template { get; set; } = string.Empty;

    [JsonPropertyName("output_format")]
    public string OutputFormat { get; set; } = "markdown"; // markdown, json, xml
}

/// <summary>
/// Represents a parameter that can be substituted in a prompt template
/// </summary>
public class PromptParameter
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "string"; // string, integer, boolean, array

    [JsonPropertyName("required")]
    public bool Required { get; set; }

    [JsonPropertyName("default")]
    public object? Default { get; set; }

    [JsonPropertyName("options")]
    public List<string>? Options { get; set; } // For enum-like parameters
}

/// <summary>
/// Represents the execution result of a prompt
/// </summary>
public class PromptResult
{
    public bool Success { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Error { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = [];
    public long ExecutionTimeMs { get; set; }
    public string AiTool { get; set; } = string.Empty; // gpt-4, claude-3, copilot, cursor
}

/// <summary>
/// Represents the resolved prompt ready for AI tool execution
/// </summary>
public class ResolvedPrompt
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Dictionary<string, string> Variables { get; set; } = [];
    public string Format { get; set; } = "markdown";
}
