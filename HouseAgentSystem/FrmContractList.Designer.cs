namespace HouseAgentSystem
{
    partial class FrmContractList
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
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tsbClear = new System.Windows.Forms.ToolStripButton();
            this.lblContractId = new System.Windows.Forms.Label();
            this.txtContractId = new System.Windows.Forms.TextBox();
            this.lblConType = new System.Windows.Forms.Label();
            this.cboConType = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblSignDate = new System.Windows.Forms.Label();
            this.dtpSignDate = new System.Windows.Forms.DateTimePicker();
            this.lblHouse = new System.Windows.Forms.Label();
            this.cboHouse = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.lblLandlord = new System.Windows.Forms.Label();
            this.cboLandlord = new System.Windows.Forms.ComboBox();
            this.lblBuyer = new System.Windows.Forms.Label();
            this.cboBuyer = new System.Windows.Forms.ComboBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvContract = new System.Windows.Forms.DataGridView();
            this.colContractId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContractType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseDisplay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLandlordName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLandlordId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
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
            this.tsbEdit,
            this.tsbDelete,
            this.tsbClose,
            this.tsbClear});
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
            // tsbEdit
            //
            this.tsbEdit.AutoSize = false;
            this.tsbEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbEdit.Image = global::HouseAgentSystem.UI.UiIcons.Edit;
            this.tsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Size = new System.Drawing.Size(80, 56);
            this.tsbEdit.Text = "修改";
            this.tsbEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbEdit.Click += new System.EventHandler(this.tsbEdit_Click);
            //
            // tsbDelete
            //
            this.tsbDelete.AutoSize = false;
            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbDelete.Image = global::HouseAgentSystem.UI.UiIcons.Delete;
            this.tsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(80, 56);
            this.tsbDelete.Text = "删除";
            this.tsbDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbDelete.Click += new System.EventHandler(this.tsbDelete_Click);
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
            // lblContractId
            //
            this.lblContractId.Location = new System.Drawing.Point(12, 73);
            this.lblContractId.Name = "lblContractId";
            this.lblContractId.Size = new System.Drawing.Size(74, 24);
            this.lblContractId.Text = "合同编号：";
            this.lblContractId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtContractId
            //
            this.txtContractId.Location = new System.Drawing.Point(88, 69);
            this.txtContractId.MaxLength = 10;
            this.txtContractId.Name = "txtContractId";
            this.txtContractId.Size = new System.Drawing.Size(180, 23);
            this.txtContractId.TabIndex = 1;
            //
            // lblConType
            //
            this.lblConType.Location = new System.Drawing.Point(12, 110);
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
            this.cboConType.Location = new System.Drawing.Point(88, 106);
            this.cboConType.Name = "cboConType";
            this.cboConType.Size = new System.Drawing.Size(180, 25);
            this.cboConType.TabIndex = 3;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(12, 147);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(74, 24);
            this.lblPrice.Text = "合同金额：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrice
            //
            this.txtPrice.Location = new System.Drawing.Point(88, 143);
            this.txtPrice.MaxLength = 14;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(180, 23);
            this.txtPrice.TabIndex = 5;
            //
            // lblSignDate
            //
            this.lblSignDate.Location = new System.Drawing.Point(12, 184);
            this.lblSignDate.Name = "lblSignDate";
            this.lblSignDate.Size = new System.Drawing.Size(74, 24);
            this.lblSignDate.Text = "签约日期：";
            this.lblSignDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dtpSignDate
            //
            this.dtpSignDate.CustomFormat = "yyyy/MM/dd";
            this.dtpSignDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSignDate.Location = new System.Drawing.Point(88, 180);
            this.dtpSignDate.Name = "dtpSignDate";
            this.dtpSignDate.ShowCheckBox = true;
            this.dtpSignDate.Size = new System.Drawing.Size(180, 23);
            this.dtpSignDate.TabIndex = 7;
            //
            // lblHouse
            //
            this.lblHouse.Location = new System.Drawing.Point(290, 73);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(100, 24);
            this.lblHouse.Text = "房源：";
            this.lblHouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouse
            //
            this.cboHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouse.DropDownWidth = 420;
            this.cboHouse.FormattingEnabled = true;
            this.cboHouse.Location = new System.Drawing.Point(394, 69);
            this.cboHouse.Name = "cboHouse";
            this.cboHouse.Size = new System.Drawing.Size(228, 25);
            this.cboHouse.TabIndex = 2;
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(290, 110);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(100, 24);
            this.lblUser.Text = "业务员：";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboUser
            //
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(394, 106);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(228, 25);
            this.cboUser.TabIndex = 4;
            //
            // lblLandlord
            //
            this.lblLandlord.Location = new System.Drawing.Point(290, 147);
            this.lblLandlord.Name = "lblLandlord";
            this.lblLandlord.Size = new System.Drawing.Size(100, 24);
            this.lblLandlord.Text = "房东客户：";
            this.lblLandlord.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboLandlord
            //
            this.cboLandlord.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLandlord.FormattingEnabled = true;
            this.cboLandlord.Location = new System.Drawing.Point(394, 143);
            this.cboLandlord.Name = "cboLandlord";
            this.cboLandlord.Size = new System.Drawing.Size(228, 25);
            this.cboLandlord.TabIndex = 6;
            //
            // lblBuyer
            //
            this.lblBuyer.Location = new System.Drawing.Point(278, 184);
            this.lblBuyer.Name = "lblBuyer";
            this.lblBuyer.Size = new System.Drawing.Size(112, 24);
            this.lblBuyer.Text = "求租/求售客户：";
            this.lblBuyer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboBuyer
            //
            this.cboBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuyer.FormattingEnabled = true;
            this.cboBuyer.Location = new System.Drawing.Point(394, 180);
            this.cboBuyer.Name = "cboBuyer";
            this.cboBuyer.Size = new System.Drawing.Size(228, 25);
            this.cboBuyer.TabIndex = 8;
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(632, 73);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(52, 24);
            this.lblRemark.Text = "备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.Location = new System.Drawing.Point(686, 69);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(250, 112);
            this.txtRemark.TabIndex = 9;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(14, 218);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(450, 17);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "提示：点击“查找”按当前条件筛选；勾选日期前的复选框后才按签约日期筛选。";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCount.Location = new System.Drawing.Point(840, 218);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(90, 17);
            this.lblCount.TabIndex = 11;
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
            this.colLandlordName,
            this.colBuyerName,
            this.colUserName,
            this.colDealPrice,
            this.colDealDate,
            this.colRemark,
            this.colHouseId,
            this.colCustId,
            this.colUserId,
            this.colLandlordId});
            this.dgvContract.Location = new System.Drawing.Point(14, 240);
            this.dgvContract.MultiSelect = false;
            this.dgvContract.Name = "dgvContract";
            this.dgvContract.ReadOnly = true;
            this.dgvContract.RowHeadersVisible = false;
            this.dgvContract.RowTemplate.Height = 28;
            this.dgvContract.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContract.Size = new System.Drawing.Size(922, 366);
            this.dgvContract.TabIndex = 12;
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
            this.colContractType.FillWeight = 70F;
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
            // colLandlordName
            //
            this.colLandlordName.DataPropertyName = "LandlordName";
            this.colLandlordName.FillWeight = 80F;
            this.colLandlordName.HeaderText = "房东客户";
            this.colLandlordName.Name = "colLandlordName";
            this.colLandlordName.ReadOnly = true;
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
            this.colDealPrice.FillWeight = 90F;
            this.colDealPrice.HeaderText = "成交金额";
            this.colDealPrice.Name = "colDealPrice";
            this.colDealPrice.ReadOnly = true;
            //
            // colDealDate
            //
            this.colDealDate.DataPropertyName = "DealDate";
            this.colDealDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            this.colDealDate.FillWeight = 95F;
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
            this.colHouseId.DataPropertyName = "HouseId";
            this.colHouseId.HeaderText = "HouseId";
            this.colHouseId.Name = "colHouseId";
            this.colHouseId.ReadOnly = true;
            this.colHouseId.Visible = false;
            this.colCustId.DataPropertyName = "CustId";
            this.colCustId.HeaderText = "CustId";
            this.colCustId.Name = "colCustId";
            this.colCustId.ReadOnly = true;
            this.colCustId.Visible = false;
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.HeaderText = "UserId";
            this.colUserId.Name = "colUserId";
            this.colUserId.ReadOnly = true;
            this.colUserId.Visible = false;
            this.colLandlordId.DataPropertyName = "LandlordId";
            this.colLandlordId.HeaderText = "LandlordId";
            this.colLandlordId.Name = "colLandlordId";
            this.colLandlordId.ReadOnly = true;
            this.colLandlordId.Visible = false;
            //
            // FrmContractList
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.dgvContract);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.lblRemark);
            this.Controls.Add(this.cboBuyer);
            this.Controls.Add(this.lblBuyer);
            this.Controls.Add(this.cboLandlord);
            this.Controls.Add(this.lblLandlord);
            this.Controls.Add(this.cboUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.cboHouse);
            this.Controls.Add(this.lblHouse);
            this.Controls.Add(this.dtpSignDate);
            this.Controls.Add(this.lblSignDate);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cboConType);
            this.Controls.Add(this.lblConType);
            this.Controls.Add(this.txtContractId);
            this.Controls.Add(this.lblContractId);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmContractList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "合同信息管理";
            this.Load += new System.EventHandler(this.FrmContractList_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContract)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.Label lblContractId;
        private System.Windows.Forms.TextBox txtContractId;
        private System.Windows.Forms.Label lblConType;
        private System.Windows.Forms.ComboBox cboConType;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblSignDate;
        private System.Windows.Forms.DateTimePicker dtpSignDate;
        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cboHouse;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label lblLandlord;
        private System.Windows.Forms.ComboBox cboLandlord;
        private System.Windows.Forms.Label lblBuyer;
        private System.Windows.Forms.ComboBox cboBuyer;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvContract;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseDisplay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLandlordName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLandlordId;
    }
}
