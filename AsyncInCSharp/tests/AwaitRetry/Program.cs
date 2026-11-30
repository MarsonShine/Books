using System.Net;
using AwaitWhatActuallyToDo;

var timeout = new WebException("First attempt", WebExceptionStatus.Timeout);
var secondError = new WebException("Second attempt", WebExceptionStatus.ConnectFailure);
var cancellation = new CancellationToken(true);

async Task ExpectAttempts(int expectedCalls, params Task[] attempts) {
    int calls = 0;
    Task operation = WhereAwaitCanNotBeUsed.RetryOnceAsync(() => attempts[calls++]);
    Task last = attempts[expectedCalls - 1];
    try {
        await operation.WaitAsync(TimeSpan.FromSeconds(3));
    } catch (OperationCanceledException ex) when (last.IsCanceled && ex.CancellationToken == cancellation) {
    } catch (Exception ex) when (last.IsFaulted && ReferenceEquals(ex, last.Exception.InnerException)) {
    }
    if (calls != expectedCalls || operation.Status != last.Status)
        throw new Exception($"Expected {expectedCalls} attempts and {last.Status}, got {calls} and {operation.Status}.");
}

await ExpectAttempts(1, Task.CompletedTask);
await ExpectAttempts(2, Task.FromException(timeout), Task.CompletedTask);
await ExpectAttempts(2, Task.FromException(timeout), Task.FromException(secondError));
await ExpectAttempts(1, Task.FromCanceled(cancellation));
await ExpectAttempts(2, Task.FromException(timeout), Task.FromCanceled(cancellation));
await ExpectAttempts(1, Task.FromException(new InvalidOperationException("Not a network failure")));

var firstAttempt = new TaskCompletionSource<object>();
var secondAttempt = new TaskCompletionSource<object>();
var retried = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
int calls = 0;
Task retry = WhereAwaitCanNotBeUsed.RetryOnceAsync(() => {
    if (++calls == 1) return firstAttempt.Task;
    retried.SetResult(null);
    return secondAttempt.Task;
});
if (retry.IsCompleted || calls != 1) throw new Exception("First attempt was not awaited.");
firstAttempt.SetException(new WebException("Connection failed", WebExceptionStatus.ConnectFailure));
await retried.Task.WaitAsync(TimeSpan.FromSeconds(3));
if (retry.IsCompleted) throw new Exception("Second attempt was not awaited.");
secondAttempt.SetResult(null);
await retry.WaitAsync(TimeSpan.FromSeconds(3));
Console.WriteLine("Retry attempts, second failure and cancellation verified.");
