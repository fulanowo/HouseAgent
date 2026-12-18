namespace HouseAgentSystem
{
    partial class FrmCustomerSearch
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbClear = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.lblCustId = new System.Windows.Forms.Label();
            this.txtCustId = new System.Windows.Forms.TextBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblCustType = new System.Windows.Forms.Label();
            this.cboCustType = new System.Windows.Forms.ComboBox();
            this.lblWantType = new System.Windows.Forms.Label();
            this.cboWantType = new System.Windows.Forms.ComboBox();
            this.lblBudget = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.lblDealState = new System.Windows.Forms.Label();
            this.cboDealState = new System.Windows.Forms.ComboBox();
            this.lblNeedRemark = new System.Windows.Forms.Label();
            this.txtNeedRemark = new System.Windows.Forms.TextBox();
            this.lblDealCount = new System.Windows.Forms.Label();
            this.txtDealCount = new System.Windows.Forms.TextBox();
            this.lblDealTotal = new System.Windows.Forms.Label();
            this.txtDealTotal = new System.Windows.Forms.TextBox();
            this.lblLastDeal = new System.Windows.Forms.Label();
            this.txtLastDeal = new System.Windows.Forms.TextBox();
            this.lblNeedRemarkDetail = new System.Windows.Forms.Label();
            this.txtNeedRemarkDetail = new System.Windows.Forms.TextBox();
            this.lblContractSummary = new System.Windows.Forms.Label();
            this.txtContractSummary = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvCustomer = new System.Windows.Forms.DataGridView();
            this.colCustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustTypeShow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWantTypeShow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBudget = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContractCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastDealDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).BeginInit();
            this.SuspendLayout();
            //
            // toolStrip1
            //
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbSearch,
            this.tsbClear,
            this.tsbClose});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.toolStrip1.Size = new System.Drawing.Size(950, 62);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            //
            // tsbSearch
            //
            this.tsbSearch.AutoSize = false;
            this.tsbSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbSearch.Image = global::HouseAgentSystem.UI.UiIcons.Search;
            this.tsbSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSearch.Name = "tsbSearch";
            this.tsbSearch.Size = new System.Drawing.Size(80, 56);
            this.tsbSearch.Text = "查找";
            this.tsbSearch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbSearch.Click += new System.EventHandler(this.tsbSearch_Click);
            //
            // tsbClear
            //
            this.tsbClear.AutoSize = false;
            this.tsbClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbClear.Image = global::HouseAgentSystem.UI.UiIcons.Clear;
            this.tsbClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbClear.Name = "tsbClear";
            this.tsbClear.Size = new System.Drawing.Size(80, 56);
            this.tsbClear.Text = "清空";
            this.tsbClear.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbClear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbClear.Click += new System.EventHandler(this.tsbClear_Click);
            //
            // tsbClose
            //
            this.tsbClose.AutoSize = false;
            this.tsbClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbClose.Image = global::HouseAgentSystem.UI.UiIcons.Close;
            this.tsbClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(80, 56);
            this.tsbClose.Text = "关闭";
            this.tsbClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            //
            // lblCustId
            //
            this.lblCustId.Location = new System.Drawing.Point(12, 72);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(74, 24);
            this.lblCustId.Text = "客户编号：";
            this.lblCustId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCustId
            //
            this.txtCustId.Location = new System.Drawing.Point(88, 68);
            this.txtCustId.MaxLength = 10;
            this.txtCustId.Name = "txtCustId";
            this.txtCustId.Size = new System.Drawing.Size(160, 23);
            this.txtCustId.TabIndex = 1;
            this.txtCustId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblCustName
            //
            this.lblCustName.Location = new System.Drawing.Point(12, 104);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(74, 24);
            this.lblCustName.Text = "客户姓名：";
            this.lblCustName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCustName
            //
            this.txtCustName.Location = new System.Drawing.Point(88, 100);
            this.txtCustName.MaxLength = 50;
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(160, 23);
            this.txtCustName.TabIndex = 2;
            this.txtCustName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblPhone
            //
            this.lblPhone.Location = new System.Drawing.Point(12, 136);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(74, 24);
            this.lblPhone.Text = "联系电话：";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(88, 132);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(160, 23);
            this.txtPhone.TabIndex = 3;
            this.txtPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblCustType
            //
            this.lblCustType.Location = new System.Drawing.Point(12, 168);
            this.lblCustType.Name = "lblCustType";
            this.lblCustType.Size = new System.Drawing.Size(74, 24);
            this.lblCustType.Text = "客户类型：";
            this.lblCustType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustType
            //
            this.cboCustType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustType.FormattingEnabled = true;
            this.cboCustType.Items.AddRange(new object[] {
            "全部",
            "求租",
            "出租",
            "求售",
            "出售",
            "未分类"});
            this.cboCustType.Location = new System.Drawing.Point(88, 164);
            this.cboCustType.Name = "cboCustType";
            this.cboCustType.Size = new System.Drawing.Size(160, 25);
            this.cboCustType.TabIndex = 4;
            //
            // lblWantType
            //
            this.lblWantType.Location = new System.Drawing.Point(12, 200);
            this.lblWantType.Name = "lblWantType";
            this.lblWantType.Size = new System.Drawing.Size(74, 24);
            this.lblWantType.Text = "意向房型：";
            this.lblWantType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboWantType
            //
            this.cboWantType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWantType.FormattingEnabled = true;
            this.cboWantType.Items.AddRange(new object[] {
            "全部",
            "一室一厅",
            "两室一厅",
            "两室两厅",
            "三室两厅",
            "四室两厅",
            "别墅",
            "二室一厅",
            "三室二厅"});
            this.cboWantType.Location = new System.Drawing.Point(88, 196);
            this.cboWantType.Name = "cboWantType";
            this.cboWantType.Size = new System.Drawing.Size(160, 25);
            this.cboWantType.TabIndex = 5;
            //
            // lblBudget
            //
            this.lblBudget.Location = new System.Drawing.Point(12, 232);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(74, 24);
            this.lblBudget.Text = "预算上限：";
            this.lblBudget.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBudget
            //
            this.txtBudget.Location = new System.Drawing.Point(88, 228);
            this.txtBudget.MaxLength = 14;
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(160, 23);
            this.txtBudget.TabIndex = 6;
            this.txtBudget.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtBudget.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblDealState
            //
            this.lblDealState.Location = new System.Drawing.Point(12, 264);
            this.lblDealState.Name = "lblDealState";
            this.lblDealState.Size = new System.Drawing.Size(74, 24);
            this.lblDealState.Text = "成交情况：";
            this.lblDealState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboDealState
            //
            this.cboDealState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDealState.FormattingEnabled = true;
            this.cboDealState.Items.AddRange(new object[] {
            "全部",
            "已成交",
            "未成交"});
            this.cboDealState.Location = new System.Drawing.Point(88, 260);
            this.cboDealState.Name = "cboDealState";
            this.cboDealState.Size = new System.Drawing.Size(160, 25);
            this.cboDealState.TabIndex = 7;
            //
            // lblNeedRemark
            //
            this.lblNeedRemark.Location = new System.Drawing.Point(12, 296);
            this.lblNeedRemark.Name = "lblNeedRemark";
            this.lblNeedRemark.Size = new System.Drawing.Size(74, 24);
            this.lblNeedRemark.Text = "需求说明：";
            this.lblNeedRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtNeedRemark
            //
            this.txtNeedRemark.Location = new System.Drawing.Point(88, 292);
            this.txtNeedRemark.MaxLength = 200;
            this.txtNeedRemark.Name = "txtNeedRemark";
            this.txtNeedRemark.Size = new System.Drawing.Size(160, 23);
            this.txtNeedRemark.TabIndex = 8;
            this.txtNeedRemark.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblDealCount
            //
            this.lblDealCount.Location = new System.Drawing.Point(270, 72);
            this.lblDealCount.Name = "lblDealCount";
            this.lblDealCount.Size = new System.Drawing.Size(74, 24);
            this.lblDealCount.Text = "成交笔数：";
            this.lblDealCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDealCount
            //
            this.txtDealCount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealCount.Location = new System.Drawing.Point(346, 68);
            this.txtDealCount.Name = "txtDealCount";
            this.txtDealCount.ReadOnly = true;
            this.txtDealCount.Size = new System.Drawing.Size(40, 23);
            this.txtDealCount.TabIndex = 9;
            this.txtDealCount.TabStop = false;
            this.txtDealCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblDealTotal
            //
            this.lblDealTotal.Location = new System.Drawing.Point(390, 72);
            this.lblDealTotal.Name = "lblDealTotal";
            this.lblDealTotal.Size = new System.Drawing.Size(74, 24);
            this.lblDealTotal.Text = "成交总额：";
            this.lblDealTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDealTotal
            //
            this.txtDealTotal.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealTotal.Location = new System.Drawing.Point(466, 68);
            this.txtDealTotal.Name = "txtDealTotal";
            this.txtDealTotal.ReadOnly = true;
            this.txtDealTotal.Size = new System.Drawing.Size(108, 23);
            this.txtDealTotal.TabIndex = 10;
            this.txtDealTotal.TabStop = false;
            this.txtDealTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblLastDeal
            //
            this.lblLastDeal.Location = new System.Drawing.Point(270, 104);
            this.lblLastDeal.Name = "lblLastDeal";
            this.lblLastDeal.Size = new System.Drawing.Size(74, 24);
            this.lblLastDeal.Text = "最近签约：";
            this.lblLastDeal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtLastDeal
            //
            this.txtLastDeal.BackColor = System.Drawing.SystemColors.Window;
            this.txtLastDeal.Location = new System.Drawing.Point(346, 100);
            this.txtLastDeal.Name = "txtLastDeal";
            this.txtLastDeal.ReadOnly = true;
            this.txtLastDeal.Size = new System.Drawing.Size(120, 23);
            this.txtLastDeal.TabIndex = 11;
            this.txtLastDeal.TabStop = false;
            //
            // lblNeedRemarkDetail
            //
            this.lblNeedRemarkDetail.Location = new System.Drawing.Point(270, 136);
            this.lblNeedRemarkDetail.Name = "lblNeedRemarkDetail";
            this.lblNeedRemarkDetail.Size = new System.Drawing.Size(74, 24);
            this.lblNeedRemarkDetail.Text = "需求说明：";
            this.lblNeedRemarkDetail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtNeedRemarkDetail
            //
            this.txtNeedRemarkDetail.BackColor = System.Drawing.SystemColors.Window;
            this.txtNeedRemarkDetail.Location = new System.Drawing.Point(346, 132);
            this.txtNeedRemarkDetail.MaxLength = 200;
            this.txtNeedRemarkDetail.Multiline = true;
            this.txtNeedRemarkDetail.Name = "txtNeedRemarkDetail";
            this.txtNeedRemarkDetail.ReadOnly = true;
            this.txtNeedRemarkDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNeedRemarkDetail.Size = new System.Drawing.Size(228, 100);
            this.txtNeedRemarkDetail.TabIndex = 12;
            this.txtNeedRemarkDetail.TabStop = false;
            //
            // lblContractSummary
            //
            this.lblContractSummary.Location = new System.Drawing.Point(600, 72);
            this.lblContractSummary.Name = "lblContractSummary";
            this.lblContractSummary.Size = new System.Drawing.Size(336, 24);
            this.lblContractSummary.Text = "关联成交合同：";
            this.lblContractSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtContractSummary
            //
            this.txtContractSummary.BackColor = System.Drawing.SystemColors.Window;
            this.txtContractSummary.Location = new System.Drawing.Point(600, 100);
            this.txtContractSummary.Multiline = true;
            this.txtContractSummary.Name = "txtContractSummary";
            this.txtContractSummary.ReadOnly = true;
            this.txtContractSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContractSummary.Size = new System.Drawing.Size(336, 132);
            this.txtContractSummary.TabIndex = 13;
            this.txtContractSummary.TabStop = false;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(12, 322);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(420, 17);
            this.lblHint.TabIndex = 14;
            this.lblHint.Text = "提示：点击“查找”按条件查询；预算上限按不超过该金额筛选；选中行查看需求说明与关联成交合同（只读）。";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCount.Location = new System.Drawing.Point(840, 322);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(80, 17);
            this.lblCount.TabIndex = 15;
            this.lblCount.Text = "共 0 条客户";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // dgvCustomer
            //
            this.dgvCustomer.AllowUserToAddRows = false;
            this.dgvCustomer.AllowUserToDeleteRows = false;
            this.dgvCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomer.AutoGenerateColumns = false;
            this.dgvCustomer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomer.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCustomer.ColumnHeadersHeight = 32;
            this.dgvCustomer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustId,
            this.colCustName,
            this.colPhone,
            this.colCustTypeShow,
            this.colWantTypeShow,
            this.colBudget,
            this.colContractCount,
            this.colDealTotal,
            this.colLastDealDate});
            this.dgvCustomer.Location = new System.Drawing.Point(14, 346);
            this.dgvCustomer.MultiSelect = false;
            this.dgvCustomer.Name = "dgvCustomer";
            this.dgvCustomer.ReadOnly = true;
            this.dgvCustomer.RowHeadersVisible = false;
            this.dgvCustomer.RowTemplate.Height = 28;
            this.dgvCustomer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomer.Size = new System.Drawing.Size(922, 260);
            this.dgvCustomer.TabIndex = 20;
            this.dgvCustomer.SelectionChanged += new System.EventHandler(this.dgvCustomer_SelectionChanged);
            this.dgvCustomer.CurrentCellChanged += new System.EventHandler(this.dgvCustomer_SelectionChanged);
            //
            // colCustId
            //
            this.colCustId.DataPropertyName = "CustId";
            this.colCustId.FillWeight = 35F;
            this.colCustId.HeaderText = "编号";
            this.colCustId.Name = "colCustId";
            this.colCustId.ReadOnly = true;
            //
            // colCustName
            //
            this.colCustName.DataPropertyName = "CustName";
            this.colCustName.FillWeight = 80F;
            this.colCustName.HeaderText = "客户姓名";
            this.colCustName.Name = "colCustName";
            this.colCustName.ReadOnly = true;
            //
            // colPhone
            //
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.FillWeight = 110F;
            this.colPhone.HeaderText = "联系电话";
            this.colPhone.Name = "colPhone";
            this.colPhone.ReadOnly = true;
            //
            // colCustTypeShow
            //
            this.colCustTypeShow.DataPropertyName = "CustTypeDisplay";
            this.colCustTypeShow.FillWeight = 70F;
            this.colCustTypeShow.HeaderText = "客户类型";
            this.colCustTypeShow.Name = "colCustTypeShow";
            this.colCustTypeShow.ReadOnly = true;
            //
            // colWantTypeShow
            //
            this.colWantTypeShow.DataPropertyName = "WantTypeDisplay";
            this.colWantTypeShow.FillWeight = 80F;
            this.colWantTypeShow.HeaderText = "意向房型";
            this.colWantTypeShow.Name = "colWantTypeShow";
            this.colWantTypeShow.ReadOnly = true;
            //
            // colBudget
            //
            this.colBudget.DataPropertyName = "Budget";
            this.colBudget.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colBudget.DefaultCellStyle.Format = "N2";
            this.colBudget.FillWeight = 90F;
            this.colBudget.HeaderText = "预算";
            this.colBudget.Name = "colBudget";
            this.colBudget.ReadOnly = true;
            //
            // colContractCount
            //
            this.colContractCount.DataPropertyName = "ContractCount";
            this.colContractCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colContractCount.FillWeight = 65F;
            this.colContractCount.HeaderText = "成交笔数";
            this.colContractCount.Name = "colContractCount";
            this.colContractCount.ReadOnly = true;
            //
            // colDealTotal
            //
            this.colDealTotal.DataPropertyName = "DealTotal";
            this.colDealTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDealTotal.DefaultCellStyle.Format = "N2";
            this.colDealTotal.FillWeight = 95F;
            this.colDealTotal.HeaderText = "成交金额";
            this.colDealTotal.Name = "colDealTotal";
            this.colDealTotal.ReadOnly = true;
            //
            // colLastDealDate
            //
            this.colLastDealDate.DataPropertyName = "LastDealDate";
            this.colLastDealDate.FillWeight = 90F;
            this.colLastDealDate.HeaderText = "最近签约";
            this.colLastDealDate.Name = "colLastDealDate";
            this.colLastDealDate.ReadOnly = true;
            //
            // FrmCustomerSearch
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.dgvCustomer);
            this.Controls.Add(this.txtContractSummary);
            this.Controls.Add(this.lblContractSummary);
            this.Controls.Add(this.txtNeedRemarkDetail);
            this.Controls.Add(this.lblNeedRemarkDetail);
            this.Controls.Add(this.txtLastDeal);
            this.Controls.Add(this.lblLastDeal);
            this.Controls.Add(this.txtDealTotal);
            this.Controls.Add(this.lblDealTotal);
            this.Controls.Add(this.txtDealCount);
            this.Controls.Add(this.lblDealCount);
            this.Controls.Add(this.txtNeedRemark);
            this.Controls.Add(this.lblNeedRemark);
            this.Controls.Add(this.cboDealState);
            this.Controls.Add(this.lblDealState);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.cboWantType);
            this.Controls.Add(this.lblWantType);
            this.Controls.Add(this.cboCustType);
            this.Controls.Add(this.lblCustType);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtCustName);
            this.Controls.Add(this.lblCustName);
            this.Controls.Add(this.txtCustId);
            this.Controls.Add(this.lblCustId);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmCustomerSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "客户综合查询";
            this.Load += new System.EventHandler(this.FrmCustomerSearch_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.Label lblCustId;
        private System.Windows.Forms.TextBox txtCustId;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblCustType;
        private System.Windows.Forms.ComboBox cboCustType;
        private System.Windows.Forms.Label lblWantType;
        private System.Windows.Forms.ComboBox cboWantType;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label lblDealState;
        private System.Windows.Forms.ComboBox cboDealState;
        private System.Windows.Forms.Label lblNeedRemark;
        private System.Windows.Forms.TextBox txtNeedRemark;
        private System.Windows.Forms.Label lblDealCount;
        private System.Windows.Forms.TextBox txtDealCount;
        private System.Windows.Forms.Label lblDealTotal;
        private System.Windows.Forms.TextBox txtDealTotal;
        private System.Windows.Forms.Label lblLastDeal;
        private System.Windows.Forms.TextBox txtLastDeal;
        private System.Windows.Forms.Label lblNeedRemarkDetail;
        private System.Windows.Forms.TextBox txtNeedRemarkDetail;
        private System.Windows.Forms.Label lblContractSummary;
        private System.Windows.Forms.TextBox txtContractSummary;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustTypeShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWantTypeShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBudget;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastDealDate;
    }
}
