namespace HouseAgentSystem
{
    partial class FrmCustList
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
            this.tabCust = new System.Windows.Forms.TabControl();
            this.tabAll = new System.Windows.Forms.TabPage();
            this.tabRent = new System.Windows.Forms.TabPage();
            this.tabLet = new System.Windows.Forms.TabPage();
            this.tabWantBuy = new System.Windows.Forms.TabPage();
            this.tabSell = new System.Windows.Forms.TabPage();
            this.dgvCust = new System.Windows.Forms.DataGridView();
            this.colCustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWantType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBudget = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeedRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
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
            this.lblBudgetUnit = new System.Windows.Forms.Label();
            this.lblNeedRemark = new System.Windows.Forms.Label();
            this.txtNeedRemark = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.tabCust.SuspendLayout();
            this.tabAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCust)).BeginInit();
            this.groupBox1.SuspendLayout();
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
            this.tsbClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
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
            // tabCust
            //
            this.tabCust.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabCust.Controls.Add(this.tabAll);
            this.tabCust.Controls.Add(this.tabRent);
            this.tabCust.Controls.Add(this.tabLet);
            this.tabCust.Controls.Add(this.tabWantBuy);
            this.tabCust.Controls.Add(this.tabSell);
            this.tabCust.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.tabCust.ItemSize = new System.Drawing.Size(76, 26);
            this.tabCust.Location = new System.Drawing.Point(20, 70);
            this.tabCust.Name = "tabCust";
            this.tabCust.SelectedIndex = 0;
            this.tabCust.Size = new System.Drawing.Size(910, 330);
            this.tabCust.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabCust.TabIndex = 1;
            this.tabCust.SelectedIndexChanged += new System.EventHandler(this.tabCust_SelectedIndexChanged);
            //
            // tabAll
            //
            this.tabAll.BackColor = System.Drawing.Color.White;
            this.tabAll.Controls.Add(this.dgvCust);
            this.tabAll.Location = new System.Drawing.Point(4, 30);
            this.tabAll.Name = "tabAll";
            this.tabAll.Padding = new System.Windows.Forms.Padding(3);
            this.tabAll.Size = new System.Drawing.Size(902, 296);
            this.tabAll.TabIndex = 0;
            this.tabAll.Tag = "";
            this.tabAll.Text = "全部";
            //
            // tabRent
            //
            this.tabRent.BackColor = System.Drawing.Color.White;
            this.tabRent.Location = new System.Drawing.Point(4, 30);
            this.tabRent.Name = "tabRent";
            this.tabRent.Padding = new System.Windows.Forms.Padding(3);
            this.tabRent.Size = new System.Drawing.Size(902, 296);
            this.tabRent.TabIndex = 1;
            this.tabRent.Tag = "求租";
            this.tabRent.Text = "求租";
            //
            // tabLet
            //
            this.tabLet.BackColor = System.Drawing.Color.White;
            this.tabLet.Location = new System.Drawing.Point(4, 30);
            this.tabLet.Name = "tabLet";
            this.tabLet.Padding = new System.Windows.Forms.Padding(3);
            this.tabLet.Size = new System.Drawing.Size(902, 296);
            this.tabLet.TabIndex = 2;
            this.tabLet.Tag = "出租";
            this.tabLet.Text = "出租";
            //
            // tabWantBuy
            //
            this.tabWantBuy.BackColor = System.Drawing.Color.White;
            this.tabWantBuy.Location = new System.Drawing.Point(4, 30);
            this.tabWantBuy.Name = "tabWantBuy";
            this.tabWantBuy.Padding = new System.Windows.Forms.Padding(3);
            this.tabWantBuy.Size = new System.Drawing.Size(902, 296);
            this.tabWantBuy.TabIndex = 3;
            this.tabWantBuy.Tag = "求售";
            this.tabWantBuy.Text = "求售";
            //
            // tabSell
            //
            this.tabSell.BackColor = System.Drawing.Color.White;
            this.tabSell.Location = new System.Drawing.Point(4, 30);
            this.tabSell.Name = "tabSell";
            this.tabSell.Padding = new System.Windows.Forms.Padding(3);
            this.tabSell.Size = new System.Drawing.Size(902, 296);
            this.tabSell.TabIndex = 4;
            this.tabSell.Tag = "出售";
            this.tabSell.Text = "出售";
            //
            // dgvCust
            //
            this.dgvCust.AllowUserToAddRows = false;
            this.dgvCust.AllowUserToDeleteRows = false;
            this.dgvCust.AutoGenerateColumns = false;
            this.dgvCust.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCust.BackgroundColor = System.Drawing.Color.White;
            this.dgvCust.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCust.ColumnHeadersHeight = 32;
            this.dgvCust.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustId,
            this.colCustName,
            this.colPhone,
            this.colCustType,
            this.colWantType,
            this.colBudget,
            this.colNeedRemark});
            this.dgvCust.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCust.Location = new System.Drawing.Point(0, 0);
            this.dgvCust.MultiSelect = false;
            this.dgvCust.Name = "dgvCust";
            this.dgvCust.ReadOnly = true;
            this.dgvCust.RowHeadersVisible = false;
            this.dgvCust.RowTemplate.Height = 28;
            this.dgvCust.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCust.Size = new System.Drawing.Size(902, 296);
            this.dgvCust.TabIndex = 0;
            this.dgvCust.Visible = false;
            this.dgvCust.SelectionChanged += new System.EventHandler(this.dgvCust_SelectionChanged);
            this.dgvCust.CurrentCellChanged += new System.EventHandler(this.dgvCust_SelectionChanged);
            //
            // colCustId
            //
            this.colCustId.DataPropertyName = "CustId";
            this.colCustId.FillWeight = 50F;
            this.colCustId.HeaderText = "编号";
            this.colCustId.Name = "colCustId";
            this.colCustId.ReadOnly = true;
            //
            // colCustName
            //
            this.colCustName.DataPropertyName = "CustName";
            this.colCustName.FillWeight = 100F;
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
            // colCustType
            //
            this.colCustType.DataPropertyName = "CustType";
            this.colCustType.DefaultCellStyle.NullValue = "未分类";
            this.colCustType.FillWeight = 75F;
            this.colCustType.HeaderText = "客户类型";
            this.colCustType.Name = "colCustType";
            this.colCustType.ReadOnly = true;
            //
            // colWantType
            //
            this.colWantType.DataPropertyName = "WantType";
            this.colWantType.DefaultCellStyle.NullValue = "不限";
            this.colWantType.FillWeight = 95F;
            this.colWantType.HeaderText = "意向房型";
            this.colWantType.Name = "colWantType";
            this.colWantType.ReadOnly = true;
            //
            // colBudget
            //
            this.colBudget.DataPropertyName = "Budget";
            this.colBudget.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colBudget.DefaultCellStyle.Format = "N2";
            this.colBudget.FillWeight = 90F;
            this.colBudget.HeaderText = "预算金额";
            this.colBudget.Name = "colBudget";
            this.colBudget.ReadOnly = true;
            //
            // colNeedRemark
            //
            this.colNeedRemark.DataPropertyName = "NeedRemark";
            this.colNeedRemark.FillWeight = 180F;
            this.colNeedRemark.HeaderText = "需求备注";
            this.colNeedRemark.Name = "colNeedRemark";
            this.colNeedRemark.ReadOnly = true;
            //
            // groupBox1
            //
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblCustId);
            this.groupBox1.Controls.Add(this.txtCustId);
            this.groupBox1.Controls.Add(this.lblCustName);
            this.groupBox1.Controls.Add(this.txtCustName);
            this.groupBox1.Controls.Add(this.lblPhone);
            this.groupBox1.Controls.Add(this.txtPhone);
            this.groupBox1.Controls.Add(this.lblCustType);
            this.groupBox1.Controls.Add(this.cboCustType);
            this.groupBox1.Controls.Add(this.lblWantType);
            this.groupBox1.Controls.Add(this.cboWantType);
            this.groupBox1.Controls.Add(this.lblBudget);
            this.groupBox1.Controls.Add(this.txtBudget);
            this.groupBox1.Controls.Add(this.lblBudgetUnit);
            this.groupBox1.Controls.Add(this.lblNeedRemark);
            this.groupBox1.Controls.Add(this.txtNeedRemark);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.groupBox1.Location = new System.Drawing.Point(20, 410);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(910, 190);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "客户详情";
            //
            // lblCustId
            //
            this.lblCustId.Location = new System.Drawing.Point(20, 31);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(80, 24);
            this.lblCustId.TabIndex = 0;
            this.lblCustId.Text = "客户编号：";
            this.lblCustId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCustId
            //
            this.txtCustId.BackColor = System.Drawing.Color.White;
            this.txtCustId.Location = new System.Drawing.Point(105, 28);
            this.txtCustId.Name = "txtCustId";
            this.txtCustId.ReadOnly = true;
            this.txtCustId.Size = new System.Drawing.Size(130, 24);
            this.txtCustId.TabIndex = 1;
            //
            // lblCustName
            //
            this.lblCustName.Location = new System.Drawing.Point(255, 31);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(80, 24);
            this.lblCustName.TabIndex = 2;
            this.lblCustName.Text = "客户姓名：";
            this.lblCustName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCustName
            //
            this.txtCustName.Location = new System.Drawing.Point(340, 28);
            this.txtCustName.MaxLength = 20;
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(150, 24);
            this.txtCustName.TabIndex = 3;
            //
            // lblPhone
            //
            this.lblPhone.Location = new System.Drawing.Point(515, 31);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(80, 24);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "联系电话：";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(600, 28);
            this.txtPhone.MaxLength = 11;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(150, 24);
            this.txtPhone.TabIndex = 5;
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            //
            // lblCustType
            //
            this.lblCustType.Location = new System.Drawing.Point(20, 74);
            this.lblCustType.Name = "lblCustType";
            this.lblCustType.Size = new System.Drawing.Size(80, 24);
            this.lblCustType.TabIndex = 6;
            this.lblCustType.Text = "客户类型：";
            this.lblCustType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustType
            //
            this.cboCustType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustType.FormattingEnabled = true;
            this.cboCustType.Items.AddRange(new object[] {
            "未分类",
            "求租",
            "出租",
            "求售",
            "出售"});
            this.cboCustType.Location = new System.Drawing.Point(105, 71);
            this.cboCustType.Name = "cboCustType";
            this.cboCustType.Size = new System.Drawing.Size(130, 24);
            this.cboCustType.TabIndex = 7;
            //
            // lblWantType
            //
            this.lblWantType.Location = new System.Drawing.Point(255, 74);
            this.lblWantType.Name = "lblWantType";
            this.lblWantType.Size = new System.Drawing.Size(80, 24);
            this.lblWantType.TabIndex = 8;
            this.lblWantType.Text = "意向房型：";
            this.lblWantType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboWantType
            //
            this.cboWantType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWantType.FormattingEnabled = true;
            this.cboWantType.Items.AddRange(new object[] {
            "不限",
            "一室一厅",
            "两室一厅",
            "两室两厅",
            "三室两厅",
            "四室两厅",
            "别墅"});
            this.cboWantType.Location = new System.Drawing.Point(340, 71);
            this.cboWantType.Name = "cboWantType";
            this.cboWantType.Size = new System.Drawing.Size(150, 24);
            this.cboWantType.TabIndex = 9;
            //
            // lblBudget
            //
            this.lblBudget.Location = new System.Drawing.Point(515, 74);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(80, 24);
            this.lblBudget.TabIndex = 10;
            this.lblBudget.Text = "预算金额：";
            this.lblBudget.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBudget
            //
            this.txtBudget.Location = new System.Drawing.Point(600, 71);
            this.txtBudget.MaxLength = 12;
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(150, 24);
            this.txtBudget.TabIndex = 11;
            //
            // lblBudgetUnit
            //
            this.lblBudgetUnit.AutoSize = true;
            this.lblBudgetUnit.Location = new System.Drawing.Point(756, 75);
            this.lblBudgetUnit.Name = "lblBudgetUnit";
            this.lblBudgetUnit.Size = new System.Drawing.Size(23, 17);
            this.lblBudgetUnit.TabIndex = 12;
            this.lblBudgetUnit.Text = "元";
            //
            // lblNeedRemark
            //
            this.lblNeedRemark.Location = new System.Drawing.Point(20, 117);
            this.lblNeedRemark.Name = "lblNeedRemark";
            this.lblNeedRemark.Size = new System.Drawing.Size(80, 24);
            this.lblNeedRemark.TabIndex = 13;
            this.lblNeedRemark.Text = "需求备注：";
            this.lblNeedRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtNeedRemark
            //
            this.txtNeedRemark.Location = new System.Drawing.Point(105, 114);
            this.txtNeedRemark.MaxLength = 200;
            this.txtNeedRemark.Multiline = true;
            this.txtNeedRemark.Name = "txtNeedRemark";
            this.txtNeedRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNeedRemark.Size = new System.Drawing.Size(645, 55);
            this.txtNeedRemark.TabIndex = 14;
            //
            // FrmCustList
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tabCust);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(880, 570);
            this.Name = "FrmCustList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "客户列表";
            this.Load += new System.EventHandler(this.FrmCustList_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tabCust.ResumeLayout(false);
            this.tabAll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCust)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.TabControl tabCust;
        private System.Windows.Forms.TabPage tabAll;
        private System.Windows.Forms.TabPage tabRent;
        private System.Windows.Forms.TabPage tabLet;
        private System.Windows.Forms.TabPage tabWantBuy;
        private System.Windows.Forms.TabPage tabSell;
        private System.Windows.Forms.DataGridView dgvCust;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWantType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBudget;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeedRemark;
        private System.Windows.Forms.GroupBox groupBox1;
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
        private System.Windows.Forms.Label lblBudgetUnit;
        private System.Windows.Forms.Label lblNeedRemark;
        private System.Windows.Forms.TextBox txtNeedRemark;
    }
}