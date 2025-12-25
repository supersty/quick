using System;

namespace QuickTaskPro.Models
{
    public class SqlTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SqlContent { get; set; }

        public SqlTemplate()
        {
            Id = 0;
            Name = string.Empty;
            SqlContent = string.Empty;
        }
    }
}
