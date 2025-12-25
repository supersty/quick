namespace QuickTaskPro.Forms
{
    partial class SqlIndexOptimizer
    {
        private System.ComponentModel.Container components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.btnExecuteSelected = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.chkAutoMode = new System.Windows.Forms.CheckBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnStopAuto = new System.Windows.Forms.Button();
            this.lblCreateIndexTimeout = new System.Windows.Forms.Label();
            this.numCreateIndexTimeout = new System.Windows.Forms.NumericUpDown();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCreateIndexTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnStopAuto);
            this.panelTop.Controls.Add(this.numInterval);
            this.panelTop.Controls.Add(this.lblInterval);
            this.panelTop.Controls.Add(this.chkAutoMode);
            this.panelTop.Controls.Add(this.progressBar);
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Controls.Add(this.btnExecuteSelected);
            this.panelTop.Controls.Add(this.btnAnalyze);
            this.panelTop.Controls.Add(this.numThreshold);
            this.panelTop.Controls.Add(this.lblThreshold);
            this.panelTop.Controls.Add(this.numCreateIndexTimeout);
            this.panelTop.Controls.Add(this.lblCreateIndexTimeout);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 90);
            this.panelTop.TabIndex = 0;
            // 
            // lblThreshold
            // 
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(12, 15);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(113, 12);
            this.lblThreshold.TabIndex = 0;
            this.lblThreshold.Text = "改进分数阈值 (>):";
            // 
            // numThreshold
            // 
            this.numThreshold.Location = new System.Drawing.Point(130, 12);
            this.numThreshold.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(80, 21);
            this.numThreshold.TabIndex = 1;
            this.numThreshold.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(220, 10);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(100, 25);
            this.btnAnalyze.TabIndex = 2;
            this.btnAnalyze.Text = "分析索引建议";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // btnExecuteSelected
            // 
            this.btnExecuteSelected.Enabled = false;
            this.btnExecuteSelected.Location = new System.Drawing.Point(330, 10);
            this.btnExecuteSelected.Name = "btnExecuteSelected";
            this.btnExecuteSelected.Size = new System.Drawing.Size(120, 25);
            this.btnExecuteSelected.TabIndex = 3;
            this.btnExecuteSelected.Text = "执行选中的索引";
            this.btnExecuteSelected.UseVisualStyleBackColor = true;
            this.btnExecuteSelected.Click += new System.EventHandler(this.btnExecuteSelected_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Blue;
            this.lblStatus.Location = new System.Drawing.Point(460, 15);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(29, 12);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "就绪";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(14, 65);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(970, 15);
            this.progressBar.TabIndex = 5;
            this.progressBar.Visible = false;
            // 
            // chkAutoMode
            // 
            this.chkAutoMode.AutoSize = true;
            this.chkAutoMode.ForeColor = System.Drawing.Color.White;
            this.chkAutoMode.Location = new System.Drawing.Point(14, 40);
            this.chkAutoMode.Name = "chkAutoMode";
            this.chkAutoMode.Size = new System.Drawing.Size(108, 16);
            this.chkAutoMode.TabIndex = 6;
            this.chkAutoMode.Text = "自动执行模式";
            this.chkAutoMode.UseVisualStyleBackColor = true;
            this.chkAutoMode.CheckedChanged += new System.EventHandler(this.chkAutoMode_CheckedChanged);
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.ForeColor = System.Drawing.Color.White;
            this.lblInterval.Location = new System.Drawing.Point(130, 42);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(89, 12);
            this.lblInterval.TabIndex = 7;
            this.lblInterval.Text = "间隔(分钟):";
            // 
            // numInterval
            // 
            this.numInterval.Location = new System.Drawing.Point(220, 38);
            this.numInterval.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(60, 21);
            this.numInterval.TabIndex = 8;
            this.numInterval.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnStopAuto
            // 
            this.btnStopAuto.Enabled = false;
            this.btnStopAuto.Location = new System.Drawing.Point(290, 36);
            this.btnStopAuto.Name = "btnStopAuto";
            this.btnStopAuto.Size = new System.Drawing.Size(80, 25);
            this.btnStopAuto.TabIndex = 9;
            this.btnStopAuto.Text = "停止自动";
            this.btnStopAuto.UseVisualStyleBackColor = true;
            this.btnStopAuto.Click += new System.EventHandler(this.btnStopAuto_Click);
            // 
            // lblCreateIndexTimeout
            // 
            this.lblCreateIndexTimeout.AutoSize = true;
            this.lblCreateIndexTimeout.ForeColor = System.Drawing.Color.White;
            this.lblCreateIndexTimeout.Location = new System.Drawing.Point(380, 42);
            this.lblCreateIndexTimeout.Name = "lblCreateIndexTimeout";
            this.lblCreateIndexTimeout.Size = new System.Drawing.Size(101, 12);
            this.lblCreateIndexTimeout.TabIndex = 10;
            this.lblCreateIndexTimeout.Text = "创建索引超时(秒):";
            // 
            // numCreateIndexTimeout
            // 
            this.numCreateIndexTimeout.Location = new System.Drawing.Point(490, 38);
            this.numCreateIndexTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numCreateIndexTimeout.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numCreateIndexTimeout.Name = "numCreateIndexTimeout";
            this.numCreateIndexTimeout.Size = new System.Drawing.Size(80, 21);
            this.numCreateIndexTimeout.TabIndex = 11;
            this.numCreateIndexTimeout.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 90);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.dataGridView);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.txtLog);
            this.splitContainer.Size = new System.Drawing.Size(1000, 510);
            this.splitContainer.SplitterDistance = 350;
            this.splitContainer.TabIndex = 1;
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 0);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowTemplate.Height = 23;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(1000, 350);
            this.dataGridView.TabIndex = 0;
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.ForeColor = System.Drawing.Color.Lime;
            this.txtLog.Location = new System.Drawing.Point(0, 0);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLog.Size = new System.Drawing.Size(1000, 156);
            this.txtLog.TabIndex = 0;
            this.txtLog.WordWrap = false;
            // 
            // SqlIndexOptimizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelTop);
            this.Name = "SqlIndexOptimizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL 索引优化器";
            this.Load += new System.EventHandler(this.SqlIndexOptimizer_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCreateIndexTimeout)).EndInit();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.NumericUpDown numThreshold;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Button btnExecuteSelected;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.CheckBox chkAutoMode;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnStopAuto;
        private System.Windows.Forms.Label lblCreateIndexTimeout;
        private System.Windows.Forms.NumericUpDown numCreateIndexTimeout;
    }
}
