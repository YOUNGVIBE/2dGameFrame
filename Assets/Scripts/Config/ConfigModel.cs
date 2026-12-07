using System;
using GameFrame.Config.Gen;
using GameFrame.MVC;

namespace GameFrame.Config
{
    /// <summary>
    /// MVC 配置表模块入口。
    /// 建议在 MVCApp.OnRegisterModules 中最先注册，确保后续业务 Model / Controller 在 OnInit 时即可查表。
    /// </summary>
    public sealed class ConfigModel : ModelBase
    {
        private readonly IConfigLoader _loader;

        public Tables Tables { get; private set; }
        public bool IsLoaded => Tables != null;

        public ConfigModel(IConfigLoader loader = null)
        {
            _loader = loader ?? new ResourcesConfigLoader();
        }

        protected override void OnInit()
        {
            Reload();
        }

        /// <summary>
        /// 重新加载全部配置表（开发期热重载配置时可用）。
        /// </summary>
        public void Reload()
        {
            Tables = new Tables(_loader.LoadByteBuf);
        }

        protected override void OnDispose()
        {
            Tables = null;
        }

        /// <summary>
        /// 便捷方法：要求配置已加载，否则抛出明确异常。
        /// </summary>
        public Tables RequireTables()
        {
            if (Tables == null)
            {
                throw new InvalidOperationException("[Config] ConfigModel has not been initialized yet.");
            }
            return Tables;
        }
    }
}
