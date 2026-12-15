using System.Collections.Concurrent;
using System.Diagnostics;
using AiRag.Core.Local;
using AiRag.Core.Rag;
using AiRag.Core.Storage;

namespace AiRag.Tests
{
    public class RagStreamingAndTelemetryTests
    {
        private static async Task<RagService> CreateSeededServiceAsync()
        {
            var rag = new RagService(new InMemoryVectorStore(), new HashingEmbeddingGenerator(), new ExtractiveChatClient(), new RagOptions { Top = 2 });
            await rag.IngestAsync("rockets", "Cohetes", "Los cohetes orbitales queman combustible líquido.");
            return rag;
        }

        [Fact]
        public async Task AskStreaming_DeltasRebuildTheNonStreamingAnswer()
        {
            var rag = await CreateSeededServiceAsync();
            var expected = await rag.AskAsync("¿Qué queman los cohetes?");

            var streaming = await rag.AskStreamingAsync("¿Qué queman los cohetes?");
            var deltas = new List<string>();
            await foreach (var delta in streaming.Deltas)
            {
                deltas.Add(delta);
            }

            Assert.True(deltas.Count > 1);
            Assert.Equal(expected.Answer, string.Concat(deltas).TrimEnd());
            Assert.Equal(expected.Citations.Select(c => c.ChunkId), streaming.Citations.Select(c => c.ChunkId));
        }

        [Fact]
        public async Task Search_EmitsActivityWithResultTags()
        {
            var rag = await CreateSeededServiceAsync();
            var activities = new ConcurrentQueue<Activity>();
            using var listener = new ActivityListener
            {
                ShouldListenTo = source => source.Name == RagTelemetry.SOURCE_NAME,
                Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
                ActivityStopped = activities.Enqueue
            };
            ActivitySource.AddActivityListener(listener);
            using var root = new Activity("test-root").Start();

            await rag.SearchAsync("cohetes");

            var search = Assert.Single(activities, a => a.OperationName == RagTelemetry.ACTIVITY_SEARCH && a.TraceId == root.TraceId);
            Assert.Equal(1, search.GetTagItem(RagTelemetry.TAG_RESULTS));
            Assert.Equal(2, search.GetTagItem(RagTelemetry.TAG_TOP));
        }
    }
}
