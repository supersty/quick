using System;
using System.Windows.Forms;
using QuickTaskPro.Data;
using QuickTaskPro.Models;

namespace QuickTaskPro.Forms
{
    public partial class SqlManager : Form
    {
        public DbConnectionInfo EditedConnection { get; private set; }
        private bool isEditMode;
        private string originalPassword;

        public SqlManager(DbConnectionInfo connectionToEdit)
        {
            InitializeComponent();

            if (connectionToEdit != null)
            {
                isEditMode = true;
                EditedConnection = connectionToEdit;
                originalPassword = string.Empty;
            }
            else
            {
                isEditMode = false;
                EditedConnection = new DbConnectionInfo();
                originalPassword = string.Empty;
            }
        }

        private void SqlManager_Load(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                this.Text = "编辑 SQL 连接";
                txtName.Text = EditedConnection.Name;
                txtServer.Text = EditedConnection.Server;
                txtUsername.Text = EditedConnection.Username;
                txtDefaultDb.Text = EditedConnection.DefaultDb;

                // 解密并显示密码
                try
                {
                    originalPassword = EncryptionHelper.Decrypt(EditedConnection.EncryptedPassword);
                    txtPassword.Text = originalPassword;
                }
                catch
                {
                    originalPassword = string.Empty;
                }
            }
            else
            {
                this.Text = "添加 SQL 连接";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入连接名称", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                MessageBox.Show("请输入服务器地址", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServer.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("请输入用户名", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("请输入密码", "验证失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // 保存数据
            EditedConnection.Name = txtName.Text.Trim();
            EditedConnection.Server = txtServer.Text.Trim();
            EditedConnection.Username = txtUsername.Text.Trim();
            EditedConnection.DefaultDb = txtDefaultDb.Text.Trim();

            // 加密密码
            try
            {
                EditedConnection.EncryptedPassword = EncryptionHelper.Encrypt(txtPassword.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("加密密码失败: " + ex.Message, "错误", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
