using System;
using System.Diagnostics;
using System.IO;
using QuickTaskPro.Models;

namespace QuickTaskPro.Services
{
    /// <summary>
    /// 负责启动外部程序、文件夹、网址等
    /// </summary>
    public class ProcessRunner
    {
        /// <summary>
        /// 运行任务（支持多种类型）
        /// </summary>
        public static void RunTask(TaskItem task)
        {
            if (task == null || string.IsNullOrWhiteSpace(task.FilePath))
            {
                throw new ArgumentException("任务路径不能为空");
            }

            try
            {
                switch (task.TaskType)
                {
                    case TaskType.Program:
                        RunProgram(task);
                        break;
                    case TaskType.Folder:
                        RunFolder(task.FilePath);
                        break;
                    case TaskType.Url:
                        RunUrl(task.FilePath);
                        break;
                    case TaskType.Script:
                        RunScript(task);
                        break;
                    default:
                        // 向后兼容：根据Type字段判断
                        if (task.Type.Equals("FOLDER", StringComparison.OrdinalIgnoreCase))
                            RunFolder(task.FilePath);
                        else if (task.Type.Equals("URL", StringComparison.OrdinalIgnoreCase))
                            RunUrl(task.FilePath);
                        else
                            RunProgram(task);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("启动失败: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// 运行程序
        /// </summary>
        private static void RunProgram(TaskItem task)
        {
            if (!File.Exists(task.FilePath))
            {
                throw new FileNotFoundException("文件不存在: " + task.FilePath);
            }

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = task.FilePath;
            
            // 关键：为批处理文件设置工作目录
            if (task.Type.Equals("BAT", StringComparison.OrdinalIgnoreCase))
            {
                psi.WorkingDirectory = Path.GetDirectoryName(task.FilePath);
            }

            // 添加启动参数
            if (!string.IsNullOrWhiteSpace(task.Arguments))
            {
                psi.Arguments = task.Arguments;
            }

            // 使用 Shell 执行，支持文档打开
            psi.UseShellExecute = true;

            Process.Start(psi);
        }

        /// <summary>
        /// 打开文件夹
        /// </summary>
        private static void RunFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("文件夹不存在: " + folderPath);
            }

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "explorer.exe";
            psi.Arguments = "\"" + folderPath + "\"";
            psi.UseShellExecute = true;
            Process.Start(psi);
        }

        /// <summary>
        /// 打开网址
        /// </summary>
        private static void RunUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("网址不能为空");
            }

            // 确保URL有协议前缀
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = url;
            psi.UseShellExecute = true;
            Process.Start(psi);
        }

        /// <summary>
        /// 运行脚本
        /// </summary>
        private static void RunScript(TaskItem task)
        {
            if (!File.Exists(task.FilePath))
            {
                throw new FileNotFoundException("脚本不存在: " + task.FilePath);
            }

            string extension = Path.GetExtension(task.FilePath).ToLower();
            ProcessStartInfo psi = new ProcessStartInfo();

            switch (extension)
            {
                case ".ps1":
                    psi.FileName = "powershell.exe";
                    psi.Arguments = "-ExecutionPolicy Bypass -File \"" + task.FilePath + "\"";
                    break;
                case ".vbs":
                    psi.FileName = "wscript.exe";
                    psi.Arguments = "\"" + task.FilePath + "\"";
                    break;
                case ".bat":
                case ".cmd":
                    psi.FileName = task.FilePath;
                    psi.WorkingDirectory = Path.GetDirectoryName(task.FilePath);
                    break;
                default:
                    psi.FileName = task.FilePath;
                    break;
            }

            if (!string.IsNullOrWhiteSpace(task.Arguments))
            {
                psi.Arguments += " " + task.Arguments;
            }

            psi.UseShellExecute = true;
            Process.Start(psi);
        }

        /// <summary>
        /// 直接运行文件路径
        /// </summary>
        public static void RunFile(string filePath, string arguments = null)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("文件不存在: " + filePath);
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = filePath;
                psi.WorkingDirectory = Path.GetDirectoryName(filePath);
                
                if (!string.IsNullOrWhiteSpace(arguments))
                {
                    psi.Arguments = arguments;
                }

                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                throw new Exception("启动失败: " + ex.Message, ex);
            }
        }
    }
}
