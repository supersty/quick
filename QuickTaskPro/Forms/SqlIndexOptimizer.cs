using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuickTaskPro.Models;
using QuickTaskPro.Services;

namespace QuickTaskPro.Forms
{
    public partial class SqlIndexOptimizer : Form
    {
        private DbConnectionInfo connection;
        private DataTable indexSuggestions;
        private System.Windows.Forms.Timer autoTimer;
        private bool isAutoMode = false;

        private const string INDEX_ANALYSIS_SQL = @"
SELECT TOP 50 
    d.name AS DatabaseName,
    mid.statement AS TableName,
    migs.avg_total_user_cost * (migs.avg_user_impact / 100.0) * (migs.user_seeks + migs.user_scans) AS ImprovementScore,
    'CREATE INDEX [ZR_' + CONVERT(varchar, mig.index_group_handle) + '_' + CONVERT(varchar, mid.index_handle) + '_' 
    + LEFT(REPLACE(REPLACE(REPLACE(PARSENAME(mid.statement, 1), ' ', ''), '.', ''), '[', ''), 20) + '] ON ' + mid.statement + ' (' + ISNULL(mid.equality_columns, '') 
    + CASE WHEN mid.equality_columns IS NOT NULL AND mid.inequality_columns IS NOT NULL THEN ',' ELSE '' END + 
    ISNULL(mid.inequality_columns, '') + ')' + ISNULL(' INCLUDE (' + mid.included_columns + ')', '') AS CreateIndexStatement
FROM sys.dm_db_missing_index_groups mig
INNER JOIN sys.dm_db_missing_index_group_stats migs ON migs.group_handle = mig.index_group_handle
INNER JOIN sys.dm_db_missing_index_details mid ON mig.index_handle = mid.index_handle
INNER JOIN sys.databases d ON d.database_id = mid.database_id
WHERE d.name NOT IN ('tempdb', 'master', 'model', 'msdb', 'distribution')
ORDER BY ImprovementScore DESC";

        public SqlIndexOptimizer(DbConnectionInfo conn)
        {
            InitializeComponent();
            connection = conn;
            
            // 初始化自动执行定时器
            autoTimer = new System.Windows.Forms.Timer();
            autoTimer.Tick += AutoTimer_Tick;
        }

        private void SqlIndexOptimizer_Load(object sender, EventArgs e)
        {
            this.Text = "SQL 索引优化器 - " + connection.Name;
            AddCheckBoxColumn();
            this.FormClosing += SqlIndexOptimizer_FormClosing;
            
            // 默认设置
            chkAutoMode.Checked = false; // 默认关闭自动模式
            numInterval.Value = 5;       // 默认5分钟间隔
            numThreshold.Value = 30;     // 默认阈值30
            
            // 设置 DataGridView 优化以避免内存溢出
            dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.RowTemplate.Height = 22;
            
            // 如果有超时设置控件，初始化为 120 秒
            if (numCreateIndexTimeout != null)
            {
                numCreateIndexTimeout.Value = 120;
            }
        }

        private void SqlIndexOptimizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (autoTimer != null)
            {
                autoTimer.Stop();
                autoTimer.Dispose();
            }
        }

        private void AddCheckBoxColumn()
        {
            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.Name = "Select";
            checkColumn.HeaderText = "选择";
            checkColumn.Width = 50;
            checkColumn.ReadOnly = false;
            dataGridView.Columns.Insert(0, checkColumn);
        }

