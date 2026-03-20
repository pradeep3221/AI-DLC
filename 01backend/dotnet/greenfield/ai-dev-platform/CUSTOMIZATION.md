# Customization Guide

## Table of Contents
1. [Creating Custom Agents](#creating-custom-agents)
2. [Creating Custom Workflows](#creating-custom-workflows)
3. [Creating Custom Prompts](#creating-custom-prompts)
4. [Extending the Context System](#extending-the-context-system)
5. [Adding Custom Skills](#adding-custom-skills)
6. [Integration Examples](#integration-examples)

---

## Creating Custom Agents

### Step 1: Define Your Agent

Create a class that implements `IAgent`:

```csharp
using AiDevPlatform.Application.Agents;
using AiDevPlatform.Core.Context;
using AiDevPlatform.Core.Models;
using Microsoft.Extensions.Logging;

namespace AiDevPlatform.Application.Agents;

/// <summary>
/// Custom Performance Optimization Agent
/// Analyzes code for performance issues and suggests optimizations
/// </summary>
public class PerformanceOptimizationAgent : IAgent
{
    private readonly IContextBuilder _contextBuilder;
    private readonly IPromptExecutor _promptExecutor;
    private readonly ILogger<PerformanceOptimizationAgent> _logger;

    public PerformanceOptimizationAgent(
        IContextBuilder contextBuilder,
        IPromptExecutor promptExecutor,
        ILogger<PerformanceOptimizationAgent> logger)
    {
        _contextBuilder = contextBuilder;
        _promptExecutor = promptExecutor;
        _logger = logger;
    }

    public AgentName AgentName => AgentName.Create("PerformanceOptimization");

    public AgentCapabilities Capabilities => new()
    {
        Name = "PerformanceOptimizationAgent",
        Description = "Analyzes code for performance bottlenecks and suggests optimizations",
        Steps = new[] { "profile", "analyze", "optimize" },
        InputTypes = new[] { "codeblock", "method" },
        OutputTypes = new[] { "optimization-report", "refactored-code" }
    };

    public async Task<LlmResult> ExecuteAsync(AiContext context, CancellationToken ct = default)
    {
        var result = new LlmResult();

        try
        {
            _logger.LogInformation("Starting performance analysis");

            // Step 1: Analyze complexity
            var profileResult = await ProfileCodeAsync(context, ct);
            if (!profileResult.Success)
                return await CompensateAsync(context, result, ct);

            result.Steps.Add(profileResult);

            // Step 2: Identify bottlenecks
            var analyzeResult = await AnalyzeBottlenecksAsync(context, profileResult.Output, ct);
            if (!analyzeResult.Success)
                return await CompensateAsync(context, result, ct);

            result.Steps.Add(analyzeResult);

            // Step 3: Generate optimizations
            var optimizeResult = await GenerateOptimizationsAsync(context, analyzeResult.Output, ct);
            result.Steps.Add(optimizeResult);

            result.FinalOutput = optimizeResult.Output;
            result.Success = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Performance optimization failed");
            result.Success = false;
            result.Error = ex.Message;
        }

        return result;
    }

    public async Task<LlmResult> CompensateAsync(
        AiContext context, 
        LlmResult previousResult, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Performing compensation - returning basic optimization checklist");

        var compensation = new LlmResult
        {
            Success = true,
            Output = @"
# Performance Optimization Checklist

## Algorithm Optimization
- [ ] Reduce time complexity
- [ ] Use appropriate data structures
- [ ] Eliminate nested loops where possible

## Memory Optimization
- [ ] Reduce memory allocations
- [ ] Use object pooling for frequently created objects
- [ ] Dispose resources properly

## Database Optimization
- [ ] Add database indexes
- [ ] Use query optimization
- [ ] Implement caching

## Caching Strategy
- [ ] Cache expensive computations
- [ ] Use distributed cache (Redis)
- [ ] Set appropriate TTLs

## Async/Parallelization
- [ ] Use async/await properly
- [ ] Identify parallelizable operations
- [ ] Monitor thread pool saturation
"
        };

        return compensation;
    }

    private async Task<StepResult> ProfileCodeAsync(AiContext context, CancellationToken ct)
    {
        // Implementation
        return new StepResult
        {
            StepName = "profile",
            Success = true,
            Output = "Profile analysis completed",
            Duration = TimeSpan.FromMilliseconds(100)
        };
    }

    private async Task<StepResult> AnalyzeBottlenecksAsync(AiContext context, string profileOutput, CancellationToken ct)
    {
        // Implementation
        return new StepResult
        {
            StepName = "analyze",
            Success = true,
            Output = "Bottleneck analysis completed",
            Duration = TimeSpan.FromMilliseconds(200)
        };
    }

    private async Task<StepResult> GenerateOptimizationsAsync(AiContext context, string analysisOutput, CancellationToken ct)
    {
        // Implementation
        return new StepResult
        {
            StepName = "optimize",
            Success = true,
            Output = "Optimization recommendations generated",
            Duration = TimeSpan.FromMilliseconds(150)
        };
    }
}
```

### Step 2: Register Your Agent

In `Program.cs`, add your agent to DI:

```csharp
// Add custom agents
services.AddScoped<IAgent>(sp => 
    new PerformanceOptimizationAgent(
        sp.GetRequiredService<IContextBuilder>(),
        sp.GetRequiredService<IPromptExecutor>(),
        sp.GetRequiredService<ILogger<PerformanceOptimizationAgent>>()));
```

### Step 3: Create a Workflow Using Your Agent

```csharp
public class PerformanceOptimizationWorkflow : IWorkflow
{
    private readonly PerformanceOptimizationAgent _agent;
    private readonly ILogger<PerformanceOptimizationWorkflow> _logger;

    public PerformanceOptimizationWorkflow(
        PerformanceOptimizationAgent agent,
        ILogger<PerformanceOptimizationWorkflow> logger)
    {
        _agent = agent;
        _logger = logger;
    }

    public string WorkflowName => "PerformanceOptimization";

    public async Task<WorkflowResult> ExecuteAsync(AiContext context, CancellationToken ct = default)
    {
        _logger.LogInformation("Executing performance optimization workflow");

        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            var agentResult = await _agent.ExecuteAsync(context, ct);
            result.AgentResults["PerformanceOptimization"] = agentResult;
            result.Success = agentResult.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Workflow failed");
            result.Success = false;
            result.Error = ex.Message;
        }

        result.CompletedAt = DateTime.UtcNow;
        return result;
    }
}
```

### Step 4: Register Your Workflow

```csharp
// Register workflow
services.AddScoped<IWorkflow, PerformanceOptimizationWorkflow>();

// Add to orchestrator
services.AddSingleton<IWorkflowOrchestrator>(sp =>
{
    var orchestrator = new WorkflowOrchestrator(sp.GetRequiredService<ILogger<WorkflowOrchestrator>>());
    
    // Register existing workflows...
    orchestrator.RegisterWorkflow(sp.GetRequiredService<FeatureWorkflow>());
    
    // Register your custom workflow
    orchestrator.RegisterWorkflow(sp.GetRequiredService<PerformanceOptimizationWorkflow>());
    
    return orchestrator;
});
```

---

## Creating Custom Workflows

### Basic Workflow Structure

```csharp
public class CustomMultiAgentWorkflow : IWorkflow
{
    private readonly Agent1 _agent1;
    private readonly Agent2 _agent2;
    private readonly Agent3 _agent3;
    private readonly IContextBuilder _contextBuilder;
    private readonly ILogger<CustomMultiAgentWorkflow> _logger;

    public CustomMultiAgentWorkflow(
        Agent1 agent1,
        Agent2 agent2,
        Agent3 agent3,
        IContextBuilder contextBuilder,
        ILogger<CustomMultiAgentWorkflow> logger)
    {
        _agent1 = agent1;
        _agent2 = agent2;
        _agent3 = agent3;
        _contextBuilder = contextBuilder;
        _logger = logger;
    }

    public string WorkflowName => "CustomMultiAgent";

    public async Task<WorkflowResult> ExecuteAsync(AiContext context, CancellationToken ct = default)
    {
        var result = new WorkflowResult
        {
            WorkflowName = WorkflowName,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            // Enrich context
            var enrichedContext = await _contextBuilder.BuildAsync(context, ct);

            // Execute agents sequentially, passing output to next agent
            var agent1Result = await _agent1.ExecuteAsync(enrichedContext, ct);
            result.AgentResults["Agent1"] = agent1Result;

            if (!agent1Result.Success)
            {
                _logger.LogWarning("Agent1 failed, attempting compensation");
                agent1Result = await _agent1.CompensateAsync(enrichedContext, agent1Result, ct);
            }

            // Pass Agent1's output to enriched context for Agent2
            enrichedContext.Knowledge.RelatedImplementations.Add(
                new RelatedImplementation
                {
                    Name = "Agent1Output",
                    Code = agent1Result.FinalOutput
                });

            var agent2Result = await _agent2.ExecuteAsync(enrichedContext, ct);
            result.AgentResults["Agent2"] = agent2Result;

            // Similar pattern for Agent3...
            var agent3Result = await _agent3.ExecuteAsync(enrichedContext, ct);
            result.AgentResults["Agent3"] = agent3Result;

            result.FinalOutput = agent3Result.FinalOutput;
            result.Success = agent1Result.Success && agent2Result.Success && agent3Result.Success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Workflow execution failed");
            result.Success = false;
            result.Error = ex.Message;
        }

        result.CompletedAt = DateTime.UtcNow;
        return result;
    }
}
```

---

## Creating Custom Prompts

### YAML Prompt Template Structure

```yaml
---
name: "custom-analysis"
version: "1.0"
description: "Custom code analysis prompt"
author: "your-team"
category: "analysis"
tags:
  - custom
  - analysis
  - code-review

# System context for the LLM
system: |
  You are an expert code analyzer specializing in ${language} development.
  You have deep knowledge of best practices, design patterns, and performance optimization.
  Your analysis should be thorough, actionable, and include code examples.

# Main prompt template with variable substitution
prompt: |
  Analyze the following ${language} code:

  ${code}

  Context:
  - File: ${file_path}
  - Framework: ${framework}
  - Architecture: ${architecture}
  - Standards: Follow ${coding_standards}

  Provide analysis in the following areas:
  1. **Code Quality**: Readability, maintainability, adherence to standards
  2. **Performance**: Time/space complexity, optimization opportunities
  3. **Security**: Potential vulnerabilities, input validation
  4. **Testing**: Test coverage recommendations, edge cases
  5. **Best Practices**: Alignment with ${framework} recommendations

  Return response as JSON:
  {
    "quality_score": 0-100,
    "issues": [
      {
        "severity": "critical|high|medium|low",
        "category": "string",
        "description": "string",
        "suggestion": "string",
        "code_example": "string"
      }
    ],
    "summary": "string"
  }

# Variables available for substitution
variables:
  - name: "code"
    type: "string"
    description: "Source code to analyze"
    required: true
  - name: "language"
    type: "string"
    description: "Programming language"
    default: "csharp"
  - name: "file_path"
    type: "string"
    description: "File path for context"
    required: false
  - name: "framework"
    type: "string"
    description: "Framework being used"
    default: "generic"
  - name: "architecture"
    type: "string"
    description: "Architectural style"
    default: "Clean Architecture"
  - name: "coding_standards"
    type: "string"
    description: "Coding standards to enforce"
    default: "C# Coding Conventions"

# Model configuration overrides
model_config:
  temperature: 0.3
  max_tokens: 2000
  top_p: 0.8

# Request/response examples
examples:
  - input:
      code: "public int Calculate(int a, int b) { return a + b; }"
      language: "csharp"
    output:
      quality_score: 85
      issues: []
      summary: "Clean, simple implementation following conventions"

# Post-processing rules
post_processing:
  - type: "json_extract"
    enabled: true
  - type: "validation"
    schema: "response-schema.json"
  - type: "formatting"
    format: "markdown"
```

### Using Custom Prompts in Code

```csharp
var customPrompt = File.ReadAllText("src/Core/Prompts/CustomAnalysis/custom-analysis.yaml");
var promptConfig = YamlDeserializer.Deserialize<PromptConfig>(customPrompt);

var request = new LlmRequest
{
    SystemPrompt = promptConfig.System,
    UserPrompt = RenderPromptTemplate(promptConfig.Prompt, new Dictionary<string, object>
    {
        { "code", sourceCode },
        { "language", "csharp" },
        { "file_path", filePath },
        { "framework", "ASP.NET Core" }
    }),
    MaxTokens = promptConfig.ModelConfig?.MaxTokens,
    Temperature = promptConfig.ModelConfig?.Temperature
};

var response = await _promptExecutor.ExecuteAsync(request);
```

---

## Extending the Context System

### Add Custom Context Layer

```csharp
// In AiContext.cs, create a new context type
public class DomainSpecificContext
{
    public string DomainName { get; set; } = string.Empty;
    public Dictionary<string, string> DomainRules { get; set; } = new();
    public List<string> RelevantPolicies { get; set; } = new();
    public Dictionary<string, object> DomainData { get; set; } = new();
}

// Update AiContext class
public class AiContext
{
    // Existing properties...
    
    /// <summary>
    /// Domain-specific context for specialized workflows
    /// </summary>
    public DomainSpecificContext Domain { get; set; } = new();
}
```

### Create Custom Context Builder

```csharp
public class DomainContextEnricher : IContextEnricher
{
    private readonly IDomainService _domainService;
    private readonly ILogger<DomainContextEnricher> _logger;

    public DomainContextEnricher(IDomainService domainService, ILogger<DomainContextEnricher> logger)
    {
        _domainService = domainService;
        _logger = logger;
    }

    public async Task<AiContext> EnrichAsync(AiContext context, CancellationToken ct = default)
    {
        var domainRules = await _domainService.GetRulesAsync(context.Request.Intent, ct);
        var policies = await _domainService.GetPoliciesAsync(context.Request.Intent, ct);

        context.Domain.DomainRules = domainRules;
        context.Domain.RelevantPolicies = policies;

        _logger.LogInformation(
            "Domain context enriched: rules={RuleCount}, policies={PolicyCount}",
            domainRules.Count, policies.Count);

        return context;
    }
}
```

---

## Adding Custom Skills

Create reusable skills for agents:

```csharp
namespace AiDevPlatform.Application.Skills;

public interface ICodeParsingSkill
{
    Task<CodeStructure> ParseAsync(string code, string language, CancellationToken ct);
}

public class CSharpParsingSkill : ICodeParsingSkill
{
    public async Task<CodeStructure> ParseAsync(string code, string language, CancellationToken ct)
    {
        // Use Roslyn for C# parsing
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = tree.GetCompilationUnitSyntax();

        return new CodeStructure
        {
            Namespaces = ExtractNamespaces(root),
            Classes = ExtractClasses(root),
            Methods = ExtractMethods(root),
            Properties = ExtractProperties(root)
        };
    }
    
    // Helper methods...
}
```

---

## Integration Examples

### Example 1: GitHub Integration

```csharp
public class GitHubWorkflowIntegration
{
    private readonly GitHubClient _github;
    private readonly IWorkflowOrchestrator _orchestrator;

    public async Task ProcessPullRequestAsync(PullRequest pr)
    {
        var context = new AiContext
        {
            Code = new CodeContext
            {
                CurrentFile = pr.Head.Sha,
                CurrentCode = pr.Diff
            },
            Request = new RequestContext
            {
                Intent = "CodeReview",
                Parameters = new Dictionary<string, string>
                {
                    { "pr_number", pr.Number.ToString() },
                    { "repository", pr.Base.Repo.FullName }
                }
            }
        };

        var result = await _orchestrator.ExecuteAsync("CodeReview", context);

        // Post review comments to GitHub
        foreach (var issue in ParseIssues(result.FinalOutput))
        {
            await _github.PullRequest.ReviewComment.Create(
                pr.Base.Repo.Owner.Login,
                pr.Base.Repo.Name,
                pr.Number,
                new PullRequestReviewComment { Body = issue.Description });
        }
    }
}
```

### Example 2: CI/CD Pipeline Integration

```yaml
# .github/workflows/ai-code-review.yml
name: AI Code Review

on:
  pull_request:
    types: [opened, synchronize, reopened]

jobs:
  ai-review:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2

      - name: Run AI Code Review
        run: |
          curl -X POST ${{ secrets.AI_PLATFORM_URL }}/api/agent/review \
            -H "Content-Type: application/json" \
            -d '{
              "pull_request": "${{ github.event.pull_request.number }}",
              "repository": "${{ github.repository }}"
            }'

      - name: Comment Results
        run: |
          # Post results as GitHub comment
```

### Example 3: VS Code Extension Integration

```typescript
// extension.ts
import vscode from 'vscode';

export async function activate(context: vscode.ExtensionContext) {
    const analyze = vscode.commands.registerCommand('ai-dev.analyzeCode', async () => {
        const editor = vscode.window.activeTextEditor;
        if (!editor) return;

        const code = editor.document.getText();
        const response = await fetch('http://localhost:5000/api/agent/review', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                code: code,
                language: editor.document.languageId
            })
        });

        const result = await response.json();
        vscode.window.showInformationMessage(result.summary);
    });

    context.subscriptions.push(analyze);
}
```

---

## Testing Your Customizations

```csharp
[Fact]
public async Task CustomAgent_ExecutesSuccessfully()
{
    // Arrange
    var mockContextBuilder = new Mock<IContextBuilder>();
    var mockExecutor = new Mock<IPromptExecutor>();
    var logger = new Mock<ILogger<PerformanceOptimizationAgent>>();

    var agent = new PerformanceOptimizationAgent(
        mockContextBuilder.Object,
        mockExecutor.Object,
        logger.Object);

    var context = new AiContext { Code = new CodeContext { CurrentCode = "test" } };

    // Act
    var result = await agent.ExecuteAsync(context);

    // Assert
    Assert.True(result.Success);
    Assert.NotEmpty(result.Steps);
}
```

---

**Ready to customize? Start with one of the examples above and adapt it to your needs!**
