using AiRag.Core.Storage;
using Microsoft.Extensions.AI;

namespace AiRag.Core.Local
{
    public sealed class HashingEmbeddingGenerator : IEmbeddingGenerator<string, Embedding<float>>
    {
        public const int DIMENSIONS = 512;

        public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
        {
            var embeddings = new GeneratedEmbeddings<Embedding<float>>(values.Select(v => new Embedding<float>(Embed(v))));
            return Task.FromResult(embeddings);
        }

        public object? GetService(Type serviceType, object? serviceKey = null)
        {
            return serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;
        }

        public void Dispose()
        {
        }

        private static float[] Embed(string text)
        {
            var vector = new float[DIMENSIONS];
            foreach (var word in Tokenizer.Tokenize(text))
            {
                vector[StableHash(word) % DIMENSIONS] += 1f;
            }
            VectorMath.Normalize(vector);
            return vector;
        }

        private static uint StableHash(string value)
        {
            var hash = 2166136261;
            foreach (var character in value)
            {
                hash = (hash ^ character) * 16777619;
            }
            return hash;
        }
    }
}
