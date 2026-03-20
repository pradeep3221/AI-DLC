# 🧠 MCP (Model Context Protocol) Architecture - Deep Dive

## What is MCP?

MCP is how AI understands your system **like a senior engineer**. Without MCP, AI generates generic code. With MCP, AI behaves like it knows your project.

## The Problem

### ❌ Without MCP
```
User: "Generate an API endpoint"
AI: Generates generic CRUD endpoint
Result: Doesn't match your patterns, standards, or architecture
```

### ✅ With MCP
```
User: "Generate an API endpoint"
AI Context = {
    - Current codebase structure
    - Your API design patterns
    - Similar implementations
    - Project standards
    - Previous decisions
}
Result: Perfectly fitted endpoint that matches your system
```

## MCP Layers

```
User Query: "Create a User service with async operations"
     │
     ▼
┌────────────────────────────┐
│ 1. STATIC CONTEXT          │  (Never changes)
│ ────────────────────────   │
│ • Coding standards         │
│ • Architecture patterns    │
│ • Design guidelines        │
│ • Project conventions      │
└────────────────────────────┘
     │
     ▼
┌────────────────────────────┐
│ 2. DYNAMIC CONTEXT         │  (Current state)
│ ────────────────────────   │
│ • Current file             │
│ • Related services         │
│ • Project structure        │
│ • Dependencies graph       │
└────────────────────────────┘
     │
     ▼
┌────────────────────────────┐
│ 3. SEMANTIC CONTEXT (RAG)  │  (Knowledge base)
│ ────────────────────────   │
│ • Similar implementations  │
│ • Historical fixes         │
│ • Best practices           │
│ • Documentation            │
└────────────────────────────┘
     │
     ▼
┌────────────────────────────┐
│ 4. MEMORY CONTEXT          │  (Learning)
│ ────────────────────────   │
│ • Short-term: Current     │
│ • Session: Today's work   │
│ • Long-term: Decisions    │
└────────────────────────────┘
     │
     ▼
  Complete Context
  ✓ Code matches your patterns
  ✓ Respects your standards
  ✓ Uses proven patterns
  ✓ Learns from history
```

## Implementation in .NET

### Layer 1: Static Context Builder

```csharp
public class StaticContextProvider
{
    public StandardsContext Build()
    {
        return new StandardsContext
        {
            Language = "csharp",
            Framework = "dotnet8",
            ArchitecturePattern = "CleanArchitecture",
            CodingStandards = new[]
            {
                "Async/await everywhere",
                "Dependency injection via constructor",
                "SOLID principles",
                "Repository pattern for data access",
                "FluentValidation for input validation"
            },
            DesignPatterns = new[]
            {
                "Dependency Injection",
                "Repository Pattern",
                "Mediator Pattern (via MediatR)",
                "Specification Pattern",
                "Value Objects"
            }
        };
    }
}
```

### Layer 2: Dynamic Context Builder

```csharp
public class DynamicContextProvider
{
    public async Task<CodeContext> BuildAsync(string currentFile)
    {
        return new CodeContext
        {
            CurrentFile = currentFile,
            CurrentClass = await _parser.ExtractClassNameAsync(currentFile),
            CurrentMethod = await _parser.ExtractMethodAsync(currentFile),
            RelatedFiles = await _analyzer.FindRelatedFilesAsync(currentFile),
            Dependencies = await _analyzer.ExtractDependenciesAsync(currentFile),
            ProjectStructure = await _filesystem.GetStructureAsync()
        };
    }
}
```

### Layer 3: Semantic Context (Vector DB + RAG)

