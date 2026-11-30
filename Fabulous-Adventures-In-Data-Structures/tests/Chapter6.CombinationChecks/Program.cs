using System.Numerics;
using chapter_6;

foreach (var (n, k, count) in new[] { (7, 2, 21), (3, 3, 1), (2, 4, 0) })
{
    int actual = Combinations.Combinations1(n, k).Count();
    if (actual != count)
        throw new InvalidOperationException($"Choosing {k} of {n}: expected {count} combinations, got {actual}.");
}

for (int n = -1; n <= 9; n++)
{
    for (int k = -1; k <= n + 2; k++)
    {
        // Increasing bit masks visit subsets in the chapter's right-to-left order.
        var expected = new List<int[]>();
        int maskCount = n < 0 ? 0 : 1 << n;
        for (int mask = 0; mask < maskCount; mask++)
        {
            if (BitOperations.PopCount((uint)mask) == k)
                expected.Add(Enumerable.Range(0, n).Where(i => (mask & (1 << i)) != 0).ToArray());
        }
        if (n.Choose(k) != expected.Count)
            throw new InvalidOperationException($"Choosing {k} of {n}: incorrect binomial coefficient.");

        Check("iterative", Combinations.Combinations1(n, k));
        Check("recursive", Combinations.Combinations2(n, k));

        void Check(string algorithm, IEnumerable<IEnumerable<int>> combinations)
        {
            // Keep each result until the enumeration has finished to detect a reused work buffer.
            var actual = combinations.ToArray();
            if (actual.Length != expected.Count)
                throw new InvalidOperationException($"{algorithm} ({n}, {k}): expected {expected.Count}, got {actual.Length}.");
            for (int i = 0; i < actual.Length; i++)
                if (!actual[i].SequenceEqual(expected[i]))
                    throw new InvalidOperationException($"{algorithm} ({n}, {k}), result {i}: expected [{string.Join(", ", expected[i])}], got [{string.Join(", ", actual[i])}].");
        }
    }
}
if (67.Choose(33) != BigInteger.Parse("14226520737620288370"))
    throw new InvalidOperationException("67 choose 33 must be exact beyond the signed 64-bit range.");
Console.WriteLine("Both enumerators and their counts match the ordered subsets.");
