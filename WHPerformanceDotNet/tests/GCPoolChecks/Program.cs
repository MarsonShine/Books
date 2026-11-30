using GCPool;

const int limit = 10 * 1024 * 1024;
var pool = new PoolManager();
var buffer = pool.GetObject<MyPoolObject>();
var data = new byte[16 * 1024];
buffer.Data = data;
for (int i = 0; i < 4; i++)
{
    buffer.UsableLength = 128;
    buffer.Dispose();
    Require(pool.TotalCount == 1, "A returned 16 KiB buffer should remain available.");
    var next = pool.GetObject<MyPoolObject>();
    Require(ReferenceEquals(next, buffer) && ReferenceEquals(next.Data, data) && next.UsableLength == 0, "Rent should reuse the reset buffer.");
    Require(pool.TotalCount == 0, "Rented buffers do not count toward pool capacity.");
}

pool.ReturnObject(buffer);
buffer.Dispose();
pool.ReturnObject(buffer);
Require(pool.TotalCount == 1, "Returning one lease repeatedly must not duplicate its entry.");
var first = pool.GetObject<MyPoolObject>();
var second = pool.GetObject<MyPoolObject>();
Require(ReferenceEquals(first, buffer) && !ReferenceEquals(first, second), "Two outstanding rentals shared an object.");

var budgets = new PoolManager();
var half = budgets.GetObject<SizedItem>();
var otherHalf = budgets.GetObject<SizedItem>();
var extra = budgets.GetObject<SizedItem>();
half.RetainedBytes = otherHalf.RetainedBytes = limit / 2;
extra.RetainedBytes = 1;
budgets.ReturnObject(half);
budgets.ReturnObject(otherHalf);
budgets.ReturnObject(extra);
Require(budgets.TotalCount == 2, "Exact per-type capacity should fit; the next byte should not.");
var oversized = new SizedItem { RetainedBytes = int.MaxValue };
budgets.ReturnObject(oversized);
Require(budgets.TotalCount == 2, "An oversized return must not overflow the capacity check.");
var independent = budgets.GetObject<DerivedItem>();
independent.RetainedBytes = limit;
budgets.ReturnObject<SizedItem>(independent);
Require(budgets.TotalCount == 3 && ReferenceEquals(budgets.GetObject<DerivedItem>(), independent),
    "A derived object's runtime type must have its own budget, even when returned through its base type.");

var reused = budgets.GetObject<SizedItem>();
Require(ReferenceEquals(reused, otherHalf), "Expected the most recently returned item.");
reused.RetainedBytes = limit / 2;
reused.WorkingBytes = limit;
budgets.ReturnObject(reused);
Require(budgets.TotalCount == 2, "Charge retained bytes after Reset and free the previous charge on rent.");
Require(ReferenceEquals(budgets.GetObject<SizedItem>(), reused), "Repeated rentals exhausted the budget.");
Require(ReferenceEquals(budgets.GetObject<SizedItem>(), half), "Distinct objects comparing equal must both be reusable.");
Console.WriteLine("Object pool reuse, single return and per-type capacity verified.");

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

class SizedItem : IPoolableObject
{
    public int RetainedBytes { get; set; }
    public int WorkingBytes { get; set; }
    public int Size => Math.Max(WorkingBytes, RetainedBytes);
    public void Reset() => WorkingBytes = 0;
    public void SetPoolManager(PoolManager manager) { }
    public void Dispose() { }
    public override bool Equals(object other) => other is SizedItem;
    public override int GetHashCode() => 0;
}

sealed class DerivedItem : SizedItem { }
