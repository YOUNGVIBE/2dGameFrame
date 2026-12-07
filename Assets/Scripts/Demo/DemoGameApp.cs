using GameFrame.MVC;

namespace GameFrame.Demo
{
    /// <summary>
    /// 示例应用的 MVC 启动入口。将其挂载到场景中的空物体（如 DemoGameApp）即可启动 MVC 框架。
    /// </summary>
    public sealed class DemoGameApp : MVCApp
    {
        protected override void OnRegisterModules(IMVCContext context)
        {
            // 1. 注册 Model
            context.RegisterModel(new PlayerModel());

            // 2. 注册 Controller
            context.RegisterController(new PlayerController());
        }
    }
}
