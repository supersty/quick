using System;

namespace QuickTaskPro.Models
{
    public class DbConnectionInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Server { get; set; }
        public string Username { get; set; }
        public string EncryptedPassword { get; set; }
        public string DefaultDb { get; set; }

        public DbConnectionInfo()
        {
            Id = 0;
            Name = string.Empty;
            Server = string.Empty;
            Username = string.Empty;
            EncryptedPassword = string.Empty;
            DefaultDb = string.Empty;
        }
    }
}
