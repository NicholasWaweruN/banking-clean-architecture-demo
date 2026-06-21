// Presentation/RateLimiting/SimpleRateLimiter.cs
namespace BankApp.Presentation.Extensions
{
    public class SimpleRateLimiter
    {
        private readonly Dictionary<string, Queue<DateTime>> _attempts = new();
        private readonly int _maxAttempts;
        private readonly TimeSpan _window;
        private readonly object _lock = new();

        public SimpleRateLimiter(int maxAttempts, TimeSpan window)
        {
            _maxAttempts = maxAttempts;
            _window = window;
        }

        public bool IsAllowed(string key)
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;

                if (!_attempts.TryGetValue(key, out var queue))
                {
                    queue = new Queue<DateTime>();
                    _attempts[key] = queue;
                }

                // Drop timestamps outside the window
                while (queue.Count > 0 && now - queue.Peek() > _window)
                    queue.Dequeue();

                if (queue.Count >= _maxAttempts)
                    return false;

                queue.Enqueue(now);
                return true;
            }
        }

        public TimeSpan TimeUntilNextAllowed(string key)
        {
            lock (_lock)
            {
                if (!_attempts.TryGetValue(key, out var queue) || queue.Count == 0)
                    return TimeSpan.Zero;

                var oldest = queue.Peek();
                var elapsed = DateTime.UtcNow - oldest;
                var remaining = _window - elapsed;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }
    }
}