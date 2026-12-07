using System;
using UnityEngine;

namespace GameFrame.MVC
{
    /// <summary>
    /// MVC 全局静态门面，提供对当前活跃 IMVCContext 的便捷访问。
    /// 支持关闭 Domain Reload 时的静态状态自动重置。
    /// </summary>
    public static class MVC
    {
        private static IMVCContext _current;

        public static bool HasContext => _current != null;

        public static IMVCContext Context
        {
            get
            {
                if (_current == null)
                {
                    throw new InvalidOperationException("[MVC] No active MVCContext has been initialized. Add an MVCApp component to your scene or call MVC.SetContext().");
                }
                return _current;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _current = null;
        }

        public static void SetContext(IMVCContext context)
        {
            _current = context;
        }

        public static void ClearContext(IMVCContext expected = null)
        {
            if (expected == null || ReferenceEquals(_current, expected))
            {
                _current = null;
            }
        }

        public static TModel GetModel<TModel>() where TModel : class, IModel
        {
            return Context.GetModel<TModel>();
        }

        public static TController GetController<TController>() where TController : class, IController
        {
            return Context.GetController<TController>();
        }

        public static TView GetView<TView>() where TView : class, IView
        {
            return Context.GetView<TView>();
        }

        public static void SendCommand<TCommand>() where TCommand : ICommand, new()
        {
            Context.SendCommand<TCommand>();
        }

        public static void SendCommand(ICommand command)
        {
            Context.SendCommand(command);
        }

        public static TResult SendCommand<TResult>(ICommand<TResult> command)
        {
            return Context.SendCommand(command);
        }

        public static IUnregister SubscribeEvent<TEvent>(Action<TEvent> handler)
        {
            return Context.EventBus.Subscribe(handler);
        }

        public static void PublishEvent<TEvent>(TEvent eventData)
        {
            Context.EventBus.Publish(eventData);
        }
    }
}
