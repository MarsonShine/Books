using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExceptionInAsync {
    public class MultipleException {
        public async Task HandleException() {
            var first = Task.FromException(new InvalidOperationException("First operation failed."));
            var second = Task.FromException(new FormatException("Second operation failed."));
            foreach (var error in await CollectFailuresAsync(first, second)) {
                Console.WriteLine(error.Message);
            }
        }

        public static async Task<IReadOnlyList<Exception>> CollectFailuresAsync(params Task[] tasks) {
            Task all = Task.WhenAll(tasks);
            try {
                await all;
            } catch when (all.IsFaulted) {
                return all.Exception.InnerExceptions;
            }
            return Array.Empty<Exception>();
        }
    }
}
