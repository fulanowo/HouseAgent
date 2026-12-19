namespace HouseAgentSystem
{
    partial class FrmPerfQuery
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.chkFrom = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.chkTo = new System.Windows.Forms.CheckBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            this.colRealName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalDealPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDetail = new System.Windows.Forms.GroupBox();
            this.dgvDetail = new System.Windows.Forms.DataGridView();
            this.colContractId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommunity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRealNameDetail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.grpFilter.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetail)).BeginInit();
            this.SuspendLayout();
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(12, 31);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(62, 24);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "业务员：";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboUser
            //
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(78, 27);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(170, 25);
            this.cboUser.TabIndex = 1;
            //
            // chkFrom
            //
            this.chkFrom.AutoSize = true;
            this.chkFrom.Location = new System.Drawing.Point(262, 31);
            this.chkFrom.Name = "chkFrom";
            this.chkFrom.Size = new System.Drawing.Size(88, 21);
            this.chkFrom.TabIndex = 2;
            this.chkFrom.Text = "起始日期：";
            this.chkFrom.UseVisualStyleBackColor = true;
            this.chkFrom.CheckedChanged += new System.EventHandler(this.chkFrom_CheckedChanged);
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Enabled = false;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(354, 27);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(132, 23);
            this.dtpFrom.TabIndex = 3;
            //
            // chkTo
            //
            this.chkTo.AutoSize = true;
            this.chkTo.Location = new System.Drawing.Point(502, 31);
            this.chkTo.Name = "chkTo";
            this.chkTo.Size = new System.Drawing.Size(88, 21);
            this.chkTo.TabIndex = 4;
            this.chkTo.Text = "结束日期：";
            this.chkTo.UseVisualStyleBackColor = true;
            this.chkTo.CheckedChanged += new System.EventHandler(this.chkTo_CheckedChanged);
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Enabled = false;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(594, 27);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(132, 23);
            this.dtpTo.TabIndex = 5;
            //
            // btnQuery
            //
            this.btnQuery.Location = new System.Drawing.Point(752, 25);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(88, 28);
            this.btnQuery.TabIndex = 6;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(850, 25);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(88, 28);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // grpFilter
            //
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.Controls.Add(this.btnReset);
            this.grpFilter.Controls.Add(this.btnQuery);
            this.grpFilter.Controls.Add(this.dtpTo);
            this.grpFilter.Controls.Add(this.chkTo);
            this.grpFilter.Controls.Add(this.dtpFrom);
            this.grpFilter.Controls.Add(this.chkFrom);
            this.grpFilter.Controls.Add(this.cboUser);
            this.grpFilter.Controls.Add(this.lblUser);
            this.grpFilter.Location = new System.Drawing.Point(12, 10);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(956, 76);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "筛选条件";
            //
            // dgvSummary
            //
            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.AllowUserToDeleteRows = false;
            this.dgvSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSummary.AutoGenerateColumns = false;
            this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSummary.BackgroundColor = System.Drawing.Color.White;
            this.dgvSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSummary.ColumnHeadersHeight = 32;
            this.dgvSummary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRealName,
            this.colDealCount,
            this.colTotalDealPrice,
            this.colCommission});
            this.dgvSummary.Location = new System.Drawing.Point(10, 26);
            this.dgvSummary.MultiSelect = false;
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.RowHeadersVisible = false;
            this.dgvSummary.RowTemplate.Height = 28;
            this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSummary.Size = new System.Drawing.Size(936, 170);
            this.dgvSummary.TabIndex = 0;
            //
            // grpSummary
            //
            this.grpSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSummary.Controls.Add(this.dgvSummary);
            this.grpSummary.Location = new System.Drawing.Point(12, 94);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(956, 206);
            this.grpSummary.TabIndex = 1;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "业绩汇总";
            //
            // colRealName
            //
            this.colRealName.DataPropertyName = "RealName";
            this.colRealName.FillWeight = 100F;
            this.colRealName.HeaderText = "业务员";
            this.colRealName.Name = "colRealName";
            this.colRealName.ReadOnly = true;
            //
            // colDealCount
            //
            this.colDealCount.DataPropertyName = "DealCount";
            this.colDealCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDealCount.FillWeight = 80F;
            this.colDealCount.HeaderText = "成交笔数";
            this.colDealCount.Name = "colDealCount";
            this.colDealCount.ReadOnly = true;
            //
            // colTotalDealPrice
            //
            this.colTotalDealPrice.DataPropertyName = "TotalDealPrice";
            this.colTotalDealPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTotalDealPrice.DefaultCellStyle.Format = "N2";
            this.colTotalDealPrice.FillWeight = 110F;
            this.colTotalDealPrice.HeaderText = "成交总额(元)";
            this.colTotalDealPrice.Name = "colTotalDealPrice";
            this.colTotalDealPrice.ReadOnly = true;
            //
            // colCommission
            //
            this.colCommission.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCommission.FillWeight = 90F;
            this.colCommission.HeaderText = "佣金";
            this.colCommission.Name = "colCommission";
            this.colCommission.ReadOnly = true;
            //
            // dgvDetail
            //
            this.dgvDetail.AllowUserToAddRows = false;
            this.dgvDetail.AllowUserToDeleteRows = false;
            this.dgvDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetail.AutoGenerateColumns = false;
            this.dgvDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetail.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDetail.ColumnHeadersHeight = 32;
            this.dgvDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colContractId,
            this.colDealDate,
            this.colCommunity,
            this.colCustName,
            this.colRealNameDetail,
            this.colDealPrice,
            this.colRemark});
            this.dgvDetail.Location = new System.Drawing.Point(10, 26);
            this.dgvDetail.MultiSelect = false;
            this.dgvDetail.Name = "dgvDetail";
            this.dgvDetail.ReadOnly = true;
            this.dgvDetail.RowHeadersVisible = false;
            this.dgvDetail.RowTemplate.Height = 28;
            this.dgvDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetail.Size = new System.Drawing.Size(936, 308);
            this.dgvDetail.TabIndex = 0;
            //
            // grpDetail
            //
            this.grpDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDetail.Controls.Add(this.dgvDetail);
            this.grpDetail.Location = new System.Drawing.Point(12, 308);
            this.grpDetail.Name = "grpDetail";
            this.grpDetail.Size = new System.Drawing.Size(956, 344);
            this.grpDetail.TabIndex = 2;
            this.grpDetail.TabStop = false;
            this.grpDetail.Text = "成交明细";
            //
            // colContractId
            //
            this.colContractId.DataPropertyName = "ContractId";
            this.colContractId.FillWeight = 70F;
            this.colContractId.HeaderText = "合同编号";
            this.colContractId.Name = "colContractId";
            this.colContractId.ReadOnly = true;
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
            // colCommunity
            //
            this.colCommunity.DataPropertyName = "Community";
            this.colCommunity.FillWeight = 150F;
            this.colCommunity.HeaderText = "房源";
            this.colCommunity.Name = "colCommunity";
            this.colCommunity.ReadOnly = true;
            //
            // colCustName
            //
            this.colCustName.DataPropertyName = "CustName";
            this.colCustName.FillWeight = 90F;
            this.colCustName.HeaderText = "成交客户";
            this.colCustName.Name = "colCustName";
            this.colCustName.ReadOnly = true;
            //
            // colRealNameDetail
            //
            this.colRealNameDetail.DataPropertyName = "RealName";
            this.colRealNameDetail.FillWeight = 80F;
            this.colRealNameDetail.HeaderText = "业务员";
            this.colRealNameDetail.Name = "colRealNameDetail";
            this.colRealNameDetail.ReadOnly = true;
            //
            // colDealPrice
            //
            this.colDealPrice.DataPropertyName = "DealPrice";
            this.colDealPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDealPrice.DefaultCellStyle.Format = "N2";
            this.colDealPrice.FillWeight = 100F;
            this.colDealPrice.HeaderText = "成交价(元)";
            this.colDealPrice.Name = "colDealPrice";
            this.colDealPrice.ReadOnly = true;
            //
            // colRemark
            //
            this.colRemark.DataPropertyName = "Remark";
            this.colRemark.FillWeight = 160F;
            this.colRemark.HeaderText = "备注";
            this.colRemark.Name = "colRemark";
            this.colRemark.ReadOnly = true;
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(12, 660);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(160, 19);
            this.lblSummary.TabIndex = 3;
            this.lblSummary.Text = "成交 0 笔，总额 0.00 元";
            //
            // FrmPerfQuery
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 692);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.grpDetail);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.grpFilter);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 640);
            this.Name = "FrmPerfQuery";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "业务员业绩查询";
            this.Load += new System.EventHandler(this.FrmPerfQuery_Load);
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpSummary.ResumeLayout(false);
            this.grpDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.CheckBox chkFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.CheckBox chkTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.DataGridView dgvSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRealName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalDealPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommission;
        private System.Windows.Forms.GroupBox grpDetail;
        private System.Windows.Forms.DataGridView dgvDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommunity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRealNameDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
        private System.Windows.Forms.Label lblSummary;
    }
}
