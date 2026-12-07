using System;

namespace GameFrame.MVC
{
    /// <summary>
    /// Model 层接口：负责纯数据与状态存储，不依赖任何 View 或 MonoBehaviour。
    /// </summary>
    public interface IModel : IDisposable
    {
        void SetContext(IMVCContext context);
        void Initialize();
    }

    /// <summary>
    /// Model 层抽象基类。
    /// 职责约束：只持有数据状态与响应式属性，通过 BindableProperty 或 EventBus 对外通知变更。
    /// </summary>
    public abstract class ModelBase : IModel
    {
        private bool _isInitialized;
        private bool _isDisposed;

        protected IMVCContext Context { get; private set; }

        void IModel.SetContext(IMVCContext context)
        {
            Context = context;
        }

        void IModel.Initialize()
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
        }

        /// <summary>
        /// Model 初始化钩子，在上下文初始化阶段先于 Controller 执行。
        /// </summary>
        protected virtual void OnInit() { }

        /// <summary>
        /// Model 释放钩子，用于清理状态与监听。
        /// </summary>
        protected virtual void OnDispose() { }

        protected void PublishEvent<TEvent>(TEvent eventData)
        {
            Context?.EventBus.Publish(eventData);
        }

        protected void PublishEvent<TEvent>() where TEvent : new()
        {
            Context?.EventBus.Publish<TEvent>();
        }
    }
}
