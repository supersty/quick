using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using QuickTaskPro.Models;
using QuickTaskPro.Services;

namespace QuickTaskPro.Forms
{
    public partial class TaskEditor : Form
    {
        public TaskItem EditedTask { get; private set; }
        private bool isEditMode;
        private bool isSelecting = false;

        public TaskEditor(TaskItem taskToEdit)
        {
            InitializeComponent();

            if (taskToEdit != null)
            {
                isEditMode = true;
                EditedTask = taskToEdit;
            }
            else
            {
                isEditMode = false;
                EditedTask = new TaskItem();
            }
        }

        private void TaskEditor_Load(object sender, EventArgs e)
        {
            cmbType.SelectedIndex = 0;

            if (isEditMode)
            {
                this.Text = "编辑任务";
                txtName.Text = EditedTask.Name;
                txtFilePath.Text = EditedTask.FilePath;
                txtArguments.Text = EditedTask.Arguments;

                switch (EditedTask.Type.ToUpper())
                {
                    case "EXE":
                        cmbType.SelectedIndex = 0;
                        break;
                    case "BAT":
                        cmbType.SelectedIndex = 1;
                        break;
                    case "DOC":
                        cmbType.SelectedIndex = 2;
                        break;
                    default:
                        cmbType.SelectedIndex = 0;
                        break;
                }
            }
            else
            {
                this.Text = "添加任务";
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (isSelecting)
                return;

            isSelecting = true;
            btnBrowse.Enabled = false;

            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "所有文件 (*.*)|*.*|可执行文件 (*.exe)|*.exe|批处理文件 (*.bat)|*.bat";
                ofd.Title = "选择文件";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = ofd.FileName;
                    string taskName = Path.GetFileNameWithoutExtension(selectedPath);
                    string ext = Path.GetExtension(selectedPath).ToLower();

                    txtFilePath.Text = selectedPath;

                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        txtName.Text = taskName;
                    }

                    if (ext == ".exe")
                    {
                        cmbType.SelectedIndex = 0;
                    }
                    else if (ext == ".bat" || ext == ".cmd")
                    {
                        cmbType.SelectedIndex = 1;
                    }
                    else
                    {
                        cmbType.SelectedIndex = 2;
                    }

                    // 异步预加载图标，不阻塞 UI
                    PreloadIconAsync(selectedPath);
                }

                ofd.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"文件选择错误: {ex.Message}");
            }
            finally
            {
                isSelecting = false;
                btnBrowse.Enabled = true;
            }
        }

        private void PreloadIconAsync(string filePath)
        {
            Task.Run(() =>
            {
                try
                {
                    using (var icon = System.Drawing.Icon.ExtractAssociatedIcon(filePath))
                    {
                        if (icon != null)
                        {
                            var bitmap = icon.ToBitmap();
                            bitmap?.Dispose();
                        }
                    }
                }
                catch
                {
                }
            });
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入任务名称", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("请选择文件路径", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnBrowse.Focus();
                return;
            }

            if (!File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("文件不存在，请重新选择", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnBrowse.Focus();
                return;
            }

            // 保存数据
            EditedTask.Name = txtName.Text.Trim();
            EditedTask.FilePath = txtFilePath.Text.Trim();
            EditedTask.Type = cmbType.SelectedItem.ToString();
            EditedTask.Arguments = txtArguments.Text.Trim();

            // 异步保存图标缓存
            Task.Run(() =>
            {
                try
                {
                    var iconCacheManager = new IconCacheManager();
                    iconCacheManager.SaveIconToCache(EditedTask.Id, EditedTask.FilePath);
                }
                catch
                {
                }
            });

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
