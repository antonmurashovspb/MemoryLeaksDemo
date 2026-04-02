namespace CopilotManagedLeaksApp
{
    /// <summary>
    /// Demonstrates memory leak via static event subscription.
    /// Subscribes to NotificationHub but never unsubscribes, preventing garbage collection.
    /// </summary>
    public class EventSubscriber {
        private readonly Func<string> _keyFactory;
        private readonly byte[] _data = new byte[1024 * 50]; // 50KB payload to make leak visible

        public EventSubscriber(string id) {

            // Subscribe with weak reference to this instance
            NotificationHub.MessageReceived += OnMessage;

            var prefix = $"key-{id}-";
            _keyFactory = () => prefix + DateTime.UtcNow.Ticks;
            Task.Delay(1).Wait(); // Simulate some startup delay
        }

        private void OnMessage(object? sender, string payload) {
            StaticCache.Add(_keyFactory(), payload);
        }
    }
}