        private async void btnAnalyze_Click(object sender, EventArgs e)
        {
            try
            {
                btnAnalyze.Enabled = false;
                btnExecuteSelected.Enabled = false;
                lblStatus.Text = "正在分析索引建议...";
                lblStatus.ForeColor = System.Drawing.Color.Blue;
                this.Cursor = Cursors.WaitCursor;

                await Task.Run(() =>
                {
                    indexSuggestions = SqlService.ExecuteQuery(connection, INDEX_ANALYSIS_SQL);
                });

                if (indexSuggestions != null && indexSuggestions.Rows.Count > 0)
                {
                    // 显示所有索引建议，不应用阈值过滤
                    dataGridView.DataSource = indexSuggestions;
                    
                    decimal threshold = numThreshold.Value;
                    lblStatus.Text = string.Format("找到 {0} 条索引建议（将只执行分数>{1}的索引）", 
                        indexSuggestions.Rows.Count, threshold);
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    btnExecuteSelected.Enabled = true;

                    // 调整列宽
                    if (dataGridView.Columns.Count > 1)
                    {
                        dataGridView.Columns[1].Width = 120; // DatabaseName
                        dataGridView.Columns[2].Width = 200; // TableName
                        dataGridView.Columns[3].Width = 100; // ImprovementScore
                        dataGridView.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // CreateIndexStatement
                    }

                    // 自动勾选所有大于阈值的建议
                    AutoSelectRows(threshold);
                }
                else
                {
                    lblStatus.Text = "没有找到索引建议";
                    lblStatus.ForeColor = System.Drawing.Color.Orange;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "分析失败";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("分析索引建议失败:\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAnalyze.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void AutoSelectRows(decimal threshold)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells["ImprovementScore"].Value != null)
                {
                    decimal score = Convert.ToDecimal(row.Cells["ImprovementScore"].Value);
                    if (score >= threshold)
                    {
                        row.Cells["Select"].Value = true;
                    }
                }
            }
        }

        private async void btnExecuteSelected_Click(object sender, EventArgs e)
        {
            // 收集选中的行并验证分数
            decimal threshold = numThreshold.Value;
            var selectedStatements = new System.Collections.Generic.List<string>();
            
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells["Select"].Value != null && 
                    (bool)row.Cells["Select"].Value == true)
                {
                    // 验证改进分数是否高于阈值
                    if (row.Cells["ImprovementScore"].Value != null)
                    {
                        decimal score = Convert.ToDecimal(row.Cells["ImprovementScore"].Value);
                        if (score > threshold)  // 只执行分数大于阈值的
                        {
                            string statement = row.Cells["CreateIndexStatement"].Value.ToString();
                            string dbName = row.Cells["DatabaseName"].Value.ToString();
                            selectedStatements.Add(string.Format("USE [{0}];\n{1}", dbName, statement));
                        }
                    }
                }
            }

            if (selectedStatements.Count == 0)
            {
                MessageBox.Show("没有符合阈值条件的索引语句可执行", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 直接执行，不弹确认框
            await ExecuteIndexStatements(selectedStatements);
        }

        private async Task ExecuteIndexStatements(System.Collections.Generic.List<string> statements)
        {
            // 获取超时设置
            int commandTimeout = 120; // 默认 120 秒
            if (numCreateIndexTimeout != null)
            {
                commandTimeout = (int)numCreateIndexTimeout.Value;
            }
            
            // 开始执行
            btnAnalyze.Enabled = false;
            btnExecuteSelected.Enabled = false;
            progressBar.Visible = true;
            progressBar.Maximum = statements.Count;
            progressBar.Value = 0;

            txtLog.Clear();
            AddLog("开始执行索引创建任务...");
            AddLog(string.Format("总共 {0} 条语句，超时设置: {1} 秒", statements.Count, commandTimeout));
            AddLog("".PadRight(50, '='));

            int successCount = 0;
            int failCount = 0;
            var startTime = DateTime.Now;

            for (int i = 0; i < statements.Count; i++)
            {
                string statement = statements[i];
                AddLog(string.Format("\n[{0}/{1}] 执行中...", i + 1, statements.Count));

                try
                {
                    await Task.Run(() =>
                    {
                        SqlService.ExecuteNonQuery(connection, statement, commandTimeout);
                    });

                    successCount++;
                    AddLog("? 成功");
                }
                catch (Exception ex)
                {
                    failCount++;
                    AddLog("? 失败: " + ex.Message);
                }

                progressBar.Value = i + 1;
                lblStatus.Text = string.Format("执行中: {0}/{1} (成功:{2}, 失败:{3})",
                    i + 1, statements.Count, successCount, failCount);
                
                await Task.Delay(100); // 短暂延迟，避免过快执行
            }

            var elapsedTime = DateTime.Now - startTime;

            AddLog("".PadRight(50, '='));
            AddLog(string.Format("\n执行完成！成功: {0}, 失败: {1}, 耗时: {2:mm\\:ss}",
                successCount, failCount, elapsedTime));

            lblStatus.Text = string.Format("执行完成 - 成功:{0}, 失败:{1}, 耗时:{2:mm\\:ss}",
                successCount, failCount, elapsedTime);
            lblStatus.ForeColor = failCount > 0 ? System.Drawing.Color.Orange : System.Drawing.Color.Green;

            progressBar.Visible = false;
            btnAnalyze.Enabled = true;
            btnExecuteSelected.Enabled = true;
        }

        private void AddLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => AddLog(message)));
            }
            else
            {
                txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\r\n");
            }
        }

        private void chkAutoMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoMode.Checked)
            {
                // 启动自动模式
                StartAutoMode();
            }
            else
            {
                // 停止自动模式
                StopAutoMode();
            }
        }

        private async void StartAutoMode()
        {
            isAutoMode = true;
            btnStopAuto.Enabled = true;
            btnAnalyze.Enabled = false;
            btnExecuteSelected.Enabled = false;
            numThreshold.Enabled = false;
            numInterval.Enabled = false;

            AddLog("========== 自动执行模式已启动 ==========");
            AddLog(string.Format("阈值: {0}, 间隔: {1} 分钟", numThreshold.Value, numInterval.Value));

            // 立即执行一次
            await RunAutoOptimization();

            // 启动定时器
            autoTimer.Interval = (int)numInterval.Value * 60 * 1000; // 转换为毫秒
            autoTimer.Start();
        }

        private void StopAutoMode()
        {
            isAutoMode = false;
            autoTimer.Stop();
            btnStopAuto.Enabled = false;
            btnAnalyze.Enabled = true;
            btnExecuteSelected.Enabled = true;
            numThreshold.Enabled = true;
            numInterval.Enabled = true;
            chkAutoMode.Checked = false;

            AddLog("========== 自动执行模式已停止 ==========");
        }

        private void btnStopAuto_Click(object sender, EventArgs e)
        {
            StopAutoMode();
        }

        private async void AutoTimer_Tick(object sender, EventArgs e)
        {
            AddLog("\n---------- 定时自动执行开始 ----------");
            await RunAutoOptimization();
        }

        private async Task RunAutoOptimization()
        {
            try
            {
                // 1. 分析索引建议
                lblStatus.Text = "自动模式：分析索引建议...";
                AddLog("步骤 1: 分析索引建议");

                await Task.Run(() =>
                {
                    indexSuggestions = SqlService.ExecuteQuery(connection, INDEX_ANALYSIS_SQL);
                });

                if (indexSuggestions == null || indexSuggestions.Rows.Count == 0)
                {
                    AddLog("没有找到索引建议");
                    lblStatus.Text = "自动模式：就绪，等待下次执行";
                    return;
                }

                // 2. 筛选并勾选
                decimal threshold = numThreshold.Value;
                DataView dv = indexSuggestions.DefaultView;
                dv.RowFilter = string.Format("ImprovementScore > {0}", threshold);

                dataGridView.DataSource = dv;
                AutoSelectRows(threshold);

                if (dv.Count == 0)
                {
                    AddLog(string.Format("没有大于阈值 {0} 的索引建议", threshold));
                    lblStatus.Text = "自动模式：就绪，等待下次执行";
                    return;
                }

                AddLog(string.Format("找到 {0} 条索引建议", dv.Count));

                // 3. 收集并执行
                var selectedStatements = new System.Collections.Generic.List<string>();
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.Cells["Select"].Value != null &&
                        (bool)row.Cells["Select"].Value == true)
                    {
                        string statement = row.Cells["CreateIndexStatement"].Value.ToString();
                        string dbName = row.Cells["DatabaseName"].Value.ToString();
                        selectedStatements.Add(string.Format("USE [{0}];\n{1}", dbName, statement));
                    }
                }

                if (selectedStatements.Count > 0)
                {
                    AddLog(string.Format("步骤 2: 执行 {0} 条索引创建", selectedStatements.Count));
                    await ExecuteIndexStatements(selectedStatements);
                }

                // 4. 检查是否继续循环
                await Task.Delay(2000); // 短暂延迟
                await RunAutoOptimization(); // 递归调用，直到没有高于阈值的索引
            }
            catch (Exception ex)
            {
                AddLog("自动执行出错: " + ex.Message);
                lblStatus.Text = "自动模式：出错";
            }
        }
    }
}
