namespace HouseAgentSystem
{
    partial class FrmContractSearch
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
            this.lblContractId = new System.Windows.Forms.Label();
            this.txtContractId = new System.Windows.Forms.TextBox();
            this.lblHouse = new System.Windows.Forms.Label();
            this.cboHouse = new System.Windows.Forms.ComboBox();
            this.lblBuyer = new System.Windows.Forms.Label();
            this.cboBuyer = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.lblConType = new System.Windows.Forms.Label();
            this.cboConType = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblDealDate = new System.Windows.Forms.Label();
            this.dtpDealDate = new System.Windows.Forms.DateTimePicker();
            this.lblRemarkFilter = new System.Windows.Forms.Label();
            this.txtRemarkFilter = new System.Windows.Forms.TextBox();
            this.lblHouseInfo = new System.Windows.Forms.Label();
            this.txtHouseInfo = new System.Windows.Forms.TextBox();
            this.lblLandlordName = new System.Windows.Forms.Label();
            this.txtLandlordName = new System.Windows.Forms.TextBox();
            this.lblBuyerInfo = new System.Windows.Forms.Label();
            this.txtBuyerInfo = new System.Windows.Forms.TextBox();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.txtUserInfo = new System.Windows.Forms.TextBox();
            this.lblRemarkDetail = new System.Windows.Forms.Label();
            this.txtRemarkDetail = new System.Windows.Forms.TextBox();
            this.pboxImg = new System.Windows.Forms.PictureBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvContract = new System.Windows.Forms.DataGridView();
            this.colContractId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContractType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseDisplay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pboxImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContract)).BeginInit();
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
            // lblContractId
            //
            this.lblContractId.Location = new System.Drawing.Point(12, 72);
            this.lblContractId.Name = "lblContractId";
            this.lblContractId.Size = new System.Drawing.Size(74, 24);
            this.lblContractId.Text = "合同编号：";
            this.lblContractId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtContractId
            //
            this.txtContractId.Location = new System.Drawing.Point(88, 68);
            this.txtContractId.MaxLength = 10;
            this.txtContractId.Name = "txtContractId";
            this.txtContractId.Size = new System.Drawing.Size(160, 23);
            this.txtContractId.TabIndex = 1;
            this.txtContractId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblHouse
            //
            this.lblHouse.Location = new System.Drawing.Point(12, 104);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(74, 24);
            this.lblHouse.Text = "房源：";
            this.lblHouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouse
            //
            this.cboHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouse.FormattingEnabled = true;
            this.cboHouse.Location = new System.Drawing.Point(88, 100);
            this.cboHouse.Name = "cboHouse";
            this.cboHouse.Size = new System.Drawing.Size(160, 25);
            this.cboHouse.TabIndex = 2;
            //
            // lblBuyer
            //
            this.lblBuyer.Location = new System.Drawing.Point(12, 136);
            this.lblBuyer.Name = "lblBuyer";
            this.lblBuyer.Size = new System.Drawing.Size(74, 24);
            this.lblBuyer.Text = "成交客户：";
            this.lblBuyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboBuyer
            //
            this.cboBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuyer.FormattingEnabled = true;
            this.cboBuyer.Location = new System.Drawing.Point(88, 132);
            this.cboBuyer.Name = "cboBuyer";
            this.cboBuyer.Size = new System.Drawing.Size(160, 25);
            this.cboBuyer.TabIndex = 3;
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(12, 168);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(74, 24);
            this.lblUser.Text = "业务员：";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboUser
            //
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(88, 164);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(160, 25);
            this.cboUser.TabIndex = 4;
            //
            // lblConType
            //
            this.lblConType.Location = new System.Drawing.Point(12, 200);
            this.lblConType.Name = "lblConType";
            this.lblConType.Size = new System.Drawing.Size(74, 24);
            this.lblConType.Text = "合同类型：";
            this.lblConType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboConType
            //
            this.cboConType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConType.FormattingEnabled = true;
            this.cboConType.Items.AddRange(new object[] {
            "全部",
            "出租",
            "出售"});
            this.cboConType.Location = new System.Drawing.Point(88, 196);
            this.cboConType.Name = "cboConType";
            this.cboConType.Size = new System.Drawing.Size(160, 25);
            this.cboConType.TabIndex = 5;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(12, 232);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(74, 24);
            this.lblPrice.Text = "成交金额：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrice
            //
            this.txtPrice.Location = new System.Drawing.Point(88, 228);
            this.txtPrice.MaxLength = 14;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(160, 23);
            this.txtPrice.TabIndex = 6;
            this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblDealDate
            //
            this.lblDealDate.Location = new System.Drawing.Point(12, 264);
            this.lblDealDate.Name = "lblDealDate";
            this.lblDealDate.Size = new System.Drawing.Size(74, 24);
            this.lblDealDate.Text = "签约日期：";
            this.lblDealDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dtpDealDate
            //
            this.dtpDealDate.CustomFormat = "yyyy/MM/dd";
            this.dtpDealDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDealDate.Location = new System.Drawing.Point(88, 260);
            this.dtpDealDate.Name = "dtpDealDate";
            this.dtpDealDate.ShowCheckBox = true;
            this.dtpDealDate.Size = new System.Drawing.Size(160, 23);
            this.dtpDealDate.TabIndex = 7;
            //
            // lblRemarkFilter
            //
            this.lblRemarkFilter.Location = new System.Drawing.Point(12, 296);
            this.lblRemarkFilter.Name = "lblRemarkFilter";
            this.lblRemarkFilter.Size = new System.Drawing.Size(74, 24);
            this.lblRemarkFilter.Text = "备注：";
            this.lblRemarkFilter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemarkFilter
            //
            this.txtRemarkFilter.Location = new System.Drawing.Point(88, 292);
            this.txtRemarkFilter.MaxLength = 200;
            this.txtRemarkFilter.Name = "txtRemarkFilter";
            this.txtRemarkFilter.Size = new System.Drawing.Size(160, 23);
            this.txtRemarkFilter.TabIndex = 8;
            this.txtRemarkFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblHouseInfo
            //
            this.lblHouseInfo.Location = new System.Drawing.Point(270, 72);
            this.lblHouseInfo.Name = "lblHouseInfo";
            this.lblHouseInfo.Size = new System.Drawing.Size(74, 24);
            this.lblHouseInfo.Text = "房源信息：";
            this.lblHouseInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtHouseInfo
            //
            this.txtHouseInfo.BackColor = System.Drawing.SystemColors.Window;
            this.txtHouseInfo.Location = new System.Drawing.Point(346, 68);
            this.txtHouseInfo.Name = "txtHouseInfo";
            this.txtHouseInfo.ReadOnly = true;
            this.txtHouseInfo.Size = new System.Drawing.Size(228, 23);
            this.txtHouseInfo.TabIndex = 9;
            this.txtHouseInfo.TabStop = false;
            //
            // lblLandlordName
            //
            this.lblLandlordName.Location = new System.Drawing.Point(270, 104);
            this.lblLandlordName.Name = "lblLandlordName";
            this.lblLandlordName.Size = new System.Drawing.Size(74, 24);
            this.lblLandlordName.Text = "房东客户：";
            this.lblLandlordName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtLandlordName
            //
            this.txtLandlordName.BackColor = System.Drawing.SystemColors.Window;
            this.txtLandlordName.Location = new System.Drawing.Point(346, 100);
            this.txtLandlordName.Name = "txtLandlordName";
            this.txtLandlordName.ReadOnly = true;
            this.txtLandlordName.Size = new System.Drawing.Size(228, 23);
            this.txtLandlordName.TabIndex = 10;
            this.txtLandlordName.TabStop = false;
            //
            // lblBuyerInfo
            //
            this.lblBuyerInfo.Location = new System.Drawing.Point(270, 136);
            this.lblBuyerInfo.Name = "lblBuyerInfo";
            this.lblBuyerInfo.Size = new System.Drawing.Size(74, 24);
            this.lblBuyerInfo.Text = "成交客户：";
            this.lblBuyerInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBuyerInfo
            //
            this.txtBuyerInfo.BackColor = System.Drawing.SystemColors.Window;
            this.txtBuyerInfo.Location = new System.Drawing.Point(346, 132);
            this.txtBuyerInfo.Name = "txtBuyerInfo";
            this.txtBuyerInfo.ReadOnly = true;
            this.txtBuyerInfo.Size = new System.Drawing.Size(228, 23);
            this.txtBuyerInfo.TabIndex = 11;
            this.txtBuyerInfo.TabStop = false;
            //
            // lblUserInfo
            //
            this.lblUserInfo.Location = new System.Drawing.Point(270, 168);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(74, 24);
            this.lblUserInfo.Text = "业务员：";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtUserInfo
            //
            this.txtUserInfo.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserInfo.Location = new System.Drawing.Point(346, 164);
            this.txtUserInfo.Name = "txtUserInfo";
            this.txtUserInfo.ReadOnly = true;
            this.txtUserInfo.Size = new System.Drawing.Size(228, 23);
            this.txtUserInfo.TabIndex = 12;
            this.txtUserInfo.TabStop = false;
            //
            // lblRemarkDetail
            //
            this.lblRemarkDetail.Location = new System.Drawing.Point(270, 200);
            this.lblRemarkDetail.Name = "lblRemarkDetail";
            this.lblRemarkDetail.Size = new System.Drawing.Size(74, 24);
            this.lblRemarkDetail.Text = "备注：";
            this.lblRemarkDetail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemarkDetail
            //
            this.txtRemarkDetail.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarkDetail.Location = new System.Drawing.Point(346, 196);
            this.txtRemarkDetail.MaxLength = 200;
            this.txtRemarkDetail.Multiline = true;
            this.txtRemarkDetail.Name = "txtRemarkDetail";
            this.txtRemarkDetail.ReadOnly = true;
            this.txtRemarkDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarkDetail.Size = new System.Drawing.Size(228, 43);
            this.txtRemarkDetail.TabIndex = 13;
            this.txtRemarkDetail.TabStop = false;
            //
            // pboxImg
            //
            this.pboxImg.BackColor = System.Drawing.Color.White;
            this.pboxImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pboxImg.Location = new System.Drawing.Point(600, 68);
            this.pboxImg.Name = "pboxImg";
            this.pboxImg.Size = new System.Drawing.Size(336, 172);
            this.pboxImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pboxImg.TabIndex = 14;
            this.pboxImg.TabStop = false;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(12, 322);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(420, 17);
            this.lblHint.TabIndex = 15;
            this.lblHint.Text = "提示：点击“查找”按条件查询；勾选日期复选框后才按签约日期筛选；选中行查看详情和房屋图片（只读）。";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCount.Location = new System.Drawing.Point(840, 322);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(80, 17);
            this.lblCount.TabIndex = 16;
            this.lblCount.Text = "共 0 条合同";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // dgvContract
            //
            this.dgvContract.AllowUserToAddRows = false;
            this.dgvContract.AllowUserToDeleteRows = false;
            this.dgvContract.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvContract.AutoGenerateColumns = false;
            this.dgvContract.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContract.BackgroundColor = System.Drawing.Color.White;
            this.dgvContract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvContract.ColumnHeadersHeight = 32;
            this.dgvContract.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colContractId,
            this.colContractType,
            this.colHouseDisplay,
            this.colHouseType,
            this.colBuyerName,
            this.colUserName,
            this.colDealPrice,
            this.colDealDate,
            this.colRemark});
            this.dgvContract.Location = new System.Drawing.Point(14, 346);
            this.dgvContract.MultiSelect = false;
            this.dgvContract.Name = "dgvContract";
            this.dgvContract.ReadOnly = true;
            this.dgvContract.RowHeadersVisible = false;
            this.dgvContract.RowTemplate.Height = 28;
            this.dgvContract.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContract.Size = new System.Drawing.Size(922, 260);
            this.dgvContract.TabIndex = 20;
            this.dgvContract.SelectionChanged += new System.EventHandler(this.dgvContract_SelectionChanged);
            this.dgvContract.CurrentCellChanged += new System.EventHandler(this.dgvContract_SelectionChanged);
            //
            // colContractId
            //
            this.colContractId.DataPropertyName = "ContractId";
            this.colContractId.FillWeight = 68F;
            this.colContractId.HeaderText = "合同编号";
            this.colContractId.Name = "colContractId";
            this.colContractId.ReadOnly = true;
            //
            // colContractType
            //
            this.colContractType.DataPropertyName = "ContractType";
            this.colContractType.FillWeight = 68F;
            this.colContractType.HeaderText = "合同类型";
            this.colContractType.Name = "colContractType";
            this.colContractType.ReadOnly = true;
            //
            // colHouseDisplay
            //
            this.colHouseDisplay.DataPropertyName = "HouseDisplay";
            this.colHouseDisplay.FillWeight = 150F;
            this.colHouseDisplay.HeaderText = "房源";
            this.colHouseDisplay.Name = "colHouseDisplay";
            this.colHouseDisplay.ReadOnly = true;
            //
            // colHouseType
            //
            this.colHouseType.DataPropertyName = "HouseType";
            this.colHouseType.FillWeight = 70F;
            this.colHouseType.HeaderText = "房型";
            this.colHouseType.Name = "colHouseType";
            this.colHouseType.ReadOnly = true;
            //
            // colBuyerName
            //
            this.colBuyerName.DataPropertyName = "BuyerName";
            this.colBuyerName.FillWeight = 80F;
            this.colBuyerName.HeaderText = "成交客户";
            this.colBuyerName.Name = "colBuyerName";
            this.colBuyerName.ReadOnly = true;
            //
            // colUserName
            //
            this.colUserName.DataPropertyName = "UserName";
            this.colUserName.FillWeight = 70F;
            this.colUserName.HeaderText = "业务员";
            this.colUserName.Name = "colUserName";
            this.colUserName.ReadOnly = true;
            //
            // colDealPrice
            //
            this.colDealPrice.DataPropertyName = "DealPrice";
            this.colDealPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDealPrice.DefaultCellStyle.Format = "N2";
            this.colDealPrice.FillWeight = 85F;
            this.colDealPrice.HeaderText = "成交金额";
            this.colDealPrice.Name = "colDealPrice";
            this.colDealPrice.ReadOnly = true;
            //
            // colDealDate
            //
            this.colDealDate.DataPropertyName = "DealDate";
            this.colDealDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            this.colDealDate.FillWeight = 90F;
            this.colDealDate.HeaderText = "签约日期";
            this.colDealDate.Name = "colDealDate";
            this.colDealDate.ReadOnly = true;
            //
            // colRemark
            //
            this.colRemark.DataPropertyName = "Remark";
            this.colRemark.FillWeight = 130F;
            this.colRemark.HeaderText = "备注";
            this.colRemark.Name = "colRemark";
            this.colRemark.ReadOnly = true;
            //
            // FrmContractSearch
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.dgvContract);
            this.Controls.Add(this.pboxImg);
            this.Controls.Add(this.txtRemarkDetail);
            this.Controls.Add(this.lblRemarkDetail);
            this.Controls.Add(this.txtUserInfo);
            this.Controls.Add(this.lblUserInfo);
            this.Controls.Add(this.txtBuyerInfo);
            this.Controls.Add(this.lblBuyerInfo);
            this.Controls.Add(this.txtLandlordName);
            this.Controls.Add(this.lblLandlordName);
            this.Controls.Add(this.txtHouseInfo);
            this.Controls.Add(this.lblHouseInfo);
            this.Controls.Add(this.txtRemarkFilter);
            this.Controls.Add(this.lblRemarkFilter);
            this.Controls.Add(this.dtpDealDate);
            this.Controls.Add(this.lblDealDate);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cboConType);
            this.Controls.Add(this.lblConType);
            this.Controls.Add(this.cboUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.cboBuyer);
            this.Controls.Add(this.lblBuyer);
            this.Controls.Add(this.cboHouse);
            this.Controls.Add(this.lblHouse);
            this.Controls.Add(this.txtContractId);
            this.Controls.Add(this.lblContractId);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmContractSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "成交合同查询";
            this.Load += new System.EventHandler(this.FrmContractSearch_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pboxImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContract)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.Label lblContractId;
        private System.Windows.Forms.TextBox txtContractId;
        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cboHouse;
        private System.Windows.Forms.Label lblBuyer;
        private System.Windows.Forms.ComboBox cboBuyer;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label lblConType;
        private System.Windows.Forms.ComboBox cboConType;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblDealDate;
        private System.Windows.Forms.DateTimePicker dtpDealDate;
        private System.Windows.Forms.Label lblRemarkFilter;
        private System.Windows.Forms.TextBox txtRemarkFilter;
        private System.Windows.Forms.Label lblHouseInfo;
        private System.Windows.Forms.TextBox txtHouseInfo;
        private System.Windows.Forms.Label lblLandlordName;
        private System.Windows.Forms.TextBox txtLandlordName;
        private System.Windows.Forms.Label lblBuyerInfo;
        private System.Windows.Forms.TextBox txtBuyerInfo;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.TextBox txtUserInfo;
        private System.Windows.Forms.Label lblRemarkDetail;
        private System.Windows.Forms.TextBox txtRemarkDetail;
        private System.Windows.Forms.PictureBox pboxImg;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvContract;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseDisplay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
    }
}
