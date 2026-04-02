namespace CopilotManagedLeaksApp {
    // Static publisher using weak references to allow subscribers to be collected
    public static class NotificationHubWithWeakReference {
        private static readonly List<(WeakReference<object>, Action<object, string>)> _weakSubscribers = new();
        private static readonly object _lock = new();

        public static void Subscribe(object subscriber, Action<object, string> handler) {
            lock (_lock) {
                // Store weak reference to the subscriber object itself
                _weakSubscribers.Add((new WeakReference<object>(subscriber), handler));
            }
        }

        public static void Push(string payload) {
            List<(object target, Action<object, string> handler)> aliveHandlers = new();

            lock (_lock) {
                // Collect alive handlers and remove dead ones
                _weakSubscribers.RemoveAll(tuple => {
                    if (tuple.Item1.TryGetTarget(out var target)) {
                        aliveHandlers.Add((target, tuple.Item2));
                        return false; // Keep alive
                    }
                    return true; // Remove dead
                });
            }

            // Invoke outside the lock
            foreach (var (target, handler) in aliveHandlers) {
                try {
                    handler(target, payload);
                } catch {
                    // Ignore errors from dead handlers
                }
            }
        }
    }
}