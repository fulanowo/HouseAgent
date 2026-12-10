namespace HouseAgentSystem
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miRelogin = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangePwd = new System.Windows.Forms.ToolStripMenuItem();
            this.miFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.miEmpAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.miEmpList = new System.Windows.Forms.ToolStripMenuItem();
            this.miHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.miHouseAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.miHouseList = new System.Windows.Forms.ToolStripMenuItem();
            this.miCustomer = new System.Windows.Forms.ToolStripMenuItem();
            this.miCustomerAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.miCustomerList = new System.Windows.Forms.ToolStripMenuItem();
            this.miCustomerFollow = new System.Windows.Forms.ToolStripMenuItem();
            this.miVisit = new System.Windows.Forms.ToolStripMenuItem();
            this.miVisitAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.miVisitList = new System.Windows.Forms.ToolStripMenuItem();
            this.miContract = new System.Windows.Forms.ToolStripMenuItem();
            this.miContractAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.miContractList = new System.Windows.Forms.ToolStripMenuItem();
            this.miQuery = new System.Windows.Forms.ToolStripMenuItem();
            this.miQueryHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.miQueryCustomer = new System.Windows.Forms.ToolStripMenuItem();
            this.miQueryContract = new System.Windows.Forms.ToolStripMenuItem();
            this.miQueryPerf = new System.Windows.Forms.ToolStripMenuItem();
            this.miStat = new System.Windows.Forms.ToolStripMenuItem();
            this.miStatHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.miStatPerf = new System.Windows.Forms.ToolStripMenuItem();
            this.miStatMonth = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelpManual = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbHouseQuery = new System.Windows.Forms.ToolStripButton();
            this.tsbCustomerQuery = new System.Windows.Forms.ToolStripButton();
            this.tsbContractQuery = new System.Windows.Forms.ToolStripButton();
            this.tsbPerfQuery = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUserInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miEmployee,
            this.miHouse,
            this.miCustomer,
            this.miVisit,
            this.miContract,
            this.miQuery,
            this.miStat,
            this.miHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1180, 31);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //
            // miFile
            //
            this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miRelogin,
            this.miChangePwd,
            this.miFileSeparator,
            this.miExit});
            this.miFile.Name = "miFile";
            this.miFile.Size = new System.Drawing.Size(76, 27);
            this.miFile.Text = "文件(&F)";
            //
            // miRelogin
            //
            this.miRelogin.Name = "miRelogin";
            this.miRelogin.Size = new System.Drawing.Size(160, 28);
            this.miRelogin.Tag = "file.relogin";
            this.miRelogin.Text = "重新登录";
            this.miRelogin.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miChangePwd
            //
            this.miChangePwd.Name = "miChangePwd";
            this.miChangePwd.Size = new System.Drawing.Size(160, 28);
            this.miChangePwd.Tag = "file.pwd";
            this.miChangePwd.Text = "修改密码";
            this.miChangePwd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miFileSeparator
            //
            this.miFileSeparator.Name = "miFileSeparator";
            this.miFileSeparator.Size = new System.Drawing.Size(157, 6);
            //
            // miExit
            //
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(160, 28);
            this.miExit.Tag = "file.exit";
            this.miExit.Text = "退出系统";
            this.miExit.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miEmployee
            //
            this.miEmployee.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miEmpAdd,
            this.miEmpList});
            this.miEmployee.Name = "miEmployee";
            this.miEmployee.Size = new System.Drawing.Size(100, 27);
            this.miEmployee.Text = "员工管理(&E)";
            //
            // miEmpAdd
            //
            this.miEmpAdd.Name = "miEmpAdd";
            this.miEmpAdd.Size = new System.Drawing.Size(180, 28);
            this.miEmpAdd.Tag = "emp.add";
            this.miEmpAdd.Text = "添加员工信息";
            this.miEmpAdd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miEmpList
            //
            this.miEmpList.Name = "miEmpList";
            this.miEmpList.Size = new System.Drawing.Size(180, 28);
            this.miEmpList.Tag = "emp.list";
            this.miEmpList.Text = "所有员工信息";
            this.miEmpList.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miHouse
            //
            this.miHouse.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHouseAdd,
            this.miHouseList});
            this.miHouse.Name = "miHouse";
            this.miHouse.Size = new System.Drawing.Size(100, 27);
            this.miHouse.Text = "房源管理(&R)";
            //
            // miHouseAdd
            //
            this.miHouseAdd.Name = "miHouseAdd";
            this.miHouseAdd.Size = new System.Drawing.Size(180, 28);
            this.miHouseAdd.Tag = "house.add";
            this.miHouseAdd.Text = "新增房源信息";
            this.miHouseAdd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miHouseList
            //
            this.miHouseList.Name = "miHouseList";
            this.miHouseList.Size = new System.Drawing.Size(180, 28);
            this.miHouseList.Tag = "house.list";
            this.miHouseList.Text = "所有房源信息";
            this.miHouseList.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miCustomer
            //
            this.miCustomer.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCustomerAdd,
            this.miCustomerList,
            this.miCustomerFollow});
            this.miCustomer.Name = "miCustomer";
            this.miCustomer.Size = new System.Drawing.Size(100, 27);
            this.miCustomer.Text = "客户管理(&C)";
            //
            // miCustomerAdd
            //
            this.miCustomerAdd.Name = "miCustomerAdd";
            this.miCustomerAdd.Size = new System.Drawing.Size(180, 28);
            this.miCustomerAdd.Tag = "cust.add";
            this.miCustomerAdd.Text = "添加客户信息";
            this.miCustomerAdd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miCustomerList
            //
            this.miCustomerList.Name = "miCustomerList";
            this.miCustomerList.Size = new System.Drawing.Size(180, 28);
            this.miCustomerList.Tag = "cust.list";
            this.miCustomerList.Text = "所有客户信息";
            this.miCustomerList.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miCustomerFollow
            //
            this.miCustomerFollow.Name = "miCustomerFollow";
            this.miCustomerFollow.Size = new System.Drawing.Size(180, 28);
            this.miCustomerFollow.Tag = "cust.follow";
            this.miCustomerFollow.Text = "客户跟进记录";
            this.miCustomerFollow.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miVisit
            //
            this.miVisit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miVisitAdd,
            this.miVisitList});
            this.miVisit.Name = "miVisit";
            this.miVisit.Size = new System.Drawing.Size(100, 27);
            this.miVisit.Text = "看房记录(&V)";
            //
            // miVisitAdd
            //
            this.miVisitAdd.Name = "miVisitAdd";
            this.miVisitAdd.Size = new System.Drawing.Size(180, 28);
            this.miVisitAdd.Tag = "visit.add";
            this.miVisitAdd.Text = "新增看房登记";
            this.miVisitAdd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miVisitList
            //
            this.miVisitList.Name = "miVisitList";
            this.miVisitList.Size = new System.Drawing.Size(180, 28);
            this.miVisitList.Tag = "visit.list";
            this.miVisitList.Text = "所有看房记录";
            this.miVisitList.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miContract
            //
            this.miContract.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miContractAdd,
            this.miContractList});
            this.miContract.Name = "miContract";
            this.miContract.Size = new System.Drawing.Size(100, 27);
            this.miContract.Text = "成交合同(&T)";
            //
            // miContractAdd
            //
            this.miContractAdd.Name = "miContractAdd";
            this.miContractAdd.Size = new System.Drawing.Size(180, 28);
            this.miContractAdd.Tag = "contract.add";
            this.miContractAdd.Text = "新建成交合同";
            this.miContractAdd.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miContractList
            //
            this.miContractList.Name = "miContractList";
            this.miContractList.Size = new System.Drawing.Size(180, 28);
            this.miContractList.Tag = "contract.list";
            this.miContractList.Text = "所有合同信息";
            this.miContractList.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miQuery
            //
            this.miQuery.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miQueryHouse,
            this.miQueryCustomer,
            this.miQueryContract,
            this.miQueryPerf});
            this.miQuery.Name = "miQuery";
            this.miQuery.Size = new System.Drawing.Size(74, 27);
            this.miQuery.Text = "查询(&Q)";
            //
            // miQueryHouse
            //
            this.miQueryHouse.Name = "miQueryHouse";
            this.miQueryHouse.Size = new System.Drawing.Size(180, 28);
            this.miQueryHouse.Tag = "query.house";
            this.miQueryHouse.Text = "房源综合查询";
            this.miQueryHouse.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miQueryCustomer
            //
            this.miQueryCustomer.Name = "miQueryCustomer";
            this.miQueryCustomer.Size = new System.Drawing.Size(180, 28);
            this.miQueryCustomer.Tag = "query.cust";
            this.miQueryCustomer.Text = "客户综合查询";
            this.miQueryCustomer.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miQueryContract
            //
            this.miQueryContract.Name = "miQueryContract";
            this.miQueryContract.Size = new System.Drawing.Size(180, 28);
            this.miQueryContract.Tag = "query.contract";
            this.miQueryContract.Text = "成交合同查询";
            this.miQueryContract.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miQueryPerf
            //
            this.miQueryPerf.Name = "miQueryPerf";
            this.miQueryPerf.Size = new System.Drawing.Size(180, 28);
            this.miQueryPerf.Tag = "query.perf";
            this.miQueryPerf.Text = "业务员业绩查询";
            this.miQueryPerf.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miStat
            //
            this.miStat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miStatHouse,
            this.miStatPerf,
            this.miStatMonth});
            this.miStat.Name = "miStat";
            this.miStat.Size = new System.Drawing.Size(74, 27);
            this.miStat.Text = "统计(&S)";
            //
            // miStatHouse
            //
            this.miStatHouse.Name = "miStatHouse";
            this.miStatHouse.Size = new System.Drawing.Size(180, 28);
            this.miStatHouse.Tag = "stat.house";
            this.miStatHouse.Text = "房源状态统计";
            this.miStatHouse.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miStatPerf
            //
            this.miStatPerf.Name = "miStatPerf";
            this.miStatPerf.Size = new System.Drawing.Size(180, 28);
            this.miStatPerf.Tag = "stat.perf";
            this.miStatPerf.Text = "业务员业绩统计";
            this.miStatPerf.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miStatMonth
            //
            this.miStatMonth.Name = "miStatMonth";
            this.miStatMonth.Size = new System.Drawing.Size(180, 28);
            this.miStatMonth.Tag = "stat.month";
            this.miStatMonth.Text = "月度成交统计";
            this.miStatMonth.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miHelp
            //
            this.miHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelpManual,
            this.miHelpAbout});
            this.miHelp.Name = "miHelp";
            this.miHelp.Size = new System.Drawing.Size(76, 27);
            this.miHelp.Text = "帮助(&H)";
            //
            // miHelpManual
            //
            this.miHelpManual.Name = "miHelpManual";
            this.miHelpManual.Size = new System.Drawing.Size(180, 28);
            this.miHelpManual.Tag = "help.manual";
            this.miHelpManual.Text = "系统使用说明";
            this.miHelpManual.Click += new System.EventHandler(this.functionItem_Click);
            //
            // miHelpAbout
            //
            this.miHelpAbout.Name = "miHelpAbout";
            this.miHelpAbout.Size = new System.Drawing.Size(180, 28);
            this.miHelpAbout.Tag = "help.about";
            this.miHelpAbout.Text = "关于系统";
            this.miHelpAbout.Click += new System.EventHandler(this.functionItem_Click);
            //
            // toolStrip1
            //
            this.toolStrip1.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbHouseQuery,
            this.tsbCustomerQuery,
            this.tsbContractQuery,
            this.tsbPerfQuery});
            this.toolStrip1.Location = new System.Drawing.Point(0, 31);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1180, 34);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            //
            // tsbHouseQuery
            //
            this.tsbHouseQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbHouseQuery.Image = global::HouseAgentSystem.UI.UiIcons.House;
            this.tsbHouseQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbHouseQuery.Name = "tsbHouseQuery";
            this.tsbHouseQuery.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbHouseQuery.Size = new System.Drawing.Size(120, 27);
            this.tsbHouseQuery.Tag = "query.house";
            this.tsbHouseQuery.Text = "房源综合查询";
            this.tsbHouseQuery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tsbHouseQuery.Click += new System.EventHandler(this.functionItem_Click);
            //
            // tsbCustomerQuery
            //
            this.tsbCustomerQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbCustomerQuery.Image = global::HouseAgentSystem.UI.UiIcons.Customers;
            this.tsbCustomerQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCustomerQuery.Name = "tsbCustomerQuery";
            this.tsbCustomerQuery.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbCustomerQuery.Size = new System.Drawing.Size(120, 27);
            this.tsbCustomerQuery.Tag = "query.cust";
            this.tsbCustomerQuery.Text = "客户综合查询";
            this.tsbCustomerQuery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tsbCustomerQuery.Click += new System.EventHandler(this.functionItem_Click);
            //
            // tsbContractQuery
            //
            this.tsbContractQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbContractQuery.Image = global::HouseAgentSystem.UI.UiIcons.Contract;
            this.tsbContractQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbContractQuery.Name = "tsbContractQuery";
            this.tsbContractQuery.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbContractQuery.Size = new System.Drawing.Size(120, 27);
            this.tsbContractQuery.Tag = "query.contract";
            this.tsbContractQuery.Text = "成交合同查询";
            this.tsbContractQuery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tsbContractQuery.Click += new System.EventHandler(this.functionItem_Click);
            //
            // tsbPerfQuery
            //
            this.tsbPerfQuery.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbPerfQuery.Image = global::HouseAgentSystem.UI.UiIcons.Chart;
            this.tsbPerfQuery.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPerfQuery.Name = "tsbPerfQuery";
            this.tsbPerfQuery.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.tsbPerfQuery.Size = new System.Drawing.Size(120, 27);
            this.tsbPerfQuery.Tag = "query.perf";
            this.tsbPerfQuery.Text = "业务员业绩查询";
            this.tsbPerfQuery.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tsbPerfQuery.Click += new System.EventHandler(this.functionItem_Click);
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 65);
            this.splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.Controls.Add(this.treeView1);
            this.splitContainer1.Panel1MinSize = 180;
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.Controls.Add(this.panelMain);
            this.splitContainer1.Panel2MinSize = 500;
            this.splitContainer1.Size = new System.Drawing.Size(1180, 624);
            this.splitContainer1.SplitterDistance = 220;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 2;
            //
            // treeView1
            //
            this.treeView1.BackColor = System.Drawing.Color.White;
            this.treeView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.treeView1.FullRowSelect = true;
            this.treeView1.HideSelection = false;
            this.treeView1.ItemHeight = 22;
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Name = "treeView1";
            this.treeView1.ShowLines = true;
            this.treeView1.ShowPlusMinus = true;
            this.treeView1.ShowRootLines = true;
            this.treeView1.Size = new System.Drawing.Size(220, 624);
            this.treeView1.TabIndex = 0;
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            //
            // panelMain
            //
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelMain.Controls.Add(this.lblHint);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(957, 624);
            this.panelMain.TabIndex = 0;
            //
            // lblHint
            //
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.lblHint.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblHint.Location = new System.Drawing.Point(0, 0);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(957, 624);
            this.lblHint.TabIndex = 0;
            this.lblHint.Text = "请从左侧功能树或顶部菜单选择要使用的功能";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // statusStrip1
            //
            this.statusStrip1.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUserInfo,
            this.lblTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 689);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1180, 26);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            //
            // lblUserInfo
            //
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(230, 20);
            this.lblUserInfo.Text = "当前登录用户：-- | 角色：--";
            //
            // lblTime
            //
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(800, 20);
            this.lblTime.Spring = true;
            this.lblTime.Text = "当前时间：";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // timerClock
            //
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            //
            // FrmMain
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1180, 715);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "房屋中介管理系统 - 主界面";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miFile;
        private System.Windows.Forms.ToolStripMenuItem miRelogin;
        private System.Windows.Forms.ToolStripMenuItem miChangePwd;
        private System.Windows.Forms.ToolStripSeparator miFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem miEmployee;
        private System.Windows.Forms.ToolStripMenuItem miEmpAdd;
        private System.Windows.Forms.ToolStripMenuItem miEmpList;
        private System.Windows.Forms.ToolStripMenuItem miHouse;
        private System.Windows.Forms.ToolStripMenuItem miHouseAdd;
        private System.Windows.Forms.ToolStripMenuItem miHouseList;
        private System.Windows.Forms.ToolStripMenuItem miCustomer;
        private System.Windows.Forms.ToolStripMenuItem miCustomerAdd;
        private System.Windows.Forms.ToolStripMenuItem miCustomerList;
        private System.Windows.Forms.ToolStripMenuItem miCustomerFollow;
        private System.Windows.Forms.ToolStripMenuItem miVisit;
        private System.Windows.Forms.ToolStripMenuItem miVisitAdd;
        private System.Windows.Forms.ToolStripMenuItem miVisitList;
        private System.Windows.Forms.ToolStripMenuItem miContract;
        private System.Windows.Forms.ToolStripMenuItem miContractAdd;
        private System.Windows.Forms.ToolStripMenuItem miContractList;
        private System.Windows.Forms.ToolStripMenuItem miQuery;
        private System.Windows.Forms.ToolStripMenuItem miQueryHouse;
        private System.Windows.Forms.ToolStripMenuItem miQueryCustomer;
        private System.Windows.Forms.ToolStripMenuItem miQueryContract;
        private System.Windows.Forms.ToolStripMenuItem miQueryPerf;
        private System.Windows.Forms.ToolStripMenuItem miStat;
        private System.Windows.Forms.ToolStripMenuItem miStatHouse;
        private System.Windows.Forms.ToolStripMenuItem miStatPerf;
        private System.Windows.Forms.ToolStripMenuItem miStatMonth;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelpManual;
        private System.Windows.Forms.ToolStripMenuItem miHelpAbout;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbHouseQuery;
        private System.Windows.Forms.ToolStripButton tsbCustomerQuery;
        private System.Windows.Forms.ToolStripButton tsbContractQuery;
        private System.Windows.Forms.ToolStripButton tsbPerfQuery;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUserInfo;
        private System.Windows.Forms.ToolStripStatusLabel lblTime;
        private System.Windows.Forms.Timer timerClock;
    }
}
