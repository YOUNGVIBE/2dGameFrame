using Luban;

namespace GameFrame.Config
{
    /// <summary>
    /// 配置二进制数据加载抽象接口。
    /// 默认使用 <see cref="ResourcesConfigLoader"/> 从 Assets/Resources/Configs 加载；
    /// 后续接入 Addressables / YooAsset 时，只需替换此接口实现（可先异步预加载到缓存字典，再同步返回 ByteBuf），业务层零改动。
    /// </summary>
    public interface IConfigLoader
    {
        /// <summary>
        /// 按 Luban 表文件名（不含扩展名，如 "equipment_tbweapon"）加载二进制数据缓冲。
        /// </summary>
        ByteBuf LoadByteBuf(string file);
    }
}
