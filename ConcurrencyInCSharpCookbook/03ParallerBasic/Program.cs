using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace _03ParallerBasic {
    class Program {
        static async Task Main() {
            double[] array = { 1, 2, 3, 4 };
            ProcessArray(array);
            Console.WriteLine("Parallel.Invoke: " + string.Join(", ", array));

            int calls = 0;
            DoAction20Times(() => Interlocked.Increment(ref calls), CancellationToken.None);
            Console.WriteLine("Actions completed: " + calls);
            try {
                DoAction20Times(() => Interlocked.Increment(ref calls), new CancellationToken(true));
            } catch (OperationCanceledException) {
                Console.WriteLine("Calls after cancellation: " + calls);
            }

            int[] values = { 1, 2, 3, 4 };
            Console.WriteLine("Parallel.ForEach: " + ParallelSum(values));
            Console.WriteLine("PLINQ Sum: " + ParallelSumByLinq(values));
            Console.WriteLine("PLINQ Aggregate: " + ParallelSumByAggregate(values));
            Console.WriteLine("PLINQ ordered: " + string.Join(", ", MultiplyBy2(values, keepOrder: true)));
            Console.WriteLine("Attached children completed: " + await ParentTask());
        }

        static void ProcessArray(double[] array) {
            int middle = array.Length / 2;
            Parallel.Invoke(
                () => ProcessPartialArray(array, 0, middle),
                () => ProcessPartialArray(array, middle, array.Length));
        }

        static void ProcessPartialArray(double[] array, int begin, int end) {
            for (int i = begin; i < end; i++)
                array[i] *= 2;
        }

        public static void DoAction20Times(Action action, CancellationToken token) {
            Action[] actions = Enumerable.Repeat(action, 20).ToArray();
            Parallel.Invoke(new ParallelOptions { CancellationToken = token }, actions);
        }

        static int ParallelSum(IEnumerable<int> values) {
            int total = 0;
            Parallel.ForEach(values, () => 0,
                (item, state, subtotal) => subtotal + item,
                subtotal => Interlocked.Add(ref total, subtotal));
            return total;
        }

        static int ParallelSumByAggregate(IEnumerable<int> values) {
            return values.AsParallel().Aggregate(
                0,
                (subtotal, item) => subtotal + item,
                (left, right) => left + right,
                total => total);
        }

        static async Task<int> ParentTask() {
            int completed = 0;
            Task parent = Task.Factory.StartNew(() => {
                for (int i = 0; i < 2; i++) {
                    Task.Factory.StartNew(() => Interlocked.Increment(ref completed),
                        CancellationToken.None, TaskCreationOptions.AttachedToParent,
                        TaskScheduler.Default);
                }
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);

            await parent;
            return completed;
        }

        static IEnumerable<int> MultiplyBy2(IEnumerable<int> values, bool keepOrder) {
            var query = values.AsParallel();
            if (keepOrder) query = query.AsOrdered();
            return query.Select(item => item * 2);
        }

        static int ParallelSumByLinq(IEnumerable<int> values) {
            return values.AsParallel().Sum();
        }
    }
}
