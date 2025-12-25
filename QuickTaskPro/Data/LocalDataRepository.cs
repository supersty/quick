using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using QuickTaskPro.Models;

namespace QuickTaskPro.Data
{
    /// <summary>
    /// 本地数据存储，使用 JSON 文件
    /// </summary>
    public class LocalDataRepository
    {
        private static readonly string DataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QuickTaskPro"
        );

        private static readonly string TasksFile = Path.Combine(DataFolder, "tasks.json");
        private static readonly string ConnectionsFile = Path.Combine(DataFolder, "connections.json");
        private static readonly string TemplatesFile = Path.Combine(DataFolder, "templates.json");

        private JavaScriptSerializer serializer;

        public LocalDataRepository()
        {
            serializer = new JavaScriptSerializer();
            EnsureDataFolderExists();
        }

        private void EnsureDataFolderExists()
        {
            if (!Directory.Exists(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
            }
        }

        #region Tasks

        public List<TaskItem> GetAllTasks()
        {
            if (!File.Exists(TasksFile))
                return new List<TaskItem>();

            try
            {
                string json = File.ReadAllText(TasksFile);
                var tasks = serializer.Deserialize<List<TaskItem>>(json);
                return tasks ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        public void SaveTasks(List<TaskItem> tasks)
        {
            string json = serializer.Serialize(tasks);
            File.WriteAllText(TasksFile, json);
        }

        public void SaveTasksOrder(List<TaskItem> tasks)
        {
            SaveTasks(tasks);
        }

        public void AddTask(TaskItem task)
        {
            var tasks = GetAllTasks();
            task.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
            tasks.Add(task);
            SaveTasks(tasks);
            
            // 保存图标到缓存
            var iconCache = new Services.IconCacheManager();
            iconCache.SaveIconToCache(task.Id, task.FilePath);
        }

        public void UpdateTask(TaskItem task)
        {
            var tasks = GetAllTasks();
            var existing = tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existing != null)
            {
                existing.Name = task.Name;
                existing.FilePath = task.FilePath;
                existing.Type = task.Type;
                existing.Arguments = task.Arguments;
                SaveTasks(tasks);
                
                // 更新图标缓存
                var iconCache = new Services.IconCacheManager();
                iconCache.UpdateCachedIcon(task.Id, task.FilePath);
            }
        }

        public void DeleteTask(int taskId)
        {
            var tasks = GetAllTasks();
            tasks.RemoveAll(t => t.Id == taskId);
            SaveTasks(tasks);
            
            // 删除图标缓存
            var iconCache = new Services.IconCacheManager();
            iconCache.DeleteCachedIcon(taskId);
        }

        #endregion

        #region Connections

        public List<DbConnectionInfo> GetAllConnections()
        {
            if (!File.Exists(ConnectionsFile))
                return new List<DbConnectionInfo>();

            try
            {
                string json = File.ReadAllText(ConnectionsFile);
                var connections = serializer.Deserialize<List<DbConnectionInfo>>(json);
                return connections ?? new List<DbConnectionInfo>();
            }
            catch
            {
                return new List<DbConnectionInfo>();
            }
        }

        public void SaveConnections(List<DbConnectionInfo> connections)
        {
            string json = serializer.Serialize(connections);
            File.WriteAllText(ConnectionsFile, json);
        }

        public void AddConnection(DbConnectionInfo connection)
        {
            var connections = GetAllConnections();
            connection.Id = connections.Count > 0 ? connections.Max(c => c.Id) + 1 : 1;
            connections.Add(connection);
            SaveConnections(connections);
        }

        public void UpdateConnection(DbConnectionInfo connection)
        {
            var connections = GetAllConnections();
            var existing = connections.FirstOrDefault(c => c.Id == connection.Id);
            if (existing != null)
            {
                existing.Name = connection.Name;
                existing.Server = connection.Server;
                existing.Username = connection.Username;
                existing.EncryptedPassword = connection.EncryptedPassword;
                existing.DefaultDb = connection.DefaultDb;
                SaveConnections(connections);
            }
        }

        public void DeleteConnection(int connectionId)
        {
            var connections = GetAllConnections();
            connections.RemoveAll(c => c.Id == connectionId);
            SaveConnections(connections);
        }

        #endregion

        #region Templates

        public List<SqlTemplate> GetAllTemplates()
        {
            if (!File.Exists(TemplatesFile))
            {
                // 返回一些默认模板
                return GetDefaultTemplates();
            }

            try
            {
                string json = File.ReadAllText(TemplatesFile);
                var templates = serializer.Deserialize<List<SqlTemplate>>(json);
                return templates ?? GetDefaultTemplates();
            }
            catch
            {
                return GetDefaultTemplates();
            }
        }

        private List<SqlTemplate> GetDefaultTemplates()
        {
            return new List<SqlTemplate>
            {
                new SqlTemplate
                {
                    Id = 1,
                    Name = "查询所有表",
                    SqlContent = "SELECT name FROM sys.tables ORDER BY name"
                },
                new SqlTemplate
                {
                    Id = 2,
                    Name = "查询数据库大小",
                    SqlContent = "EXEC sp_spaceused"
                },
                new SqlTemplate
                {
                    Id = 3,
                    Name = "查询活动连接",
                    SqlContent = "SELECT session_id, login_name, host_name, program_name, status\nFROM sys.dm_exec_sessions\nWHERE is_user_process = 1"
                },
                new SqlTemplate
                {
                    Id = 4,
                    Name = "查询死锁",
                    SqlContent = "SELECT * FROM sys.dm_tran_locks WHERE request_status = 'WAIT'"
                }
            };
        }

        public void SaveTemplates(List<SqlTemplate> templates)
        {
            string json = serializer.Serialize(templates);
            File.WriteAllText(TemplatesFile, json);
        }

        public void AddTemplate(SqlTemplate template)
        {
            var templates = GetAllTemplates();
            // 生成新 ID
            template.Id = templates.Count > 0 ? templates.Max(t => t.Id) + 1 : 1;
            templates.Add(template);
            SaveTemplates(templates);
        }

        public void UpdateTemplate(SqlTemplate template)
        {
            var templates = GetAllTemplates();
            var existing = templates.FirstOrDefault(t => t.Id == template.Id);
            if (existing != null)
            {
                existing.Name = template.Name;
                existing.SqlContent = template.SqlContent;
                SaveTemplates(templates);
            }
        }

        public void DeleteTemplate(int id)
        {
            var templates = GetAllTemplates();
            templates.RemoveAll(t => t.Id == id);
            SaveTemplates(templates);
        }

        #endregion
    }
}
