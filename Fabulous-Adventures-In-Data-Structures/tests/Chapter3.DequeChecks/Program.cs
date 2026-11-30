using System.Collections;
using chapter_3;

var empty = Deque<int>.Empty;
var three = empty.PushRight(1).PushRight(2).PushRight(3);
Check(three.PopLeft(), [2, 3]);
Check(three, [1, 2, 3]);

// Grow both fingers, then pop until the recursively nested middle is empty.
IDeque<int> deque = empty;
var model = new List<int>();
for (int i = 1; i <= 80; i++)
{
    deque = deque.PushRight(i).PushLeft(-i);
    model.Insert(0, -i);
    model.Add(i);
    Check(deque, model);
}
var snapshot = deque;
var original = model.ToArray();
while (model.Count > 0)
{
    deque = deque.PopLeft().PopRight();
    model.RemoveAt(0);
    model.RemoveAt(model.Count - 1);
    Check(deque, model);
}
Check(snapshot, original);

// Build toward the join so that all combinations of one- to four-item fingers meet.
int[] lengths = [0, 1, 2, 3, 4, 5, 6, 7, 8, 39, 80];
foreach (int leftLength in lengths)
{
    var leftItems = Enumerable.Range(0, leftLength).ToArray();
    var left = leftItems.Aggregate(empty, (q, x) => q.PushRight(x));
    foreach (int rightLength in lengths)
    {
        var rightItems = Enumerable.Range(leftLength, rightLength).ToArray();
        var right = rightItems.Reverse().Aggregate(empty, (q, x) => q.PushLeft(x));
        var expected = leftItems.Concat(rightItems).ToArray();
        var joined = left.Concatenate(right);
        Check(joined, expected);
        for (int i = 0; i < expected.Length; i++)
        {
            if (joined.Left() != expected[i])
                throw new InvalidOperationException("Concatenated deque changed order during removal");
            joined = joined.PopLeft();
        }
        Check(joined, []);
        Check(left, leftItems);
        Check(right, rightItems);
    }
}

// Concatenate accepts any IDeque<T>, including a different implementation.
var wrapped = new WrappedDeque(three);
Check(empty.Concatenate(wrapped), [1, 2, 3]);
Check(empty.PushLeft(0).Concatenate(wrapped), [0, 1, 2, 3]);
Check(empty.PushLeft(0).PushLeft(-1).Concatenate(wrapped), [-1, 0, 1, 2, 3]);
Check(wrapped, [1, 2, 3]);
Console.WriteLine("Chapter 3 deque checks passed.");

static void Check(IDeque<int> actual, IReadOnlyList<int> expected)
{
    if (actual.IsEmpty() != (expected.Count == 0) || !actual.SequenceEqual(expected))
        throw new InvalidOperationException($"Expected [{string.Join(", ", expected)}], got [{string.Join(", ", actual)}]");
    if (expected.Count > 0 && (actual.Left() != expected[0] || actual.Right() != expected[^1]))
        throw new InvalidOperationException("Deque ends disagree with its contents");
}

sealed class WrappedDeque(IDeque<int> inner) : IDeque<int>
{
    public bool IsEmpty() => inner.IsEmpty();
    public int Left() => inner.Left();
    public int Right() => inner.Right();
    public IDeque<int> PushLeft(int value) => inner.PushLeft(value);
    public IDeque<int> PushRight(int value) => inner.PushRight(value);
    public IDeque<int> PopLeft() => inner.PopLeft();
    public IDeque<int> PopRight() => inner.PopRight();
    public IDeque<int> Concatenate(IDeque<int> items) => inner.Concatenate(items);
    public IEnumerator<int> GetEnumerator() => inner.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
