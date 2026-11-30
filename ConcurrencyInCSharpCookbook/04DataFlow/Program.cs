using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace _04DataFlow {
    class Program {
        static async Task Main() {
            int[] sequential = await RunPipeline(new[] { 10, 10, 10, 10 }, 1);
            Console.WriteLine("Sequential pipeline: " + string.Join(", ", sequential));

            await HandleBlockFault();
            await HandlePropagatedFault();

            int[] parallel = await RunPipeline(new[] { 10, 11, 12, 13 }, 2);
            Console.WriteLine("Parallel pipeline: " + string.Join(", ", parallel));
            Console.WriteLine("Available after unlink: " + await ReleaseBlock());

            var custom = CreateCustomBlock();
            await custom.SendAsync(10);
            custom.Complete();
            Console.WriteLine("Custom block: " + await custom.ReceiveAsync());
            await custom.Completion;
        }

        static async Task<int[]> RunPipeline(int[] values, int parallelism) {
            var options = new ExecutionDataflowBlockOptions {
                BoundedCapacity = 2,
                MaxDegreeOfParallelism = parallelism
            };
            var multiply = new TransformBlock<int, int>(item => item * 2, options);
            var subtract = new TransformBlock<int, int>(item => item - 2);
            var results = new List<int>();
            var collect = new ActionBlock<int>(results.Add);
            var link = new DataflowLinkOptions { PropagateCompletion = true };
            multiply.LinkTo(subtract, link);
            subtract.LinkTo(collect, link);

            foreach (int value in values) {
                if (!await multiply.SendAsync(value))
                    throw new InvalidOperationException("Pipeline declined an input.");
            }
            multiply.Complete();
            await collect.Completion;
            return results.ToArray();
        }

        static int DoubleExceptOne(int item) {
            if (item == 1) throw new InvalidOperationException("input 1");
            return item * 2;
        }

        static async Task HandleBlockFault() {
            var block = new TransformBlock<int, int>(DoubleExceptOne);
            block.Post(1);
            block.Complete();
            try {
                await block.Completion;
            } catch (InvalidOperationException error) {
                Console.WriteLine("Source fault: " + error.Message);
            }
        }

        static async Task HandlePropagatedFault() {
            var source = new TransformBlock<int, int>(DoubleExceptOne);
            var sink = new ActionBlock<int>(item => Console.WriteLine(item));
            source.LinkTo(sink, new DataflowLinkOptions { PropagateCompletion = true });
            source.Post(1);
            source.Complete();
            try {
                await sink.Completion;
            } catch (AggregateException error) {
                foreach (var cause in error.Flatten().InnerExceptions)
                    Console.WriteLine("Propagated fault: " + cause.Message);
            }
        }

        static async Task<int> ReleaseBlock() {
            var source = new BufferBlock<int>();
            var target = new BufferBlock<int>();
            using (source.LinkTo(target)) {
                source.Post(1);
                await target.ReceiveAsync();
            }
            source.Post(2);
            source.Complete();
            int value = await source.ReceiveAsync();
            await source.Completion;
            return value;
        }

        static IPropagatorBlock<int, int> CreateCustomBlock() {
            var multiply = new TransformBlock<int, int>(item => item * 2);
            var add = new TransformBlock<int, int>(item => item + 2);
            var divide = new TransformBlock<int, int>(item => item / 2);
            var link = new DataflowLinkOptions { PropagateCompletion = true };
            multiply.LinkTo(add, link);
            add.LinkTo(divide, link);
            return DataflowBlock.Encapsulate(multiply, divide);
        }
    }
}
