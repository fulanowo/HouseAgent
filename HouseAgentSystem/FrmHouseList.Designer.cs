namespace HouseAgentSystem
{
    partial class FrmHouseList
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
            this.groupQuery = new System.Windows.Forms.GroupBox();
            this.lblQueryCommunity = new System.Windows.Forms.Label();
            this.txtQueryCommunity = new System.Windows.Forms.TextBox();
            this.lblQueryHouseType = new System.Windows.Forms.Label();
            this.cboQueryHouseType = new System.Windows.Forms.ComboBox();
            this.lblQueryStatus = new System.Windows.Forms.Label();
            this.cboQueryHouseStatus = new System.Windows.Forms.ComboBox();
            this.lblQueryRentSell = new System.Windows.Forms.Label();
            this.cboQueryRentSell = new System.Windows.Forms.ComboBox();
            this.lblQueryHint = new System.Windows.Forms.Label();
            this.dgvHouse = new System.Windows.Forms.DataGridView();
            this.colHouseId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommunity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDirection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRentSell = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHouseStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImgPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblCommunity = new System.Windows.Forms.Label();
            this.txtCommunity = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.txtFloor = new System.Windows.Forms.TextBox();
            this.lblHouseType = new System.Windows.Forms.Label();
            this.cboHouseType = new System.Windows.Forms.ComboBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.cboDirection = new System.Windows.Forms.ComboBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.cboCustName = new System.Windows.Forms.ComboBox();
            this.lblHouseStatus = new System.Windows.Forms.Label();
            this.cboHouseStatus = new System.Windows.Forms.ComboBox();
            this.lblRentSell = new System.Windows.Forms.Label();
            this.cboRentSell = new System.Windows.Forms.ComboBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.picHouse = new System.Windows.Forms.PictureBox();
            this.btnSelectImg = new System.Windows.Forms.Button();
            this.btnClearImg = new System.Windows.Forms.Button();
            this.toolStrip1.SuspendLayout();
            this.groupQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouse)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHouse)).BeginInit();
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
            // groupQuery
            //
            this.groupQuery.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupQuery.Controls.Add(this.lblQueryCommunity);
            this.groupQuery.Controls.Add(this.txtQueryCommunity);
            this.groupQuery.Controls.Add(this.lblQueryHouseType);
            this.groupQuery.Controls.Add(this.cboQueryHouseType);
            this.groupQuery.Controls.Add(this.lblQueryStatus);
            this.groupQuery.Controls.Add(this.cboQueryHouseStatus);
            this.groupQuery.Controls.Add(this.lblQueryRentSell);
            this.groupQuery.Controls.Add(this.cboQueryRentSell);
            this.groupQuery.Controls.Add(this.lblQueryHint);
            this.groupQuery.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.groupQuery.Location = new System.Drawing.Point(20, 70);
            this.groupQuery.Name = "groupQuery";
            this.groupQuery.Size = new System.Drawing.Size(910, 80);
            this.groupQuery.TabIndex = 1;
            this.groupQuery.TabStop = false;
            this.groupQuery.Text = "查询条件";
            //
            // lblQueryCommunity
            //
            this.lblQueryCommunity.Location = new System.Drawing.Point(15, 26);
            this.lblQueryCommunity.Name = "lblQueryCommunity";
            this.lblQueryCommunity.Size = new System.Drawing.Size(55, 24);
            this.lblQueryCommunity.TabIndex = 0;
            this.lblQueryCommunity.Text = "小区：";
            this.lblQueryCommunity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtQueryCommunity
            //
            this.txtQueryCommunity.Location = new System.Drawing.Point(75, 23);
            this.txtQueryCommunity.MaxLength = 50;
            this.txtQueryCommunity.Name = "txtQueryCommunity";
            this.txtQueryCommunity.Size = new System.Drawing.Size(150, 24);
            this.txtQueryCommunity.TabIndex = 1;
            this.txtQueryCommunity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQueryCommunity_KeyDown);
            //
            // lblQueryHouseType
            //
            this.lblQueryHouseType.Location = new System.Drawing.Point(250, 26);
            this.lblQueryHouseType.Name = "lblQueryHouseType";
            this.lblQueryHouseType.Size = new System.Drawing.Size(55, 24);
            this.lblQueryHouseType.TabIndex = 2;
            this.lblQueryHouseType.Text = "房型：";
            this.lblQueryHouseType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboQueryHouseType
            //
            this.cboQueryHouseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQueryHouseType.FormattingEnabled = true;
            this.cboQueryHouseType.Items.AddRange(new object[] {
            "全部",
            "一室一厅",
            "两室一厅",
            "两室两厅",
            "三室两厅",
            "四室两厅",
            "别墅",
            "二室一厅",
            "三室二厅"});
            this.cboQueryHouseType.Location = new System.Drawing.Point(310, 23);
            this.cboQueryHouseType.Name = "cboQueryHouseType";
            this.cboQueryHouseType.Size = new System.Drawing.Size(120, 24);
            this.cboQueryHouseType.TabIndex = 3;
            //
            // lblQueryStatus
            //
            this.lblQueryStatus.Location = new System.Drawing.Point(455, 26);
            this.lblQueryStatus.Name = "lblQueryStatus";
            this.lblQueryStatus.Size = new System.Drawing.Size(80, 24);
            this.lblQueryStatus.TabIndex = 4;
            this.lblQueryStatus.Text = "房源状态：";
            this.lblQueryStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboQueryHouseStatus
            //
            this.cboQueryHouseStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQueryHouseStatus.FormattingEnabled = true;
            this.cboQueryHouseStatus.Items.AddRange(new object[] {
            "全部",
            "待售",
            "待租",
            "已售",
            "已租"});
            this.cboQueryHouseStatus.Location = new System.Drawing.Point(540, 23);
            this.cboQueryHouseStatus.Name = "cboQueryHouseStatus";
            this.cboQueryHouseStatus.Size = new System.Drawing.Size(120, 24);
            this.cboQueryHouseStatus.TabIndex = 5;
            //
            // lblQueryRentSell
            //
            this.lblQueryRentSell.Location = new System.Drawing.Point(685, 26);
            this.lblQueryRentSell.Name = "lblQueryRentSell";
            this.lblQueryRentSell.Size = new System.Drawing.Size(80, 24);
            this.lblQueryRentSell.TabIndex = 6;
            this.lblQueryRentSell.Text = "租售类型：";
            this.lblQueryRentSell.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboQueryRentSell
            //
            this.cboQueryRentSell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQueryRentSell.FormattingEnabled = true;
            this.cboQueryRentSell.Items.AddRange(new object[] {
            "全部",
            "出售",
            "出租"});
            this.cboQueryRentSell.Location = new System.Drawing.Point(770, 23);
            this.cboQueryRentSell.Name = "cboQueryRentSell";
            this.cboQueryRentSell.Size = new System.Drawing.Size(120, 24);
            this.cboQueryRentSell.TabIndex = 7;
            //
            // lblQueryHint
            //
            this.lblQueryHint.AutoSize = true;
            this.lblQueryHint.ForeColor = System.Drawing.Color.Gray;
            this.lblQueryHint.Location = new System.Drawing.Point(15, 55);
            this.lblQueryHint.Name = "lblQueryHint";
            this.lblQueryHint.Size = new System.Drawing.Size(263, 17);
            this.lblQueryHint.TabIndex = 8;
            this.lblQueryHint.Text = "选择条件后点击工具栏“查找”应用筛选";
            //
            // dgvHouse
            //
            this.dgvHouse.AllowUserToAddRows = false;
            this.dgvHouse.AllowUserToDeleteRows = false;
            this.dgvHouse.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHouse.AutoGenerateColumns = false;
            this.dgvHouse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHouse.BackgroundColor = System.Drawing.Color.White;
            this.dgvHouse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHouse.ColumnHeadersHeight = 32;
            this.dgvHouse.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHouseId,
            this.colCommunity,
            this.colHouseType,
            this.colArea,
            this.colFloor,
            this.colDirection,
            this.colPrice,
            this.colRentSell,
            this.colHouseStatus,
            this.colCustName,
            this.colImgPath,
            this.colRemark,
            this.colCustId});
            this.dgvHouse.Location = new System.Drawing.Point(20, 160);
            this.dgvHouse.MultiSelect = false;
            this.dgvHouse.Name = "dgvHouse";
            this.dgvHouse.ReadOnly = true;
            this.dgvHouse.RowHeadersVisible = false;
            this.dgvHouse.RowTemplate.Height = 28;
            this.dgvHouse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHouse.Size = new System.Drawing.Size(910, 200);
            this.dgvHouse.TabIndex = 2;
            this.dgvHouse.SelectionChanged += new System.EventHandler(this.dgvHouse_SelectionChanged);
            this.dgvHouse.CurrentCellChanged += new System.EventHandler(this.dgvHouse_SelectionChanged);
            //
            // colHouseId
            //
            this.colHouseId.DataPropertyName = "HouseId";
            this.colHouseId.FillWeight = 45F;
            this.colHouseId.HeaderText = "编号";
            this.colHouseId.Name = "colHouseId";
            this.colHouseId.ReadOnly = true;
            //
            // colCommunity
            //
            this.colCommunity.DataPropertyName = "Community";
            this.colCommunity.FillWeight = 120F;
            this.colCommunity.HeaderText = "小区";
            this.colCommunity.Name = "colCommunity";
            this.colCommunity.ReadOnly = true;
            //
            // colHouseType
            //
            this.colHouseType.DataPropertyName = "HouseType";
            this.colHouseType.FillWeight = 80F;
            this.colHouseType.HeaderText = "房型";
            this.colHouseType.Name = "colHouseType";
            this.colHouseType.ReadOnly = true;
            //
            // colArea
            //
            this.colArea.DataPropertyName = "Area";
            this.colArea.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colArea.DefaultCellStyle.Format = "0.##";
            this.colArea.FillWeight = 55F;
            this.colArea.HeaderText = "面积";
            this.colArea.Name = "colArea";
            this.colArea.ReadOnly = true;
            //
            // colFloor
            //
            this.colFloor.DataPropertyName = "Floor";
            this.colFloor.FillWeight = 55F;
            this.colFloor.HeaderText = "楼层";
            this.colFloor.Name = "colFloor";
            this.colFloor.ReadOnly = true;
            //
            // colDirection
            //
            this.colDirection.DataPropertyName = "Direction";
            this.colDirection.FillWeight = 50F;
            this.colDirection.HeaderText = "朝向";
            this.colDirection.Name = "colDirection";
            this.colDirection.ReadOnly = true;
            //
            // colPrice
            //
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.DefaultCellStyle.Format = "N2";
            this.colPrice.FillWeight = 80F;
            this.colPrice.HeaderText = "价格";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            //
            // colRentSell
            //
            this.colRentSell.DataPropertyName = "RentSell";
            this.colRentSell.FillWeight = 60F;
            this.colRentSell.HeaderText = "租售";
            this.colRentSell.Name = "colRentSell";
            this.colRentSell.ReadOnly = true;
            //
            // colHouseStatus
            //
            this.colHouseStatus.DataPropertyName = "HouseStatus";
            this.colHouseStatus.FillWeight = 60F;
            this.colHouseStatus.HeaderText = "状态";
            this.colHouseStatus.Name = "colHouseStatus";
            this.colHouseStatus.ReadOnly = true;
            //
            // colCustName
            //
            this.colCustName.DataPropertyName = "CustName";
            this.colCustName.FillWeight = 75F;
            this.colCustName.HeaderText = "客户";
            this.colCustName.Name = "colCustName";
            this.colCustName.ReadOnly = true;
            //
            // colImgPath
            //
            this.colImgPath.DataPropertyName = "ImgPath";
            this.colImgPath.HeaderText = "图片路径";
            this.colImgPath.Name = "colImgPath";
            this.colImgPath.ReadOnly = true;
            this.colImgPath.Visible = false;
            //
            // colRemark
            //
            this.colRemark.DataPropertyName = "Remark";
            this.colRemark.HeaderText = "备注";
            this.colRemark.Name = "colRemark";
            this.colRemark.ReadOnly = true;
            this.colRemark.Visible = false;
            //
            // colCustId
            //
            this.colCustId.DataPropertyName = "CustId";
            this.colCustId.HeaderText = "客户编号";
            this.colCustId.Name = "colCustId";
            this.colCustId.ReadOnly = true;
            this.colCustId.Visible = false;
            //
            // groupBox1
            //
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblCommunity);
            this.groupBox1.Controls.Add(this.txtCommunity);
            this.groupBox1.Controls.Add(this.lblArea);
            this.groupBox1.Controls.Add(this.txtArea);
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.txtPrice);
            this.groupBox1.Controls.Add(this.lblFloor);
            this.groupBox1.Controls.Add(this.txtFloor);
            this.groupBox1.Controls.Add(this.lblHouseType);
            this.groupBox1.Controls.Add(this.cboHouseType);
            this.groupBox1.Controls.Add(this.lblDirection);
            this.groupBox1.Controls.Add(this.cboDirection);
            this.groupBox1.Controls.Add(this.lblCustName);
            this.groupBox1.Controls.Add(this.cboCustName);
            this.groupBox1.Controls.Add(this.lblHouseStatus);
            this.groupBox1.Controls.Add(this.cboHouseStatus);
            this.groupBox1.Controls.Add(this.lblRentSell);
            this.groupBox1.Controls.Add(this.cboRentSell);
            this.groupBox1.Controls.Add(this.lblRemark);
            this.groupBox1.Controls.Add(this.txtRemark);
            this.groupBox1.Controls.Add(this.picHouse);
            this.groupBox1.Controls.Add(this.btnSelectImg);
            this.groupBox1.Controls.Add(this.btnClearImg);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.groupBox1.Location = new System.Drawing.Point(20, 370);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(910, 235);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "房源详情（可修改）";
            //
            // lblCommunity
            //
            this.lblCommunity.Location = new System.Drawing.Point(15, 28);
            this.lblCommunity.Name = "lblCommunity";
            this.lblCommunity.Size = new System.Drawing.Size(80, 24);
            this.lblCommunity.TabIndex = 0;
            this.lblCommunity.Text = "小区名称：";
            this.lblCommunity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCommunity
            //
            this.txtCommunity.Location = new System.Drawing.Point(100, 25);
            this.txtCommunity.MaxLength = 50;
            this.txtCommunity.Name = "txtCommunity";
            this.txtCommunity.Size = new System.Drawing.Size(120, 24);
            this.txtCommunity.TabIndex = 1;
            //
            // lblArea
            //
            this.lblArea.Location = new System.Drawing.Point(245, 28);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(80, 24);
            this.lblArea.TabIndex = 2;
            this.lblArea.Text = "面积：";
            this.lblArea.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtArea
            //
            this.txtArea.Location = new System.Drawing.Point(330, 25);
            this.txtArea.MaxLength = 10;
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(100, 24);
            this.txtArea.TabIndex = 3;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(455, 28);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(85, 24);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "价格：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrice
            //
            this.txtPrice.Location = new System.Drawing.Point(545, 25);
            this.txtPrice.MaxLength = 14;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(105, 24);
            this.txtPrice.TabIndex = 5;
            //
            // lblFloor
            //
            this.lblFloor.Location = new System.Drawing.Point(15, 70);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(80, 24);
            this.lblFloor.TabIndex = 6;
            this.lblFloor.Text = "楼层：";
            this.lblFloor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtFloor
            //
            this.txtFloor.Location = new System.Drawing.Point(100, 67);
            this.txtFloor.MaxLength = 20;
            this.txtFloor.Name = "txtFloor";
            this.txtFloor.Size = new System.Drawing.Size(120, 24);
            this.txtFloor.TabIndex = 7;
            //
            // lblHouseType
            //
            this.lblHouseType.Location = new System.Drawing.Point(245, 70);
            this.lblHouseType.Name = "lblHouseType";
            this.lblHouseType.Size = new System.Drawing.Size(80, 24);
            this.lblHouseType.TabIndex = 8;
            this.lblHouseType.Text = "房型：";
            this.lblHouseType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouseType
            //
            this.cboHouseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouseType.FormattingEnabled = true;
            this.cboHouseType.Items.AddRange(new object[] {
            "一室一厅",
            "两室一厅",
            "两室两厅",
            "三室两厅",
            "四室两厅",
            "别墅"});
            this.cboHouseType.Location = new System.Drawing.Point(330, 67);
            this.cboHouseType.Name = "cboHouseType";
            this.cboHouseType.Size = new System.Drawing.Size(100, 24);
            this.cboHouseType.TabIndex = 9;
            //
            // lblDirection
            //
            this.lblDirection.Location = new System.Drawing.Point(455, 70);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(85, 24);
            this.lblDirection.TabIndex = 10;
            this.lblDirection.Text = "朝向：";
            this.lblDirection.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboDirection
            //
            this.cboDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDirection.FormattingEnabled = true;
            this.cboDirection.Items.AddRange(new object[] {
            "（不填）",
            "东",
            "南",
            "西",
            "北",
            "东南",
            "西南",
            "东北",
            "西北"});
            this.cboDirection.Location = new System.Drawing.Point(545, 67);
            this.cboDirection.Name = "cboDirection";
            this.cboDirection.Size = new System.Drawing.Size(105, 24);
            this.cboDirection.TabIndex = 11;
            //
            // lblCustName
            //
            this.lblCustName.Location = new System.Drawing.Point(15, 112);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(80, 24);
            this.lblCustName.TabIndex = 12;
            this.lblCustName.Text = "客户姓名：";
            this.lblCustName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustName
            //
            this.cboCustName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustName.DropDownWidth = 280;
            this.cboCustName.FormattingEnabled = true;
            this.cboCustName.Location = new System.Drawing.Point(100, 109);
            this.cboCustName.Name = "cboCustName";
            this.cboCustName.Size = new System.Drawing.Size(120, 24);
            this.cboCustName.TabIndex = 13;
            //
            // lblHouseStatus
            //
            this.lblHouseStatus.Location = new System.Drawing.Point(245, 112);
            this.lblHouseStatus.Name = "lblHouseStatus";
            this.lblHouseStatus.Size = new System.Drawing.Size(80, 24);
            this.lblHouseStatus.TabIndex = 14;
            this.lblHouseStatus.Text = "房源状态：";
            this.lblHouseStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouseStatus
            //
            this.cboHouseStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouseStatus.FormattingEnabled = true;
            this.cboHouseStatus.Items.AddRange(new object[] {
            "待售",
            "待租",
            "已售",
            "已租"});
            this.cboHouseStatus.Location = new System.Drawing.Point(330, 109);
            this.cboHouseStatus.Name = "cboHouseStatus";
            this.cboHouseStatus.Size = new System.Drawing.Size(100, 24);
            this.cboHouseStatus.TabIndex = 15;
            //
            // lblRentSell
            //
            this.lblRentSell.Location = new System.Drawing.Point(455, 112);
            this.lblRentSell.Name = "lblRentSell";
            this.lblRentSell.Size = new System.Drawing.Size(85, 24);
            this.lblRentSell.TabIndex = 16;
            this.lblRentSell.Text = "租售类型：";
            this.lblRentSell.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboRentSell
            //
            this.cboRentSell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRentSell.FormattingEnabled = true;
            this.cboRentSell.Items.AddRange(new object[] {
            "出售",
            "出租"});
            this.cboRentSell.Location = new System.Drawing.Point(545, 109);
            this.cboRentSell.Name = "cboRentSell";
            this.cboRentSell.Size = new System.Drawing.Size(105, 24);
            this.cboRentSell.TabIndex = 17;
            this.cboRentSell.SelectedIndexChanged += new System.EventHandler(this.cboRentSell_SelectedIndexChanged);
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(15, 154);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(70, 24);
            this.lblRemark.TabIndex = 18;
            this.lblRemark.Text = "备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.Location = new System.Drawing.Point(90, 151);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(420, 55);
            this.txtRemark.TabIndex = 19;
            //
            // picHouse
            //
            this.picHouse.BackColor = System.Drawing.Color.White;
            this.picHouse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHouse.Location = new System.Drawing.Point(700, 20);
            this.picHouse.Name = "picHouse";
            this.picHouse.Size = new System.Drawing.Size(190, 135);
            this.picHouse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHouse.TabIndex = 20;
            this.picHouse.TabStop = false;
            //
            // btnSelectImg
            //
            this.btnSelectImg.Location = new System.Drawing.Point(700, 160);
            this.btnSelectImg.Name = "btnSelectImg";
            this.btnSelectImg.Size = new System.Drawing.Size(190, 28);
            this.btnSelectImg.TabIndex = 21;
            this.btnSelectImg.Text = "选择图片...";
            this.btnSelectImg.UseVisualStyleBackColor = true;
            this.btnSelectImg.Click += new System.EventHandler(this.btnSelectImg_Click);
            //
            // btnClearImg
            //
            this.btnClearImg.Location = new System.Drawing.Point(700, 193);
            this.btnClearImg.Name = "btnClearImg";
            this.btnClearImg.Size = new System.Drawing.Size(190, 28);
            this.btnClearImg.TabIndex = 22;
            this.btnClearImg.Text = "清除图片";
            this.btnClearImg.UseVisualStyleBackColor = true;
            this.btnClearImg.Click += new System.EventHandler(this.btnClearImg_Click);
            //
            // FrmHouseList
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvHouse);
            this.Controls.Add(this.groupQuery);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(880, 570);
            this.Name = "FrmHouseList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "房源信息管理";
            this.Load += new System.EventHandler(this.FrmHouseList_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupQuery.ResumeLayout(false);
            this.groupQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouse)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHouse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.GroupBox groupQuery;
        private System.Windows.Forms.Label lblQueryCommunity;
        private System.Windows.Forms.TextBox txtQueryCommunity;
        private System.Windows.Forms.Label lblQueryHouseType;
        private System.Windows.Forms.ComboBox cboQueryHouseType;
        private System.Windows.Forms.Label lblQueryStatus;
        private System.Windows.Forms.ComboBox cboQueryHouseStatus;
        private System.Windows.Forms.Label lblQueryRentSell;
        private System.Windows.Forms.ComboBox cboQueryRentSell;
        private System.Windows.Forms.Label lblQueryHint;
        private System.Windows.Forms.DataGridView dgvHouse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommunity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDirection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRentSell;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHouseStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImgPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustId;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblCommunity;
        private System.Windows.Forms.TextBox txtCommunity;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.TextBox txtFloor;
        private System.Windows.Forms.Label lblHouseType;
        private System.Windows.Forms.ComboBox cboHouseType;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox cboDirection;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.ComboBox cboCustName;
        private System.Windows.Forms.Label lblHouseStatus;
        private System.Windows.Forms.ComboBox cboHouseStatus;
        private System.Windows.Forms.Label lblRentSell;
        private System.Windows.Forms.ComboBox cboRentSell;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.PictureBox picHouse;
        private System.Windows.Forms.Button btnSelectImg;
        private System.Windows.Forms.Button btnClearImg;
    }
}