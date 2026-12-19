namespace HouseAgentSystem
{
    partial class FrmStatPerf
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
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRealName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDealCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalDealPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(14, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 34);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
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
            this.colRank,
            this.colRealName,
            this.colDealCount,
            this.colTotalDealPrice,
            this.colCommission});
            this.dgv.Location = new System.Drawing.Point(14, 56);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowTemplate.Height = 28;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(922, 496);
            this.dgv.TabIndex = 1;
            //
            // colRank
            //
            this.colRank.DataPropertyName = "Rank";
            this.colRank.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colRank.FillWeight = 45F;
            this.colRank.HeaderText = "排名";
            this.colRank.Name = "colRank";
            this.colRank.ReadOnly = true;
            //
            // colRealName
            //
            this.colRealName.DataPropertyName = "RealName";
            this.colRealName.FillWeight = 110F;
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
            this.colCommission.DataPropertyName = "Commission";
            this.colCommission.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colCommission.FillWeight = 90F;
            this.colCommission.HeaderText = "佣金";
            this.colCommission.Name = "colCommission";
            this.colCommission.ReadOnly = true;
            //
            // lblSummary
            //
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSummary.Location = new System.Drawing.Point(14, 564);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(185, 17);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "合计：0 笔，成交总额 0.00 元";
            //
            // FrmStatPerf
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnRefresh);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmStatPerf";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "业务员业绩统计";
            this.Load += new System.EventHandler(this.FrmStatPerf_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRealName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDealCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalDealPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommission;
        private System.Windows.Forms.Label lblSummary;
    }
}
