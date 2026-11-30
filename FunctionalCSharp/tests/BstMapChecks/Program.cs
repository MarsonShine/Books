using Marsonshine.Functional.Data;

var source = Tree.Empty<int>().Insert(2).Insert(1).Insert(3);
var reversed = source.Map(x => -x);
foreach (var value in reversed.AsEnumerable())
    Require(reversed.Contains(value), $"Negated tree enumerates {value}, but Contains({value}) is false.");
Require(reversed.AsEnumerable().SequenceEqual(new[] { -3, -2, -1 }), "Negated keys must enumerate in order.");
Require(!reversed.Contains(1), "An unmapped source key should be absent.");
Require(reversed.Insert(-4).AsEnumerable().SequenceEqual(new[] { -4, -3, -2, -1 }), "Insert on a mapped tree failed.");
Require(source.AsEnumerable().SequenceEqual(new[] { 1, 2, 3 }), "Mapping changed the source tree.");

var asymmetric = source.Insert(5).Insert(4);
var identity = asymmetric.Map(x => x);
Require(identity.Equals(asymmetric), "Identity map must preserve the observable tree shape.");

// Equal sort keys can belong to different objects. Insert keeps the first such value.
var visits = new List<int>();
var byRemainder = asymmetric.Map(x =>
{
    visits.Add(x);
    return new Key(x % 3, x);
});
Require(visits.SequenceEqual(new[] { 1, 2, 3, 4, 5 }), "Map must visit each source value once in order.");
var expected = new[] { new Key(0, 3), new Key(1, 1), new Key(2, 2) };
Require(byRemainder.AsEnumerable().SequenceEqual(expected), "Map must order and deduplicate keys using CompareTo.");
foreach (var key in expected)
    Require(byRemainder.Contains(new Key(key.Remainder, 99)), "Lookup must use the target comparison.");
Require(asymmetric.Map(_ => 7).AsEnumerable().SequenceEqual(new[] { 7 }), "A constant map must have one key.");
Require(Tree.Empty<int>().Map<int, string>(_ => throw new Exception("Visited an empty tree")).IsEmpty,
        "Mapping an empty tree must yield an empty tree.");

Console.WriteLine("BST map checks passed.");

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed record Key(int Remainder, int Source) : IComparable<Key>
{
    public int CompareTo(Key other) => Remainder.CompareTo(other.Remainder);
}
