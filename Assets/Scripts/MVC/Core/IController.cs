using System;

namespace GameFrame.MVC
{
    /// <summary>
    /// Controller 层接口：负责业务规则、流程编排与 Model 状态变更，不直接承载渲染细节。
    /// </summary>
    public interface IController : IDisposable
    {
        void SetContext(IMVCContext context);
        void Initialize();
    }

    /// <summary>
    /// 需要每帧 Update 驱动的纯 C# Controller 可实现此接口。
    /// </summary>
    public interface ITickable
    {
        void Tick(float deltaTime);
    }

    /// <summary>
    /// 需要 FixedUpdate 物理帧驱动的纯 C# Controller 可实现此接口。
    /// </summary>
    public interface IFixedTickable
    {
        void FixedTick(float fixedDeltaTime);
    }

    /// <summary>
    /// Controller 层抽象基类。内置订阅列表，在 Dispose 时自动释放所有事件/属性监听。
    /// </summary>
    public abstract class ControllerBase : IController
    {
        private readonly UnregisterList _subscriptions = new UnregisterList();
        private bool _isInitialized;
        private bool _isDisposed;

        protected IMVCContext Context { get; private set; }

        void IController.SetContext(IMVCContext context)
        {
            Context = context;
        }

        void IController.Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            _isDisposed = false;
            OnInit();
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            _isInitialized = false;
            OnDispose();
            _subscriptions.UnregisterAll();
        }

        /// <summary>
        /// Controller 初始化钩子，此时所有已注册 Model 均已初始化完毕。
        /// </summary>
        protected virtual void OnInit() { }

        /// <summary>
        /// Controller 销毁钩子。
        /// </summary>
        protected virtual void OnDispose() { }

        protected TModel GetModel<TModel>() where TModel : class, IModel
        {
            return Context.GetModel<TModel>();
        }

        protected TController GetController<TController>() where TController : class, IController
        {
            return Context.GetController<TController>();
        }

        protected TView GetView<TView>() where TView : class, IView
        {
            return Context.GetView<TView>();
        }

        protected bool TryGetView<TView>(out TView view) where TView : class, IView
        {
            return Context.TryGetView(out view);
        }

        protected IUnregister SubscribeEvent<TEvent>(Action<TEvent> handler)
        {
            var unregister = Context.EventBus.Subscribe(handler);
            _subscriptions.Add(unregister);
            return unregister;
        }

        protected void PublishEvent<TEvent>(TEvent eventData)
        {
            Context.EventBus.Publish(eventData);
        }

        protected void PublishEvent<TEvent>() where TEvent : new()
        {
            Context.EventBus.Publish<TEvent>();
        }

        protected void SendCommand<TCommand>() where TCommand : ICommand, new()
        {
            Context.SendCommand<TCommand>();
        }

        protected void SendCommand(ICommand command)
        {
            Context.SendCommand(command);
        }

        protected TResult SendCommand<TResult>(ICommand<TResult> command)
        {
            return Context.SendCommand(command);
        }

        protected void TrackSubscription(IUnregister unregister)
        {
            _subscriptions.Add(unregister);
        }
    }
}
