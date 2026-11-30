using System;
using System.Threading;
using System.Threading.Tasks;

namespace ExceptionInAsync {
    public class FireAndForget {
    }

    public static class TaskExtension {
        public static void ForgetSafety(this Task task) {
            _ = task.ContinueWith(failed => Console.Error.WriteLine(failed.Exception),
                CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
        }
    }
}
