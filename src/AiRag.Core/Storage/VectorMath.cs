namespace AiRag.Core.Storage
{
    public static class VectorMath
    {
        public static double CosineSimilarity(ReadOnlySpan<float> left, ReadOnlySpan<float> right)
        {
            if (left.Length != right.Length || left.Length == 0)
            {
                return 0;
            }
            double dot = 0, leftNorm = 0, rightNorm = 0;
            for (var i = 0; i < left.Length; i++)
            {
                dot += left[i] * right[i];
                leftNorm += left[i] * left[i];
                rightNorm += right[i] * right[i];
            }
            return leftNorm == 0 || rightNorm == 0 ? 0 : dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
        }

        public static void Normalize(Span<float> vector)
        {
            double sum = 0;
            foreach (var value in vector)
            {
                sum += value * value;
            }
            if (sum == 0)
            {
                return;
            }
            var norm = (float)Math.Sqrt(sum);
            for (var i = 0; i < vector.Length; i++)
            {
                vector[i] /= norm;
            }
        }
    }
}
