namespace QuickTaskPro.Forms
{
    partial class SqlCenterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 释放计时器
                connectionCheckTimer?.Dispose();
                
                // 释放图标列表
                treeImageList?.Dispose();
                
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.treeViewConnections = new System.Windows.Forms.TreeView();
            this.contextMenuTree = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuItemSelect100 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemScriptCreate = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemScriptSelect = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemDesignTable = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemViewColumns = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemViewIndexes = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemNewQuery = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemEdit200 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemNewProc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemModifyProc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemExecuteProc = new System.Windows.Forms.ToolStripMenuItem();
            this.panelConnButtons = new System.Windows.Forms.Panel();
            this.btnDeleteConn = new System.Windows.Forms.Button();
            this.btnEditConn = new System.Windows.Forms.Button();
            this.btnAddConn = new System.Windows.Forms.Button();
            this.panelSqlRight = new System.Windows.Forms.Panel();
            this.splitContainerSql = new System.Windows.Forms.SplitContainer();
            this.tabControlQueries = new System.Windows.Forms.TabControl();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.panelSqlTop = new System.Windows.Forms.Panel();
            this.flowLayoutTopRow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTestConn = new System.Windows.Forms.Button();
            this.btnIndexOptimizer = new System.Windows.Forms.Button();
            this.btnNewTab = new System.Windows.Forms.Button();
            this.btnExecuteSql = new System.Windows.Forms.Button();
            this.flowLayoutBottomRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.cmbTemplates = new System.Windows.Forms.ComboBox();
            this.btnAddTemplate = new System.Windows.Forms.Button();
            this.btnEditTemplate = new System.Windows.Forms.Button();
            this.btnDeleteTemplate = new System.Windows.Forms.Button();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.cmbDatabase = new System.Windows.Forms.ComboBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.numCommandTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblExecutionStatus = new System.Windows.Forms.Label();
            this.panelConnButtons.SuspendLayout();
            this.panelSqlRight.SuspendLayout();
            this.contextMenuTree.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerSql)).BeginInit();
            this.splitContainerSql.Panel1.SuspendLayout();
            this.splitContainerSql.Panel2.SuspendLayout();
            this.splitContainerSql.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.panelSqlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommandTimeout)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.treeViewConnections);
            this.splitContainer.Panel1.Controls.Add(this.panelConnButtons);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.panelSqlRight);
            this.splitContainer.Size = new System.Drawing.Size(900, 600);
            this.splitContainer.SplitterDistance = 250;
            this.splitContainer.TabIndex = 0;
            // 
            // treeViewConnections
            // 
            this.treeViewConnections.ContextMenuStrip = this.contextMenuTree;
            this.treeViewConnections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewConnections.Location = new System.Drawing.Point(0, 0);
            this.treeViewConnections.Name = "treeViewConnections";
            this.treeViewConnections.Size = new System.Drawing.Size(250, 560);
            this.treeViewConnections.TabIndex = 1;
            this.treeViewConnections.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewConnections_AfterSelect);
            this.treeViewConnections.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewConnections_NodeMouseClick);
            this.treeViewConnections.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewConnections_NodeMouseDoubleClick);
            // 
            // contextMenuTree
            // 
            this.contextMenuTree.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemSelect100,
            this.menuItemSelectAll,
            this.menuItemScriptCreate,
            this.menuItemScriptSelect,
            this.menuItemRefresh,
            this.toolStripSeparator1,
            this.menuItemDesignTable,
            this.menuItemViewColumns,
            this.menuItemViewIndexes,
            this.toolStripSeparator2,
            this.menuItemNewQuery,
            this.menuItemEdit200,
            this.toolStripSeparator3,
            this.menuItemNewProc,
            this.menuItemModifyProc,
            this.menuItemExecuteProc});
            this.contextMenuTree.Name = "contextMenuTree";
            this.contextMenuTree.Size = new System.Drawing.Size(200, 300);
            this.contextMenuTree.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuTree_Opening);
            // 
            // menuItemSelect100
            // 
            this.menuItemSelect100.Name = "menuItemSelect100";
            this.menuItemSelect100.Size = new System.Drawing.Size(199, 22);
            this.menuItemSelect100.Text = "查询前100行";
            this.menuItemSelect100.Click += new System.EventHandler(this.menuItemSelect100_Click);
            // 
            // menuItemSelectAll
            // 
            this.menuItemSelectAll.Name = "menuItemSelectAll";
            this.menuItemSelectAll.Size = new System.Drawing.Size(199, 22);
            this.menuItemSelectAll.Text = "查询所有行";
            this.menuItemSelectAll.Click += new System.EventHandler(this.menuItemSelectAll_Click);
            // 
            // menuItemScriptCreate
            // 
            this.menuItemScriptCreate.Name = "menuItemScriptCreate";
            this.menuItemScriptCreate.Size = new System.Drawing.Size(199, 22);
            this.menuItemScriptCreate.Text = "生成CREATE脚本";
            this.menuItemScriptCreate.Click += new System.EventHandler(this.menuItemScriptCreate_Click);
            // 
            // menuItemScriptSelect
            // 
            this.menuItemScriptSelect.Name = "menuItemScriptSelect";
            this.menuItemScriptSelect.Size = new System.Drawing.Size(199, 22);
            this.menuItemScriptSelect.Text = "生成SELECT语句";
            this.menuItemScriptSelect.Click += new System.EventHandler(this.menuItemScriptSelect_Click);
            // 
            // menuItemRefresh
            // 
            this.menuItemRefresh.Name = "menuItemRefresh";
            this.menuItemRefresh.Size = new System.Drawing.Size(199, 22);
            this.menuItemRefresh.Text = "刷新";
            this.menuItemRefresh.Click += new System.EventHandler(this.menuItemRefresh_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(196, 6);
            // 
            // menuItemDesignTable
            // 
            this.menuItemDesignTable.Name = "menuItemDesignTable";
            this.menuItemDesignTable.Size = new System.Drawing.Size(199, 22);
            this.menuItemDesignTable.Text = "设计表";
            this.menuItemDesignTable.Click += new System.EventHandler(this.menuItemDesignTable_Click);
            // 
            // menuItemViewColumns
            // 
            this.menuItemViewColumns.Name = "menuItemViewColumns";
            this.menuItemViewColumns.Size = new System.Drawing.Size(199, 22);
            this.menuItemViewColumns.Text = "查看列信息";
            this.menuItemViewColumns.Click += new System.EventHandler(this.menuItemViewColumns_Click);
            // 
            // menuItemViewIndexes
            // 
            this.menuItemViewIndexes.Name = "menuItemViewIndexes";
            this.menuItemViewIndexes.Size = new System.Drawing.Size(199, 22);
            this.menuItemViewIndexes.Text = "查看索引";
            this.menuItemViewIndexes.Click += new System.EventHandler(this.menuItemViewIndexes_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(196, 6);
            // 
            // menuItemNewQuery
            // 
            this.menuItemNewQuery.Name = "menuItemNewQuery";
            this.menuItemNewQuery.Size = new System.Drawing.Size(199, 22);
            this.menuItemNewQuery.Text = "新建查询";
            // 
            // menuItemEdit200
            // 
            this.menuItemEdit200.Name = "menuItemEdit200";
            this.menuItemEdit200.Size = new System.Drawing.Size(199, 22);
            this.menuItemEdit200.Text = "编辑前200行";
            this.menuItemEdit200.Click += new System.EventHandler(this.menuItemEdit200_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(196, 6);
            // 
            // menuItemNewProc
            // 
            this.menuItemNewProc.Name = "menuItemNewProc";
            this.menuItemNewProc.Size = new System.Drawing.Size(199, 22);
            this.menuItemNewProc.Text = "新建存储过程";
            this.menuItemNewProc.Click += new System.EventHandler(this.menuItemNewProc_Click);
            // 
            // menuItemModifyProc
            // 
            this.menuItemModifyProc.Name = "menuItemModifyProc";
            this.menuItemModifyProc.Size = new System.Drawing.Size(199, 22);
            this.menuItemModifyProc.Text = "修改存储过程";
            this.menuItemModifyProc.Click += new System.EventHandler(this.menuItemModifyProc_Click);
            // 
            // menuItemExecuteProc
            // 
            this.menuItemExecuteProc.Name = "menuItemExecuteProc";
            this.menuItemExecuteProc.Size = new System.Drawing.Size(199, 22);
            this.menuItemExecuteProc.Text = "执行存储过程";
            this.menuItemExecuteProc.Click += new System.EventHandler(this.menuItemExecuteProc_Click);
            // 
            // panelConnButtons
            // 
            this.panelConnButtons.Controls.Add(this.btnDeleteConn);
            this.panelConnButtons.Controls.Add(this.btnEditConn);
            this.panelConnButtons.Controls.Add(this.btnAddConn);
            this.panelConnButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelConnButtons.Location = new System.Drawing.Point(0, 560);
            this.panelConnButtons.Name = "panelConnButtons";
            this.panelConnButtons.Size = new System.Drawing.Size(250, 40);
            this.panelConnButtons.TabIndex = 1;
            // 
            // btnDeleteConn
            // 
            this.btnDeleteConn.Location = new System.Drawing.Point(170, 8);
            this.btnDeleteConn.Name = "btnDeleteConn";
            this.btnDeleteConn.Size = new System.Drawing.Size(75, 25);
            this.btnDeleteConn.TabIndex = 2;
            this.btnDeleteConn.Text = "删除";
            this.btnDeleteConn.UseVisualStyleBackColor = true;
            this.btnDeleteConn.Click += new System.EventHandler(this.btnDeleteConn_Click);
            // 
            // btnEditConn
            // 
            this.btnEditConn.Location = new System.Drawing.Point(88, 8);
            this.btnEditConn.Name = "btnEditConn";
            this.btnEditConn.Size = new System.Drawing.Size(75, 25);
            this.btnEditConn.TabIndex = 1;
            this.btnEditConn.Text = "编辑";
            this.btnEditConn.UseVisualStyleBackColor = true;
            this.btnEditConn.Click += new System.EventHandler(this.btnEditConn_Click);
            // 
            // btnAddConn
            // 
            this.btnAddConn.Location = new System.Drawing.Point(6, 8);
            this.btnAddConn.Name = "btnAddConn";
            this.btnAddConn.Size = new System.Drawing.Size(75, 25);
            this.btnAddConn.TabIndex = 0;
            this.btnAddConn.Text = "添加";
            this.btnAddConn.UseVisualStyleBackColor = true;
            this.btnAddConn.Click += new System.EventHandler(this.btnAddConn_Click);
            // 
            // panelSqlRight
            // 
            this.panelSqlRight.Controls.Add(this.splitContainerSql);
            this.panelSqlRight.Controls.Add(this.panelSqlTop);
            this.panelSqlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSqlRight.Location = new System.Drawing.Point(0, 0);
            this.panelSqlRight.Name = "panelSqlRight";
            this.panelSqlRight.Size = new System.Drawing.Size(646, 600);
            this.panelSqlRight.TabIndex = 0;
            // 
            // splitContainerSql
            // 
            this.splitContainerSql.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerSql.Location = new System.Drawing.Point(0, 112);
            this.splitContainerSql.Name = "splitContainerSql";
            this.splitContainerSql.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerSql.Panel1
            // 
            this.splitContainerSql.Panel1.Controls.Add(this.tabControlQueries);
            // 
            // splitContainerSql.Panel2
            // 
            this.splitContainerSql.Panel2.Controls.Add(this.dataGridView);
            this.splitContainerSql.Size = new System.Drawing.Size(646, 488);
            this.splitContainerSql.SplitterDistance = 200;
            this.splitContainerSql.TabIndex = 1;
            // 
            // tabControlQueries
            // 
            this.tabControlQueries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlQueries.Location = new System.Drawing.Point(0, 0);
            this.tabControlQueries.Name = "tabControlQueries";
            this.tabControlQueries.SelectedIndex = 0;
            this.tabControlQueries.Size = new System.Drawing.Size(646, 200);
            this.tabControlQueries.TabIndex = 0;
            this.tabControlQueries.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tabControlQueries_MouseDown);
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 0);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowTemplate.Height = 23;
            this.dataGridView.Size = new System.Drawing.Size(646, 296);
            this.dataGridView.TabIndex = 0;
            // 
            // panelSqlTop
            // 
            this.panelSqlTop.AutoSize = true;
            this.panelSqlTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelSqlTop.Controls.Add(this.flowLayoutBottomRow);
            this.panelSqlTop.Controls.Add(this.flowLayoutTopRow);
            this.panelSqlTop.Controls.Add(this.lblExecutionStatus);
            this.panelSqlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSqlTop.Location = new System.Drawing.Point(0, 0);
            this.panelSqlTop.Name = "panelSqlTop";
            this.panelSqlTop.Padding = new System.Windows.Forms.Padding(5, 5, 5, 0);
            this.panelSqlTop.Size = new System.Drawing.Size(646, 112);
            this.panelSqlTop.TabIndex = 0;
            // 
            // flowLayoutTopRow
            // 
            this.flowLayoutTopRow.AutoSize = true;
            this.flowLayoutTopRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutTopRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutTopRow.Location = new System.Drawing.Point(5, 5);
            this.flowLayoutTopRow.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutTopRow.Name = "flowLayoutTopRow";
            this.flowLayoutTopRow.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.flowLayoutTopRow.Size = new System.Drawing.Size(636, 30);
            this.flowLayoutTopRow.TabIndex = 12;
            // 
            // btnTestConn
            // 
            this.btnTestConn.AutoSize = true;
            this.btnTestConn.Location = new System.Drawing.Point(3, 3);
            this.btnTestConn.Name = "btnTestConn";
            this.btnTestConn.Size = new System.Drawing.Size(90, 25);
            this.btnTestConn.TabIndex = 0;
            this.btnTestConn.Text = "测试连接";
            this.btnTestConn.UseVisualStyleBackColor = true;
            this.btnTestConn.Click += new System.EventHandler(this.btnTestConn_Click);
            // 
            // btnIndexOptimizer
            // 
            this.btnIndexOptimizer.AutoSize = true;
            this.btnIndexOptimizer.Location = new System.Drawing.Point(99, 3);
            this.btnIndexOptimizer.Name = "btnIndexOptimizer";
            this.btnIndexOptimizer.Size = new System.Drawing.Size(90, 25);
            this.btnIndexOptimizer.TabIndex = 1;
            this.btnIndexOptimizer.Text = "索引优化器";
            this.btnIndexOptimizer.UseVisualStyleBackColor = true;
            this.btnIndexOptimizer.Click += new System.EventHandler(this.btnIndexOptimizer_Click);
            // 
            // btnNewTab
            // 
            this.btnNewTab.AutoSize = true;
            this.btnNewTab.Location = new System.Drawing.Point(195, 3);
            this.btnNewTab.Name = "btnNewTab";
            this.btnNewTab.Size = new System.Drawing.Size(100, 25);
            this.btnNewTab.TabIndex = 2;
            this.btnNewTab.Text = "新建查询标签";
            this.btnNewTab.UseVisualStyleBackColor = true;
            this.btnNewTab.Click += new System.EventHandler(this.btnNewTab_Click);
            // 
            // btnExecuteSql
            // 
            this.btnExecuteSql.AutoSize = true;
            this.btnExecuteSql.Location = new System.Drawing.Point(301, 3);
            this.btnExecuteSql.Name = "btnExecuteSql";
            this.btnExecuteSql.Size = new System.Drawing.Size(90, 25);
            this.btnExecuteSql.TabIndex = 3;
            this.btnExecuteSql.Text = "执行 (F5)";
            this.btnExecuteSql.UseVisualStyleBackColor = true;
            this.btnExecuteSql.Click += new System.EventHandler(this.btnExecuteSql_Click);
            // 
            // flowLayoutTopRow.Controls.Add(this.btnTestConn);
            // flowLayoutTopRow.Controls.Add(this.btnIndexOptimizer);
            // flowLayoutTopRow.Controls.Add(this.btnNewTab);
            // flowLayoutTopRow.Controls.Add(this.btnExecuteSql);
            this.flowLayoutTopRow.Controls.Add(this.btnTestConn);
            this.flowLayoutTopRow.Controls.Add(this.btnIndexOptimizer);
            this.flowLayoutTopRow.Controls.Add(this.btnNewTab);
            this.flowLayoutTopRow.Controls.Add(this.btnExecuteSql);
            // 
            // flowLayoutBottomRow
            // 
            this.flowLayoutBottomRow.AutoSize = true;
            this.flowLayoutBottomRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutBottomRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutBottomRow.Location = new System.Drawing.Point(5, 35);
            this.flowLayoutBottomRow.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutBottomRow.Name = "flowLayoutBottomRow";
            this.flowLayoutBottomRow.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.flowLayoutBottomRow.Size = new System.Drawing.Size(636, 41);
            this.flowLayoutBottomRow.TabIndex = 13;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Location = new System.Drawing.Point(3, 3);
            this.lblTemplate.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(65, 12);
            this.lblTemplate.TabIndex = 0;
            this.lblTemplate.Text = "SQL模板:";
            // 
            // cmbTemplates
            // 
            this.cmbTemplates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplates.FormattingEnabled = true;
            this.cmbTemplates.Location = new System.Drawing.Point(74, 3);
            this.cmbTemplates.Name = "cmbTemplates";
            this.cmbTemplates.Size = new System.Drawing.Size(220, 20);
            this.cmbTemplates.TabIndex = 1;
            this.cmbTemplates.SelectedIndexChanged += new System.EventHandler(this.cmbTemplates_SelectedIndexChanged);
            // 
            // btnAddTemplate
            // 
            this.btnAddTemplate.AutoSize = true;
            this.btnAddTemplate.Location = new System.Drawing.Point(300, 3);
            this.btnAddTemplate.Name = "btnAddTemplate";
            this.btnAddTemplate.Size = new System.Drawing.Size(75, 25);
            this.btnAddTemplate.TabIndex = 2;
            this.btnAddTemplate.Text = "添加模板";
            this.btnAddTemplate.UseVisualStyleBackColor = true;
            this.btnAddTemplate.Click += new System.EventHandler(this.btnAddTemplate_Click);
            // 
            // btnEditTemplate
            // 
            this.btnEditTemplate.AutoSize = true;
            this.btnEditTemplate.Location = new System.Drawing.Point(381, 3);
            this.btnEditTemplate.Name = "btnEditTemplate";
            this.btnEditTemplate.Size = new System.Drawing.Size(75, 25);
            this.btnEditTemplate.TabIndex = 3;
            this.btnEditTemplate.Text = "编辑模板";
            this.btnEditTemplate.UseVisualStyleBackColor = true;
            this.btnEditTemplate.Click += new System.EventHandler(this.btnEditTemplate_Click);
            // 
            // btnDeleteTemplate
            // 
            this.btnDeleteTemplate.AutoSize = true;
            this.btnDeleteTemplate.Location = new System.Drawing.Point(462, 3);
            this.btnDeleteTemplate.Name = "btnDeleteTemplate";
            this.btnDeleteTemplate.Size = new System.Drawing.Size(75, 25);
            this.btnDeleteTemplate.TabIndex = 4;
            this.btnDeleteTemplate.Text = "删除模板";
            this.btnDeleteTemplate.UseVisualStyleBackColor = true;
            this.btnDeleteTemplate.Click += new System.EventHandler(this.btnDeleteTemplate_Click);
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(543, 3);
            this.lblDatabase.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(53, 12);
            this.lblDatabase.TabIndex = 5;
            this.lblDatabase.Text = "数据库:";
            // 
            // cmbDatabase
            // 
            this.cmbDatabase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDatabase.FormattingEnabled = true;
            this.cmbDatabase.Location = new System.Drawing.Point(602, 3);
            this.cmbDatabase.Name = "cmbDatabase";
            this.cmbDatabase.Size = new System.Drawing.Size(100, 20);
            this.cmbDatabase.TabIndex = 6;
            this.cmbDatabase.SelectedIndexChanged += new System.EventHandler(this.cmbDatabase_SelectedIndexChanged);
            // 
            // lblTimeout
            // 
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(3, 31);
            this.lblTimeout.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(83, 12);
            this.lblTimeout.TabIndex = 7;
            this.lblTimeout.Text = "超时(秒):";
            // 
            // numCommandTimeout
            // 
            this.numCommandTimeout.Increment = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numCommandTimeout.Location = new System.Drawing.Point(92, 29);
            this.numCommandTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numCommandTimeout.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numCommandTimeout.Name = "numCommandTimeout";
            this.numCommandTimeout.Size = new System.Drawing.Size(80, 21);
            this.numCommandTimeout.TabIndex = 8;
            this.numCommandTimeout.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.flowLayoutBottomRow.Controls.Add(this.lblTemplate);
            this.flowLayoutBottomRow.Controls.Add(this.cmbTemplates);
            this.flowLayoutBottomRow.Controls.Add(this.btnAddTemplate);
            this.flowLayoutBottomRow.Controls.Add(this.btnEditTemplate);
            this.flowLayoutBottomRow.Controls.Add(this.btnDeleteTemplate);
            this.flowLayoutBottomRow.Controls.Add(this.lblDatabase);
            this.flowLayoutBottomRow.Controls.Add(this.cmbDatabase);
            this.flowLayoutBottomRow.Controls.Add(this.lblTimeout);
            this.flowLayoutBottomRow.Controls.Add(this.numCommandTimeout);
            // 
            // lblExecutionStatus
            // 
            this.lblExecutionStatus.AutoEllipsis = true;
            this.lblExecutionStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblExecutionStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblExecutionStatus.Location = new System.Drawing.Point(5, 92);
            this.lblExecutionStatus.Name = "lblExecutionStatus";
            this.lblExecutionStatus.Size = new System.Drawing.Size(636, 20);
            this.lblExecutionStatus.TabIndex = 14;
            this.lblExecutionStatus.Text = "等待执行";
            this.lblExecutionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SqlCenterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.splitContainer);
            this.Name = "SqlCenterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SQL 中心";
            this.Load += new System.EventHandler(this.SqlCenterForm_Load);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelConnButtons.ResumeLayout(false);
            this.panelSqlRight.ResumeLayout(false);
            this.contextMenuTree.ResumeLayout(false);
            this.splitContainerSql.Panel1.ResumeLayout(false);
            this.splitContainerSql.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerSql)).EndInit();
            this.splitContainerSql.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.panelSqlTop.ResumeLayout(false);
            this.panelSqlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommandTimeout)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeViewConnections;
        private System.Windows.Forms.Panel panelConnButtons;
        private System.Windows.Forms.Button btnDeleteConn;
        private System.Windows.Forms.Button btnEditConn;
        private System.Windows.Forms.Button btnAddConn;
        private System.Windows.Forms.Panel panelSqlRight;
        private System.Windows.Forms.SplitContainer splitContainerSql;
        private System.Windows.Forms.TabControl tabControlQueries;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel panelSqlTop;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutTopRow;
        private System.Windows.Forms.Button btnTestConn;
        private System.Windows.Forms.Button btnIndexOptimizer;
        private System.Windows.Forms.Button btnNewTab;
        private System.Windows.Forms.Button btnExecuteSql;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutBottomRow;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cmbTemplates;
        private System.Windows.Forms.Button btnAddTemplate;
        private System.Windows.Forms.Button btnEditTemplate;
        private System.Windows.Forms.Button btnDeleteTemplate;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.ComboBox cmbDatabase;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numCommandTimeout;
        private System.Windows.Forms.Label lblExecutionStatus;
        private System.Windows.Forms.ContextMenuStrip contextMenuTree;
        private System.Windows.Forms.ToolStripMenuItem menuItemSelect100;
        private System.Windows.Forms.ToolStripMenuItem menuItemSelectAll;
        private System.Windows.Forms.ToolStripMenuItem menuItemScriptCreate;
        private System.Windows.Forms.ToolStripMenuItem menuItemScriptSelect;
        private System.Windows.Forms.ToolStripMenuItem menuItemRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuItemDesignTable;
        private System.Windows.Forms.ToolStripMenuItem menuItemViewColumns;
        private System.Windows.Forms.ToolStripMenuItem menuItemViewIndexes;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuItemNewQuery;
        private System.Windows.Forms.ToolStripMenuItem menuItemEdit200;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem menuItemNewProc;
        private System.Windows.Forms.ToolStripMenuItem menuItemModifyProc;
        private System.Windows.Forms.ToolStripMenuItem menuItemExecuteProc;
    }
}
