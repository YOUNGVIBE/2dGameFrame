using System;
using System.Collections.Generic;

namespace GameFrame.MVC
{
    /// <summary>
    /// MVC 运行时上下文（轻量级 IoC 容器 + 生命周期调度中心）。
    /// </summary>
    public interface IMVCContext : IDisposable
    {
        bool IsInitialized { get; }
        IEventBus EventBus { get; }

        void RegisterModel<TModel>(TModel model) where TModel : class, IModel;
        void RegisterController<TController>(TController controller) where TController : class, IController;
        void RegisterView<TView>(TView view) where TView : class, IView;
        void RegisterView(IView view);
        void UnregisterView<TView>(TView view) where TView : class, IView;
        void UnregisterView(IView view);

        TModel GetModel<TModel>() where TModel : class, IModel;
        bool TryGetModel<TModel>(out TModel model) where TModel : class, IModel;

        TController GetController<TController>() where TController : class, IController;
        bool TryGetController<TController>(out TController controller) where TController : class, IController;

        TView GetView<TView>() where TView : class, IView;
        bool TryGetView<TView>(out TView view) where TView : class, IView;

        void SendCommand<TCommand>() where TCommand : ICommand, new();
        void SendCommand(ICommand command);
        TResult SendCommand<TResult>(ICommand<TResult> command);

        void Initialize();
        void Tick(float deltaTime);
        void FixedTick(float fixedDeltaTime);
    }

    /// <summary>
    /// 默认 MVC 上下文实现。
    /// 支持无 MonoBehaviour 的纯 C# 实例化，便于在 EditMode 单元测试中独立运行。
    /// </summary>
    public sealed class MVCContext : IMVCContext
    {
        private readonly Dictionary<Type, IModel> _models = new Dictionary<Type, IModel>();
        private readonly List<IModel> _modelOrder = new List<IModel>();

        private readonly Dictionary<Type, IController> _controllers = new Dictionary<Type, IController>();
        private readonly List<IController> _controllerOrder = new List<IController>();
        private readonly List<ITickable> _tickables = new List<ITickable>();
        private readonly List<IFixedTickable> _fixedTickables = new List<IFixedTickable>();

        private readonly Dictionary<Type, IView> _views = new Dictionary<Type, IView>();

        private bool _isDisposed;

        public bool IsInitialized { get; private set; }
        public IEventBus EventBus { get; }

        public MVCContext(IEventBus eventBus = null)
        {
            EventBus = eventBus ?? new EventBus();
        }

        public void RegisterModel<TModel>(TModel model) where TModel : class, IModel
        {
            ThrowIfDisposed();
            if (model == null) throw new ArgumentNullException(nameof(model));

            var type = typeof(TModel);
            if (_models.ContainsKey(type))
            {
                throw new InvalidOperationException($"[MVC] Model '{type.Name}' is already registered.");
            }

            model.SetContext(this);
            _models[type] = model;
            _modelOrder.Add(model);

            if (IsInitialized)
            {
                model.Initialize();
            }
        }

        public void RegisterController<TController>(TController controller) where TController : class, IController
        {
            ThrowIfDisposed();
            if (controller == null) throw new ArgumentNullException(nameof(controller));

            var type = typeof(TController);
            if (_controllers.ContainsKey(type))
            {
                throw new InvalidOperationException($"[MVC] Controller '{type.Name}' is already registered.");
            }

            controller.SetContext(this);
            _controllers[type] = controller;
            _controllerOrder.Add(controller);

            if (controller is ITickable tickable)
            {
                _tickables.Add(tickable);
            }

            if (controller is IFixedTickable fixedTickable)
            {
                _fixedTickables.Add(fixedTickable);
            }

            if (IsInitialized)
            {
                controller.Initialize();
            }
        }

        public void RegisterView<TView>(TView view) where TView : class, IView
        {
            ThrowIfDisposed();
            if (view == null) throw new ArgumentNullException(nameof(view));

            _views[typeof(TView)] = view;
            var concreteType = view.GetType();
            if (concreteType != typeof(TView))
            {
                _views[concreteType] = view;
            }
        }

        public void RegisterView(IView view)
        {
            ThrowIfDisposed();
            if (view == null) throw new ArgumentNullException(nameof(view));

            _views[view.GetType()] = view;
        }