```csharp
public class SemanticContextProvider
{
    private readonly IVectorDb _vectorDb;

    public async Task<KnowledgeContext> BuildAsync(string query, CodeContext codeContext)
    {
        // Use vector embeddings to find similar code
        var embeddings = await _embeddingService.GenerateAsync(query);
        var results = await _vectorDb.SearchAsync(embeddings, topK: 5);

        return new KnowledgeContext
        {
            SimilarImplementations = results.Select(r => new RelatedImplementation
            {
                FilePath = r.FilePath,
                Code = r.CodeSnippet,
                RelevanceScore = r.Score,
                Description = r.Summary
            }).ToList(),
            
            HistoricalFixes = await _history.GetFixesForAsync(query),
            BestPractices = await _knowledge.GetBestPracticesForAsync(codeContext)
        };
    }
}
```

### Layer 4: Memory Context

```csharp
public class MemoryContextProvider
{
    private readonly IDistributedCache _cache;
    private readonly IMemoryRepository _db;

    public async Task<MemoryContext> BuildAsync(string query)
    {
        return new MemoryContext
        {
            // Immediate context
            ShortTermMemory = await _cache.GetStringAsync($"context:{query}"),
            
            // Today's decisions
            SessionMemory = await _db.GetSessionAsync(HttpContext.Session.Id),
            
            // Project-wide knowledge
            LongTermMemory = await _db.GetArchitectureDecisionsAsync()
        };
    }
}
```

## Complete Context Assembly

```csharp
public class ContextBuilder : IContextBuilder
{
    private readonly StaticContextProvider _staticProvider;
    private readonly DynamicContextProvider _dynamicProvider;
    private readonly SemanticContextProvider _semanticProvider;
    private readonly MemoryContextProvider _memoryProvider;

    public async Task<AiContext> BuildAsync(string query, string? currentFile = null)
    {
        var context = new AiContext
        {
            Request = new RequestContext
            {
                UserQuery = query,
                Intent = ExtractIntent(query),  // "CodeGeneration", "BugFix", etc
                Tags = ExtractTags(query)
            },
            
            // Build each layer
            Standards = _staticProvider.Build(),
            Code = await _dynamicProvider.BuildAsync(currentFile),
            Knowledge = await _semanticProvider.BuildAsync(query, code),
            Memory = await _memoryProvider.BuildAsync(query)
        };

        return context;
    }
}
```

## Context Enrichment

After building, **enrich** the context:

```csharp
public class ContextEnricher : IContextEnricher
{
    public async Task<AiContext> EnrichAsync(AiContext context)
    {
        // 1. Score relevance of knowledge items
        foreach (var impl in context.Knowledge.SimilarImplementations)
        {
            impl.RelevanceScore = await DocsimilarityScore(
                context.Request.UserQuery,
                impl.Code
            );
        }

        // 2. Analyze dependencies
        context.Code.Dependencies = await _analyzer.AnalyzeAsync(context.Code.CurrentFile);

        // 3. Add related services
        context.Code.RelatedServices = await _graph.FindRelatedAsync(context.Code.CurrentClass);

        // 4. Compress context if too large
        if (context.EstimateTokens() > 8000)
        {
            context = await CompressAsync(context);
        }

        return context;
    }
}
```

## What Gets Sent to LLM

After all processing, the prompt sent to LLM looks like:

```
SYSTEM CONTEXT:
================
Your project uses:
- Clean Architecture
- .NET 8 with async/await
- Repository pattern
- FluentValidation
- MediatR for requests

CURRENT STATE:
==============
File: src/Services/UserService.cs
Class: UserService
Related: UserRepository, UserValidator, UserDto

SIMILAR EXAMPLES:
=================
1. ProductService.cs (similarity: 0.92)
   - Pattern: Same structure
   - Implementation: [code snippet]

2. OrderService.cs (similarity: 0.87)
   - Pattern: Similar validation
   - Implementation: [code snippet]

STANDARDS:
==========
- All methods must be async
- Use dependency injection
- Implement IValidationRule
- Handle exceptions with ProblemDetails
- Add logging at entry/exit

USER QUERY:
===========
"Generate async user creation service with validation"

GENERATE: [Your contextually-aware response here]
```

