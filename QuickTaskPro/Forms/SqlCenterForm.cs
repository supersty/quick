using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuickTaskPro.Data;
using QuickTaskPro.Models;
using QuickTaskPro.Services;

namespace QuickTaskPro.Forms
{
    public partial class SqlCenterForm : Form
    {
        private LocalDataRepository repository;
        private List<DbConnectionInfo> currentConnections;
        private List<SqlTemplate> currentTemplates;
        private DbConnectionInfo selectedConnection;
        private string selectedDatabase;
        
        // 后台连接检测相关
        private System.Threading.Timer connectionCheckTimer;
        private object treeUpdateLock = new object();
        private ImageList treeImageList;

        // 节点类型枚举
        private enum NodeType
        {
            Connection,      // 连接节点
            Database,        // 数据库节点
            TablesFolder,    // "表"文件夹节点
            Table,           // 表节点
            ViewsFolder,     // "视图"文件夹节点
            View,            // 视图节点
            ProcsFolder,     // "存储过程"文件夹节点
            Proc             // 存储过程节点
        }

        // 节点数据类
        private class TreeNodeData
        {
            public NodeType Type { get; set; }
            public DbConnectionInfo Connection { get; set; }
            public string DatabaseName { get; set; }
            public string ObjectName { get; set; }
        }

        public SqlCenterForm()
        {
            InitializeComponent();
            repository = new LocalDataRepository();
            currentConnections = new List<DbConnectionInfo>();
            currentTemplates = new List<SqlTemplate>();
            
            this.KeyPreview = true;
            this.KeyDown += SqlCenterForm_KeyDown;
            
            // 添加TreeView事件
            treeViewConnections.BeforeExpand += treeViewConnections_BeforeExpand;
            
            // 初始化图标列表
            InitializeTreeImageList();
            
            // 初始化标签页
            InitializeTabs();
        }

        // 初始化TreeView图标列表
        private void InitializeTreeImageList()
        {
            treeImageList = new ImageList();
            treeImageList.ImageSize = new Size(16, 16);
            treeImageList.ColorDepth = ColorDepth.Depth32Bit;
            
            // 创建数据库图标
            Bitmap dbIcon = CreateDatabaseIcon();
            treeImageList.Images.Add("database", dbIcon);
            
            treeViewConnections.ImageList = treeImageList;
        }

