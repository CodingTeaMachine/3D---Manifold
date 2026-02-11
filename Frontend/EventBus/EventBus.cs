using System.Collections.Concurrent;

namespace Frontend.EventBus;

public class EventBus : IEventBus
{
    private ConcurrentDictionary<Type, List<Delegate>> Handlers { get; } = new();
    private readonly Lock _lock = new();
    
    public void Publish<TEvent>(TEvent @event)
    {
        if (!Handlers.TryGetValue(typeof(TEvent), out var handlers))
            return;
        
        
        Delegate[] executionList;

        lock (_lock)
        {
            executionList = handlers.ToArray();
        }

        foreach (var handler in executionList)
        {
            ((Action<TEvent>)handler)(@event);
        }
    }

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
    {
        var eventType = typeof(TEvent);

        lock (_lock)
        {
            if (!Handlers.ContainsKey(eventType))
                Handlers[eventType] = new List<Delegate>();

            Handlers[eventType].Add(handler);
        }

        return new Subscription(() =>
        {
            lock (_lock)
            {
                if (!Handlers.TryGetValue(eventType, out var handlers)) 
                    return;
                
                handlers.Remove(handler);

                if (handlers.Count == 0)
                    Handlers.TryRemove(eventType, out _);
            }
        });
    }
    
    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        private bool _isDisposed;

        public void Dispose()
        {
            if (_isDisposed) return;
            unsubscribe();
            _isDisposed = true;
        }
    }
}