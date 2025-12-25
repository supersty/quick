using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuickTaskPro.Models;
using QuickTaskPro.Services;

namespace QuickTaskPro.Forms
{
    // SQL 中心 - 多标签页和存储过程管理部分
    public partial class SqlCenterForm
    {
        // 标签页数据类
        private class TabData
        {
            public string ObjectName { get; set; }
            public string DatabaseName { get; set; }
            public DbConnectionInfo Connection { get; set; }
            public bool IsModified { get; set; }
            public NodeType ObjectType { get; set; }
        }

        // 标签拖动相关
        private TabPage draggedTab = null;
        private Rectangle dragBoxFromMouseDown;
        private int dragImageOffset = 0;

        // 右键菜单
        private ContextMenuStrip tabContextMenu;

        // 初始化标签页控件
        private void InitializeTabs()
        {
            // 创建默认查询标签
            AddNewQueryTab();
            
            // 初始化右键菜单
            InitializeTabContextMenu();
            
            // 设置标签页样式（支持关闭按钮）
            tabControlQueries.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlQueries.DrawItem += tabControlQueries_DrawItem;
            
            // 设置标签页宽度（增加20%）
            tabControlQueries.SizeMode = TabSizeMode.Fixed;
            tabControlQueries.ItemSize = new Size(144, 25); // 原来120，增加20% = 144
            
            // 标签拖动事件
            tabControlQueries.MouseDown += tabControlQueries_MouseDownForDrag;
            tabControlQueries.MouseMove += tabControlQueries_MouseMove;
            tabControlQueries.MouseUp += tabControlQueries_MouseUp;
        }

        // 初始化标签页右键菜单
        private void InitializeTabContextMenu()
        {
            tabContextMenu = new ContextMenuStrip();
            
            var menuClose = new ToolStripMenuItem("关闭当前标签");
            menuClose.Click += (s, e) => CloseCurrentTab();
            
            var menuCloseOthers = new ToolStripMenuItem("关闭其他标签");
            menuCloseOthers.Click += (s, e) => CloseOtherTabs();
            
            var menuCloseAll = new ToolStripMenuItem("关闭所有标签");
            menuCloseAll.Click += (s, e) => CloseAllTabs();
            
            var menuCloseRight = new ToolStripMenuItem("关闭右侧标签");
            menuCloseRight.Click += (s, e) => CloseRightTabs();
            
            tabContextMenu.Items.Add(menuClose);
            tabContextMenu.Items.Add(menuCloseOthers);
            tabContextMenu.Items.Add(new ToolStripSeparator());
            tabContextMenu.Items.Add(menuCloseAll);
            tabContextMenu.Items.Add(menuCloseRight);
            
            tabControlQueries.ContextMenuStrip = tabContextMenu;
        }

        // 绘制标签页（添加关闭按钮）
        private void tabControlQueries_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
                Rectangle r = tabControlQueries.GetTabRect(e.Index);
                
                // 绘制背景
                if (e.Index == tabControlQueries.SelectedIndex)
                {
                    e.Graphics.FillRectangle(Brushes.White, r);
                }
                else
                {
                    e.Graphics.FillRectangle(Brushes.LightGray, r);
                }
                
                // 绘制文本（不换行）
                string tabText = tabControlQueries.TabPages[e.Index].Text;
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter; // 超长显示省略号
                sf.FormatFlags = StringFormatFlags.NoWrap; // 不换行
                
                // 文本区域（留出关闭按钮空间）
                Rectangle textRect = new Rectangle(r.Left + 6, r.Top, r.Width - 26, r.Height);
                e.Graphics.DrawString(tabText, e.Font, Brushes.Black, textRect, sf);
                
                // 绘制关闭按钮（使用更清晰的 X 图标）
                Rectangle closeRect = new Rectangle(r.Right - 20, r.Top + 5, 15, 15);
                
                // 绘制关闭按钮背景（鼠标悬停效果可选）
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                
                // 绘制 X 图标
                using (Pen closePen = new Pen(Color.DarkRed, 2))
                {
                    // 画 X 的两条线
                    e.Graphics.DrawLine(closePen, 
                        closeRect.Left + 3, closeRect.Top + 3, 
                        closeRect.Right - 3, closeRect.Bottom - 3);
                    e.Graphics.DrawLine(closePen, 
                        closeRect.Right - 3, closeRect.Top + 3, 
                        closeRect.Left + 3, closeRect.Bottom - 3);
                }
                
