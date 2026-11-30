using ExceptionInAsync;

await new MultipleException().HandleException().WaitAsync(TimeSpan.FromSeconds(3));

var first = new InvalidOperationException("first");
var second = new FormatException("second");
var pending = new TaskCompletionSource<object>();
var token = new CancellationToken(true);
Task<IReadOnlyList<Exception>> all = MultipleException.CollectFailuresAsync(
    Task.FromException(first), pending.Task, Task.FromCanceled(token));
if (all.IsCompleted) throw new Exception("WhenAll must wait for the last task.");
pending.SetException(second);
var errors = await all.WaitAsync(TimeSpan.FromSeconds(3));
if (errors.Count != 2 || !errors.Contains(first) || !errors.Contains(second))
    throw new Exception("Expected both original faults.");

var succeeded = await MultipleException.CollectFailuresAsync(Task.CompletedTask);
if (succeeded.Count != 0) throw new Exception("A successful group reported errors.");

var canceled = MultipleException.CollectFailuresAsync(Task.CompletedTask, Task.FromCanceled(token));
try {
    await canceled.WaitAsync(TimeSpan.FromSeconds(3));
    throw new Exception("Expected a canceled group.");
} catch (OperationCanceledException ex) when (ex.CancellationToken == token && canceled.IsCanceled) {
}

var originalError = Console.Error;
using var log = new FirstLineWriter();
Console.SetError(log);
try {
    var later = new TaskCompletionSource<object>();
    later.Task.ForgetSafety();
    if (log.Line.Task.IsCompleted) throw new Exception("An incomplete task was reported as a fault.");
    Task.CompletedTask.ForgetSafety();
    Task.FromCanceled(new CancellationToken(true)).ForgetSafety();
    later.SetException(new InvalidOperationException("background failure"));
    string line = await log.Line.Task.WaitAsync(TimeSpan.FromSeconds(3));
    if (!line.Contains("background failure")) throw new Exception("Wrong background fault.");
} finally {
    Console.SetError(originalError);
}
Console.WriteLine("Multiple failures, success, cancellation and background fault verified.");

sealed class FirstLineWriter : StringWriter {
    public TaskCompletionSource<string> Line { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public override void WriteLine(string value) => Line.TrySetResult(value);
}
