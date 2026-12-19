namespace HouseAgentSystem
{
    partial class FrmVisitList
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
            this.lblHouse = new System.Windows.Forms.Label();
            this.cboHouse = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colVisitId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommunity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRealName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVisitTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            //
            // lblHouse
            //
            this.lblHouse.Location = new System.Drawing.Point(14, 16);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(50, 24);
            this.lblHouse.TabIndex = 0;
            this.lblHouse.Text = "房源：";
            this.lblHouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouse
            //
            this.cboHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouse.DropDownWidth = 360;
            this.cboHouse.FormattingEnabled = true;
            this.cboHouse.Location = new System.Drawing.Point(66, 13);
            this.cboHouse.Name = "cboHouse";
            this.cboHouse.Size = new System.Drawing.Size(180, 25);
            this.cboHouse.TabIndex = 1;
            this.cboHouse.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            //
            // lblCustomer
            //
            this.lblCustomer.Location = new System.Drawing.Point(258, 16);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(50, 24);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "客户：";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustomer
            //
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.DropDownWidth = 300;
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(312, 13);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(160, 25);
            this.cboCustomer.TabIndex = 3;
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(484, 16);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(56, 24);
            this.lblUser.TabIndex = 4;
            this.lblUser.Text = "业务员：";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboUser
            //
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.DropDownWidth = 260;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(544, 13);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(150, 25);
            this.cboUser.TabIndex = 5;
            this.cboUser.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            //
            // btnQuery
            //
            this.btnQuery.Location = new System.Drawing.Point(706, 11);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(80, 30);
            this.btnQuery.TabIndex = 6;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            //
            // btnReset
            //
            this.btnReset.Location = new System.Drawing.Point(794, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(80, 30);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(14, 52);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(100, 52);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "删除";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(194, 59);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(350, 17);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "提示：选择房源、客户或业务员即可筛选；选中一行后可删除。";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCount.Location = new System.Drawing.Point(854, 59);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(82, 17);
            this.lblCount.TabIndex = 11;
            this.lblCount.Text = "共 0 条";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // dgv
            //
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoGenerateColumns = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgv.ColumnHeadersHeight = 32;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVisitId,
            this.colCommunity,
            this.colCustName,
            this.colRealName,
            this.colVisitTime,
            this.colRemark});
            this.dgv.Location = new System.Drawing.Point(14, 94);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowTemplate.Height = 28;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(922, 512);
            this.dgv.TabIndex = 12;
            //
            // colVisitId
            //
            this.colVisitId.DataPropertyName = "VisitId";
            this.colVisitId.FillWeight = 55F;
            this.colVisitId.HeaderText = "编号";
            this.colVisitId.Name = "colVisitId";
            this.colVisitId.ReadOnly = true;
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
            this.colCustName.FillWeight = 100F;
            this.colCustName.HeaderText = "客户";
            this.colCustName.Name = "colCustName";
            this.colCustName.ReadOnly = true;
            //
            // colRealName
            //
            this.colRealName.DataPropertyName = "RealName";
            this.colRealName.FillWeight = 85F;
            this.colRealName.HeaderText = "业务员";
            this.colRealName.Name = "colRealName";
            this.colRealName.ReadOnly = true;
            //
            // colVisitTime
            //
            this.colVisitTime.DataPropertyName = "VisitTime";
            this.colVisitTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            this.colVisitTime.FillWeight = 130F;
            this.colVisitTime.HeaderText = "看房时间";
            this.colVisitTime.Name = "colVisitTime";
            this.colVisitTime.ReadOnly = true;
            //
            // colRemark
            //
            this.colRemark.DataPropertyName = "Remark";
            this.colRemark.FillWeight = 200F;
            this.colRemark.HeaderText = "备注";
            this.colRemark.Name = "colRemark";
            this.colRemark.ReadOnly = true;
            //
            // FrmVisitList
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.cboUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.cboCustomer);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.cboHouse);
            this.Controls.Add(this.lblHouse);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmVisitList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "所有看房记录";
            this.Load += new System.EventHandler(this.FrmVisitList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cboHouse;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVisitId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommunity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRealName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVisitTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
    }
}
