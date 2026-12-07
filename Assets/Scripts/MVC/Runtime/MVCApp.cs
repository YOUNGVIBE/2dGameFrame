using UnityEngine;

namespace GameFrame.MVC
{
    /// <summary>
    /// Unity 场景中的 MVC 应用启动入口基类。
    /// 通过 DefaultExecutionOrder(-1000) 确保在所有普通 ViewBase 之前完成上下文构建与初始化。
    /// 继承此类并在 OnRegisterModules 中注册项目所需的 Model 与 Controller。
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public abstract class MVCApp : MonoBehaviour
    {
        [Tooltip("是否在切换场景时保留该 MVC 应用根节点")]
        [SerializeField] private bool _dontDestroyOnLoad = true;

        private MVCContext _context;

        public IMVCContext Context => _context;

        protected virtual void Awake()
        {
            if (MVC.HasContext)
            {
                Debug.LogWarning($"[MVC] An active MVCContext already exists. Destroying duplicate MVCApp '{name}'.");
                Destroy(gameObject);
                return;
            }

            if (_dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }

            _context = new MVCContext();
            MVC.SetContext(_context);

            OnRegisterModules(_context);
            _context.Initialize();
            OnAppInitialized(_context);
        }

        protected virtual void Update()
        {
            _context?.Tick(Time.deltaTime);
        }

        protected virtual void FixedUpdate()
        {
            _context?.FixedTick(Time.fixedDeltaTime);
        }

        protected virtual void OnDestroy()
        {
            if (_context == null) return;

            OnAppShutdown(_context);
            MVC.ClearContext(_context);
            _context.Dispose();
            _context = null;
        }

        /// <summary>
        /// 在此注册所有 Model 与 Controller 模块。
        /// </summary>
        protected abstract void OnRegisterModules(IMVCContext context);

        /// <summary>
        /// 所有 Model 与 Controller 初始化完成后的钩子。
        /// </summary>
        protected virtual void OnAppInitialized(IMVCContext context) { }

        /// <summary>
        /// 应用销毁前的清理钩子。
        /// </summary>
        protected virtual void OnAppShutdown(IMVCContext context) { }
    }
}
