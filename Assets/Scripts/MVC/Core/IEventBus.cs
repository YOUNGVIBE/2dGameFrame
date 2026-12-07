using System;
using System.Collections.Generic;

namespace GameFrame.MVC
{
    /// <summary>
    /// 强类型事件总线接口，用于 MVC 各层之间的松耦合通信。
    /// </summary>
    public interface IEventBus
    {
        IUnregister Subscribe<TEvent>(Action<TEvent> handler);
        void Unsubscribe<TEvent>(Action<TEvent> handler);
        void Publish<TEvent>(TEvent eventData);
        void Publish<TEvent>() where TEvent : new();
        void Clear();
    }

    /// <summary>
    /// 默认强类型事件总线实现。基于不可变多播委托链，遍历发布时增删订阅安全。
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private interface IEventChannel
        {
            void Clear();
        }

        private sealed class EventChannel<TEvent> : IEventChannel
        {
            private Action<TEvent> _handlers;

            public void Subscribe(Action<TEvent> handler)
            {
                _handlers += handler;
            }

            public void Unsubscribe(Action<TEvent> handler)
            {
                _handlers -= handler;
            }

            public void Publish(TEvent eventData)
            {
                // 委托链不可变，捕获局部变量后触发可安全应对回调中增删订阅
                var snapshot = _handlers;
                snapshot?.Invoke(eventData);
            }

            public void Clear()
            {
                _handlers = null;
            }
        }

        private readonly Dictionary<Type, IEventChannel> _channels = new Dictionary<Type, IEventChannel>();

        public IUnregister Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null) return null;

            var channel = GetOrCreateChannel<TEvent>();
            channel.Subscribe(handler);
            return new CustomUnregister(() => Unsubscribe(handler));
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null) return;

            if (_channels.TryGetValue(typeof(TEvent), out var rawChannel) &&
                rawChannel is EventChannel<TEvent> channel)
            {
                channel.Unsubscribe(handler);
            }
        }

        public void Publish<TEvent>(TEvent eventData)
        {
            if (_channels.TryGetValue(typeof(TEvent), out var rawChannel) &&
                rawChannel is EventChannel<TEvent> channel)
            {
                channel.Publish(eventData);
            }
        }

        public void Publish<TEvent>() where TEvent : new()
        {
            Publish(new TEvent());
        }

        public void Clear()
        {
            foreach (var channel in _channels.Values)
            {
                channel.Clear();
            }
            _channels.Clear();
        }

        private EventChannel<TEvent> GetOrCreateChannel<TEvent>()
        {
            var type = typeof(TEvent);
            if (_channels.TryGetValue(type, out var existing))
            {
                return (EventChannel<TEvent>)existing;
            }

            var created = new EventChannel<TEvent>();
            _channels[type] = created;
            return created;
        }
    }
}
