using Timer = System.Timers.Timer;

namespace CopilotManagedLeaksApp
{
    /// <summary>
    /// Demonstrates memory leak via undisposed Timer.
    /// The Timer holds a delegate that captures 'this', preventing garbage collection.
    /// </summary>
    public class UserSession : IDisposable
    {
        private readonly Timer _timer;
        private readonly string _id;
        private readonly byte[] _data = new byte[1024 * 50]; // 50KB payload to make leak visible
        private bool _disposed = false;

        public UserSession(string id)
        {
            _id = id;

            _timer = new Timer(100);
            _timer.Elapsed += (s, e) => { var _ = _id.GetHashCode(); };
            _timer.AutoReset = true;
            _timer.Start();
            Task.Delay(1).Wait(); // Simulate some startup delay
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _timer.Dispose();
                _disposed = true;
            }
        }
    }
}
