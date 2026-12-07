namespace GameFrame.MVC
{
    /// <summary>
    /// 无返回值命令接口，用于封装 View 向 Controller / Model 发起的业务操作。
    /// </summary>
    public interface ICommand
    {
        void SetContext(IMVCContext context);
        void Execute();
    }

    /// <summary>
    /// 带返回值的命令接口。
    /// </summary>
    public interface ICommand<out TResult>
    {
        void SetContext(IMVCContext context);
        TResult Execute();
    }

    /// <summary>
    /// 无返回值命令基类，提供便捷的 Model / Controller / EventBus 访问能力。
    /// </summary>
    public abstract class CommandBase : ICommand
    {
        protected IMVCContext Context { get; private set; }

        void ICommand.SetContext(IMVCContext context)
        {
            Context = context;
        }

        void ICommand.Execute()
        {
            OnExecute();
        }

        protected abstract void OnExecute();

        protected TModel GetModel<TModel>() where TModel : class, IModel
        {
            return Context.GetModel<TModel>();
        }

        protected TController GetController<TController>() where TController : class, IController
        {
            return Context.GetController<TController>();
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
    }

    /// <summary>
    /// 带返回值的命令基类。
    /// </summary>
    public abstract class CommandBase<TResult> : ICommand<TResult>
    {
        protected IMVCContext Context { get; private set; }

        void ICommand<TResult>.SetContext(IMVCContext context)
        {
            Context = context;
        }

        TResult ICommand<TResult>.Execute()
        {
            return OnExecute();
        }

        protected abstract TResult OnExecute();

        protected TModel GetModel<TModel>() where TModel : class, IModel
        {
            return Context.GetModel<TModel>();
        }

        protected TController GetController<TController>() where TController : class, IController
        {
            return Context.GetController<TController>();
        }

        protected void PublishEvent<TEvent>(TEvent eventData)
        {
            Context.EventBus.Publish(eventData);
        }
    }
}
