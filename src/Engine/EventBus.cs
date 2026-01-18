using System;
using System.Collections.Generic;

namespace IdleTowerDefense.Engine
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var list))
            {
                list = new List<Delegate>();
                _handlers[type] = list;
            }

            list.Add(handler);
        }

        public void Publish<T>(T payload)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list))
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                ((Action<T>)list[i]).Invoke(payload);
            }
        }
    }
}
