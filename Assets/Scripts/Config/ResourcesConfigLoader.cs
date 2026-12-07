using System;
using Luban;
using UnityEngine;

namespace GameFrame.Config
{
    /// <summary>
    /// 基于 Unity Resources 的默认配置加载器。
    /// 从 Assets/Resources/Configs/{file}.bytes 读取二进制配置表。
    /// </summary>
    public sealed class ResourcesConfigLoader : IConfigLoader
    {
        private readonly string _resourceFolder;

        public ResourcesConfigLoader(string resourceFolder = "Configs")
        {
            _resourceFolder = string.IsNullOrEmpty(resourceFolder)
                ? string.Empty
                : resourceFolder.TrimEnd('/');
        }

        public ByteBuf LoadByteBuf(string file)
        {
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentException("[Config] Table file name cannot be null or empty.", nameof(file));
            }

            string path = string.IsNullOrEmpty(_resourceFolder) ? file : $"{_resourceFolder}/{file}";
            var textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                throw new InvalidOperationException(
                    $"[Config] Failed to load config bytes at Resources path '{path}'. " +
                    "请确认已通过 Tools/Luban 导表生成对应的 .bytes 文件。");
            }

            byte[] bytes = textAsset.bytes;
            Resources.UnloadAsset(textAsset);
            return new ByteBuf(bytes);
        }
    }
}
