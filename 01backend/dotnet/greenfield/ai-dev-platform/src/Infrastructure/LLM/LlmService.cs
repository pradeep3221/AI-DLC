using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text;

namespace AiDevPlatform.Infrastructure.LLM;

/// <summary>
/// Interface for executing prompts with an LLM
/// </summary>
public interface IPromptExecutor
{
    Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken ct = default);
}

/// <summary>
/// Production LLM service supporting OpenAI, Azure OpenAI, and other providers
/// </summary>
public class LlmService : IPromptExecutor
{
    private readonly LlmConfig _config;
    private readonly HttpClient _httpClient;
    private readonly IDistributedCache _cache;
    private readonly ILogger<LlmService> _logger;

    public LlmService(
        LlmConfig config,
        HttpClient httpClient,
        IDistributedCache cache,
        ILogger<LlmService> logger)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Configure HTTP client
        _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "AiDevPlatform/1.0");
    }

    public async Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken ct = default)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // Check cache if enabled
            if (_config.EnableCaching && !string.IsNullOrEmpty(request.CacheKey))
            {
                var cached = await _cache.GetStringAsync(request.CacheKey, ct);
                if (!string.IsNullOrEmpty(cached))
                {
                    _logger.LogInformation("Cache hit for prompt: {CacheKey}", request.CacheKey);
                    var response = JsonSerializer.Deserialize<LlmResponse>(cached)!;
                    response.IsCached = true;
                    return response;
                }
            }

            // Execute based on provider
            LlmResponse response = _config.Provider.ToLower() switch
            {
                "openai" => await ExecuteOpenAiAsync(request, ct),
                "azure" => await ExecuteAzureOpenAiAsync(request, ct),
                "ollama" => await ExecuteOllamaAsync(request, ct),
                _ => throw new NotSupportedException($"Provider '{_config.Provider}' is not supported")
            };

            response.Duration = DateTime.UtcNow - startTime;

            // Cache the response if enabled
            if (_config.EnableCaching && !string.IsNullOrEmpty(request.CacheKey))
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_config.CacheDurationSeconds)
                };
                var serialized = JsonSerializer.Serialize(response);
                await _cache.SetStringAsync(request.CacheKey, serialized, options, ct);
            }

            _logger.LogInformation(
                "LLM execution completed: model={Model}, tokens={TotalTokens}, duration={Duration}ms",
                response.Model, response.TotalTokens, response.Duration.TotalMilliseconds);

            return response;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error executing LLM prompt");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing LLM prompt");
            throw;
        }
    }

    private async Task<LlmResponse> ExecuteOpenAiAsync(LlmRequest request, CancellationToken ct)
    {
        const string endpoint = "https://api.openai.com/v1/chat/completions";
        var headers = new Dictionary<string, string>
        {
            { "Authorization", $"Bearer {_config.ApiKey}" }
        };

        if (!string.IsNullOrEmpty(_config.OrganizationId))
        {
            headers["OpenAI-Organization"] = _config.OrganizationId;
        }

        return await ExecuteChatCompletionAsync(endpoint, headers, request, ct);
    }

    private async Task<LlmResponse> ExecuteAzureOpenAiAsync(LlmRequest request, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(_config.Endpoint) || string.IsNullOrEmpty(_config.DeploymentName))
        {
            throw new InvalidOperationException("Azure endpoint and deployment name are required");
        }

        var endpoint = $"{_config.Endpoint}/openai/deployments/{_config.DeploymentName}/chat/completions" +
                      $"?api-version={_config.ApiVersion ?? "2024-02-15-preview"}";

        var headers = new Dictionary<string, string>
        {
            { "api-key", _config.ApiKey }
        };

        return await ExecuteChatCompletionAsync(endpoint, headers, request, ct);
    }

    private async Task<LlmResponse> ExecuteOllamaAsync(LlmRequest request, CancellationToken ct)
    {
        var endpoint = $"{_config.Endpoint ?? "http://localhost:11434"}/api/generate";

        var payload = new
        {
            model = _config.Model,
            prompt = $"{request.SystemPrompt}\n\n{request.UserPrompt}",
            stream = false,
            options = new
            {
                temperature = request.Temperature ?? _config.Temperature,
                top_p = _config.TopP,
                num_predict = request.MaxTokens ?? _config.MaxTokens
            }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync(endpoint, content, ct);
        response.EnsureSuccessStatusCode();

        var responseText = await response.Content.ReadAsStringAsync(ct);
        var jsonDoc = JsonDocument.Parse(responseText);

        return new LlmResponse
        {
            Content = jsonDoc.RootElement.GetProperty("response").GetString() ?? string.Empty,
            Model = _config.Model,
            InputTokens = 0,
            OutputTokens = 0
        };
    }

    private async Task<LlmResponse> ExecuteChatCompletionAsync(
        string endpoint,
        Dictionary<string, string> headers,
        LlmRequest request,
        CancellationToken ct)
    {
        var payload = new
        {
            model = _config.Model,
            messages = new[]
            {
                new { role = "system", content = request.SystemPrompt },
                new { role = "user", content = request.UserPrompt }
            },
            max_tokens = request.MaxTokens ?? _config.MaxTokens,
            temperature = request.Temperature ?? _config.Temperature,
            top_p = _config.TopP,
            stop = request.StopSequences.Count > 0 ? request.StopSequences : null
        };

        using var requestMsg = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };

        foreach (var (key, value) in headers)
        {
            requestMsg.Headers.Add(key, value);
        }

        var response = await _httpClient.SendAsync(requestMsg, ct);
        response.EnsureSuccessStatusCode();

        var responseText = await response.Content.ReadAsStringAsync(ct);
        var jsonDoc = JsonDocument.Parse(responseText);

        var root = jsonDoc.RootElement;
        var content = root
            .GetProperty("choices")
            .EnumerateArray()
            .First()
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        var usage = root.GetProperty("usage");
        var inputTokens = usage.GetProperty("prompt_tokens").GetInt32();
        var outputTokens = usage.GetProperty("completion_tokens").GetInt32();

        return new LlmResponse
        {
            Content = content,
            Model = _config.Model,
            InputTokens = inputTokens,
            OutputTokens = outputTokens
        };
    }
}

/// <summary>
/// Extension methods for configuring LLM services
/// </summary>
public static class LlmServiceExtensions
{
    public static IServiceCollection AddLlmService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var config = configuration.GetSection(LlmConfig.SectionName).Get<LlmConfig>()
                    ?? new LlmConfig();

        // Validate configuration
        if (string.IsNullOrEmpty(config.ApiKey))
        {
            throw new InvalidOperationException(
                $"LLM API key not configured. Set '{LlmConfig.SectionName}:ApiKey' in configuration.");
        }

        services.AddSingleton(config);
        services.AddHttpClient<IPromptExecutor, LlmService>();

        return services;
    }
}
