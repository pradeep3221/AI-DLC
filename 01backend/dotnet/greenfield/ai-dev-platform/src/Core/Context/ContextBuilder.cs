using AiDevPlatform.Core.Models;

namespace AiDevPlatform.Core.Context;

/// <summary>
/// Core MCP implementation - builds rich context for AI models
/// This is where the magic happens - turning user queries into AI-understanding
/// </summary>
public interface IContextBuilder
{
    /// <summary>
    /// Build complete AI context from user query
    /// </summary>
    Task<AiContext> BuildAsync(string userQuery, string? currentFile = null);
}

public class ContextBuilder : IContextBuilder
{
    private readonly ICodeRepositoryService _codeRepo;
    private readonly IVectorDbService _vectorDb;
    private readonly IStandardsProvider _standards;
    private readonly IMemoryManager _memory;
    private readonly ILogger<ContextBuilder> _logger;

    public ContextBuilder(
        ICodeRepositoryService codeRepo,
        IVectorDbService vectorDb,
        IStandardsProvider standards,
        IMemoryManager memory,
        ILogger<ContextBuilder> logger)
    {
        _codeRepo = codeRepo;
        _vectorDb = vectorDb;
        _standards = standards;
        _memory = memory;
        _logger = logger;
    }

    public async Task<AiContext> BuildAsync(string userQuery, string? currentFile = null)
    {
        _logger.LogInformation("Building AI context for query: {Query}", userQuery);

        var context = new AiContext
        {
            Request = new RequestContext
            {
                UserQuery = userQuery,
                Intent = await ExtractIntentAsync(userQuery),
                Tags = ExtractTags(userQuery)
            }
        };

        // Layer 1: Static Context - Standards and guidelines
        context.Standards = await _standards.GetStandardsAsync();
        _logger.LogDebug("Loaded standards context");

        // Layer 2: Dynamic Context - Current code state
        context.Code = await _codeRepo.GetCodeContextAsync(currentFile);
        _logger.LogDebug("Loaded code context");

        // Layer 3: Semantic Context - RAG/Vector search
        context.Knowledge = await _vectorDb.SearchAsync(userQuery, context.Code);
        _logger.LogDebug("Loaded knowledge context via vector search");

        // Layer 4: Memory Context - Short/session/long-term
        context.Memory = await _memory.GetContextMemoryAsync(userQuery);
        _logger.LogDebug("Loaded memory context");

        return context;
    }

    private async Task<string> ExtractIntentAsync(string query)
    {
        // Simple intent extraction - can be enhanced with ML
        return query.ToLower() switch
        {
            var q when q.Contains("generate") || q.Contains("create") => "CodeGeneration",
            var q when q.Contains("review") || q.Contains("analyze") => "CodeReview",
            var q when q.Contains("fix") || q.Contains("bug") => "BugFix",
            var q when q.Contains("test") => "Testing",
            var q when q.Contains("optimize") || q.Contains("refactor") => "Optimization",
            var q when q.Contains("migrate") => "Migration",
            _ => "General"
        };
    }

    private List<string> ExtractTags(string query)
    {
        var tags = new List<string>();

        if (query.Contains("API", StringComparison.OrdinalIgnoreCase))
            tags.Add("API");
        if (query.Contains("database", StringComparison.OrdinalIgnoreCase))
            tags.Add("Database");
        if (query.Contains("async", StringComparison.OrdinalIgnoreCase))
            tags.Add("Async");
        if (query.Contains("error", StringComparison.OrdinalIgnoreCase))
            tags.Add("ErrorHandling");
        if (query.Contains("security", StringComparison.OrdinalIgnoreCase))
            tags.Add("Security");

        return tags;
    }
}

/// <summary>
/// Enriches context with additional information
/// </summary>
public interface IContextEnricher
{
    Task<AiContext> EnrichAsync(AiContext context);
}

public class ContextEnricher : IContextEnricher
{
    private readonly IDependencyAnalyzer _dependencyAnalyzer;
    private readonly IRelevancyScorer _relevancyScorer;
    private readonly ILogger<ContextEnricher> _logger;

