using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using QuickTaskPro.Models;

namespace QuickTaskPro.Data
{
    /// <summary>
    /// 配置文件导出器，支持将所有配置导出为XML格式
    /// </summary>
    public class ConfigExporter
    {
        private readonly LocalDataRepository repository;

        public ConfigExporter()
        {
            repository = new LocalDataRepository();
        }

        /// <summary>
        /// 导出所有配置到XML文件
        /// </summary>
        /// <param name="filePath">导出文件路径</param>
        /// <returns>导出是否成功</returns>
        public bool ExportToXml(string filePath)
        {
            try
            {
                // 创建根元素
                XElement root = new XElement("QuickTaskProConfig",
                    new XAttribute("Version", "1.0"),
                    new XAttribute("ExportDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                );

                // 导出任务
                XElement tasksElement = ExportTasks();
                root.Add(tasksElement);

                // 导出数据库连接
                XElement connectionsElement = ExportConnections();
                root.Add(connectionsElement);

                // 导出SQL模板
                XElement templatesElement = ExportTemplates();
                root.Add(templatesElement);

                // 创建XML文档并保存
                XDocument doc = new XDocument(
                    new XDeclaration("1.0", "utf-8", "yes"),
                    root
                );

                // 确保目录存在
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                doc.Save(filePath);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"导出配置失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 从XML文件导入配置
        /// </summary>
        /// <param name="filePath">导入文件路径</param>
        /// <returns>导入是否成功</returns>
        public bool ImportFromXml(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return false;

                XDocument doc = XDocument.Load(filePath);
                XElement root = doc.Root;

                if (root == null || root.Name != "QuickTaskProConfig")
                    return false;

                // 导入任务
                XElement tasksElement = root.Element("Tasks");
                if (tasksElement != null)
                {
                    ImportTasks(tasksElement);
                }

                // 导入数据库连接
                XElement connectionsElement = root.Element("Connections");
                if (connectionsElement != null)
                {
                    ImportConnections(connectionsElement);
                }

                // 导入SQL模板
                XElement templatesElement = root.Element("Templates");
                if (templatesElement != null)
                {
                    ImportTemplates(templatesElement);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"导入配置失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 导出任务列表为XML元素
        /// </summary>
        private XElement ExportTasks()
        {
            XElement tasksElement = new XElement("Tasks");

            List<TaskItem> tasks = repository.GetAllTasks();
            foreach (var task in tasks)
            {
                XElement taskElement = new XElement("Task",
                    new XAttribute("Id", task.Id),
                    new XElement("Name", task.Name ?? ""),
                    new XElement("FilePath", task.FilePath ?? ""),
                    new XElement("Type", task.Type ?? ""),
                    new XElement("Arguments", task.Arguments ?? "")
                );
                tasksElement.Add(taskElement);
            }

            return tasksElement;
        }

        /// <summary>
        /// 导出数据库连接为XML元素
        /// </summary>
        private XElement ExportConnections()
        {
            XElement connectionsElement = new XElement("Connections");

            List<DbConnectionInfo> connections = repository.GetAllConnections();
            foreach (var conn in connections)
            {
                XElement connElement = new XElement("Connection",
                    new XAttribute("Id", conn.Id),
                    new XElement("Name", conn.Name ?? ""),
                    new XElement("Server", conn.Server ?? ""),
                    new XElement("Username", conn.Username ?? ""),
                    new XElement("EncryptedPassword", conn.EncryptedPassword ?? ""),
                    new XElement("DefaultDb", conn.DefaultDb ?? "")
                );
                connectionsElement.Add(connElement);
            }

            return connectionsElement;
        }

        /// <summary>
        /// 导出SQL模板为XML元素
        /// </summary>
        private XElement ExportTemplates()
        {
            XElement templatesElement = new XElement("Templates");

            List<SqlTemplate> templates = repository.GetAllTemplates();
            foreach (var template in templates)
            {
                XElement templateElement = new XElement("Template",
                    new XAttribute("Id", template.Id),
                    new XElement("Name", template.Name ?? ""),
                    new XElement("SqlContent", template.SqlContent ?? "")
                );
                templatesElement.Add(templateElement);
            }

            return templatesElement;
        }

        /// <summary>
        /// 从XML元素导入任务
        /// </summary>
        private void ImportTasks(XElement tasksElement)
        {
            List<TaskItem> tasks = new List<TaskItem>();

            foreach (var taskElement in tasksElement.Elements("Task"))
            {
                try
                {
                    TaskItem task = new TaskItem
                    {
                        Id = int.Parse(taskElement.Attribute("Id")?.Value ?? "0"),
                        Name = taskElement.Element("Name")?.Value ?? "",
                        FilePath = taskElement.Element("FilePath")?.Value ?? "",
                        Type = taskElement.Element("Type")?.Value ?? "",
                        Arguments = taskElement.Element("Arguments")?.Value ?? ""
                    };
                    tasks.Add(task);
                }
                catch { }
            }

            if (tasks.Count > 0)
            {
                repository.SaveTasks(tasks);
            }
        }

        /// <summary>
        /// 从XML元素导入数据库连接
        /// </summary>
        private void ImportConnections(XElement connectionsElement)
        {
            List<DbConnectionInfo> connections = new List<DbConnectionInfo>();

            foreach (var connElement in connectionsElement.Elements("Connection"))
            {
                try
                {
                    DbConnectionInfo conn = new DbConnectionInfo
                    {
                        Id = int.Parse(connElement.Attribute("Id")?.Value ?? "0"),
                        Name = connElement.Element("Name")?.Value ?? "",
                        Server = connElement.Element("Server")?.Value ?? "",
                        Username = connElement.Element("Username")?.Value ?? "",
                        EncryptedPassword = connElement.Element("EncryptedPassword")?.Value ?? "",
                        DefaultDb = connElement.Element("DefaultDb")?.Value ?? ""
                    };
                    connections.Add(conn);
                }
                catch { }
            }

            if (connections.Count > 0)
            {
                repository.SaveConnections(connections);
            }
        }

        /// <summary>
        /// 从XML元素导入SQL模板
        /// </summary>
        private void ImportTemplates(XElement templatesElement)
        {
            List<SqlTemplate> templates = new List<SqlTemplate>();

            foreach (var templateElement in templatesElement.Elements("Template"))
            {
                try
                {
                    SqlTemplate template = new SqlTemplate
                    {
                        Id = int.Parse(templateElement.Attribute("Id")?.Value ?? "0"),
                        Name = templateElement.Element("Name")?.Value ?? "",
                        SqlContent = templateElement.Element("SqlContent")?.Value ?? ""
                    };
                    templates.Add(template);
                }
                catch { }
            }

            if (templates.Count > 0)
            {
                repository.SaveTemplates(templates);
            }
        }
    }
}
