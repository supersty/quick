using System;
using System.Data;
using System.Data.SqlClient;
using QuickTaskPro.Data;
using QuickTaskPro.Models;

namespace QuickTaskPro.Services
{
    /// <summary>
    /// 负责 SQL Server 交互
    /// </summary>
    public class SqlService
    {
        /// <summary>
        /// 构建连接字符串
        /// </summary>
        public static string BuildConnectionString(DbConnectionInfo connInfo)
        {
            if (connInfo == null)
                throw new ArgumentNullException("连接信息不能为空");

            string password = EncryptionHelper.Decrypt(connInfo.EncryptedPassword);
            
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = connInfo.Server;
            builder.UserID = connInfo.Username;
            builder.Password = password;
            builder.ConnectTimeout = 10;

            if (!string.IsNullOrWhiteSpace(connInfo.DefaultDb))
            {
                builder.InitialCatalog = connInfo.DefaultDb;
            }

            return builder.ConnectionString;
        }

        /// <summary>
        /// 测试连接
        /// </summary>
        public static bool TestConnection(DbConnectionInfo connInfo, out string errorMessage)
        {
            errorMessage = string.Empty;
            
            try
            {
                string connectionString = BuildConnectionString(connInfo);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    conn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 执行查询并返回 DataTable
        /// </summary>
        public static DataTable ExecuteQuery(DbConnectionInfo connInfo, string sqlQuery, int commandTimeoutSeconds = 300)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
                throw new ArgumentException("SQL 语句不能为空");

            try
            {
                string connectionString = BuildConnectionString(connInfo);
                
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.CommandTimeout = commandTimeoutSeconds;
                        
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("执行 SQL 失败: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// 执行非查询语句（INSERT, UPDATE, DELETE）
        /// </summary>
        public static int ExecuteNonQuery(DbConnectionInfo connInfo, string sqlCommand, int commandTimeoutSeconds = 300)
        {
            if (string.IsNullOrWhiteSpace(sqlCommand))
                throw new ArgumentException("SQL 语句不能为空");

            try
            {
                string connectionString = BuildConnectionString(connInfo);
                
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    using (SqlCommand cmd = new SqlCommand(sqlCommand, conn))
                    {
                        cmd.CommandTimeout = commandTimeoutSeconds;
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("执行 SQL 失败: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// 获取数据库列表
        /// </summary>
        public static DataTable GetDatabases(DbConnectionInfo connInfo)
        {
            string sql = "SELECT name FROM sys.databases WHERE database_id > 4 ORDER BY name";
            return ExecuteQuery(connInfo, sql);
        }
    }
}