    public ContextEnricher(
        IDependencyAnalyzer dependencyAnalyzer,
        IRelevancyScorer relevancyScorer,
        ILogger<ContextEnricher> logger)
    {
        _dependencyAnalyzer = dependencyAnalyzer;
        _relevancyScorer = relevancyScorer;
        _logger = logger;
    }

    public async Task<AiContext> EnrichAsync(AiContext context)
    {
        _logger.LogInformation("Enriching context with dependency and relevancy analysis");

        // Analyze dependencies
        if (!string.IsNullOrEmpty(context.Code.CurrentFile))
        {
            var dependencies = await _dependencyAnalyzer.AnalyzeAsync(context.Code.CurrentFile);
            context.Code.Dependencies = dependencies;
        }

        // Score relevancy of knowledge items
        foreach (var implementation in context.Knowledge.SimilarImplementations)
        {
            implementation.RelevanceScore = await _relevancyScorer.ScoreAsync(
                context.Request.UserQuery,
                implementation.Code
            );
        }

        // Sort by relevance
        context.Knowledge.SimilarImplementations
            .Sort((a, b) => b.RelevanceScore.CompareTo(a.RelevanceScore));

        return context;
    }
}

/// <summary>
/// Manages different types of memory for AI context
/// </summary>
public interface IMemoryManager
{
    Task<MemoryContext> GetContextMemoryAsync(string query);
    Task StoreShortTermMemoryAsync(string key, string value);
    Task StoreSessionMemoryAsync(string sessionId, string key, string value);
    Task StoreLongTermMemoryAsync(string key, string value);
}

public class MemoryManager : IMemoryManager
{
    private readonly IDistributedCache _cache;
    private readonly IMemoryRepository _repository;
    private readonly ILogger<MemoryManager> _logger;

    public MemoryManager(
        IDistributedCache cache,
        IMemoryRepository repository,
        ILogger<MemoryManager> logger)
    {
        _cache = cache;
        _repository = repository;
        _logger = logger;
    }

    public async Task<MemoryContext> GetContextMemoryAsync(string query)
    {
        var memory = new MemoryContext();

        // Short-term: current context
        memory.ShortTermMemory = await _cache.GetStringAsync("current_context") ?? string.Empty;

        // Session: previous queries
        memory.SessionMemory = await _repository.GetSessionMemoryAsync();

        // Long-term: architectural decisions
        memory.LongTermMemory = await _repository.GetLongTermMemoryAsync();

        _logger.LogDebug("Retrieved memory context with {ShortTerm} short-term, {Session} session items",
            memory.ShortTermMemory.Length, memory.SessionMemory.Count);

        return memory;
    }

    public async Task StoreShortTermMemoryAsync(string key, string value)
    {
        await _cache.SetStringAsync(key, value, TimeSpan.FromMinutes(30));
    }

    public async Task StoreSessionMemoryAsync(string sessionId, string key, string value)
    {
        await _repository.StoreSessionMemoryAsync(sessionId, key, value);
    }

    public async Task StoreLongTermMemoryAsync(string key, string value)
    {
        await _repository.StoreLongTermMemoryAsync(key, value);
    }
}

// Supporting interfaces

public interface ICodeRepositoryService
{
    Task<CodeContext> GetCodeContextAsync(string? currentFile = null);
    Task<List<string>> GetRelatedFilesAsync(string query);
}

public interface IVectorDbService
{
    Task<KnowledgeContext> SearchAsync(string query, CodeContext codeContext);
}

public interface IStandardsProvider
{
    Task<StandardsContext> GetStandardsAsync();
}

public interface IDependencyAnalyzer
{
    Task<List<string>> AnalyzeAsync(string filePath);
}

public interface IRelevancyScorer
{
    Task<double> ScoreAsync(string query, string code);
}

public interface IMemoryRepository
{
    Task<Dictionary<string, string>> GetSessionMemoryAsync();
    Task<Dictionary<string, string>> GetLongTermMemoryAsync();
    Task StoreSessionMemoryAsync(string sessionId, string key, string value);
    Task StoreLongTermMemoryAsync(string key, string value);
}
