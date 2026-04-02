namespace CopilotManagedLeaksApp
{
    /// <summary>
    /// Demonstrates memory leak via static event subscription.
    /// Subscribes to NotificationHub but never unsubscribes, preventing garbage collection.
    /// </summary>
    public class EventSubscriberWithWeakReference {
        private readonly Func<string> _keyFactory;
        private readonly byte[] _data = new byte[1024 * 50]; // 50KB payload to make leak visible

        public EventSubscriberWithWeakReference(string id) {

            // Subscribe with weak reference to this instance
            NotificationHubWithWeakReference.Subscribe(this, OnMessageStatic);

            var prefix = $"key-{id}-";
            _keyFactory = () => prefix + DateTime.UtcNow.Ticks;
            Task.Delay(1).Wait(); // Simulate some startup delay
        }

        private static void OnMessageStatic(object target, string payload) {
            // Cast back to EventSubscriber and call instance method
            ((EventSubscriberWithWeakReference)target).OnMessage(payload);
        }

        private void OnMessage(string payload) {
            StaticCache.Add(_keyFactory(), payload);
        }
    }
}

