using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ByteDance.PICO.Enterprise
{
    internal sealed class ListenerProxyRegistry<TCallback, TProxy>
        where TCallback : class
        where TProxy : class
    {
        private readonly object gate = new object();
        private readonly Dictionary<TCallback, Entry> proxies =
            new Dictionary<TCallback, Entry>(ReferenceIdentityComparer<TCallback>.Instance);

        internal TProxy GetOrAdd(
            TCallback callback,
            Func<TCallback, TProxy> factory,
            out bool created)
        {
            lock (gate)
            {
                if (proxies.TryGetValue(callback, out Entry entry))
                {
                    created = false;
                    return entry.Proxy;
                }

                TProxy proxy = factory(callback);
                proxies.Add(callback, new Entry(proxy, true));
                created = true;
                return proxy;
            }
        }

        internal TProxy BeginRegistration(
            TCallback callback,
            Func<TCallback, TProxy> factory,
            out bool created,
            out long generation)
        {
            lock (gate)
            {
                if (!proxies.TryGetValue(callback, out Entry entry))
                {
                    entry = new Entry(factory(callback), false);
                    proxies.Add(callback, entry);
                    created = true;
                }
                else
                {
                    created = false;
                }

                generation = entry.BeginOperation(true);
                return entry.Proxy;
            }
        }

        internal void CompleteRegistration(
            TCallback callback,
            TProxy proxy,
            long generation,
            bool created,
            bool success)
        {
            CompleteOperation(callback, proxy, generation, success);
        }

        internal bool TryGet(TCallback callback, out TProxy proxy)
        {
            lock (gate)
            {
                if (callback == null)
                {
                    proxy = null;
                    return false;
                }

                if (proxies.TryGetValue(callback, out Entry entry))
                {
                    proxy = entry.Proxy;
                    return true;
                }

                proxy = null;
                return false;
            }
        }

        internal bool TryBeginUnregister(
            TCallback callback,
            out TProxy proxy,
            out long generation)
        {
            lock (gate)
            {
                if (callback == null || !proxies.TryGetValue(callback, out Entry entry))
                {
                    proxy = null;
                    generation = 0;
                    return false;
                }

                proxy = entry.Proxy;
                generation = entry.BeginOperation(false);
                return true;
            }
        }

        internal void CompleteUnregister(
            TCallback callback,
            TProxy proxy,
            long generation,
            bool success)
        {
            CompleteOperation(callback, proxy, generation, success);
        }

        internal bool Remove(TCallback callback, TProxy expectedProxy)
        {
            lock (gate)
            {
                if (callback == null
                    || !proxies.TryGetValue(callback, out Entry entry)
                    || !ReferenceEquals(entry.Proxy, expectedProxy))
                {
                    return false;
                }

                return proxies.Remove(callback);
            }
        }

        internal void Clear()
        {
            lock (gate)
            {
                proxies.Clear();
            }
        }

        internal int Count
        {
            get
            {
                lock (gate)
                {
                    return proxies.Count;
                }
            }
        }

        private void CompleteOperation(
            TCallback callback,
            TProxy expectedProxy,
            long generation,
            bool success)
        {
            lock (gate)
            {
                if (callback != null
                    && proxies.TryGetValue(callback, out Entry entry)
                    && ReferenceEquals(entry.Proxy, expectedProxy)
                    && entry.CompleteOperation(generation, success))
                {
                    proxies.Remove(callback);
                }
            }
        }

        private sealed class Entry
        {
            private readonly Dictionary<long, bool> pendingOperations =
                new Dictionary<long, bool>();

            internal Entry(TProxy proxy, bool nativeRegistered)
            {
                Proxy = proxy;
                NativeRegistered = nativeRegistered;
            }

            internal TProxy Proxy { get; }
            internal long Generation { get; private set; }
            private bool NativeRegistered { get; set; }

            internal long BeginOperation(bool registeredOnSuccess)
            {
                long operation = ++Generation;
                pendingOperations.Add(operation, registeredOnSuccess);
                return operation;
            }

            internal bool CompleteOperation(long operation, bool success)
            {
                if (!pendingOperations.TryGetValue(
                        operation,
                        out bool registeredOnSuccess))
                {
                    return false;
                }

                pendingOperations.Remove(operation);
                if (success)
                {
                    NativeRegistered = registeredOnSuccess;
                }

                return pendingOperations.Count == 0 && !NativeRegistered;
            }
        }
    }

    internal sealed class ReferenceIdentityComparer<T> : IEqualityComparer<T>
        where T : class
    {
        internal static readonly ReferenceIdentityComparer<T> Instance =
            new ReferenceIdentityComparer<T>();

        private ReferenceIdentityComparer()
        {
        }

        public bool Equals(T left, T right)
        {
            return ReferenceEquals(left, right);
        }

        public int GetHashCode(T value)
        {
            return RuntimeHelpers.GetHashCode(value);
        }
    }
}
