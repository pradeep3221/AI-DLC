using AiDevPlatform.Api.Extensions;
using AiDevPlatform.Application.Agents;
using AiDevPlatform.Application.Workflows;
using AiDevPlatform.Core.Context;
using Serilog;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Configure Serilog for structured logging
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Core Services - MCP Implementation
builder.Services.AddScoped<IContextBuilder, ContextBuilder>();
builder.Services.AddScoped<IContextEnricher, ContextEnricher>();
builder.Services.AddScoped<IMemoryManager, MemoryManager>();

// Register Infrastructure Services
builder.Services.AddScoped<IPromptExecutor, PromptExecutor>();
builder.Services.AddScoped<IVectorDbService, VectorDbService>();
builder.Services.AddScoped<ICodeRepositoryService, CodeRepositoryService>();
builder.Services.AddScoped<IStandardsProvider, StandardsProvider>();
builder.Services.AddScoped<IDependencyAnalyzer, DependencyAnalyzer>();
builder.Services.AddScoped<IRelevancyScorer, RelevancyScorer>();
builder.Services.AddScoped<IMemoryRepository, MemoryRepository>();

// Register Agents (Saga Steps)
builder.Services.AddScoped<FeatureAgent>();
builder.Services.AddScoped<ReviewAgent>();
builder.Services.AddScoped<BugFixAgent>();
builder.Services.AddScoped<MigrationAgent>();

// Register Workflows
builder.Services.AddScoped<FeatureWorkflow>();
builder.Services.AddScoped<CodeReviewWorkflow>();
builder.Services.AddScoped<DebugWorkflow>();
builder.Services.AddScoped<MigrationWorkflow>();

// Register Workflow Orchestrator
builder.Services.AddScoped<IWorkflowOrchestrator>(services =>
{
    var orchestrator = new WorkflowOrchestrator(
        services.GetRequiredService<ILogger<WorkflowOrchestrator>>()
    );

    // Register all workflows
    orchestrator.RegisterWorkflow("FeatureDevelopment", 
        services.GetRequiredService<FeatureWorkflow>());
    orchestrator.RegisterWorkflow("CodeReview", 
        services.GetRequiredService<CodeReviewWorkflow>());
    orchestrator.RegisterWorkflow("BugFixing", 
        services.GetRequiredService<DebugWorkflow>());
    orchestrator.RegisterWorkflow("Migration", 
        services.GetRequiredService<MigrationWorkflow>());

    return orchestrator;
});

// Add caching for memory management
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// Add database context
builder.Services.AddDbContext<AiDevPlatformDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add problem details for error handling
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow })
    .WithName("Health")
    .WithOpenApi();

// Workflow status endpoint
app.MapGet("/workflows", (IWorkflowOrchestrator orchestrator) =>
{
    return new
    {
        workflows = new[] 
        { 
            "FeatureDevelopment",
            "CodeReview", 
            "BugFixing",
            "Migration" 
        },
        agents = new[]
        {
            new { name = "FeatureAgent", capabilities = new[] { "Entity", "API", "Tests", "Review", "Optimization" } },
            new { name = "ReviewAgent", capabilities = new[] { "Security", "Performance", "Quality", "BestPractices" } },
            new { name = "BugFixAgent", capabilities = new[] { "Diagnosis", "Analysis", "Fixing", "Validation" } },
            new { name = "MigrationAgent", capabilities = new[] { "Planning", "Infrastructure", "Deployment" } }
        }
    };
})
.WithName("ListWorkflows")
.WithOpenApi();

app.Run();

// DbContext for demonstration
public class AiDevPlatformDbContext : DbContext
{
    public AiDevPlatformDbContext(DbContextOptions<AiDevPlatformDbContext> options)
        : base(options)
    {
    }

    public DbSet<PromptHistory> PromptHistory { get; set; }
    public DbSet<WorkflowExecution> WorkflowExecutions { get; set; }
    public DbSet<MemoryEntry> MemoryEntries { get; set; }
}