                // 绘制边框
                e.Graphics.DrawRectangle(Pens.DarkGray, r);
            }
            catch { }
        }

        // 标签页鼠标按下事件（处理关闭按钮和中键）
        private void tabControlQueries_MouseDown(object sender, MouseEventArgs e)
        {
            // 中键关闭
            if (e.Button == MouseButtons.Middle)
            {
                for (int i = 0; i < tabControlQueries.TabCount; i++)
                {
                    if (tabControlQueries.GetTabRect(i).Contains(e.Location))
                    {
                        CloseTab(i);
                        break;
                    }
                }
                return;
            }
            
            // 左键点击关闭按钮
            if (e.Button == MouseButtons.Left)
            {
                for (int i = 0; i < tabControlQueries.TabCount; i++)
                {
                    Rectangle r = tabControlQueries.GetTabRect(i);
                    Rectangle closeRect = new Rectangle(r.Right - 20, r.Top + 5, 15, 15);
                    
                    if (closeRect.Contains(e.Location))
                    {
                        CloseTab(i);
                        break;
                    }
                }
            }
        }

        // ==================== 标签拖动功能 ====================
        
        private void tabControlQueries_MouseDownForDrag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                for (int i = 0; i < tabControlQueries.TabCount; i++)
                {
                    Rectangle r = tabControlQueries.GetTabRect(i);
                    Rectangle closeRect = new Rectangle(r.Right - 20, r.Top + 5, 15, 15);
                    
                    // 如果点击的不是关闭按钮，开始拖动
                    if (r.Contains(e.Location) && !closeRect.Contains(e.Location))
                    {
                        draggedTab = tabControlQueries.TabPages[i];
                        dragBoxFromMouseDown = r;
                        dragImageOffset = e.X - r.X;
                        break;
                    }
                }
            }
        }

        private void tabControlQueries_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggedTab != null && e.Button == MouseButtons.Left)
            {
                // 计算鼠标在哪个标签上
                for (int i = 0; i < tabControlQueries.TabCount; i++)
                {
                    Rectangle r = tabControlQueries.GetTabRect(i);
                    if (r.Contains(e.Location))
                    {
                        TabPage targetTab = tabControlQueries.TabPages[i];
                        if (targetTab != draggedTab)
                        {
                            // 交换标签位置
                            int dragIndex = tabControlQueries.TabPages.IndexOf(draggedTab);
                            int targetIndex = i;
                            
                            tabControlQueries.TabPages.Remove(draggedTab);
                            tabControlQueries.TabPages.Insert(targetIndex, draggedTab);
                            tabControlQueries.SelectedTab = draggedTab;
                        }
                        break;
                    }
                }
            }
        }

        private void tabControlQueries_MouseUp(object sender, MouseEventArgs e)
        {
            draggedTab = null;
        }

        // ==================== 标签关闭功能 ====================
        
        // 关闭当前标签
        private void CloseCurrentTab()
        {
            if (tabControlQueries.SelectedTab != null)
            {
                int index = tabControlQueries.SelectedIndex;
                CloseTab(index);
            }
        }

        // 关闭其他标签
        private void CloseOtherTabs()
        {
            if (tabControlQueries.TabCount <= 1) return;
            
            int currentIndex = tabControlQueries.SelectedIndex;
            
            // 从后往前删除，避免索引变化
            for (int i = tabControlQueries.TabCount - 1; i >= 0; i--)
            {
                if (i != currentIndex)
                {
                    CloseTab(i);
                }
            }
        }

        // 关闭所有标签
        private void CloseAllTabs()
        {
            var result = MessageBox.Show(
                "确定要关闭所有标签吗？未保存的更改将丢失.",
                "确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            
            if (result == DialogResult.Yes)
            {
                // 清空所有标签
                tabControlQueries.TabPages.Clear();
                // 创建一个新的默认标签
                AddNewQueryTab();
            }
        }

        // 关闭右侧标签
        private void CloseRightTabs()
        {
            int currentIndex = tabControlQueries.SelectedIndex;
            
            // 从后往前删除右侧的所有标签
            for (int i = tabControlQueries.TabCount - 1; i > currentIndex; i--)
            {
                CloseTab(i);
            }
        }

        // ==================== 原有功能 ====================

        // 添加新查询标签
        private TabPage AddNewQueryTab(string title = null)
        {
            int tabNumber = tabControlQueries.TabPages.Count + 1;
            string tabTitle = title ?? $"查询 {tabNumber}";
            
            TabPage tabPage = new TabPage(tabTitle);
            TextBox txtQuery = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 10F),
                WordWrap = false
            };
            
            tabPage.Controls.Add(txtQuery);
            tabControlQueries.TabPages.Add(tabPage);
            tabControlQueries.SelectedTab = tabPage;
            
            // 保存标签数据
            tabPage.Tag = new TabData
            {
                ObjectType = NodeType.Database,
                IsModified = false
            };
            
            // 添加文本变化事件
            txtQuery.TextChanged += (s, e) =>
            {
                TabData data = tabPage.Tag as TabData;
                if (data != null && !data.IsModified)
                {
                    data.IsModified = true;
                    if (!tabPage.Text.EndsWith("*"))
                    {
                        tabPage.Text += "*";
                    }
                }
            };
            
            return tabPage;
        }

        // 获取当前标签页的文本框
        private TextBox GetCurrentTextBox()
        {
            if (tabControlQueries.SelectedTab != null && 
                tabControlQueries.SelectedTab.Controls.Count > 0)
            {
                return tabControlQueries.SelectedTab.Controls[0] as TextBox;
            }
            return null;
        }

        // 获取当前标签页文本
        private string GetCurrentQueryText()
        {
            TextBox txt = GetCurrentTextBox();
            return txt?.Text ?? string.Empty;
        }

        // 设置当前标签页文本
        private void SetCurrentQueryText(string text)
        {
            TextBox txt = GetCurrentTextBox();
            if (txt != null)
            {
                txt.Text = text;
            }
        }

        // 关闭指定标签页
        private void CloseTab(int index)
        {
            if (index < 0 || index >= tabControlQueries.TabPages.Count)
                return;

            if (tabControlQueries.TabPages.Count <= 1)
            {
                MessageBox.Show("至少需要保留一个查询标签", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TabPage tabPage = tabControlQueries.TabPages[index];
            TabData data = tabPage.Tag as TabData;
            
            if (data != null && data.IsModified)
            {
                var result = MessageBox.Show(
                    $"标签 \"{tabPage.Text.TrimEnd('*')}\" 已修改，是否保存？",
                    "确认关闭",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Cancel)
                {
                    return;
                }
                else if (result == DialogResult.Yes)
                {
                    SaveCurrentProcedure();
                }
            }

            tabControlQueries.TabPages.RemoveAt(index);
        }

        // ==================== 存储过程管理 ====================

        // 新建存储过程
        private void menuItemNewProc_Click(object sender, EventArgs e)
        {
            if (selectedConnection == null)
            {
                MessageBox.Show("请先选择一个数据库连接", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(selectedDatabase))
            {
                MessageBox.Show("请先选择一个数据库", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 提示输入存储过程名称
            string procName = PromptForInput("新建存储过程", "请输入存储过程名称（不含schema）:");
            if (string.IsNullOrEmpty(procName))
            {
                return;
            }

            // 生成存储过程模板
            string template = $@"USE [{selectedDatabase}]
GO

CREATE PROCEDURE [dbo].[{procName}]
    -- 在此添加参数
    -- @Parameter1 int = 0,
    -- @Parameter2 varchar(50) = ''
AS
BEGIN
    SET NOCOUNT ON;
    
    -- 在此编写存储过程代码
    
END
GO";

            // 创建新标签页
            TabPage tabPage = AddNewQueryTab($"新建: {procName}");
            SetCurrentQueryText(template);
            
            // 设置标签数据
            tabPage.Tag = new TabData
            {
                ObjectName = $"dbo.{procName}",
                DatabaseName = selectedDatabase,
                Connection = selectedConnection,
                ObjectType = NodeType.Proc,
                IsModified = false
            };
        }

        // 修改存储过程
        private void menuItemModifyProc_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || data.Type != NodeType.Proc) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                // 获取存储过程定义
                string sql = $"SELECT OBJECT_DEFINITION(OBJECT_ID('{data.ObjectName}')) AS ProcDefinition";
                DataTable result = SqlService.ExecuteQuery(tempConn, sql);

                if (result.Rows.Count > 0 && result.Rows[0]["ProcDefinition"] != DBNull.Value)
                {
                    string procDef = result.Rows[0]["ProcDefinition"].ToString();
                    
                    // 替换 CREATE 为 ALTER
                    procDef = System.Text.RegularExpressions.Regex.Replace(
                        procDef, 
                        @"CREATE\s+PROCEDURE", 
                        "ALTER PROCEDURE", 
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase
                    );

                    // 创建新标签页
                    TabPage tabPage = AddNewQueryTab($"修改: {data.ObjectName}");
                    SetCurrentQueryText($"USE [{data.DatabaseName}]\nGO\n\n" + procDef);

                    // 设置标签数据
                    tabPage.Tag = new TabData
                    {
                        ObjectName = data.ObjectName,
                        DatabaseName = data.DatabaseName,
                        Connection = data.Connection,
                        ObjectType = NodeType.Proc,
                        IsModified = false
                    };
                }
                else
                {
                    MessageBox.Show("无法获取存储过程定义", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("获取存储过程定义失败:\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // 执行存储过程
        private void menuItemExecuteProc_Click(object sender, EventArgs e)
        {
            if (rightClickedNode == null) return;
            TreeNodeData data = rightClickedNode.Tag as TreeNodeData;
            if (data == null || data.Type != NodeType.Proc) return;

            // 生成EXEC语句
            string execSql = $"USE [{data.DatabaseName}]\nGO\n\nEXEC {data.ObjectName}\n-- 请在此添加参数";
            
            // 在当前或新标签中显示
            if (tabControlQueries.SelectedTab != null)
            {
                SetCurrentQueryText(execSql);
            }
            else
            {
                TabPage tabPage = AddNewQueryTab($"执行: {data.ObjectName}");
                SetCurrentQueryText(execSql);
            }
        }

        // 保存当前存储过程
        private void SaveCurrentProcedure()
        {
            if (tabControlQueries.SelectedTab == null) return;

            TabData data = tabControlQueries.SelectedTab.Tag as TabData;
            if (data == null || data.ObjectType != NodeType.Proc) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                string sql = GetCurrentQueryText();
                if (string.IsNullOrWhiteSpace(sql))
                {
                    MessageBox.Show("SQL 内容为空", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var tempConn = new DbConnectionInfo
                {
                    Id = data.Connection.Id,
                    Name = data.Connection.Name,
                    Server = data.Connection.Server,
                    Username = data.Connection.Username,
                    EncryptedPassword = data.Connection.EncryptedPassword,
                    DefaultDb = data.DatabaseName
                };

                // 执行SQL
                SqlService.ExecuteNonQuery(tempConn, sql);

                // 标记为已保存
                data.IsModified = false;
                tabControlQueries.SelectedTab.Text = tabControlQueries.SelectedTab.Text.TrimEnd('*');

                MessageBox.Show("存储过程已保存", "成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 刷新树视图中的存储过程列表
                RefreshProceduresFolder(data.DatabaseName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败:\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // 刷新存储过程文件夹
        private void RefreshProceduresFolder(string databaseName)
        {
            // 查找对应的存储过程文件夹节点并刷新
            foreach (TreeNode connNode in treeViewConnections.Nodes)
            {
                foreach (TreeNode dbNode in connNode.Nodes)
                {
                    TreeNodeData dbData = dbNode.Tag as TreeNodeData;
                    if (dbData != null && dbData.DatabaseName == databaseName)
                    {
                        foreach (TreeNode folderNode in dbNode.Nodes)
                        {
                            TreeNodeData folderData = folderNode.Tag as TreeNodeData;
                            if (folderData != null && folderData.Type == NodeType.ProcsFolder)
                            {
                                // 刷新此节点
                                folderNode.Nodes.Clear();
                                folderNode.Nodes.Add(new TreeNode("加载中..."));
                                folderNode.Collapse();
                                folderNode.Expand();
                                break;
                            }
                        }
                        break;
                    }
                }
            }
        }

        // 提示输入对话框
        private string PromptForInput(string title, string prompt)
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 360, Text = prompt };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "确定", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "取消", Left = 290, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            confirmation.Click += (sender, e) => { promptForm.Close(); };
            cancel.Click += (sender, e) => { promptForm.Close(); };

            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(confirmation);
            promptForm.Controls.Add(cancel);
            promptForm.AcceptButton = confirmation;
            promptForm.CancelButton = cancel;

            return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }
    }
}