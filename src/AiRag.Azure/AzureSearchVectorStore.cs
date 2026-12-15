using System.Text.RegularExpressions;
using AiRag.Core.Chunking;
using AiRag.Core.Storage;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;

namespace AiRag.Azure
{
    public sealed partial class AzureSearchVectorStore : IVectorStore
    {
        private const string FIELD_ID = "id";
        private const string FIELD_DOCUMENT_ID = "documentId";
        private const string FIELD_TITLE = "title";
        private const string FIELD_INDEX = "index";
        private const string FIELD_CONTENT = "content";
        private const string FIELD_VECTOR = "vector";
        private const string VECTOR_PROFILE = "vector-profile";
        private const string VECTOR_ALGORITHM = "hnsw";

        private readonly SearchIndexClient _indexClient;
        private readonly SearchClient _searchClient;
        private readonly string _indexName;
        private bool _created;

        public AzureSearchVectorStore(AzureOptions options)
        {
            var credential = new AzureKeyCredential(options.SearchApiKey);
            _indexName = options.SearchIndex;
            _indexClient = new SearchIndexClient(new Uri(options.SearchEndpoint), credential);
            _searchClient = _indexClient.GetSearchClient(_indexName);
        }

        public async Task EnsureCreatedAsync(int dimensions, CancellationToken cancellationToken = default)
        {
            if (_created)
            {
                return;
            }
            var index = new SearchIndex(_indexName)
            {
                Fields =
                {
                    new SimpleField(FIELD_ID, SearchFieldDataType.String) { IsKey = true },
                    new SimpleField(FIELD_DOCUMENT_ID, SearchFieldDataType.String) { IsFilterable = true },
                    new SearchableField(FIELD_TITLE),
                    new SimpleField(FIELD_INDEX, SearchFieldDataType.Int32),
                    new SearchableField(FIELD_CONTENT),
                    new VectorSearchField(FIELD_VECTOR, dimensions, VECTOR_PROFILE)
                },
                VectorSearch = new VectorSearch
                {
                    Profiles = { new VectorSearchProfile(VECTOR_PROFILE, VECTOR_ALGORITHM) },
                    Algorithms = { new HnswAlgorithmConfiguration(VECTOR_ALGORITHM) }
                }
            };
            await _indexClient.CreateOrUpdateIndexAsync(index, cancellationToken: cancellationToken);
            _created = true;
        }

        public async Task UpsertAsync(IReadOnlyList<EmbeddedChunk> chunks, CancellationToken cancellationToken = default)
        {
            var documents = chunks.Select(c => new SearchDocument
            {
                [FIELD_ID] = ToKey(c.Chunk.Id),
                [FIELD_DOCUMENT_ID] = c.Chunk.DocumentId,
                [FIELD_TITLE] = c.Chunk.Title,
                [FIELD_INDEX] = c.Chunk.Index,
                [FIELD_CONTENT] = c.Chunk.Content,
                [FIELD_VECTOR] = c.Vector.ToArray()
            });
            await _searchClient.MergeOrUploadDocumentsAsync(documents, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<ScoredChunk>> SearchAsync(string queryText, ReadOnlyMemory<float> queryVector, int top, CancellationToken cancellationToken = default)
        {
            var options = new SearchOptions
            {
                Size = top,
                Select = { FIELD_ID, FIELD_DOCUMENT_ID, FIELD_TITLE, FIELD_INDEX, FIELD_CONTENT },
                VectorSearch = new VectorSearchOptions
                {
                    Queries = { new VectorizedQuery(queryVector) { KNearestNeighborsCount = top, Fields = { FIELD_VECTOR } } }
                }
            };
            var response = await _searchClient.SearchAsync<SearchDocument>(queryText, options, cancellationToken);
            var results = new List<ScoredChunk>();
            await foreach (var result in response.Value.GetResultsAsync().WithCancellation(cancellationToken))
            {
                var document = result.Document;
                var chunk = new DocumentChunk(
                    document.GetString(FIELD_ID),
                    document.GetString(FIELD_DOCUMENT_ID),
                    document.GetString(FIELD_TITLE),
                    document.GetInt32(FIELD_INDEX) ?? 0,
                    document.GetString(FIELD_CONTENT));
                results.Add(new ScoredChunk(chunk, result.Score ?? 0));
            }
            return results;
        }

        private static string ToKey(string id)
        {
            return InvalidKeyCharsRegex().Replace(id, "_");
        }

        [GeneratedRegex("[^A-Za-z0-9_=-]")]
        private static partial Regex InvalidKeyCharsRegex();
    }
}
