using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GameFrame.Editor.Luban
{
    /// <summary>
    /// Unity 编辑器 Luban 一键导表菜单。
    /// </summary>
    public static class LubanMenu
    {
        private static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        private static string ConfigsDir => Path.Combine(ProjectRoot, "Configs");
        private static string OutputJsonDir => Path.Combine(ConfigsDir, "OutputJson");
        private static string GenBatPath => Path.Combine(ConfigsDir, "gen.bat");

        [MenuItem("Tools/Luban/导表 (Bin + Debug JSON) %#l", false, 100)]
        public static void ExportConfigs()
        {
            if (!File.Exists(GenBatPath))
            {
                Debug.LogError($"[Luban] 找不到导表脚本: {GenBatPath}");
                return;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c \"\"{GenBatPath}\"\"",
                WorkingDirectory = ConfigsDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            var outputBuilder = new StringBuilder();
            var errorBuilder = new StringBuilder();

            try
            {
                using var process = new Process { StartInfo = startInfo };
                process.OutputDataReceived += (_, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data)) outputBuilder.AppendLine(e.Data);
                };
                process.ErrorDataReceived += (_, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data)) errorBuilder.AppendLine(e.Data);
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();

                string stdout = outputBuilder.ToString().Trim();
                string stderr = errorBuilder.ToString().Trim();

                if (process.ExitCode == 0)
                {
                    AssetDatabase.Refresh();
                    Debug.Log($"[Luban] 导表成功！已更新 C# 代码、Resources/Configs/*.bytes 与 Configs/OutputJson。\n{stdout}");
                }
                else
                {
                    Debug.LogError($"[Luban] 导表失败 (ExitCode={process.ExitCode})：\n{stdout}\n{stderr}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Luban] 执行导表脚本异常：{ex}");
            }
        }

        [MenuItem("Tools/Luban/打开配置源目录 (Configs)", false, 200)]
        public static void OpenConfigsFolder()
        {
            EditorUtility.RevealInFinder(ConfigsDir);
        }

        [MenuItem("Tools/Luban/打开调试 JSON 目录 (OutputJson)", false, 201)]
        public static void OpenOutputJsonFolder()
        {
            if (!Directory.Exists(OutputJsonDir))
            {
                Directory.CreateDirectory(OutputJsonDir);
            }
            EditorUtility.RevealInFinder(OutputJsonDir);
        }
    }
}
