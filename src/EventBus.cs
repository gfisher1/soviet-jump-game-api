using System;
using System.Collections.Generic;

namespace Sjg.Api
{
    /// <summary>Base type for all API events.</summary>
    public abstract class SjgEvent { }

    public sealed class ApiReadyEvent : SjgEvent { }
    public sealed class LocalPlayerSpawnedEvent : SjgEvent { public PlayerMachine Player; }
    public sealed class RoundStartEvent : SjgEvent { }
    public sealed class RoundEndEvent : SjgEvent { }
    public sealed class WallSpawnEvent : SjgEvent { public Wall Wall; }
    public sealed class MenuLoadedEvent : SjgEvent { }

    /// <summary>
    /// A tiny synchronous event bus. The API raises the built-in events; mods can
    /// also publish their own to talk to each other.
    /// </summary>
    public class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<T>(Action<T> handler) where T : SjgEvent
        {
            if (!_handlers.TryGetValue(typeof(T), out var list))
            {
                list = new List<Delegate>();
                _handlers[typeof(T)] = list;
            }
            list.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : SjgEvent
        {
            if (_handlers.TryGetValue(typeof(T), out var list))
                list.Remove(handler);
        }

        public void Publish<T>(T evt) where T : SjgEvent
        {
            if (!_handlers.TryGetValue(typeof(T), out var list))
                return;
            foreach (var handler in list.ToArray())
            {
                try
                {
                    ((Action<T>)handler)(evt);
                }
                catch (Exception e)
                {
                    SjgApi.Error($"Event handler for {typeof(T).Name} threw: {e}");
                }
            }
        }
    }
}
