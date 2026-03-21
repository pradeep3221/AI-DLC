namespace PromptEngine.Core;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Yaml.Serialization;
using PromptEngine.Core.Models;

/// <summary>
/// Core prompt engine orchestrator that:
/// 1. Loads prompt YAML definitions
/// 2. Resolves block includes
/// 3. Substitutes template variables
/// 4. Formats for target AI tool
/// </summary>
public class PromptEngine
{
    private readonly string _promptLibraryPath;
    private readonly Dictionary<string, string> _blockCache = [];

    public PromptEngine(string promptLibraryPath)
    {
        _promptLibraryPath = promptLibraryPath ?? throw new ArgumentNullException(nameof(promptLibraryPath));
        
        if (!Directory.Exists(_promptLibraryPath))
            throw new DirectoryNotFoundException($"Prompt library path not found: {_promptLibraryPath}");
    }

    /// <summary>
    /// Load and build a complete prompt from a YAML template file
    /// </summary>
    public async Task<PromptDefinition> LoadPromptAsync(string templatePath)
    {
        var fullPath = Path.Combine(_promptLibraryPath, templatePath);
        
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Prompt template not found: {fullPath}");

        var yaml = await File.ReadAllTextAsync(fullPath);
        var deserializer = new YamlDeserializer();
        
        var prompt = deserializer.Deserialize<PromptDefinition>(yaml)
            ?? throw new InvalidOperationException($"Failed to deserialize prompt: {templatePath}");

        return prompt;
    }

    /// <summary>
    /// Build a complete prompt by:
    /// 1. Resolving all block includes
    /// 2. Substituting variables
    /// 3. Cleaning up formatting
    /// </summary>
    public async Task<ResolvedPrompt> BuildPromptAsync(
        PromptDefinition definition,
        Dictionary<string, string>? variables = null)
    {
        // Step 1: Resolve includes (block files)
        var resolvedTemplate = await ResolveIncludesAsync(definition.Template);

        // Step 2: Substitute variables
        variables ??= [];
        var substitutedContent = SubstituteVariables(resolvedTemplate, variables);

        // Step 3: Clean up formatting
        var finalContent = CleanupFormatting(substitutedContent);

        return new ResolvedPrompt
        {
            Id = definition.Id,
            Content = finalContent,
            Variables = variables,
            Format = definition.OutputFormat
        };
    }

    /// <summary>
    /// Resolve {{include: blocks/name.yaml}} directives by loading and inserting block content
    /// </summary>
    private async Task<string> ResolveIncludesAsync(string template)
    {
        var result = template;
        var includePattern = new Regex(@"\{\{include:\s*([^}]+)\}\}", RegexOptions.IgnoreCase);

        foreach (Match match in includePattern.Matches(template))
        {
            var blockPath = match.Groups[1].Value.Trim();
            var blockContent = await LoadBlockAsync(blockPath);
            result = result.Replace(match.Value, blockContent);
        }

        return result;
    }

    /// <summary>
    /// Load block content with caching for performance
    /// </summary>
    private async Task<string> LoadBlockAsync(string blockPath)
    {
        // Check cache first
        if (_blockCache.TryGetValue(blockPath, out var cached))
            return cached;

        var fullPath = Path.Combine(_promptLibraryPath, blockPath);
        
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Block file not found: {fullPath}");

        var content = await File.ReadAllTextAsync(fullPath);
        
        // Extract YAML content, skip metadata comments at the top
        var lines = content.Split('\n');
        var relevantLines = lines
            .SkipWhile(l => l.StartsWith("#") || string.IsNullOrWhiteSpace(l))
            .ToList();

        var cleanedContent = string.Join('\n', relevantLines).Trim();

        // Cache it
        _blockCache[blockPath] = cleanedContent;

        return cleanedContent;
    }

    /// <summary>
    /// Substitute {{variable}} placeholders with provided values
    /// </summary>
    private string SubstituteVariables(string template, Dictionary<string, string> variables)
    {
        var result = template;
        
        foreach (var variable in variables)
        {
            var placeholder = $"{{{{{variable.Key}}}}}";
            result = result.Replace(placeholder, variable.Value, StringComparison.OrdinalIgnoreCase);
        }

        return result;
    }

    /// <summary>
    /// Clean up formatting: remove extra blank lines, fix indentation
    /// </summary>
    private string CleanupFormatting(string content)
    {
        // Replace multiple blank lines with single blank line
        content = Regex.Replace(content, @"\n\n\n+", "\n\n");
        
        // Trim leading/trailing whitespace
        content = content.Trim();

        return content;
    }

    /// <summary>
    /// Find all available prompts in the library matching search criteria
    /// </summary>
    public async Task<List<PromptDefinition>> SearchPromptsAsync(
        string? searchTerm = null,
        List<string>? tags = null,
        string? language = null)
    {
        var results = new List<PromptDefinition>();
        var searchPath = _promptLibraryPath;

        // Recursively search for all .yaml files
        var ymlFiles = Directory.GetFiles(searchPath, "*.yaml", SearchOption.AllDirectories)
            .Where(f => !f.Contains("blocks", StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var file in ymlFiles)
        {
            try
            {
                var yaml = await File.ReadAllTextAsync(file);
                var deserializer = new YamlDeserializer();
                var prompt = deserializer.Deserialize<PromptDefinition>(yaml);

                if (prompt == null) continue;

                // Apply filters
                if (!string.IsNullOrEmpty(searchTerm) &&
                    !prompt.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) &&
                    !prompt.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (tags?.Any() == true &&
                    !tags.Any(tag => prompt.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)))
                    continue;

                if (!string.IsNullOrEmpty(language) &&
                    !prompt.Tags.Contains(language, StringComparer.OrdinalIgnoreCase))
                    continue;

                results.Add(prompt);
            }
            catch
            {
                // Skip files that can't be parsed
                continue;
            }
        }

        return results;
    }
}
