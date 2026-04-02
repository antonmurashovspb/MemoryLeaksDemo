namespace CopilotManagedLeaksApp
{
    // Static publisher (common GC root)
    public static class NotificationHub
    {
        public static event EventHandler<string>? MessageReceived;
        public static void Push(string payload) => MessageReceived?.Invoke(null, payload);
    }
}
