using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text;

namespace AiDevPlatform.Infrastructure.VectorDB;

/// <summary>
/// Interface for vector database operations (similarity search, indexing, etc.)
/// </summary>
public interface IVectorDbService
{
    Task<List<SearchResult>> SearchAsync(VectorSearchQuery query, CancellationToken ct = default);
    Task<IndexResult> IndexAsync(IndexRequest request, CancellationToken ct = default);
    Task DeleteAsync(string id, string collection = "default", CancellationToken ct = default);
    Task<bool> CollectionExistsAsync(string collection, CancellationToken ct = default);
    Task CreateCollectionAsync(string collection, int dimension, CancellationToken ct = default);
}

/// <summary>
/// Qdrant Vector Database Service
/// Production implementation for similarity search and RAG
/// </summary>
public class QdrantVectorDbService : IVectorDbService
{
    private readonly VectorDbConfig _config;
    private readonly HttpClient _httpClient;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<QdrantVectorDbService> _logger;

    public QdrantVectorDbService(
        VectorDbConfig config,
        HttpClient httpClient,
        IEmbeddingService embeddingService,
        ILogger<QdrantVectorDbService> logger)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _embeddingService = embeddingService ?? throw new ArgumentNullException(nameof(embeddingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _httpClient.BaseAddress = new Uri(_config.Endpoint);
        _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutSeconds);

        if (!string.IsNullOrEmpty(_config.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("api-key", _config.ApiKey);
        }
    }

    public async Task<List<SearchResult>> SearchAsync(VectorSearchQuery query, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(query.Query))
            return new List<SearchResult>();

        try
        {
            // Generate embedding for the query
            var queryEmbedding = await _embeddingService.EmbedAsync(query.Query, ct);

            var collection = query.Collection ?? _config.DefaultCollection;
            var limit = query.Limit > 0 ? query.Limit : _config.MaxSearchResults;
            var minSimilarity = query.MinSimilarity ?? _config.SimilarityThreshold;

            // Build Qdrant search payload
            var payload = new
            {
                vector = queryEmbedding,
                limit = limit,
                score_threshold = minSimilarity,
                with_payload = true,
                with_vectors = false,
                filter = BuildFilter(query)
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"/collections/{collection}/points/search",
                content,
                ct);

            response.EnsureSuccessStatusCode();

            var responseText = await response.Content.ReadAsStringAsync(ct);
            var jsonDoc = JsonDocument.Parse(responseText);

            var results = new List<SearchResult>();
            var rank = 1;

            foreach (var result in jsonDoc.RootElement.GetProperty("result").EnumerateArray())
            {
                var payload_obj = result.GetProperty("payload");
                var doc = new VectorDocument
                {
                    Id = result.GetProperty("id").GetString() ?? Guid.NewGuid().ToString(),
                    Content = payload_obj.GetProperty("content").GetString() ?? string.Empty,
                    ContentType = payload_obj.GetProperty("content_type").GetString() ?? "code",
                    Source = payload_obj.TryGetProperty("source", out var src) ? src.GetString() : null,
                    Language = payload_obj.TryGetProperty("language", out var lang) ? lang.GetString() : null,
                    Metadata = ExtractMetadata(payload_obj)
                };

                results.Add(new SearchResult
                {
                    Document = doc,
                    Similarity = result.GetProperty("score").GetDouble(),
                    RankPosition = rank++
                });
            }

            _logger.LogInformation(
                "Vector search completed: collection={Collection}, query={Query}, results={Count}",
                collection, query.Query, results.Count);

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing vector search");
            throw;
        }
    }

