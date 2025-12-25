using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO;
using QuickTaskPro.Data;
using QuickTaskPro.Models;
using QuickTaskPro.Services;

namespace QuickTaskPro.Forms
{
    public partial class MainForm : Form
    {
        private LocalDataRepository repository;
        private List<TaskItem> tasks;
        private NotifyIcon trayIcon;
        private const int HOTKEY_ID = 9000;
        
        // 拖拽相关
        private Button draggedButton;
        private Point dragStartPoint;

        // 导入 user32.dll 进行热键注册
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // 窗口激活相关
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private const int SW_RESTORE = 9;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint VK_Q = 0x51;

        private GlobalMouseHook mouseHook;

        public MainForm()
        {
            InitializeComponent();
            repository = new LocalDataRepository();
            InitializeTrayIcon();
            RegisterGlobalHotKey();
            InitializeMouseHook();
        }

        private void InitializeMouseHook()
        {
            mouseHook = new GlobalMouseHook();
            mouseHook.MiddleClick += MouseHook_MiddleClick;
            mouseHook.Start();
        }

        private void MouseHook_MiddleClick(object sender, EventArgs e)
        {
            // 在 UI 线程执行
            this.Invoke(new Action(() =>
            {
                ToggleMainWindow();
            }));
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 设置程序图标
            try
            {
                this.Icon = IconFactory.CreateAppIcon();
            }
            catch { }

            LoadTasks();
            // 注册鼠标滚轮事件用于托盘图标
            if (trayIcon != null)
            {
                trayIcon.MouseClick += TrayIcon_MouseClick;
                // 更新托盘图标
                trayIcon.Icon = this.Icon;
            }
        }

