namespace PromptEngine.CLI;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PromptEngine.Adapters;
using PromptEngine.Core;

/// <summary>
/// Command-line interface for the Prompt Engine
/// Usage: dotnet run -- --template sdlc/development/code-generation-dotnet.yaml --tool gpt-4 --param language=csharp
/// </summary>
public class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            var options = ParseArguments(args);

            if (options.ShowHelp)
            {
                PrintHelp();
                return;
            }

            if (options.ListTools)
            {
                PrintAvailableTools();
                return;
            }

            // Initialize the engine
            var libraryPath = Path.Combine(Directory.GetCurrentDirectory(), "prompt-library");
            if (!Directory.Exists(libraryPath))
                throw new DirectoryNotFoundException($"Prompt library not found at: {libraryPath}");

            var engine = new PromptEngine(libraryPath);

            // Load the prompt template
            Console.WriteLine($"Loading prompt: {options.TemplatePath}");
            var definition = await engine.LoadPromptAsync(options.TemplatePath);
            
            Console.WriteLine($"✓ Loaded: {definition.Name} (v{definition.Version})");
            Console.WriteLine($"  Description: {definition.Description}");

            // Build the complete prompt
            Console.WriteLine($"\nBuilding prompt with {options.Variables.Count} variables...");
            var resolved = await engine.BuildPromptAsync(definition, options.Variables);
            
            Console.WriteLine($"✓ Prompt built ({resolved.Content.Length} characters)");

            // Format for target AI tool
            Console.WriteLine($"\nFormatting for {options.AiTool}...");
            var adapter = AiToolAdapterFactory.GetAdapter(options.AiTool);
            var formattedPrompt = adapter.FormatPrompt(resolved);
            
            Console.WriteLine($"✓ Formatted for {adapter.ToolName}");
            Console.WriteLine($"  Context window: {adapter.ContextWindow:N0} tokens");
            Console.WriteLine($"  Estimated tokens: {(formattedPrompt.Length / 4):N0}");

            // Output the final prompt
            if (options.OutputFile != null)
            {
                await File.WriteAllTextAsync(options.OutputFile, formattedPrompt);
                Console.WriteLine($"\n✓ Prompt written to: {options.OutputFile}");
            }
            else
            {
                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("FINAL PROMPT:");
                Console.WriteLine(new string('=', 80));
                Console.WriteLine(formattedPrompt);
                Console.WriteLine(new string('=', 80));
            }

            // Optional: Search for similar prompts
            if (options.Search != null)
            {
                Console.WriteLine($"\nSearching for prompts matching '{options.Search}'...");
                var results = await engine.SearchPromptsAsync(options.Search, null, null);
                
                if (results.Any())
                {
                    Console.WriteLine($"Found {results.Count} matching prompts:");
                    foreach (var prompt in results.Take(5))
                    {
                        Console.WriteLine($"  - {prompt.Name} (tags: {string.Join(", ", prompt.Tags)})");
                    }
                }
                else
                {
                    Console.WriteLine("No matches found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"❌ Error: {ex.Message}");
            if (!string.IsNullOrEmpty(ex.InnerException?.Message))
                Console.Error.WriteLine($"   Details: {ex.InnerException.Message}");
            Environment.Exit(1);
        }
    }

    private static void PrintHelp()
    {
        Console.WriteLine(@"
Prompt Engine CLI - AI Prompt Builder and Executor
Version 1.0.0

USAGE:
  dotnet run -- [OPTIONS]

OPTIONS:
  --template <path>          Path to prompt template (required)
                             Example: sdlc/development/code-generation-dotnet.yaml
  
  --tool <tool>              Target AI tool (default: gpt-4)
                             Options: gpt-4, claude-3, copilot, cursor
  
  --param <key=value>        Template variable (repeatable)
                             Example: --param language=csharp --param framework=aspnetcore
  
  --output <file>            Write prompt to file instead of stdout
  
  --list-tools               Show available AI tools
  
  --search <term>            Search for prompts matching term
  
  --help                     Show this help message

EXAMPLES:
  # Generate a C# service with GPT-4
  dotnet run -- --template sdlc/development/code-generation-dotnet.yaml ^
    --tool gpt-4 ^
    --param language=csharp ^
    --param framework=aspnetcore ^
    --output gen-dotnet-prompt.txt

  # Generate Python FastAPI endpoint with Claude
  dotnet run -- --template languages/python/code-generation-python.yaml ^
    --tool claude-3 ^
    --param framework=fastapi

  # Search for testing prompts
  dotnet run -- --search ""unit test""
");
    }

    private static void PrintAvailableTools()
    {
        Console.WriteLine("Available AI Tools:\n");
        
        var tools = AiToolAdapterFactory.GetSupportedTools();
        foreach (var tool in tools)
        {
            var adapter = AiToolAdapterFactory.GetAdapter(tool);
            Console.WriteLine($"  {adapter.ToolName,-15} Context: {adapter.ContextWindow:N0} tokens");
        }
    }

    private static CliOptions ParseArguments(string[] args)
    {
        var options = new CliOptions();

        for (int i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            var value = i + 1 < args.Length ? args[i + 1] : null;

            switch (arg.ToLower())
            {
                case "--template":
                    options.TemplatePath = value ?? throw new ArgumentException("--template requires a value");
                    i++;
                    break;

                case "--tool":
                    options.AiTool = value ?? throw new ArgumentException("--tool requires a value");
                    i++;
                    break;

                case "--param":
                    if (string.IsNullOrEmpty(value) || !value.Contains('='))
                        throw new ArgumentException("--param format: key=value");
                    
                    var parts = value.Split('=', 2);
                    options.Variables[parts[0].Trim()] = parts[1].Trim();
                    i++;
                    break;

                case "--output":
                    options.OutputFile = value ?? throw new ArgumentException("--output requires a value");
                    i++;
                    break;

                case "--search":
                    options.Search = value ?? throw new ArgumentException("--search requires a value");
                    i++;
                    break;

                case "--list-tools":
                    options.ListTools = true;
                    break;

                case "--help":
                    options.ShowHelp = true;
                    break;
            }
        }

        // Validate required options
        if (!options.ShowHelp && !options.ListTools && string.IsNullOrEmpty(options.TemplatePath))
            throw new ArgumentException("--template is required (or use --help for usage)");

        return options;
    }
}

public class CliOptions
{
    public string TemplatePath { get; set; } = string.Empty;
    public string AiTool { get; set; } = "gpt-4";
    public Dictionary<string, string> Variables { get; set; } = [];
    public string? OutputFile { get; set; }
    public string? Search { get; set; }
    public bool ShowHelp { get; set; }
    public bool ListTools { get; set; }
}
