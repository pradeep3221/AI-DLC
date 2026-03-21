namespace PromptEngine.Adapters;

using System;
using System.Collections.Generic;
using PromptEngine.Core.Models;

/// <summary>
/// Abstract base class for AI tool-specific adapters
/// Transforms a resolved prompt into the format expected by each AI platform
/// </summary>
public abstract class AiToolAdapter
{
    public abstract string ToolName { get; }
    public abstract int MaxTokens { get; }
    public abstract int ContextWindow { get; }

    /// <summary>
    /// Format the prompt for this specific AI tool
    /// </summary>
    public abstract string FormatPrompt(ResolvedPrompt prompt);

    /// <summary>
    /// Truncate prompt if it exceeds tool's context window
    /// </summary>
    protected string TruncateIfNeeded(string content)
    {
        var maxChars = ContextWindow * 4; // Rough estimate: 1 token ≈ 4 characters
        
        if (content.Length > maxChars)
        {
            var truncated = content[..maxChars];
            return truncated + "\n\n[... content truncated due to context window limit ...]";
        }

        return content;
    }
}

/// <summary>
/// Adapter for GPT-4 (OpenAI)
/// Uses JSON mode for structured outputs
/// </summary>
public class Gpt4Adapter : AiToolAdapter
{
    public override string ToolName => "gpt-4";
    public override int MaxTokens => 4096;
    public override int ContextWindow => 128000;

    public override string FormatPrompt(ResolvedPrompt prompt)
    {
        return prompt.Format.ToLower() switch
        {
            "json" => FormatAsJson(prompt.Content),
            "xml" => FormatAsXml(prompt.Content),
            _ => TruncateIfNeeded(prompt.Content)
        };
    }

    private string FormatAsJson(string content)
    {
        return content + "\n\nRespond in valid JSON format with proper structure and escaping.";
    }

    private string FormatAsXml(string content)
    {
        return content + "\n\nWrap your response in <response> tags with appropriate XML structure.";
    }
}

/// <summary>
/// Adapter for Claude 3 (Anthropic)
/// Uses XML tags for clarity and structure
/// </summary>
public class Claude3Adapter : AiToolAdapter
{
    public override string ToolName => "claude-3";
    public override int MaxTokens => 4096;
    public override int ContextWindow => 200000;

    public override string FormatPrompt(ResolvedPrompt prompt)
    {
        var formatted = prompt.Format.ToLower() switch
        {
            "json" => prompt.Content + "\n\nRespond with valid JSON inside <response_json> tags.",
            "xml" => prompt.Content + "\n\nRespond with XML inside <response_xml> tags.",
            _ => prompt.Content
        };

        return TruncateIfNeeded(formatted);
    }
}

/// <summary>
/// Adapter for GitHub Copilot
/// Optimized for VS Code integration with shorter context
/// </summary>
public class CopilotAdapter : AiToolAdapter
{
    public override string ToolName => "copilot";
    public override int MaxTokens => 2048;
    public override int ContextWindow => 8000; // Limited in VS Code context

    public override string FormatPrompt(ResolvedPrompt prompt)
    {
        // Copilot works best with shorter, focused prompts
        var truncated = TruncateIfNeeded(prompt.Content);
        
        // Add Copilot-specific formatting hints
        return truncated + "\n\n// TODO: Implement based on the above requirements";
    }
}

/// <summary>
/// Adapter for Cursor AI
/// Similar to Copilot but with composer mode support
/// </summary>
public class CursorAdapter : AiToolAdapter
{
    public override string ToolName => "cursor";
    public override int MaxTokens => 4096;
    public override int ContextWindow => 16000;

    public override string FormatPrompt(ResolvedPrompt prompt)
    {
        return TruncateIfNeeded(prompt.Content);
    }
}

/// <summary>
/// Factory for creating tool-specific adapters
/// </summary>
public class AiToolAdapterFactory
{
    private static readonly Dictionary<string, AiToolAdapter> Adapters = new(StringComparer.OrdinalIgnoreCase)
    {
        { "gpt-4", new Gpt4Adapter() },
        { "gpt-4-turbo", new Gpt4Adapter() },
        { "claude-3", new Claude3Adapter() },
        { "claude-3-5-sonnet", new Claude3Adapter() },
        { "copilot", new CopilotAdapter() },
        { "cursor", new CursorAdapter() }
    };

    public static AiToolAdapter GetAdapter(string toolName)
    {
        return Adapters.TryGetValue(toolName, out var adapter)
            ? adapter
            : throw new ArgumentException($"Unknown AI tool: {toolName}. Supported tools: {string.Join(", ", Adapters.Keys)}");
    }

    public static List<string> GetSupportedTools() => new(Adapters.Keys);
}
