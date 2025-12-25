using System;

namespace QuickTaskPro.Models
{
    public enum TaskType
    {
        Program,    // 程序 (EXE, BAT等)
        Folder,     // 文件夹
        Url,        // 网址
        Script      // 脚本 (PowerShell, VBS等)
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public string Type { get; set; } // 'EXE', 'BAT', 'DOC', 'FOLDER', 'URL', 'SCRIPT'
        public string Arguments { get; set; }
        public TaskType TaskType { get; set; } // 新增枚举类型

        public TaskItem()
        {
            Id = 0;
            Name = string.Empty;
            FilePath = string.Empty;
            Type = "EXE";
            Arguments = string.Empty;
            TaskType = Models.TaskType.Program;
        }
    }
}
