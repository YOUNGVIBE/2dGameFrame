using System;
using System.IO;
using Luban;

namespace GameFrame.Config
{
    /// <summary>
    /// 基于本地文件系统的配置加载器。
    /// 适用于 EditMode 单元测试、工具脚本或 StreamingAssets 目录读取。
    /// </summary>
    public sealed class FileConfigLoader : IConfigLoader
    {
        private readonly string _directory;

        public FileConfigLoader(string directory)
        {
            if (string.IsNullOrEmpty(directory))
            {
                throw new ArgumentException("[Config] Directory path cannot be null or empty.", nameof(directory));
            }

            _directory = directory;
        }

        public ByteBuf LoadByteBuf(string file)
        {
            if (string.IsNullOrEmpty(file))
            {
                throw new ArgumentException("[Config] Table file name cannot be null or empty.", nameof(file));
            }

            string fullPath = Path.Combine(_directory, $"{file}.bytes");
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"[Config] Config bytes file not found: '{fullPath}'", fullPath);
            }

            return new ByteBuf(File.ReadAllBytes(fullPath));
        }
    }
}