        // 创建数据库图标
        private Bitmap CreateDatabaseIcon()
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 120, 215)))
                {
                    g.FillEllipse(brush, 1, 1, 14, 4);
                    g.FillRectangle(brush, 1, 3, 14, 10);
                    g.FillEllipse(brush, 1, 11, 14, 4);
                }
                
                using (Pen pen = new Pen(Color.White, 1f))
                {
                    g.DrawEllipse(pen, 1, 1, 14, 4);
                    g.DrawLine(pen, 1, 3, 1, 13);
                    g.DrawLine(pen, 15, 3, 15, 13);
                    g.DrawEllipse(pen, 1, 11, 14, 4);
                }
            }
            return bmp;
        }

        private void SqlCenterForm_Load(object sender, EventArgs e)
        {
            // 设置窗口图标
            try
            {
                this.Icon = IconFactory.CreateSqlIcon();
            }
            catch { }

            LoadConnections();
            LoadTemplates();
            
            // 启动后台连接检测
            StartConnectionCheck();
        }

        // 启动后台连接检测
        private void StartConnectionCheck()
        {
            // 停止旧的计时器
            connectionCheckTimer?.Dispose();
            
            // 立即检测一次
            Task.Run(() => CheckAllConnections(null));
            
            // 创建定时器，每30秒检测一次
            connectionCheckTimer = new System.Threading.Timer(
                CheckAllConnections, 
                null, 
                TimeSpan.FromSeconds(30), 
                TimeSpan.FromSeconds(30));
        }

        // 检测所有连接状态
        private void CheckAllConnections(object state)
        {
            foreach (var conn in currentConnections)
            {
                DbConnectionInfo connCopy = conn;
                Task.Run(() =>
                {
                    bool isConnected = TestConnectionQuick(connCopy);
                    UpdateConnectionNodeColor(connCopy, isConnected);
                });
            }
        }

        // 快速测试连接
        private bool TestConnectionQuick(DbConnectionInfo conn)
        {
            try
            {
                string errorMessage;
                return SqlService.TestConnection(conn, out errorMessage);
            }
            catch
            {
                return false;
            }
        }

        // 更新连接节点颜色
        private void UpdateConnectionNodeColor(DbConnectionInfo conn, bool isConnected)
        {
            if (treeViewConnections.InvokeRequired)
            {
                treeViewConnections.BeginInvoke(new Action(() => UpdateConnectionNodeColor(conn, isConnected)));
                return;
            }

            lock (treeUpdateLock)
            {
                try
                {
                    foreach (TreeNode node in treeViewConnections.Nodes)
                    {
                        TreeNodeData data = node.Tag as TreeNodeData;
                        if (data != null && data.Type == NodeType.Connection && data.Connection.Id == conn.Id)
                        {
                            // 未连接显示红色，已连接使用默认颜色（不设置ForeColor让TreeView使用默认）
                            if (!isConnected)
                            {
                                node.ForeColor = Color.Red;
                                // 如果未连接，移除子节点
                                if (node.Nodes.Count > 0)
                                {
                                    node.Nodes.Clear();
                                }
                            }
                            else
                            {
                                // 连接成功，重置为TreeView的默认前景色
                                node.ForeColor = treeViewConnections.ForeColor;
                            }
                            break;
                        }
                    }
                }
                catch { }
            }
        }

        private void SqlCenterForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                btnExecuteSql_Click(sender, e);
                e.Handled = true;
            }
        }

        private void LoadConnections()
        {
            currentConnections = repository.GetAllConnections();
            LoadConnectionsToTree();
        }

        private void LoadConnectionsToTree()
        {
            treeViewConnections.BeginUpdate();
            treeViewConnections.Nodes.Clear();
            
            // 优化字体和行高
            treeViewConnections.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Regular);
            treeViewConnections.ItemHeight = 28;
            
            foreach (var conn in currentConnections)
            {
                // 移除"服务器"前缀，只显示连接名称和服务器地址
                TreeNode connNode = new TreeNode(conn.Name + " (" + conn.Server + ")");
                connNode.Tag = new TreeNodeData 
                { 
                    Type = NodeType.Connection, 
                    Connection = conn 
                };
                
                // 一级目录不设置图标
                connNode.ImageIndex = -1;
                connNode.SelectedImageIndex = -1;
                
                // 添加占位符，显示可 expandable图标
                connNode.Nodes.Add(new TreeNode("加载中..."));
                
                treeViewConnections.Nodes.Add(connNode);
            }
            
            treeViewConnections.EndUpdate();
            
            // 启动后台连接检测
            StartConnectionCheck();
        }

        private async void treeViewConnections_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            TreeNodeData data = node.Tag as TreeNodeData;
            
            if (data == null) return;
            
            // 检查是否已加载
            if (node.Nodes.Count == 1 && node.Nodes[0].Text == "加载中...")
            {
                node.Nodes.Clear();
                
                switch (data.Type)
                {
                    case NodeType.Connection:
                        await LoadDatabasesAsync(node, data.Connection);
                        break;
                        
                    case NodeType.Database:
                        LoadDatabaseObjects(node, data.Connection, data.DatabaseName);
                        break;
                        
                    case NodeType.TablesFolder:
                        await LoadTablesAsync(node, data.Connection, data.DatabaseName);
                        break;
                        
                    case NodeType.ViewsFolder:
                        await LoadViewsAsync(node, data.Connection, data.DatabaseName);
                        break;
                        
                    case NodeType.ProcsFolder:
                        await LoadProcsAsync(node, data.Connection, data.DatabaseName);
                        break;
                }
            }
        }

        private async Task LoadDatabasesAsync(TreeNode parentNode, DbConnectionInfo conn)
        {
            try
            {
                string sql = "SELECT name FROM sys.databases WHERE state_desc = 'ONLINE' ORDER BY name";
                DataTable databases = null;
                
                await Task.Run(() =>
                {
                    try
                    {
                        databases = SqlService.ExecuteQuery(conn, sql);
                    }
                    catch { }
                });
                
                if (databases != null && databases.Rows.Count > 0)
                {
                    foreach (DataRow row in databases.Rows)
                    {
                        string dbName = row["name"].ToString();
                        // 去掉 "[DB]" 前缀，只显示数据库名称
                        TreeNode dbNode = new TreeNode(dbName);
                        dbNode.Tag = new TreeNodeData
                        {
                            Type = NodeType.Database,
                            Connection = conn,
                            DatabaseName = dbName
                        };
                        
                        // 设置数据库图标
                        dbNode.ImageKey = "database";
                        dbNode.SelectedImageKey = "database";
                        
                        // 添加占位符
                        dbNode.Nodes.Add(new TreeNode("加载中..."));
                        parentNode.Nodes.Add(dbNode);
                    }
                }
                else
                {
                    parentNode.Nodes.Add(new TreeNode("(无可用数据库)"));
                }
            }
            catch
            {
                parentNode.Nodes.Add(new TreeNode("(加载失败)"));
            }
        }

        private void LoadDatabaseObjects(TreeNode parentNode, DbConnectionInfo conn, string dbName)
        {
            // 添加三个文件夹节点
            TreeNode tablesFolder = new TreeNode("[表]");
            tablesFolder.Tag = new TreeNodeData
            {
                Type = NodeType.TablesFolder,
                Connection = conn,
                DatabaseName = dbName
            };
            tablesFolder.Nodes.Add(new TreeNode("加载中..."));
            
            TreeNode viewsFolder = new TreeNode("[视图]");
            viewsFolder.Tag = new TreeNodeData
            {
                Type = NodeType.ViewsFolder,
                Connection = conn,
                DatabaseName = dbName
            };
            viewsFolder.Nodes.Add(new TreeNode("加载中..."));
            
            TreeNode procsFolder = new TreeNode("[存储过程]");
            procsFolder.Tag = new TreeNodeData
            {
                Type = NodeType.ProcsFolder,
                Connection = conn,
                DatabaseName = dbName
            };
            procsFolder.Nodes.Add(new TreeNode("加载中..."));
            
            parentNode.Nodes.Add(tablesFolder);
            parentNode.Nodes.Add(viewsFolder);
            parentNode.Nodes.Add(procsFolder);
        }

        private async Task LoadTablesAsync(TreeNode parentNode, DbConnectionInfo conn, string dbName)
        {
            try
            {
                string sql = $"SELECT SCHEMA_NAME(schema_id) + '.' + name AS TableName FROM sys.tables ORDER BY name";
                DataTable tables = null;
                
                // 临时修改连接的数据库
                var tempConn = new DbConnectionInfo
                {
                    Id = conn.Id,
                    Name = conn.Name,
                    Server = conn.Server,
                    Username = conn.Username,
                    EncryptedPassword = conn.EncryptedPassword,
                    DefaultDb = dbName
                };
                
                await Task.Run(() =>
                {
                    try
                    {
                        tables = SqlService.ExecuteQuery(tempConn, sql);
                    }
                    catch { }
                });
                
                if (tables != null && tables.Rows.Count > 0)
                {
                    foreach (DataRow row in tables.Rows)
                    {
                        string tableName = row["TableName"].ToString();
                        TreeNode tableNode = new TreeNode("  " + tableName);
                        tableNode.Tag = new TreeNodeData
                        {
                            Type = NodeType.Table,
                            Connection = conn,
                            DatabaseName = dbName,
                            ObjectName = tableName
                        };
                        parentNode.Nodes.Add(tableNode);
                    }
                }
                else
                {
                    parentNode.Nodes.Add(new TreeNode("(无表)"));
                }
            }
            catch
            {
                parentNode.Nodes.Add(new TreeNode("(加载失败)"));
            }
        }

        private async Task LoadViewsAsync(TreeNode parentNode, DbConnectionInfo conn, string dbName)
        {
            try
            {
                string sql = $"SELECT SCHEMA_NAME(schema_id) + '.' + name AS ViewName FROM sys.views ORDER BY name";
                DataTable views = null;
                
                var tempConn = new DbConnectionInfo
                {
                    Id = conn.Id,
                    Name = conn.Name,
                    Server = conn.Server,
                    Username = conn.Username,
                    EncryptedPassword = conn.EncryptedPassword,
                    DefaultDb = dbName
                };
                
                await Task.Run(() =>
                {
                    try
                    {
                        views = SqlService.ExecuteQuery(tempConn, sql);
                    }
                    catch { }
                });
                
                if (views != null && views.Rows.Count > 0)
                {
                    foreach (DataRow row in views.Rows)
                    {
                        string viewName = row["ViewName"].ToString();
                        TreeNode viewNode = new TreeNode("  " + viewName);
                        viewNode.Tag = new TreeNodeData
                        {
                            Type = NodeType.View,
                            Connection = conn,
                            DatabaseName = dbName,
                            ObjectName = viewName
                        };
                        parentNode.Nodes.Add(viewNode);
                    }
                }
                else
                {
                    parentNode.Nodes.Add(new TreeNode("(无视图)"));
                }
            }
            catch
            {
                parentNode.Nodes.Add(new TreeNode("(加载失败)"));
            }
        }

        private async Task LoadProcsAsync(TreeNode parentNode, DbConnectionInfo conn, string dbName)
        {
            try
            {
                string sql = $"SELECT SCHEMA_NAME(schema_id) + '.' + name AS ProcName FROM sys.procedures ORDER BY name";
                DataTable procs = null;
                
                var tempConn = new DbConnectionInfo
                {
                    Id = conn.Id,
                    Name = conn.Name,
                    Server = conn.Server,
                    Username = conn.Username,
                    EncryptedPassword = conn.EncryptedPassword,
                    DefaultDb = dbName
                };
                
                await Task.Run(() =>
                {
                    try
                    {
                        procs = SqlService.ExecuteQuery(tempConn, sql);
                    }
                    catch { }
                });
                
                if (procs != null && procs.Rows.Count > 0)
                {
                    foreach (DataRow row in procs.Rows)
                    {
                        string procName = row["ProcName"].ToString();
                        TreeNode procNode = new TreeNode("  " + procName);
                        procNode.Tag = new TreeNodeData
                        {
                            Type = NodeType.Proc,
                            Connection = conn,
                            DatabaseName = dbName,
                            ObjectName = procName
                        };
                        parentNode.Nodes.Add(procNode);
                    }
                }
                else
                {
                    parentNode.Nodes.Add(new TreeNode("(无存储过程)"));
                }
            }
            catch
            {
                parentNode.Nodes.Add(new TreeNode("(加载失败)"));
            }
        }

        private void treeViewConnections_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            TreeNodeData data = node.Tag as TreeNodeData;
            
            if (data == null) return;
            
            // 更新选中的连接
            selectedConnection = data.Connection;
            
            // 如果选中的是数据库相关节点，切换到该数据库
            if (!string.IsNullOrEmpty(data.DatabaseName))
            {
                selectedDatabase = data.DatabaseName;
                selectedConnection.DefaultDb = data.DatabaseName;
                
                // 更新数据库下拉框（如果需要）
                LoadDatabaseDropdown();
            }
        }

        private async void LoadDatabaseDropdown()
        {
            if (selectedConnection == null) return;

            try
            {
                cmbDatabase.Items.Clear();
                cmbDatabase.Items.Add("加载中...");
                cmbDatabase.Enabled = false;
                
                string sql = "SELECT name FROM sys.databases WHERE state_desc = 'ONLINE' ORDER BY name";
                DataTable databases = null;
                
                await Task.Run(() =>
                {
                    try
                    {
                        databases = SqlService.ExecuteQuery(selectedConnection, sql);
                    }
                    catch { }
                });
                
                cmbDatabase.Items.Clear();
                
                if (databases != null && databases.Rows.Count > 0)
                {
                    foreach (DataRow row in databases.Rows)
                    {
                        cmbDatabase.Items.Add(row["name"].ToString());
                    }
                    
                    if (!string.IsNullOrEmpty(selectedDatabase) && cmbDatabase.Items.Contains(selectedDatabase))
                    {
                        cmbDatabase.SelectedItem = selectedDatabase;
                    }
                    else if (cmbDatabase.Items.Count > 0)
                    {
                        cmbDatabase.SelectedIndex = 0;
                    }
                }
                
                cmbDatabase.Enabled = true;
            }
            catch
            {
                cmbDatabase.Items.Clear();
                cmbDatabase.Items.Add("(加载失败)");
                cmbDatabase.Enabled = true;
            }
        }

        private void LoadTemplates()
        {
            currentTemplates = repository.GetAllTemplates();
            RefreshTemplatesUI();
        }

        private void RefreshTemplatesUI()
        {
            cmbTemplates.Items.Clear();
            cmbTemplates.Items.Add("-- 选择模板 --");
            
            foreach (var template in currentTemplates)
            {
                cmbTemplates.Items.Add(template.Name);
            }

            if (cmbTemplates.Items.Count > 0)
            {
                cmbTemplates.SelectedIndex = 0;
            }
        }

        private void btnAddConn_Click(object sender, EventArgs e)
        {
            SqlManager manager = new SqlManager(null);
            if (manager.ShowDialog() == DialogResult.OK)
            {
                repository.AddConnection(manager.EditedConnection);
                LoadConnections();
            }
        }

        private void btnEditConn_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个连接", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SqlManager manager = new SqlManager(selectedConnection);
            if (manager.ShowDialog() == DialogResult.OK)
            {
                repository.UpdateConnection(manager.EditedConnection);
                LoadConnections();
            }
        }

        private void btnDeleteConn_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个连接", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                "确定要删除连接 \"" + selectedConnection.Name + "\" 吗？",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                repository.DeleteConnection(selectedConnection.Id);
                selectedConnection = null;
                LoadConnections();
            }
        }

        private void btnTestConn_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个连接", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string errorMessage;
            bool success = SqlService.TestConnection(selectedConnection, out errorMessage);

            if (success)
            {
                MessageBox.Show("连接成功！", "测试连接", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("连接失败:\n" + errorMessage, "测试连接", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedIndex > 0)
            {
                int templateIndex = cmbTemplates.SelectedIndex - 1;
                if (templateIndex >= 0 && templateIndex < currentTemplates.Count)
                {
                    SetCurrentQueryText(currentTemplates[templateIndex].SqlContent);
                }
            }
        }

        private void btnAddTemplate_Click(object sender, EventArgs e)
        {
            SqlTemplateEditor editor = new SqlTemplateEditor(null);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                repository.AddTemplate(editor.EditedTemplate);
                LoadTemplates();
            }
        }

        private void btnEditTemplate_Click(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedIndex <= 0)
            {
                MessageBox.Show("请先选择一个模板", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int templateIndex = cmbTemplates.SelectedIndex - 1;
            if (templateIndex >= 0 && templateIndex < currentTemplates.Count)
            {
                SqlTemplate template = currentTemplates[templateIndex];
                SqlTemplateEditor editor = new SqlTemplateEditor(template);
                if (editor.ShowDialog() == DialogResult.OK)
                {
                    repository.UpdateTemplate(editor.EditedTemplate);
                    LoadTemplates();
                }
            }
        }

        private void btnDeleteTemplate_Click(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedIndex <= 0)
            {
                MessageBox.Show("请先选择一个模板", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int templateIndex = cmbTemplates.SelectedIndex - 1;
            if (templateIndex >= 0 && templateIndex < currentTemplates.Count)
            {
                SqlTemplate template = currentTemplates[templateIndex];
                var result = MessageBox.Show(
                    "确定要删除模板 \"" + template.Name + "\" 吗？",
                    "确认删除",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    repository.DeleteTemplate(template.Id);
                    LoadTemplates();
                }
            }
        }

        private void btnIndexOptimizer_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个数据库连接", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DbConnectionInfo connectionForOptimizer = CloneConnection(selectedConnection);
            SqlIndexOptimizer optimizer = new SqlIndexOptimizer(connectionForOptimizer)
            {
                StartPosition = FormStartPosition.CenterParent
            };
            optimizer.Show(this);
        }

        private async void btnExecuteSql_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个连接", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sqlText = GetCurrentQueryText();
            if (string.IsNullOrWhiteSpace(sqlText))
            {
                MessageBox.Show("请输入 SQL 语句", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int commandTimeout = GetCommandTimeout();

            btnExecuteSql.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            UpdateExecutionStatus("正在执行 SQL ...", Color.DodgerBlue);

            DataTable result = null;
            Exception execException = null;
            var stopwatch = Stopwatch.StartNew();

            await Task.Run(() =>
            {
                try
                {
                    result = SqlService.ExecuteQuery(selectedConnection, sqlText, commandTimeout);
                }
                catch (Exception ex)
                {
                    execException = ex;
                }
            });
            stopwatch.Stop();

            if (execException == null)
            {
                if (result != null && result.Columns.Count > 0)
                {
                    dataGridView.DataSource = result;
                }
                else
                {
                    dataGridView.DataSource = null;
                }

                string rowInfo = result != null ? result.Rows.Count.ToString() : "0";
                UpdateExecutionStatus($"执行成功，用时 {stopwatch.ElapsedMilliseconds} ms，返回 {rowInfo} 行", Color.ForestGreen);
            }
            else
            {
                UpdateExecutionStatus("执行失败：" + execException.Message, Color.Red);
                MessageBox.Show("执行失败:\n" + execException.Message, "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnExecuteSql.Enabled = true;
            this.Cursor = Cursors.Default;
        }

        private void cmbDatabase_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectedConnection != null && cmbDatabase.SelectedItem != null)
            {
                selectedDatabase = cmbDatabase.SelectedItem.ToString();
                selectedConnection.DefaultDb = selectedDatabase;
            }
        }

        // ==================== SSMS风格功能 ====================

        private TreeNode rightClickedNode;

        private void treeViewConnections_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                rightClickedNode = e.Node;
                treeViewConnections.SelectedNode = e.Node;
            }
        }

        private void treeViewConnections_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            TreeNodeData data = node.Tag as TreeNodeData;
            
            if (data == null) return;

            // 双击表或视图：生成SELECT语句
            if (data.Type == NodeType.Table || data.Type == NodeType.View)
            {
                string sql = $"SELECT * FROM [{data.DatabaseName}].{data.ObjectName}";
                SetCurrentQueryText(sql);
                TextBox txt = GetCurrentTextBox();
                if (txt != null) txt.Focus();
            }
            // 双击存储过程：生成EXEC语句
            else if (data.Type == NodeType.Proc)
            {
                string sql = $"EXEC [{data.DatabaseName}].{data.ObjectName}";
                SetCurrentQueryText(sql);
                TextBox txt = GetCurrentTextBox();
                if (txt != null) txt.Focus();
            }
        }

        private void contextMenuTree_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (rightClickedNode == null)
            {
                e.Cancel = true;
                return;
            }

            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null)
            {
                e.Cancel = true;
                return;
            }

            // 根据节点类型显示不同的菜单项
            bool isTable = (data.Type == NodeType.Table);
            bool isView = (data.Type == NodeType.View);
            bool isProc = (data.Type == NodeType.Proc);
            bool isTableOrView = (isTable || isView);
            bool isFolder = (data.Type == NodeType.Connection || data.Type == NodeType.Database || 
                            data.Type == NodeType.TablesFolder || data.Type == NodeType.ViewsFolder || 
                            data.Type == NodeType.ProcsFolder);
            
            menuItemSelect100.Visible = isTableOrView;
            menuItemSelectAll.Visible = isTableOrView;
            menuItemScriptCreate.Visible = (isTableOrView || isProc);
            menuItemScriptSelect.Visible = isTableOrView;
            menuItemRefresh.Visible = isFolder;
            toolStripSeparator1.Visible = isTableOrView;
            menuItemDesignTable.Visible = isTable;
            menuItemViewColumns.Visible = isTableOrView;
            menuItemViewIndexes.Visible = isTable;
            toolStripSeparator2.Visible = (isTableOrView || isProc || data.Type == NodeType.Database);
            menuItemNewQuery.Visible = (data.Type == NodeType.Database || isTableOrView || isProc);
            menuItemEdit200.Visible = isTable;
            toolStripSeparator3.Visible = (isProc || data.Type == NodeType.ProcsFolder);
            menuItemNewProc.Visible = (data.Type == NodeType.ProcsFolder);
            menuItemModifyProc.Visible = isProc;
            menuItemExecuteProc.Visible = isProc;
        }

        private void menuItemSelect100_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || (data.Type != NodeType.Table && data.Type != NodeType.View)) return;

            string sql = $"USE [{data.DatabaseName}];\nGO\nSELECT TOP 100 * FROM {data.ObjectName}";
            SetCurrentQueryText(sql);
            
            // 自动执行
            btnExecuteSql_Click(sender, e);
        }

        private void menuItemSelectAll_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || (data.Type != NodeType.Table && data.Type != NodeType.View)) return;

            string sql = $"USE [{data.DatabaseName}];\nGO\nSELECT * FROM {data.ObjectName}";
            SetCurrentQueryText(sql);
            TextBox txt = GetCurrentTextBox();
            if (txt != null) txt.Focus();
        }

        private async void menuItemScriptCreate_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;
                
                string scriptSql = "";
                if (data.Type == NodeType.Table)
                {
                    scriptSql = GenerateTableCreateScript(data);
                }
                else if (data.Type == NodeType.View)
                {
                    scriptSql = GenerateViewCreateScript(data);
                }
                else if (data.Type == NodeType.Proc)
                {
                    scriptSql = GenerateProcCreateScript(data);
                }

                if (!string.IsNullOrEmpty(scriptSql))
                {
                    SetCurrentQueryText(scriptSql);
                    MessageBox.Show("CREATE脚本已生成", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("生成脚本失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private string GenerateTableCreateScript(TreeNodeData data)
        {
            // 简化版：生成基本的CREATE TABLE脚本
            var tempConn = new DbConnectionInfo
            {
                Id = data.Connection.Id,
                Name = data.Connection.Name,
                Server = data.Connection.Server,
                Username = data.Connection.Username,
                EncryptedPassword = data.Connection.EncryptedPassword,
                DefaultDb = data.DatabaseName
            };

            string sql = $@"
USE [{data.DatabaseName}];
GO

-- 查询表结构
SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.precision AS Precision,
    c.scale AS Scale,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('{data.ObjectName}')
ORDER BY c.column_id";

            DataTable columns = SqlService.ExecuteQuery(tempConn, sql);
            
            string script = $"-- CREATE TABLE 脚本\nUSE [{data.DatabaseName}]\nGO\n\n";
            script += $"CREATE TABLE {data.ObjectName}\n(\n";
            
            for (int i = 0; i < columns.Rows.Count; i++)
            {
                DataRow row = columns.Rows[i];
                string colName = row["ColumnName"].ToString();
                string dataType = row["DataType"].ToString();
                bool isNullable = (bool)row["IsNullable"];
                bool isIdentity = (bool)row["IsIdentity"];
                
                script += $"    [{colName}] {dataType}";
                
                if (isIdentity)
                    script += " IDENTITY(1,1)";
                    
                if (!isNullable)
                    script += " NOT NULL";
                else
                    script += " NULL";
                
                if (i < columns.Rows.Count - 1)
                    script += ",";
                    
                script += "\n";
            }
            
            script += ")\nGO";
            
            return script;
        }

        private string GenerateViewCreateScript(TreeNodeData data)
        {
            var tempConn = new DbConnectionInfo
            {
                Id = data.Connection.Id,
                Name = data.Connection.Name,
                Server = data.Connection.Server,
                Username = data.Connection.Username,
                EncryptedPassword = data.Connection.EncryptedPassword,
                DefaultDb = data.DatabaseName
            };

            string sql = $"USE [{data.DatabaseName}]; SELECT OBJECT_DEFINITION(OBJECT_ID('{data.ObjectName}')) AS ViewDefinition";
            DataTable result = SqlService.ExecuteQuery(tempConn, sql);
            
            if (result.Rows.Count > 0)
            {
                return $"USE [{data.DatabaseName}]\nGO\n\n" + result.Rows[0]["ViewDefinition"].ToString();
            }
            
            return "";
        }

        private string GenerateProcCreateScript(TreeNodeData data)
        {
            var tempConn = new DbConnectionInfo
            {
                Id = data.Connection.Id,
                Name = data.Connection.Name,
                Server = data.Connection.Server,
                Username = data.Connection.Username,
                EncryptedPassword = data.Connection.EncryptedPassword,
                DefaultDb = data.DatabaseName
            };

            string sql = $"USE [{data.DatabaseName}]; SELECT OBJECT_DEFINITION(OBJECT_ID('{data.ObjectName}')) AS ProcDefinition";
            DataTable result = SqlService.ExecuteQuery(tempConn, sql);
            
            if (result.Rows.Count > 0)
            {
                return $"USE [{data.DatabaseName}]\nGO\n\n" + result.Rows[0]["ProcDefinition"].ToString();
            }
            
            return "";
        }

        private void menuItemScriptSelect_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || (data.Type != NodeType.Table && data.Type != NodeType.View)) return;

            // 生成带列名的SELECT语句
            var tempConn = new DbConnectionInfo
            {
                Id = data.Connection.Id,
                Name = data.Connection.Name,
                Server = data.Connection.Server,
                Username = data.Connection.Username,
                EncryptedPassword = data.Connection.EncryptedPassword,
                DefaultDb = data.DatabaseName
            };

            try
            {
                string sql = $@"
USE [{data.DatabaseName}];
SELECT c.name AS ColumnName
FROM sys.columns c
WHERE c.object_id = OBJECT_ID('{data.ObjectName}')
ORDER BY c.column_id";

                DataTable columns = SqlService.ExecuteQuery(tempConn, sql);
                
                string selectSql = $"USE [{data.DatabaseName}]\nGO\n\nSELECT\n";
                
                for (int i = 0; i < columns.Rows.Count; i++)
                {
                    string colName = columns.Rows[i]["ColumnName"].ToString();
                    selectSql += $"    [{colName}]";
                    
                    if (i < columns.Rows.Count - 1)
                        selectSql += ",";
                        
                    selectSql += "\n";
                }
                
                selectSql += $"FROM {data.ObjectName}";
                
                SetCurrentQueryText(selectSql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("生成SELECT语句失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuItemRefresh_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            
            // 清除子节点并重新添加占位符
            rightClickedNode.Nodes.Clear();
            rightClickedNode.Nodes.Add(new TreeNode("加载中..."));
            
            // 折叠再展开以触发重新加载
            rightClickedNode.Collapse();
            rightClickedNode.Expand();
        }

        // ==================== 新增 SSMS 风格功能 ====================
        
        private void menuItemDesignTable_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || data.Type != NodeType.Table) return;

            try
            {
                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                string sql = $@"
SELECT 
    c.column_id AS [序号],
    c.name AS [列名],
    t.name AS [数据类型],
    CASE 
        WHEN t.name IN ('char', 'varchar', 'nchar', 'nvarchar') 
        THEN CAST(c.max_length AS VARCHAR) + CASE WHEN t.name LIKE 'n%' THEN ' (Unicode)' ELSE '' END
        WHEN t.name IN ('decimal', 'numeric')
        THEN CAST(c.precision AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR)
        ELSE ''
    END AS [长度/精度],
    CASE WHEN c.is_nullable = 1 THEN '是' ELSE '否' END AS [允许空],
    CASE WHEN c.is_identity = 1 THEN '是' ELSE '否' END AS [标识],
    ISNULL(dc.definition, '') AS [默认值]
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
LEFT JOIN sys.default_constraints dc ON c.default_object_id = dc.object_id
WHERE c.object_id = OBJECT_ID('{data.ObjectName}')
ORDER BY c.column_id";

                DataTable result = SqlService.ExecuteQuery(tempConn, sql);
                dataGridView.DataSource = result;
                SetCurrentQueryText($"-- 表设计: {data.ObjectName}\n-- 数据库: {data.DatabaseName}\n\n" + sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("查看表设计失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuItemViewColumns_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || (data.Type != NodeType.Table && data.Type != NodeType.View)) return;

            try
            {
                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                string sql = $@"
SELECT 
    c.column_id AS [列ID],
    c.name AS [列名],
    t.name AS [数据类型],
    c.max_length AS [最大长度],
    c.precision AS [精度],
    c.scale AS [小数位],
    CASE WHEN c.is_nullable = 1 THEN '是' ELSE '否' END AS [可为空],
    CASE WHEN c.is_identity = 1 THEN '是' ELSE '否' END AS [标识列],
    CASE WHEN c.is_computed = 1 THEN '是' ELSE '否' END AS [计算列]
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('{data.ObjectName}')
ORDER BY c.column_id";

                DataTable result = SqlService.ExecuteQuery(tempConn, sql);
                dataGridView.DataSource = result;
                SetCurrentQueryText($"-- 列信息: {data.ObjectName}\n\n" + sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("查看列信息失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuItemViewIndexes_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || data.Type != NodeType.Table) return;

            try
            {
                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                string sql = $@"
SELECT 
    i.name AS [索引名称],
    CASE WHEN i.is_primary_key = 1 THEN '主键'
         WHEN i.is_unique = 1 THEN '唯一索引'
         ELSE '普通索引' END AS [索引类型],
    STUFF((
        SELECT ',' + c.name
        FROM sys.index_columns ic
        INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
        WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
        ORDER BY ic.key_ordinal
        FOR XML PATH('')
    ), 1, 1, '') AS [索引列],
    CASE WHEN i.is_disabled = 1 THEN '已禁用' ELSE '已启用' END AS [状态]
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID('{data.ObjectName}')
  AND i.type > 0
ORDER BY i.name";

                DataTable result = SqlService.ExecuteQuery(tempConn, sql);
                dataGridView.DataSource = result;
                SetCurrentQueryText($"-- 索引信息: {data.ObjectName}\n\n" + sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("查看索引失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuItemNewQuery_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null) return;

            // 创建新查询标签
            TabPage newTab = AddNewQueryTab();
            
            // 如果选中数据库或对象，设置 USE 语句
            if (!string.IsNullOrEmpty(data.DatabaseName))
            {
                SetCurrentQueryText($"USE [{data.DatabaseName}]\nGO\n\n-- 在此输入 SQL 查询\n");
                TextBox txt = GetCurrentTextBox();
                if (txt != null)
                {
                    txt.SelectionStart = txt.Text.Length;
                    txt.Focus();
                }
            }
        }

        private void menuItemEdit200_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || data.Type != NodeType.Table) return;

            try
            {
                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                string sql = $"SELECT TOP 200 * FROM {data.ObjectName}";
                DataTable result = SqlService.ExecuteQuery(tempConn, sql);
                dataGridView.DataSource = result;
                SetCurrentQueryText($"USE [{data.DatabaseName}]\nGO\n\n" + sql);
                
                // 允许编辑
                dataGridView.ReadOnly = false;
                MessageBox.Show("已加载前200行数据，您可以直接在表格中编辑。\n注意：修改不会自动保存到数据库。", 
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载数据失败:\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DbConnectionInfo CloneConnection(DbConnectionInfo source)
        {
            if (source == null) return null;

            return new DbConnectionInfo
            {
                Id = source.Id,
                Name = source.Name,
                Server = source.Server,
                Username = source.Username,
                EncryptedPassword = source.EncryptedPassword,
                DefaultDb = source.DefaultDb
            };
        }

        private void btnNewTab_Click(object sender, EventArgs e)
        {
            AddNewQueryTab();
        }

        private void UpdateExecutionStatus(string message, Color? color = null)
        {
            if (lblExecutionStatus == null) return;
            lblExecutionStatus.Text = message;
            if (color.HasValue)
            {
                lblExecutionStatus.ForeColor = color.Value;
            }
        }

        private int GetCommandTimeout()
        {
            if (numCommandTimeout == null)
            {
                return 300;
            }

            return (int)numCommandTimeout.Value;
        }
    }
 }