        private void InitializeTrayIcon()
        {
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            trayIcon.Text = "QuickTask Pro";
            trayIcon.Visible = true;

            ContextMenuStrip trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("显示窗口", null, (s, e) => ShowMainWindow());
            trayMenu.Items.Add("退出程序", null, (s, e) => ExitApplication());
            trayIcon.ContextMenuStrip = trayMenu;

            trayIcon.DoubleClick += (s, e) => ShowMainWindow();
        }

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                ShowMainWindow();
            }
        }

        private void RegisterGlobalHotKey()
        {
            // Ctrl + Shift + Q
            if (!RegisterHotKey(this.Handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT, VK_Q))
            {
                MessageBox.Show("全局热键 Ctrl+Shift+Q 注册失败，可能被其他程序占用。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleMainWindow();
            }
            base.WndProc(ref m);
        }

        private void ToggleMainWindow()
        {
            IntPtr foregroundWindow = GetForegroundWindow();
            bool isForeground = (foregroundWindow == this.Handle);

            if (this.Visible)
            {
                if (isForeground)
                {
                    HideMainWindow();
                }
                else
                {
                    // 如果可见但不是当前活动窗口（被遮挡），则激活并移动到鼠标位置
                    ShowMainWindow();
                }
            }
            else
            {
                ShowMainWindow();
            }
        }

        private void ShowMainWindow()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            ShowWindow(this.Handle, SW_RESTORE);
            SetForegroundWindow(this.Handle);
            this.Activate();
            
            // 移动到鼠标位置
            MoveToMousePosition();
        }

        private void MoveToMousePosition()
        {
            Point mousePos = Cursor.Position;
            Screen screen = Screen.FromPoint(mousePos);
            
            int x = mousePos.X - (this.Width / 2);
            int y = mousePos.Y - (this.Height / 2);

            // 确保窗口在屏幕内
            if (x < screen.WorkingArea.Left) x = screen.WorkingArea.Left;
            if (x + this.Width > screen.WorkingArea.Right) x = screen.WorkingArea.Right - this.Width;
            if (y < screen.WorkingArea.Top) y = screen.WorkingArea.Top;
            if (y + this.Height > screen.WorkingArea.Bottom) y = screen.WorkingArea.Bottom - this.Height;

            this.Location = new Point(x, y);
        }

        private void HideMainWindow()
        {
            this.Hide();
        }

        private void ExitApplication()
        {
            if (mouseHook != null)
            {
                mouseHook.Dispose();
            }
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            trayIcon.Visible = false;
            trayIcon.Dispose();
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideMainWindow();
            }
            else
            {
                UnregisterHotKey(this.Handle, HOTKEY_ID);
            }
        }

        private void LoadTasks()
        {
            tasks = repository.GetAllTasks();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            tableLayoutPanel.Controls.Clear();
            tableLayoutPanel.RowStyles.Clear();
            tableLayoutPanel.ColumnStyles.Clear();

            // 设置行列
            tableLayoutPanel.ColumnCount = 4;
            tableLayoutPanel.RowCount = 7;

            for (int i = 0; i < tableLayoutPanel.ColumnCount; i++)
            {
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            for (int i = 0; i < tableLayoutPanel.RowCount; i++)
            {
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            }

            // 添加 SQL 中心按钮 (0,0)
            AddSqlCenterButton();

            // 添加任务按钮
            int totalCells = 28;
            for (int i = 1; i < totalCells; i++)
            {
                TaskItem task = tasks.Find(t => t.Id == i); // 假设 ID 对应位置，或者我们需要一个位置字段
                // 实际上 ID 并不一定对应位置，这里简化处理，假设 tasks 列表按顺序填充
                // 如果需要固定位置，TaskItem 需要一个 Position 属性
                // 暂时按列表顺序填充，或者如果 ID 是位置索引
                
                // 修正：应该根据位置查找任务，或者简单地按顺序显示
                // 为了支持拖拽排序，最好 TaskItem 有个 OrderIndex
                // 这里简单起见，假设 tasks 列表就是顺序的
                
                TaskItem currentTask = null;
                if (i - 1 < tasks.Count)
                {
                    currentTask = tasks[i - 1];
                }

                Button btn = CreateTaskButton(currentTask, i);
                tableLayoutPanel.Controls.Add(btn, i % 4, i / 4);
            }
        }

        private void AddSqlCenterButton()
        {
            Button btn = new Button();
            btn.Dock = DockStyle.Fill;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(62, 62, 64);
            btn.ForeColor = Color.White;
            btn.Text = "SQL中心";
            btn.TextAlign = ContentAlignment.BottomCenter;
            btn.TextImageRelation = TextImageRelation.ImageAboveText;
            btn.Tag = "SQL_CENTER";
            
            // 设置图标
            try
            {
                btn.Image = IconFactory.CreateSqlImage(48);
            }
            catch { }
            
            btn.Click += (s, e) => OpenSqlCenter();
            
            // 鼠标悬停效果
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(75, 110, 175);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(62, 62, 64);

            tableLayoutPanel.Controls.Add(btn, 0, 0);
        }

        private Button CreateTaskButton(TaskItem task, int index)
        {
            Button btn = new Button();
            btn.Dock = DockStyle.Fill;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(62, 62, 64);
            btn.ForeColor = Color.White;
            btn.Tag = task; // 存储任务对象或 null
            
            // 允许拖放
            btn.AllowDrop = true;
            btn.MouseDown += Btn_MouseDown;
            btn.MouseMove += Btn_MouseMove;
            btn.DragEnter += Btn_DragEnter;
            btn.DragDrop += Btn_DragDrop;

            if (task != null)
            {
                btn.Text = task.Name;
                btn.TextAlign = ContentAlignment.BottomCenter;
                btn.TextImageRelation = TextImageRelation.ImageAboveText;
                
                // 异步加载图标
                LoadTaskIconAsync(btn, task);

                btn.Click += (s, e) => ExecuteTask(task);
                btn.MouseDown += (s, e) => 
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        ShowContextMenu(btn, task);
                    }
                };
            }
            else
            {
                btn.Text = "";
                // 空格子左键点击不弹出添加窗口
                // btn.Click += (s, e) => AddNewTask(); 
                
                btn.MouseDown += (s, e) => 
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        ShowContextMenu(btn, null);
                    }
                };
            }

            // 鼠标悬停效果
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(75, 110, 175);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(62, 62, 64);

            return btn;
        }

        private async void LoadTaskIconAsync(Button btn, TaskItem task)
        {
            await Task.Run(() =>
            {
                try
                {
                    var iconCache = new IconCacheManager();
                    Image img = iconCache.LoadIconFromCache(task.Id);
                    
                    if (img == null)
                    {
                        // 如果缓存没有，尝试提取并保存
                        if (File.Exists(task.FilePath))
                        {
                            iconCache.SaveIconToCache(task.Id, task.FilePath);
                            img = iconCache.LoadIconFromCache(task.Id);
                        }
                    }

                    if (img != null)
                    {
                        if (btn.IsHandleCreated && !btn.IsDisposed)
                        {
                            btn.Invoke(new Action(() => 
                            {
                                if (!btn.IsDisposed)
                                    btn.Image = img;
                            }));
                        }
                    }
                }
                catch { }
            });
        }

        private void Btn_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragStartPoint = e.Location;
                draggedButton = sender as Button;
            }
        }

        private void Btn_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && draggedButton != null)
            {
                if (Math.Abs(e.X - dragStartPoint.X) > 5 || Math.Abs(e.Y - dragStartPoint.Y) > 5)
                {
                    TaskItem task = draggedButton.Tag as TaskItem;
                    if (task != null)
                    {
                        draggedButton.DoDragDrop(draggedButton, DragDropEffects.Move);
                    }
                }
            }
        }

        private void Btn_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Button)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void Btn_DragDrop(object sender, DragEventArgs e)
        {
            Button targetBtn = sender as Button;
            Button sourceBtn = e.Data.GetData(typeof(Button)) as Button;

            if (targetBtn != null && sourceBtn != null && targetBtn != sourceBtn)
            {
                // 交换任务
                TaskItem sourceTask = sourceBtn.Tag as TaskItem;
                TaskItem targetTask = targetBtn.Tag as TaskItem;

                // 这里需要更新 tasks 列表中的顺序
                // 简单实现：交换 Tag 并刷新 UI
                // 实际应该交换 tasks 列表中的元素并保存
                
                int sourceIndex = tasks.IndexOf(sourceTask);
                int targetIndex = tasks.IndexOf(targetTask);

                if (sourceIndex != -1)
                {
                    if (targetIndex != -1)
                    {
                        // 交换两个任务
                        tasks[sourceIndex] = targetTask;
                        tasks[targetIndex] = sourceTask;
                    }
                    else
                    {
                        // 移动到空白位置 (需要更复杂的逻辑来处理空白位置的索引)
                        // 暂时只支持已存在任务之间的交换，或者需要重构 tasks 存储结构以包含位置信信息
                    }
                    
                    repository.SaveTasks(tasks);
                    RefreshGrid();
                }
            }
        }

        private void ShowContextMenu(Button btn, TaskItem task)
        {
            contextMenuTask.Tag = task; // 存储当前操作的任务
            
            if (task == null)
            {
                menuItemEdit.Visible = false;
                menuItemDelete.Visible = false;
                menuItemAdd.Visible = true;
            }
            else
            {
                menuItemEdit.Visible = true;
                menuItemDelete.Visible = true;
                menuItemAdd.Visible = false;
            }
            
            contextMenuTask.Show(btn, new Point(btn.Width / 2, btn.Height / 2));
        }

        private void OpenSqlCenter()
        {
            this.Hide();
            SqlCenterForm sqlForm = new SqlCenterForm();
            sqlForm.Show();
        }

        private void ExecuteTask(TaskItem task)
        {
            try
            {
                ProcessRunner.RunTask(task);
                HideMainWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddNewTask()
        {
            TaskEditor editor = new TaskEditor(null);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                repository.AddTask(editor.EditedTask);
                LoadTasks();
            }
        }

        private void EditTask(TaskItem task)
        {
            if (task == null) return;
            
            TaskEditor editor = new TaskEditor(task);
            if (editor.ShowDialog() == DialogResult.OK)
            {
                repository.UpdateTask(editor.EditedTask);
                LoadTasks();
            }
        }

        private void DeleteTask(TaskItem task)
        {
            if (task == null) return;

            if (MessageBox.Show($"确定要删除任务 \"{task.Name}\" 吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                repository.DeleteTask(task.Id);
                LoadTasks();
            }
        }

        // 菜单事件处理
        private void menuItemAdd_Click(object sender, EventArgs e)
        {
            AddNewTask();
        }

        private void menuItemEdit_Click(object sender, EventArgs e)
        {
            TaskItem task = contextMenuTask.Tag as TaskItem;
            EditTask(task);
        }

        private void menuItemDelete_Click(object sender, EventArgs e)
        {
            TaskItem task = contextMenuTask.Tag as TaskItem;
            DeleteTask(task);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ContextMenuStrip settingsMenu = new ContextMenuStrip();
            
            // Auto Start option
            ToolStripMenuItem autoStartItem = new ToolStripMenuItem("开机自启动");
            autoStartItem.Checked = IsAutoStartEnabled();
            autoStartItem.Click += (s, ev) => ToggleAutoStart();
            settingsMenu.Items.Add(autoStartItem);
            
            settingsMenu.Items.Add("导出配置(XML)", null, (s, ev) => ExportConfiguration());
            settingsMenu.Items.Add("-");
            settingsMenu.Items.Add("关于", null, (s, ev) => ShowAbout());
            
            settingsMenu.Show(btnSettings, new Point(0, btnSettings.Height));
        }

        private bool IsAutoStartEnabled()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", false))
                {
                    return key.GetValue("QuickTaskPro") != null;
                }
            }
            catch
            {
                return false;
            }
        }

        private void ToggleAutoStart()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (IsAutoStartEnabled())
                    {
                        key.DeleteValue("QuickTaskPro", false);
                        MessageBox.Show("已取消开机自启动。", "设置", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        key.SetValue("QuickTaskPro", Application.ExecutablePath);
                        MessageBox.Show("已开启开机自启动。", "设置", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show("QuickTask Pro v2.0\n\n快捷键: Ctrl+Shift+Q\n\n开发人员专用效率工具", "关于", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportConfiguration()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "XML 文件 (*.xml)|*.xml";
            sfd.FileName = "QuickTaskPro_Backup.xml";
            
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var exportData = new ConfigurationExport
                    {
                        Tasks = repository.GetAllTasks(),
                        Connections = repository.GetAllConnections(),
                        Templates = repository.GetAllTemplates()
                    };

                    System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(ConfigurationExport));
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(sfd.FileName))
                    {
                        serializer.Serialize(writer, exportData);
                    }

                    MessageBox.Show("配置导出成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 用于XML序列化的类
        public class ConfigurationExport
        {
            public List<TaskItem> Tasks { get; set; }
            public List<DbConnectionInfo> Connections { get; set; }
            public List<SqlTemplate> Templates { get; set; }
        }
    }
}