## Memory Types

### Short-Term Memory (Minutes)
```csharp
// Current operation
var memory = new MemoryContext
{
    ShortTermMemory = "User just created UserEntity, now building API"
};

// After 5 minutes: expires
```

### Session Memory (Hours)
```csharp
// What happened in this dev session
var memory = new MemoryContext
{
    SessionMemory = new Dictionary<string, string>
    {
        { "created_user_entity", "src/Domain/User.cs" },
        { "team_decision_async_routes", "true" },
        { "current_pattern", "clean_architecture" }
    }
};
```

### Long-Term Memory (Persistent)
```csharp
// Project-wide knowledge
var memory = new MemoryContext
{
    LongTermMemory = new Dictionary<string, string>
    {
        { "architecture", "clean_architecture_2024" },
        { "db_approach", "event_sourcing" },
        { "api_versioning", "header_based_v1" },
        { "auth_strategy", "jwt_with_refresh_tokens" }
    }
};
```

## Vector DB Integration (RAG)

```csharp
public class VectorDbService : IVectorDbService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public async Task<KnowledgeContext> SearchAsync(string query)
    {
        // 1. Generate embedding from query
        var queryEmbedding = await _embeddingService.GenerateAsync(query);

        // 2. Search vector DB
        var results = await _vectorStore.SearchAsync(queryEmbedding, limit: 5);

        // 3. Return as knowledge context
        return new KnowledgeContext
        {
            SimilarImplementations = results.Select(Map).ToList(),
            RelevanceThreshold = 0.75
        };
    }
}
```

## Context Compression Strategy

If context gets too large for LLM:

```csharp
public class ContextCompressor
{
    public async Task<AiContext> CompressAsync(AiContext context)
    {
        // Keep high relevance only
        context.Knowledge.SimilarImplementations
            .RemoveWhere(x => x.RelevanceScore < 0.6);

        // Summarize methods > 20 lines
        context.Code.CurrentClass = await _summarizer.SummarizeAsync(
            context.Code.CurrentClass,
            maxLines: 20
        );

        // Keep only directly related files
        context.Code.RelatedFiles = context.Code.RelatedFiles
            .Where(f => _dependencyGraph.IsDirectlyRelated(f))
            .ToList();

        return context;
    }
}
```

## Performance Considerations

| Component | Latency | Optimization |
|-----------|---------|--------------|
| Static Context | 0ms | Cache (never changes) |
| Dynamic Context | 50-100ms | Parallel extraction |
| Vector Search | 100-200ms | Pre-indexed embeddings |
| Memory Retrieval | 20-50ms | Redis cache |
| Enrichment | 50-100ms | Async scoring |
| **Total** | **~300ms** | Good for real-time use |

## Testing MCP

```csharp
[Test]
public async Task ContextBuilder_IncludesRelevantCode_WhenGeneratingAPI()
{
    // Arrange
    var builder = new ContextBuilder(/* services */);
    var query = "Generate user creation API";

    // Act
    var context = await builder.BuildAsync(query, "src/Services/UserService.cs");

    // Assert
    Assert.That(context.Code.RelatedFiles, Contains("UserRepository.cs"));
    Assert.That(context.Knowledge.SimilarImplementations, Is.Not.Empty);
    Assert.That(context.Standards.CodingStandards, Contains("Async/await everywhere"));
}
```

## Key Metrics

- **Context Building Time**: < 500ms
- **Relevance Score**: > 0.75 for top results
- **Memory Hit Rate**: > 80%
- **Token Efficiency**: Use 20-30% fewer tokens than generic prompts

## Result: AI That Knows Your System

With proper MCP:
✅ Generated code matches your patterns
✅ API follows your conventions  
✅ Tests use your testing framework
✅ Comments match your documentation style
✅ Error handling matches your approach
✅ Deployment configs match your infrastructure

**This is the difference between AI as a tool and AI as a teammate.**
