using System;
using UnityEngine;

namespace GameFrame.MVC
{
    /// <summary>
    /// View 层接口：负责画面表现（UI / 2D Sprite / 动画音效）与用户输入采集。
    /// </summary>
    public interface IView
    {
        bool IsBound { get; }
        void Bind(IMVCContext context);
        void Unbind();
    }

    /// <summary>
    /// 基于 MonoBehaviour 的 View 抽象基类。
    /// 职责约束：
    /// 1. 通过监听 Model 的只读属性或 EventBus 更新表现。
    /// 2. 通过 SendCommand 或调用 Controller 传递用户意图，不直接编写核心业务规则。
    /// 3. 在 OnDestroy 时自动解绑所有事件与属性订阅，避免内存泄漏与 MissingReferenceException。
    /// </summary>
    public abstract class ViewBase : MonoBehaviour, IView
    {
        private readonly UnregisterList _subscriptions = new UnregisterList();
        private bool _isBound;

        protected IMVCContext Context { get; private set; }
        public bool IsBound => _isBound;

        protected virtual void Start()
        {
            if (!_isBound && MVC.HasContext)
            {
                Bind(MVC.Context);
            }
            else if (!_isBound)
            {
                Debug.LogWarning($"[MVC] View '{GetType().Name}' on '{name}' could not auto-bind because no active MVCContext exists yet. Ensure an MVCApp exists in the scene.");
            }
        }

        protected virtual void OnDestroy()
        {
            Unbind();
        }

        /// <summary>
        /// 绑定到指定 MVC 上下文。支持场景自动绑定，也支持测试/动态生成时手动注入。
        /// </summary>
        public void Bind(IMVCContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (_isBound)
            {
                if (ReferenceEquals(Context, context)) return;
                Unbind();
            }

            Context = context;
            _isBound = true;
            Context.RegisterView(this);
            OnBind();
        }

        /// <summary>
        /// 解除与 MVC 上下文的绑定并释放全部已托管订阅。
        /// </summary>
        public void Unbind()
        {
            if (!_isBound) return;

            OnUnbind();
            _subscriptions.UnregisterAll();
            Context?.UnregisterView(this);
            Context = null;
            _isBound = false;
        }

        /// <summary>
        /// View 绑定上下文时触发：在此订阅 Model 属性与事件。
        /// </summary>
        protected virtual void OnBind() { }

        /// <summary>
        /// View 解绑/销毁时触发。
        /// </summary>
        protected virtual void OnUnbind() { }

        protected TModel GetModel<TModel>() where TModel : class, IModel
        {
            return Context.GetModel<TModel>();
        }

        protected TController GetController<TController>() where TController : class, IController
        {
            return Context.GetController<TController>();
        }

        /// <summary>
        /// 绑定只读响应式属性，并在 View 解绑/销毁时自动取消监听。
        /// </summary>
        protected IUnregister BindProperty<T>(IReadOnlyBindableProperty<T> property, Action<T> onChanged, bool invokeImmediately = true)
        {
            if (property == null || onChanged == null) return null;

            var unregister = invokeImmediately
                ? property.RegisterWithInitValue(onChanged)
                : property.Register(onChanged);

            _subscriptions.Add(unregister);
            return unregister;
        }

        /// <summary>
        /// 订阅事件总线，并在 View 解绑/销毁时自动取消监听。
        /// </summary>
        protected IUnregister SubscribeEvent<TEvent>(Action<TEvent> handler)
        {
            var unregister = Context.EventBus.Subscribe(handler);
            _subscriptions.Add(unregister);
            return unregister;
        }

        protected void SendCommand<TCommand>() where TCommand : ICommand, new()
        {
            if (!_isBound) return;
            Context.SendCommand<TCommand>();
        }

        protected void SendCommand(ICommand command)
        {
            if (!_isBound) return;
            Context.SendCommand(command);
        }

        protected TResult SendCommand<TResult>(ICommand<TResult> command)
        {
            if (!_isBound) return default;
            return Context.SendCommand(command);
        }

        protected void TrackSubscription(IUnregister unregister)
        {
            _subscriptions.Add(unregister);
        }
    }
}
