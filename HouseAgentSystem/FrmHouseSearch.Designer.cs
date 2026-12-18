namespace HouseAgentSystem
{
    partial class FrmHouseSearch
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
            this.lblHouseId = new System.Windows.Forms.Label();
            this.txtHouseId = new System.Windows.Forms.TextBox();
            this.lblHouseType = new System.Windows.Forms.Label();
            this.cboHouseType = new System.Windows.Forms.ComboBox();
            this.lblHouseStatus = new System.Windows.Forms.Label();
            this.cboHouseStatus = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.txtDirection = new System.Windows.Forms.TextBox();
            this.lblCommunity = new System.Windows.Forms.Label();
            this.txtCommunity = new System.Windows.Forms.TextBox();
            this.lblRentSell = new System.Windows.Forms.Label();
            this.cboRentSell = new System.Windows.Forms.ComboBox();
            this.lblLandlord = new System.Windows.Forms.Label();
            this.cboLandlord = new System.Windows.Forms.ComboBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.txtFloor = new System.Windows.Forms.TextBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.pboxImg = new System.Windows.Forms.PictureBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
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
            this.colOwnerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImgPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pboxImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouse)).BeginInit();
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
            // lblHouseId
            //
            this.lblHouseId.Location = new System.Drawing.Point(12, 72);
            this.lblHouseId.Name = "lblHouseId";
            this.lblHouseId.Size = new System.Drawing.Size(74, 24);
            this.lblHouseId.Text = "房源编号：";
            this.lblHouseId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtHouseId
            //
            this.txtHouseId.Location = new System.Drawing.Point(88, 68);
            this.txtHouseId.MaxLength = 10;
            this.txtHouseId.Name = "txtHouseId";
            this.txtHouseId.Size = new System.Drawing.Size(160, 23);
            this.txtHouseId.TabIndex = 1;
            this.txtHouseId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblHouseType
            //
            this.lblHouseType.Location = new System.Drawing.Point(12, 104);
            this.lblHouseType.Name = "lblHouseType";
            this.lblHouseType.Size = new System.Drawing.Size(74, 24);
            this.lblHouseType.Text = "房型：";
            this.lblHouseType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouseType
            //
            this.cboHouseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouseType.FormattingEnabled = true;
            this.cboHouseType.Items.AddRange(new object[] {
            "全部",
            "一室一厅",
            "两室一厅",
            "两室两厅",
            "三室两厅",
            "四室两厅",
            "别墅",
            "二室一厅",
            "三室二厅"});
            this.cboHouseType.Location = new System.Drawing.Point(88, 100);
            this.cboHouseType.Name = "cboHouseType";
            this.cboHouseType.Size = new System.Drawing.Size(160, 25);
            this.cboHouseType.TabIndex = 3;
            //
            // lblHouseStatus
            //
            this.lblHouseStatus.Location = new System.Drawing.Point(12, 136);
            this.lblHouseStatus.Name = "lblHouseStatus";
            this.lblHouseStatus.Size = new System.Drawing.Size(74, 24);
            this.lblHouseStatus.Text = "房源状态：";
            this.lblHouseStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouseStatus
            //
            this.cboHouseStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouseStatus.FormattingEnabled = true;
            this.cboHouseStatus.Items.AddRange(new object[] {
            "全部",
            "待售",
            "待租",
            "已售",
            "已租"});
            this.cboHouseStatus.Location = new System.Drawing.Point(88, 132);
            this.cboHouseStatus.Name = "cboHouseStatus";
            this.cboHouseStatus.Size = new System.Drawing.Size(160, 25);
            this.cboHouseStatus.TabIndex = 5;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(12, 168);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(74, 24);
            this.lblPrice.Text = "价格：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrice
            //
            this.txtPrice.Location = new System.Drawing.Point(88, 164);
            this.txtPrice.MaxLength = 14;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(160, 23);
            this.txtPrice.TabIndex = 7;
            this.txtPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblDirection
            //
            this.lblDirection.Location = new System.Drawing.Point(12, 200);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(74, 24);
            this.lblDirection.Text = "朝向：";
            this.lblDirection.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDirection
            //
            this.txtDirection.BackColor = System.Drawing.SystemColors.Window;
            this.txtDirection.Location = new System.Drawing.Point(88, 196);
            this.txtDirection.Name = "txtDirection";
            this.txtDirection.ReadOnly = true;
            this.txtDirection.Size = new System.Drawing.Size(160, 23);
            this.txtDirection.TabIndex = 8;
            this.txtDirection.TabStop = false;
            //
            // lblCommunity
            //
            this.lblCommunity.Location = new System.Drawing.Point(12, 232);
            this.lblCommunity.Name = "lblCommunity";
            this.lblCommunity.Size = new System.Drawing.Size(74, 24);
            this.lblCommunity.Text = "小区名称：";
            this.lblCommunity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCommunity
            //
            this.txtCommunity.Location = new System.Drawing.Point(88, 228);
            this.txtCommunity.MaxLength = 50;
            this.txtCommunity.Name = "txtCommunity";
            this.txtCommunity.Size = new System.Drawing.Size(160, 23);
            this.txtCommunity.TabIndex = 9;
            this.txtCommunity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QueryControl_KeyDown);
            //
            // lblRentSell
            //
            this.lblRentSell.Location = new System.Drawing.Point(12, 264);
            this.lblRentSell.Name = "lblRentSell";
            this.lblRentSell.Size = new System.Drawing.Size(74, 24);
            this.lblRentSell.Text = "租售类型：";
            this.lblRentSell.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboRentSell
            //
            this.cboRentSell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRentSell.FormattingEnabled = true;
            this.cboRentSell.Items.AddRange(new object[] {
            "全部",
            "出售",
            "出租"});
            this.cboRentSell.Location = new System.Drawing.Point(88, 260);
            this.cboRentSell.Name = "cboRentSell";
            this.cboRentSell.Size = new System.Drawing.Size(160, 25);
            this.cboRentSell.TabIndex = 11;
            //
            // lblLandlord
            //
            this.lblLandlord.Location = new System.Drawing.Point(12, 296);
            this.lblLandlord.Name = "lblLandlord";
            this.lblLandlord.Size = new System.Drawing.Size(74, 24);
            this.lblLandlord.Text = "房东客户：";
            this.lblLandlord.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboLandlord
            //
            this.cboLandlord.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLandlord.FormattingEnabled = true;
            this.cboLandlord.Location = new System.Drawing.Point(88, 292);
            this.cboLandlord.Name = "cboLandlord";
            this.cboLandlord.Size = new System.Drawing.Size(160, 25);
            this.cboLandlord.TabIndex = 13;
            //
            // lblArea
            //
            this.lblArea.Location = new System.Drawing.Point(270, 72);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(48, 24);
            this.lblArea.Text = "面积：";
            this.lblArea.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtArea
            //
            this.txtArea.BackColor = System.Drawing.SystemColors.Window;
            this.txtArea.Location = new System.Drawing.Point(320, 68);
            this.txtArea.Name = "txtArea";
            this.txtArea.ReadOnly = true;
            this.txtArea.Size = new System.Drawing.Size(90, 23);
            this.txtArea.TabIndex = 14;
            this.txtArea.TabStop = false;
            //
            // lblFloor
            //
            this.lblFloor.Location = new System.Drawing.Point(424, 72);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(48, 24);
            this.lblFloor.Text = "楼层：";
            this.lblFloor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtFloor
            //
            this.txtFloor.BackColor = System.Drawing.SystemColors.Window;
            this.txtFloor.Location = new System.Drawing.Point(474, 68);
            this.txtFloor.Name = "txtFloor";
            this.txtFloor.ReadOnly = true;
            this.txtFloor.Size = new System.Drawing.Size(100, 23);
            this.txtFloor.TabIndex = 15;
            this.txtFloor.TabStop = false;
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(270, 104);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(48, 24);
            this.lblRemark.Text = "备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemark.Location = new System.Drawing.Point(320, 100);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ReadOnly = true;
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(254, 90);
            this.txtRemark.TabIndex = 16;
            this.txtRemark.TabStop = false;
            //
            // pboxImg
            //
            this.pboxImg.BackColor = System.Drawing.Color.White;
            this.pboxImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pboxImg.Location = new System.Drawing.Point(600, 68);
            this.pboxImg.Name = "pboxImg";
            this.pboxImg.Size = new System.Drawing.Size(336, 172);
            this.pboxImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pboxImg.TabIndex = 17;
            this.pboxImg.TabStop = false;
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(12, 322);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(420, 17);
            this.lblHint.TabIndex = 18;
            this.lblHint.Text = "提示：点击“查找”按条件查询；选中行后显示面积、楼层、朝向、备注和图片（只读）。";
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblCount.Location = new System.Drawing.Point(840, 322);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(80, 17);
            this.lblCount.TabIndex = 19;
            this.lblCount.Text = "共 0 条房源";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // dgvHouse
            //
            this.dgvHouse.AllowUserToAddRows = false;
            this.dgvHouse.AllowUserToDeleteRows = false;
            this.dgvHouse.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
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
            this.colOwnerName,
            this.colImgPath,
            this.colRemark,
            this.colCustId});
            this.dgvHouse.Location = new System.Drawing.Point(14, 346);
            this.dgvHouse.MultiSelect = false;
            this.dgvHouse.Name = "dgvHouse";
            this.dgvHouse.ReadOnly = true;
            this.dgvHouse.RowHeadersVisible = false;
            this.dgvHouse.RowTemplate.Height = 28;
            this.dgvHouse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHouse.Size = new System.Drawing.Size(922, 260);
            this.dgvHouse.TabIndex = 20;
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
            // colOwnerName
            //
            this.colOwnerName.DataPropertyName = "OwnerName";
            this.colOwnerName.FillWeight = 85F;
            this.colOwnerName.HeaderText = "房东客户";
            this.colOwnerName.Name = "colOwnerName";
            this.colOwnerName.ReadOnly = true;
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
            // FrmHouseSearch
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.dgvHouse);
            this.Controls.Add(this.pboxImg);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.lblRemark);
            this.Controls.Add(this.txtFloor);
            this.Controls.Add(this.lblFloor);
            this.Controls.Add(this.txtArea);
            this.Controls.Add(this.lblArea);
            this.Controls.Add(this.cboLandlord);
            this.Controls.Add(this.lblLandlord);
            this.Controls.Add(this.cboRentSell);
            this.Controls.Add(this.lblRentSell);
            this.Controls.Add(this.txtCommunity);
            this.Controls.Add(this.lblCommunity);
            this.Controls.Add(this.txtDirection);
            this.Controls.Add(this.lblDirection);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cboHouseStatus);
            this.Controls.Add(this.lblHouseStatus);
            this.Controls.Add(this.cboHouseType);
            this.Controls.Add(this.lblHouseType);
            this.Controls.Add(this.txtHouseId);
            this.Controls.Add(this.lblHouseId);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(900, 590);
            this.Name = "FrmHouseSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "房源综合查询";
            this.Load += new System.EventHandler(this.FrmHouseSearch_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pboxImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbSearch;
        private System.Windows.Forms.ToolStripButton tsbClear;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.Label lblHouseId;
        private System.Windows.Forms.TextBox txtHouseId;
        private System.Windows.Forms.Label lblHouseType;
        private System.Windows.Forms.ComboBox cboHouseType;
        private System.Windows.Forms.Label lblHouseStatus;
        private System.Windows.Forms.ComboBox cboHouseStatus;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.TextBox txtDirection;
        private System.Windows.Forms.Label lblCommunity;
        private System.Windows.Forms.TextBox txtCommunity;
        private System.Windows.Forms.Label lblRentSell;
        private System.Windows.Forms.ComboBox cboRentSell;
        private System.Windows.Forms.Label lblLandlord;
        private System.Windows.Forms.ComboBox cboLandlord;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.TextBox txtFloor;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.PictureBox pboxImg;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblCount;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colOwnerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImgPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemark;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustId;
    }
}
