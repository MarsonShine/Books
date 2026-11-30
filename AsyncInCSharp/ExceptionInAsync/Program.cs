using System;
using System.Threading.Tasks;

namespace ExceptionInAsync {
    class Program {
        static async Task Main(string[] args) {
            await new MultipleException().HandleException();
        }

        public void SyncThrowException() {

        }

        private Task<int> GetIntegerAsync(int number) {
            if (number == 0) throw new ArgumentException(nameof(number));
            return GetIntegerInternalAsync(number);
        }

        private Task<int> GetIntegerInternalAsync(int number) {
            return Task.FromResult(number);
        }

        private async void AlexsMethod() {
            try {
                await DelayForever();
            } finally {
                //
            }
        }

        private Task DelayForever() {
            return new TaskCompletionSource<object>().Task;
        }
    }
}