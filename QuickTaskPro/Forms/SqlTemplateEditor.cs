using System;
using System.Windows.Forms;
using QuickTaskPro.Models;

namespace QuickTaskPro.Forms
{
    public partial class SqlTemplateEditor : Form
    {
        public SqlTemplate EditedTemplate { get; private set; }

        public SqlTemplateEditor(SqlTemplate template)
        {
            InitializeComponent();
            
            if (template != null)
            {
                EditedTemplate = new SqlTemplate
                {
                    Id = template.Id,
                    Name = template.Name,
                    SqlContent = template.SqlContent
                };
            }
            else
            {
                EditedTemplate = new SqlTemplate
                {
                    Id = 0,
                    Name = "",
                    SqlContent = ""
                };
            }
        }

        private void SqlTemplateEditor_Load(object sender, EventArgs e)
        {
            txtName.Text = EditedTemplate.Name;
            txtSqlContent.Text = EditedTemplate.SqlContent;
            txtName.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入模板名称", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSqlContent.Text))
            {
                MessageBox.Show("请输入 SQL 内容", "提示", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSqlContent.Focus();
                return;
            }

            EditedTemplate.Name = txtName.Text.Trim();
            EditedTemplate.SqlContent = txtSqlContent.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