public class PromptHistory
{
    public int Id { get; set; }
    public string PromptName { get; set; } = string.Empty;
    public string UserQuery { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public DateTime ExecutedAt { get; set; }
}

public class WorkflowExecution
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string WorkflowName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int StepsCompleted { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class MemoryEntry
{
    public int Id { get; set; }
    public string MemoryType { get; set; } = string.Empty; // Short-term, Session, Long-term
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

// Placeholder implementations for demonstration
public class PromptExecutor : IPromptExecutor
{
    private readonly ILogger<PromptExecutor> _logger;

    public PromptExecutor(ILogger<PromptExecutor> logger)
    {
        _logger = logger;
    }

    public async Task<LlmResult> ExecuteAsync(string promptName, object context)
    {
        _logger.LogInformation("Executing prompt: {PromptName}", promptName);
        
        // In real implementation, call LLM here
        await Task.Delay(100); // Simulate execution
        
        return new LlmResult
        {
            Content = $"Generated content for {promptName}",
            TokensUsed = 500,
            Model = "gpt-4"
        };
    }
}

public class VectorDbService : IVectorDbService
{
    private readonly ILogger<VectorDbService> _logger;

    public VectorDbService(ILogger<VectorDbService> logger)
    {
        _logger = logger;
    }

    public async Task<KnowledgeContext> SearchAsync(string query, CodeContext codeContext)
    {
        _logger.LogInformation("Searching vector DB for: {Query}", query);
        
        return await Task.FromResult(new KnowledgeContext
        {
            SimilarImplementations = new List<RelatedImplementation>(),
            BestPractices = new List<string> { "Use async/await", "Handle exceptions" },
            HistoricalFixes = new List<string>()
        });
    }
}

public class CodeRepositoryService : ICodeRepositoryService
{
    private readonly ILogger<CodeRepositoryService> _logger;

    public CodeRepositoryService(ILogger<CodeRepositoryService> logger)
    {
        _logger = logger;
    }

    public async Task<CodeContext> GetCodeContextAsync(string? currentFile = null)
    {
        _logger.LogInformation("Loading code context from: {File}", currentFile ?? "root");
        
        return await Task.FromResult(new CodeContext
        {
            CurrentFile = currentFile ?? "root",
            ProjectStructure = "Clean Architecture",
        });
    }

    public async Task<List<string>> GetRelatedFilesAsync(string query)
    {
        return await Task.FromResult(new List<string>());
    }
}

public class StandardsProvider : IStandardsProvider
{
    private readonly ILogger<StandardsProvider> _logger;

    public StandardsProvider(ILogger<StandardsProvider> logger)
    {
        _logger = logger;
    }

    public async Task<StandardsContext> GetStandardsAsync()
    {
        _logger.LogInformation("Loading coding standards");
        
        return await Task.FromResult(new StandardsContext
        {
            Language = "csharp",
            Framework = "dotnet8",
            ArchitecturePattern = "CleanArchitecture",
            CodingStandards = new List<string> 
            { 
                "Async/await everywhere",
                "Dependency injection",
                "SOLID principles"
            }
        });
    }
}

public class DependencyAnalyzer : IDependencyAnalyzer
{
    private readonly ILogger<DependencyAnalyzer> _logger;

    public DependencyAnalyzer(ILogger<DependencyAnalyzer> logger)
    {
        _logger = logger;
    }

    public async Task<List<string>> AnalyzeAsync(string filePath)
    {
        _logger.LogInformation("Analyzing dependencies for: {File}", filePath);
        return await Task.FromResult(new List<string>());
    }
}

public class RelevancyScorer : IRelevancyScorer
{
    private readonly ILogger<RelevancyScorer> _logger;

    public RelevancyScorer(ILogger<RelevancyScorer> logger)
    {
        _logger = logger;
    }

    public async Task<double> ScoreAsync(string query, string code)
    {
        // Simple relevancy scoring - can be enhanced with embeddings
        var score = query.Split(' ').Count(word => code.Contains(word, StringComparison.OrdinalIgnoreCase)) / 100.0;
        return await Task.FromResult(Math.Min(score, 1.0));
    }
}

public class MemoryRepository : IMemoryRepository
{
    private readonly AiDevPlatformDbContext _context;
    private readonly ILogger<MemoryRepository> _logger;

    public MemoryRepository(AiDevPlatformDbContext context, ILogger<MemoryRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Dictionary<string, string>> GetSessionMemoryAsync()
    {
        _logger.LogInformation("Retrieving session memory");
        return new Dictionary<string, string>();
    }

    public async Task<Dictionary<string, string>> GetLongTermMemoryAsync()
    {
        _logger.LogInformation("Retrieving long-term memory");
        return new Dictionary<string, string>();
    }

    public async Task StoreSessionMemoryAsync(string sessionId, string key, string value)
    {
        _logger.LogInformation("Storing session memory for {SessionId}: {Key}", sessionId, key);
        await Task.CompletedTask;
    }

    public async Task StoreLongTermMemoryAsync(string key, string value)
    {
        _logger.LogInformation("Storing long-term memory: {Key}", key);
        await Task.CompletedTask;
    }
}