    public async Task<IndexResult> IndexAsync(IndexRequest request, CancellationToken ct = default)
    {
        var startTime = DateTime.UtcNow;
        var result = new IndexResult();

        try
        {
            // Ensure collection exists
            if (!await CollectionExistsAsync(request.Collection, ct))
            {
                if (_config.AutoCreateCollections)
                {
                    await CreateCollectionAsync(request.Collection, _config.EmbeddingDimension, ct);
                }
                else
                {
                    throw new InvalidOperationException($"Collection '{request.Collection}' does not exist");
                }
            }

            // Process documents in batches
            for (int i = 0; i < request.Documents.Count; i += request.BatchSize)
            {
                var batch = request.Documents
                    .Skip(i)
                    .Take(request.BatchSize)
                    .ToList();

                // Generate embeddings for batch
                var embeddings = new List<(string id, float[] embedding, VectorDocument doc)>();

                foreach (var doc in batch)
                {
                    var embedding = await _embeddingService.EmbedAsync(
                        $"{doc.ContentType}: {doc.Content}",
                        ct);

                    embeddings.Add((doc.Id, embedding, doc));
                }

                // Upload to Qdrant
                var points = embeddings.Select((item, idx) => new
                {
                    id = item.id,
                    vector = item.embedding,
                    payload = new
                    {
                        content = item.doc.Content,
                        content_type = item.doc.ContentType,
                        source = item.doc.Source,
                        language = item.doc.Language,
                        created_at = item.doc.CreatedAt,
                        metadata = item.doc.Metadata
                    }
                }).ToList();

                var payload = request.Upsert
                    ? new { upsert = new { points = points } }
                    : new { upload = new { points = points } };

                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PutAsync(
                    $"/collections/{request.Collection}/points",
                    content,
                    ct);

                if (!response.IsSuccessStatusCode)
                {
                    result.FailedCount += batch.Count;
                    _logger.LogWarning(
                        "Failed to index batch: status={Status}, batch={BatchNumber}",
                        response.StatusCode, i / request.BatchSize);
                }
                else
                {
                    result.IndexedCount += batch.Count;
                }
            }

            result.Duration = DateTime.UtcNow - startTime;

            _logger.LogInformation(
                "Indexing completed: collection={Collection}, indexed={Count}, failed={Failed}, duration={Duration}ms",
                request.Collection, result.IndexedCount, result.FailedCount, result.Duration.TotalMilliseconds);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing documents");
            throw;
        }
    }

    public async Task DeleteAsync(string id, string collection = "default", CancellationToken ct = default)
    {
        try
        {
            var payload = new { points_selector = new { points = new[] { id } } };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"/collections/{collection}/points/delete",
                content,
                ct);

            response.EnsureSuccessStatusCode();

            _logger.LogInformation("Document deleted: id={Id}, collection={Collection}", id, collection);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document");
            throw;
        }
    }

    public async Task<bool> CollectionExistsAsync(string collection, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"/collections/{collection}",
                ct);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking collection existence");
            return false;
        }
    }

    public async Task CreateCollectionAsync(string collection, int dimension, CancellationToken ct = default)
    {
        try
        {
            var payload = new
            {
                vectors = new
                {
                    size = dimension,
                    distance = "Cosine"
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PutAsync(
                $"/collections/{collection}",
                content,
                ct);

            response.EnsureSuccessStatusCode();

            _logger.LogInformation(
                "Collection created: collection={Collection}, dimension={Dimension}",
                collection, dimension);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating collection");
            throw;
        }
    }

    private object? BuildFilter(VectorSearchQuery query)
    {
        if (query.Filter == null && query.ContentTypes == null)
            return null;

        var filters = new List<object>();

        if (query.ContentTypes?.Length > 0)
        {
            var contentTypeOrConditions = query.ContentTypes
                .Select(ct => new { key = "content_type", match = new { value = ct } })
                .ToList();

            if (contentTypeOrConditions.Count == 1)
                filters.Add(contentTypeOrConditions[0]);
            else
                filters.Add(new { should = contentTypeOrConditions });
        }

        return filters.Count > 0 ? new { must = filters } : null;
    }

    private Dictionary<string, string> ExtractMetadata(JsonElement payloadElement)
    {
        var metadata = new Dictionary<string, string>();

        if (payloadElement.TryGetProperty("metadata", out var metaElement))
        {
            foreach (var prop in metaElement.EnumerateObject())
            {
                metadata[prop.Name] = prop.Value.GetString() ?? string.Empty;
            }
        }

        return metadata;
    }
}

/// <summary>
/// Interface for embedding generation
/// </summary>
public interface IEmbeddingService
{
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
}

/// <summary>
/// Vector database service extensions
/// </summary>
public static class VectorDbServiceExtensions
{
    public static IServiceCollection AddVectorDbService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var config = configuration.GetSection(VectorDbConfig.SectionName).Get<VectorDbConfig>()
                    ?? new VectorDbConfig();

        services.AddSingleton(config);

        switch (config.Provider.ToLower())
        {
            case "qdrant":
                services.AddHttpClient<IVectorDbService, QdrantVectorDbService>();
                break;
            default:
                throw new NotSupportedException($"Vector DB provider '{config.Provider}' is not configured");
        }

        return services;
    }
}
