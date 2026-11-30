using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GCPool {
    public class PoolManager {
        private sealed class Pool {
            public readonly Stack<IPoolableObject> Items = new Stack<IPoolableObject>();
            public int PooledSize;
        }

        private sealed class ByReference : IEqualityComparer<IPoolableObject> {
            public bool Equals(IPoolableObject x, IPoolableObject y) => ReferenceEquals(x, y);
            public int GetHashCode(IPoolableObject value) => RuntimeHelpers.GetHashCode(value);
        }

        private const int MaxSizePerType = 10 * 1024 * 1024;
        private readonly Dictionary<Type, Pool> pools = new Dictionary<Type, Pool>();
        // Record exactly the charge made at return, keyed by instance rather than value equality.
        private readonly Dictionary<IPoolableObject, int> retainedSizes =
            new Dictionary<IPoolableObject, int>(new ByReference());

        public int TotalCount => retainedSizes.Count;

        public T GetObject<T>()
        where T : class, IPoolableObject, new() {
            T value;
            if (pools.TryGetValue(typeof(T), out Pool pool) && pool.Items.Count > 0) {
                value = (T)pool.Items.Pop();
                retainedSizes.Remove(value, out int size);
                pool.PooledSize -= size;
            } else {
                value = new T();
            }
            value.SetPoolManager(this);
            return value;
        }

        public void ReturnObject<T>(T value)
        where T : class, IPoolableObject, new() {
            if (retainedSizes.ContainsKey(value)) return;
            value.Reset();
            value.SetPoolManager(null);
            int size = value.Size;
            if (size < 0 || size > MaxSizePerType) return;

            Type type = value.GetType();
            if (!pools.TryGetValue(type, out Pool pool)) {
                pool = new Pool();
                pools.Add(type, pool);
            }
            if (size > MaxSizePerType - pool.PooledSize) return;

            pool.Items.Push(value);
            retainedSizes.Add(value, size);
            pool.PooledSize += size;
        }
    }
}
