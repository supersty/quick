using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace QuickTaskPro.Services
{
    /// <summary>
    /// 图标缓存管理器
    /// 负责缓存快捷方式图标到本地，提高启动速度
    /// </summary>
    public class IconCacheManager
    {
        private static readonly string CacheFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QuickTaskPro",
            "IconCache"
        );

        public IconCacheManager()
        {
            EnsureCacheFolderExists();
        }

        private void EnsureCacheFolderExists()
        {
            if (!Directory.Exists(CacheFolder))
            {
                Directory.CreateDirectory(CacheFolder);
            }
        }

        /// <summary>
        /// 获取缓存图标的文件路径
        /// </summary>
        private string GetCachedIconPath(int taskId)
        {
            return Path.Combine(CacheFolder, $"task_{taskId}.png");
        }

        /// <summary>
        /// 保存图标到缓存
        /// </summary>
        public bool SaveIconToCache(int taskId, string sourceFilePath)
        {
            try
            {
                if (string.IsNullOrEmpty(sourceFilePath) || !File.Exists(sourceFilePath))
                    return false;

                // 提取图标
                using (Icon icon = Icon.ExtractAssociatedIcon(sourceFilePath))
                {
                    if (icon == null)
                        return false;

                    // 转换为 Bitmap 并保存为 PNG
                    using (Bitmap bitmap = icon.ToBitmap())
                    {
                        string cachedPath = GetCachedIconPath(taskId);
                        bitmap.Save(cachedPath, ImageFormat.Png);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存图标缓存失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 从缓存加载图标
        /// </summary>
        public Image LoadIconFromCache(int taskId)
        {
            try
            {
                string cachedPath = GetCachedIconPath(taskId);
                
                if (!File.Exists(cachedPath))
                    return null;

                // 使用 FileStream 读取，避免文件锁定
                using (var stream = new FileStream(cachedPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return Image.FromStream(stream);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载图标缓存失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 检查缓存是否存在
        /// </summary>
        public bool HasCachedIcon(int taskId)
        {
            string cachedPath = GetCachedIconPath(taskId);
            return File.Exists(cachedPath);
        }

        /// <summary>
        /// 删除缓存的图标
        /// </summary>
        public void DeleteCachedIcon(int taskId)
        {
            try
            {
                string cachedPath = GetCachedIconPath(taskId);
                if (File.Exists(cachedPath))
                {
                    File.Delete(cachedPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"删除图标缓存失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 更新缓存的图标（删除旧的，保存新的）
        /// </summary>
        public bool UpdateCachedIcon(int taskId, string newSourceFilePath)
        {
            DeleteCachedIcon(taskId);
            return SaveIconToCache(taskId, newSourceFilePath);
        }

        /// <summary>
        /// 清理所有缓存（可选功能）
        /// </summary>
        public void ClearAllCache()
        {
            try
            {
                if (Directory.Exists(CacheFolder))
                {
                    foreach (var file in Directory.GetFiles(CacheFolder, "task_*.png"))
                    {
                        try
                        {
                            File.Delete(file);
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"清理图标缓存失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理孤立的缓存文件（任务已删除但缓存仍存在）
        /// </summary>
        public void CleanOrphanedCache(System.Collections.Generic.List<int> validTaskIds)
        {
            try
            {
                if (!Directory.Exists(CacheFolder))
                    return;

                foreach (var file in Directory.GetFiles(CacheFolder, "task_*.png"))
                {
                    try
                    {
                        string fileName = Path.GetFileNameWithoutExtension(file);
                        string idStr = fileName.Replace("task_", "");
                        
                        if (int.TryParse(idStr, out int taskId))
                        {
                            if (!validTaskIds.Contains(taskId))
                            {
                                File.Delete(file);
                            }
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"清理孤立缓存失败: {ex.Message}");
            }
        }
    }
}
