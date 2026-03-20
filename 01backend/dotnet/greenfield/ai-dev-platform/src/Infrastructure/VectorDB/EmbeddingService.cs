using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AiDevPlatform.Infrastructure.VectorDB;

/// <summary>
/// Production embedding service using OpenAI embeddings API
/// </summary>
public class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly VectorDbConfig _config;
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAiEmbeddingService> _logger;
    private readonly Dictionary<string, float[]> _cache = new();

    public OpenAiEmbeddingService(
        VectorDbConfig config,
        HttpClient httpClient,
        ILogger<OpenAiEmbeddingService> logger)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        // Check cache
        if (_cache.TryGetValue(text, out var cached))
        {
            _logger.LogDebug("Embedding cache hit for text: {TextLength}", text.Length);
            return cached;
        }

        try
        {
            const string endpoint = "https://api.openai.com/v1/embeddings";

            var payload = new
            {
                model = _config.EmbeddingModel,
                input = text
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json")
            };

            request.Headers.Add("Authorization", $"Bearer {_config.ApiKey}");

            var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(ct);
            var jsonDoc = JsonDocument.Parse(responseContent);

            var embedding = jsonDoc
                .RootElement
                .GetProperty("data")
                .EnumerateArray()
                .First()
                .GetProperty("embedding")
                .EnumerateArray()
                .Select(x => (float)x.GetDouble())
                .ToArray();

            // Cache the embedding
            _cache[text] = embedding;

            if (_cache.Count > 10000) // Simple cache eviction
            {
                var oldestKey = _cache.Keys.First();
                _cache.Remove(oldestKey);
            }

            _logger.LogDebug("Generated embedding: model={Model}, dimension={Dimension}", 
                _config.EmbeddingModel, embedding.Length);

            return embedding;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating embedding");
            throw;
        }
    }
}

/// <summary>
/// Mock embedding service for development (generates consistent random embeddings)
/// </summary>
public class MockEmbeddingService : IEmbeddingService
{
    private readonly VectorDbConfig _config;
    private readonly Dictionary<string, float[]> _cache = new();
    private readonly Random _random = new Random(42); // Deterministic for testing

    public MockEmbeddingService(VectorDbConfig config)
    {
        _config = config;
    }

    public Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        if (_cache.TryGetValue(text, out var cached))
            return Task.FromResult(cached);

        // Generate deterministic embedding based on text
        var embedding = new float[_config.EmbeddingDimension];
        var hash = text.GetHashCode();

        for (int i = 0; i < embedding.Length; i++)
        {
            embedding[i] = (float)Math.Sin(hash * (i + 1)) / 2 + 0.5f;
        }

        // Normalize
        var magnitude = (float)Math.Sqrt(embedding.Sum(x => x * x));
        if (magnitude > 0)
        {
            for (int i = 0; i < embedding.Length; i++)
            {
                embedding[i] /= magnitude;
            }
        }

        _cache[text] = embedding;
        return Task.FromResult(embedding);
    }
}