        public void UnregisterView<TView>(TView view) where TView : class, IView
        {
            if (view == null) return;

            var key = typeof(TView);
            if (_views.TryGetValue(key, out var registered) && ReferenceEquals(registered, view))
            {
                _views.Remove(key);
            }

            UnregisterView((IView)view);
        }

        public void UnregisterView(IView view)
        {
            if (view == null) return;

            List<Type> keysToRemove = null;
            foreach (var pair in _views)
            {
                if (ReferenceEquals(pair.Value, view))
                {
                    if (keysToRemove == null) keysToRemove = new List<Type>();
                    keysToRemove.Add(pair.Key);
                }
            }

            if (keysToRemove != null)
            {
                for (int i = 0; i < keysToRemove.Count; i++)
                {
                    _views.Remove(keysToRemove[i]);
                }
            }
        }

        public TModel GetModel<TModel>() where TModel : class, IModel
        {
            if (TryGetModel<TModel>(out var model))
            {
                return model;
            }
            throw new KeyNotFoundException($"[MVC] Model '{typeof(TModel).Name}' is not registered in this context.");
        }

        public bool TryGetModel<TModel>(out TModel model) where TModel : class, IModel
        {
            if (_models.TryGetValue(typeof(TModel), out var raw) && raw is TModel typed)
            {
                model = typed;
                return true;
            }
            model = null;
            return false;
        }

        public TController GetController<TController>() where TController : class, IController
        {
            if (TryGetController<TController>(out var controller))
            {
                return controller;
            }
            throw new KeyNotFoundException($"[MVC] Controller '{typeof(TController).Name}' is not registered in this context.");
        }

        public bool TryGetController<TController>(out TController controller) where TController : class, IController
        {
            if (_controllers.TryGetValue(typeof(TController), out var raw) && raw is TController typed)
            {
                controller = typed;
                return true;
            }
            controller = null;
            return false;
        }

        public TView GetView<TView>() where TView : class, IView
        {
            if (TryGetView<TView>(out var view))
            {
                return view;
            }
            throw new KeyNotFoundException($"[MVC] View '{typeof(TView).Name}' is not registered in this context.");
        }

        public bool TryGetView<TView>(out TView view) where TView : class, IView
        {
            if (_views.TryGetValue(typeof(TView), out var raw) && raw is TView typed)
            {
                view = typed;
                return true;
            }
            view = null;
            return false;
        }

        public void SendCommand<TCommand>() where TCommand : ICommand, new()
        {
            SendCommand(new TCommand());
        }

        public void SendCommand(ICommand command)
        {
            ThrowIfDisposed();
            if (command == null) throw new ArgumentNullException(nameof(command));

            command.SetContext(this);
            command.Execute();
        }

        public TResult SendCommand<TResult>(ICommand<TResult> command)
        {
            ThrowIfDisposed();
            if (command == null) throw new ArgumentNullException(nameof(command));

            command.SetContext(this);
            return command.Execute();
        }

        public void Initialize()
        {
            ThrowIfDisposed();
            if (IsInitialized) return;

            // 先初始化全部 Model，再初始化全部 Controller，确保 Controller.OnInit 可以安全访问所有 Model
            for (int i = 0; i < _modelOrder.Count; i++)
            {
                _modelOrder[i].Initialize();
            }

            for (int i = 0; i < _controllerOrder.Count; i++)
            {
                _controllerOrder[i].Initialize();
            }

            IsInitialized = true;
        }

        public void Tick(float deltaTime)
        {
            if (!IsInitialized || _isDisposed) return;

            for (int i = 0; i < _tickables.Count; i++)
            {
                _tickables[i].Tick(deltaTime);
            }
        }

        public void FixedTick(float fixedDeltaTime)
        {
            if (!IsInitialized || _isDisposed) return;

            for (int i = 0; i < _fixedTickables.Count; i++)
            {
                _fixedTickables[i].FixedTick(fixedDeltaTime);
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            IsInitialized = false;

            // 逆序释放：Controller -> View 引用 -> Model -> EventBus
            for (int i = _controllerOrder.Count - 1; i >= 0; i--)
            {
                _controllerOrder[i].Dispose();
            }
            _controllerOrder.Clear();
            _controllers.Clear();
            _tickables.Clear();
            _fixedTickables.Clear();

            _views.Clear();

            for (int i = _modelOrder.Count - 1; i >= 0; i--)
            {
                _modelOrder[i].Dispose();
            }
            _modelOrder.Clear();
            _models.Clear();

            EventBus.Clear();
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(MVCContext));
            }
        }
    }
}
