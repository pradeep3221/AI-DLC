using Serilog;
using AiDevPlatform.Infrastructure.LLM;
using AiDevPlatform.Infrastructure.VectorDB;
using AiDevPlatform.Application.Agents;
using AiDevPlatform.Application.Workflows;
using AiDevPlatform.Core.Context;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/app-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "AiDevPlatform")
    .CreateLogger();

builder.Host.UseSerilog();

try
{
    Log.Information("Starting AI Development Platform");

    // Add services to the container
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Configure CORS
    var allowedOrigins = builder.Configuration.GetSection("ApiConfig:AllowedCors").Get<string[]>() ?? new[] { "*" };
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowConfigured", policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
    });

    // ==================== Core Services ====================
    builder.Services.AddScoped<IContextBuilder, ContextBuilder>();
    builder.Services.AddScoped<IContextEnricher, ContextEnricher>();
    builder.Services.AddScoped<IMemoryManager, MemoryManager>();

    // ==================== Infrastructure Services ====================
    
    // LLM Service
    var llmConfig = builder.Configuration.GetSection(LlmConfig.SectionName).Get<LlmConfig>();
    if (llmConfig != null)
    {
        builder.Services.AddSingleton(llmConfig);
        builder.Services.AddHttpClient<IPromptExecutor, LlmService>();
        Log.Information("LLM Service configured: Provider={Provider}, Model={Model}", 
            llmConfig.Provider, llmConfig.Model);
    }
    else
    {
        Log.Warning("LLM Service not configured. Add 'LlmConfig' to appsettings");
    }

    // Vector Database Service
    var vectorDbConfig = builder.Configuration.GetSection(VectorDbConfig.SectionName).Get<VectorDbConfig>();
    if (vectorDbConfig != null)
    {
        builder.Services.AddSingleton(vectorDbConfig);
        
        // Add embedding service based on provider
        if (vectorDbConfig.EmbeddingProvider == "openai")
        {
            builder.Services.AddScoped<IEmbeddingService, OpenAiEmbeddingService>();
        }
        else
        {
            builder.Services.AddScoped<IEmbeddingService, MockEmbeddingService>();
        }

        // Add vector DB service based on provider
        if (vectorDbConfig.Provider.ToLower() == "qdrant")
        {
            builder.Services.AddHttpClient<IVectorDbService, QdrantVectorDbService>();
        }

        Log.Information("Vector DB Service configured: Provider={Provider}, EmbeddingModel={Model}",
            vectorDbConfig.Provider, vectorDbConfig.EmbeddingModel);
    }
    else
    {
        Log.Warning("Vector DB Service not configured. Add 'VectorDbConfig' to appsettings");
    }

    // Distributed Cache (Redis)
    var cacheConfig = builder.Configuration.GetSection("CacheConfig").Get<Dictionary<string, string>>();
    if (cacheConfig != null && cacheConfig.ContainsKey("ConnectionString"))
    {
        var connectionString = cacheConfig["ConnectionString"];
        if (!string.IsNullOrEmpty(connectionString) && connectionString.Contains(":"))
        {
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.ConnectionString = connectionString;
            });
            Log.Information("Redis Cache configured: {Endpoint}", 
                connectionString.Split(',')[0]);
        }
        else
        {
            builder.Services.AddMemoryCache();
            builder.Services.AddDistributedMemoryCache();
            Log.Information("Memory Cache configured (fallback)");
        }
    }
    else
    {
        builder.Services.AddMemoryCache();
        builder.Services.AddDistributedMemoryCache();
        Log.Information("Memory Cache configured");
    }

    // ==================== Application Services (Agents & Workflows) ====================
    
    // Register agents
    builder.Services.AddScoped<FeatureAgent>();
    builder.Services.AddScoped<ReviewAgent>();
    builder.Services.AddScoped<BugFixAgent>();
    builder.Services.AddScoped<MigrationAgent>();

    // Register custom agents (examples)
    builder.Services.AddScoped<SecurityAuditAgent>();
    builder.Services.AddScoped<DocumentationGeneratorAgent>();
    builder.Services.AddScoped<PerformanceOptimizationAgent>();

    // Register workflows
    builder.Services.AddScoped<FeatureWorkflow>();
    builder.Services.AddScoped<CodeReviewWorkflow>();
    builder.Services.AddScoped<DebugWorkflow>();
    builder.Services.AddScoped<MigrationWorkflow>();
    builder.Services.AddScoped<SecurityAuditWorkflow>();
    builder.Services.AddScoped<PerformanceOptimizationWorkflow>();

    // Register workflow orchestrator with all workflows
    builder.Services.AddSingleton<IWorkflowOrchestrator>(sp =>
    {
        var orchestrator = new WorkflowOrchestrator(
            sp.GetRequiredService<ILogger<WorkflowOrchestrator>>());

        // Register feature workflow
        var featureWorkflow = sp.GetRequiredService<FeatureWorkflow>();
        orchestrator.RegisterWorkflow(featureWorkflow);

        // Register code review workflow
        var reviewWorkflow = sp.GetRequiredService<CodeReviewWorkflow>();
        orchestrator.RegisterWorkflow(reviewWorkflow);

        // Register debug workflow
        var debugWorkflow = sp.GetRequiredService<DebugWorkflow>();
        orchestrator.RegisterWorkflow(debugWorkflow);

        // Register migration workflow
        var migrationWorkflow = sp.GetRequiredService<MigrationWorkflow>();
        orchestrator.RegisterWorkflow(migrationWorkflow);

        // Register custom workflows
        var securityWorkflow = sp.GetRequiredService<SecurityAuditWorkflow>();
        orchestrator.RegisterWorkflow(securityWorkflow);

        var perfWorkflow = sp.GetRequiredService<PerformanceOptimizationWorkflow>();
        orchestrator.RegisterWorkflow(perfWorkflow);

        Log.Information("Workflow orchestrator configured with {Count} workflows",
            orchestrator.RegisteredWorkflowCount);

        return orchestrator;
    });

    // ==================== Database Configuration ====================
    
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (!string.IsNullOrEmpty(connectionString))
    {
        // TODO: Add DbContext configuration when database schema is defined
        // builder.Services.AddDbContext<AiDevDbContext>(options =>
        // {
        //     options.UseSqlServer(connectionString);
        // });
        Log.Information("Database connection configured");
    }

    // ==================== Health Checks ====================
    builder.Services.AddHealthChecks()
        .AddCheck("API", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

    var app = builder.Build();

    // ==================== Middleware Configuration ====================
    
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowConfigured");
    app.UseRouting();
    app.UseAuthorization();

    // ==================== Endpoints ====================
    
    app.MapControllers();

    // Health endpoint
    app.MapHealthChecks("/health");

    // Workflows listing endpoint
    app.MapGet("/workflows", (IWorkflowOrchestrator orchestrator) =>
    {
        return Results.Ok(new
        {
            availableWorkflows = orchestrator.GetRegisteredWorkflows(),
            timestamp = DateTime.UtcNow
        });
    });

    // API info endpoint
    app.MapGet("/api/info", () =>
    {
        return Results.Ok(new
        {
            name = "AI Development Platform",
            version = "1.0.0",
            environment = app.Environment.EnvironmentName,
            timestamp = DateTime.UtcNow
        });
    });

    // ==================== Start Application ====================
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
