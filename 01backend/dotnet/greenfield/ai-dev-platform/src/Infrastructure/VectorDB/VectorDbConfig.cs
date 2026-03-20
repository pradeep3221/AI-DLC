namespace AiDevPlatform.Infrastructure.VectorDB;

/// <summary>
/// Configuration for Vector Database (Qdrant)
/// </summary>
public class VectorDbConfig
{
    public const string SectionName = "VectorDbConfig";

    /// <summary>
    /// Vector DB provider: "qdrant", "pinecone", "weaviate", "milvus"
    /// </summary>
    public string Provider { get; set; } = "qdrant";

    /// <summary>
    /// Connection endpoint (e.g., http://localhost:6333 for Qdrant)
    /// </summary>
    public string Endpoint { get; set; } = "http://localhost:6333";

    /// <summary>
    /// API key (if required by provider)
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// Embedding model to use (text-embedding-3-small, all-MiniLM-L6-v2, etc.)
    /// </summary>
    public string EmbeddingModel { get; set; } = "text-embedding-3-small";

    /// <summary>
    /// Embedding provider: "openai", "hugging-face", "ollama"
    /// </summary>
    public string EmbeddingProvider { get; set; } = "openai";

    /// <summary>
    /// Size of embedding vectors
    /// </summary>
    public int EmbeddingDimension { get; set; } = 1536; // OpenAI embedding size

    /// <summary>
    /// Default collection name for code documents
    /// </summary>
    public string DefaultCollection { get; set; } = "code-documents";

    /// <summary>
    /// Similarity threshold for search results (0-1)
    /// </summary>
    public double SimilarityThreshold { get; set; } = 0.7;

    /// <summary>
    /// Maximum number of results to return per search
    /// </summary>
    public int MaxSearchResults { get; set; } = 10;

    /// <summary>
    /// Enable automatic collection creation if not exists
    /// </summary>
    public bool AutoCreateCollections { get; set; } = true;

    /// <summary>
    /// Connection timeout in seconds
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}

/// <summary>
/// Document representation for vector database
/// </summary>
public class VectorDocument
{
    /// <summary>
    /// Unique document identifier
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Document content/text
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Embedding vector (computed separately)
    /// </summary>
    public float[]? Embedding { get; set; }

    /// <summary>
    /// Document metadata (file path, class name, etc.)
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; } = new();

    /// <summary>
    /// Content type: "code", "documentation", "test", "comment"
    /// </summary>
    public string ContentType { get; set; } = "code";

    /// <summary>
    /// Document creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Source file path or URL
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// Language (csharp, typescript, python, etc.)
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Confidence score or relevance
    /// </summary>
    public double Score { get; set; } = 1.0;
}

/// <summary>
/// Search result containing document and relevance score
/// </summary>
public class SearchResult
{
    public VectorDocument Document { get; set; } = new();
    public double Similarity { get; set; }
    public int RankPosition { get; set; }
}

/// <summary>
/// Search query for vector database
/// </summary>
public class VectorSearchQuery
{
    /// <summary>
    /// Text query to search for
    /// </summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>
    /// Number of results to return
    /// </summary>
    public int Limit { get; set; } = 10;

    /// <summary>
    /// Minimum similarity threshold (0-1)
    /// </summary>
    public double? MinSimilarity { get; set; }

    /// <summary>
    /// Collection to search in (optional, uses default if not specified)
    /// </summary>
    public string? Collection { get; set; }

    /// <summary>
    /// Metadata filter (e.g., { "language": "csharp" })
    /// </summary>
    public Dictionary<string, string>? Filter { get; set; }

    /// <summary>
    /// Content types to filter by (code, documentation, test, comment)
    /// </summary>
    public string[]? ContentTypes { get; set; }
}

/// <summary>
/// Document indexing request
/// </summary>
public class IndexRequest
{
    /// <summary>
    /// Documents to index
    /// </summary>
    public List<VectorDocument> Documents { get; set; } = new();

    /// <summary>
    /// Collection to index into
    /// </summary>
    public string Collection { get; set; } = "default";

    /// <summary>
    /// Whether to update existing documents
    /// </summary>
    public bool Upsert { get; set; } = true;

    /// <summary>
    /// Batch size for indexing
    /// </summary>
    public int BatchSize { get; set; } = 100;
}

/// <summary>
/// Indexing result
/// </summary>
public class IndexResult
{
    /// <summary>
    /// Number of documents successfully indexed
    /// </summary>
    public int IndexedCount { get; set; }

    /// <summary>
    /// Number of documents that failed
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// Operation duration
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Errors that occurred during indexing
    /// </summary>
    public List<string> Errors { get; set; } = new();
}
