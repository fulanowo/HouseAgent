namespace HouseAgentSystem
{
    partial class FrmHouseAdd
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblCommunity = new System.Windows.Forms.Label();
            this.txtCommunity = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.cboDirection = new System.Windows.Forms.ComboBox();
            this.lblRentSell = new System.Windows.Forms.Label();
            this.cboRentSell = new System.Windows.Forms.ComboBox();
            this.lblHouseType = new System.Windows.Forms.Label();
            this.cboHouseType = new System.Windows.Forms.ComboBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.txtFloor = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.lblHouseStatus = new System.Windows.Forms.Label();
            this.cboHouseStatus = new System.Windows.Forms.ComboBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.cboCustName = new System.Windows.Forms.ComboBox();
            this.picHouse = new System.Windows.Forms.PictureBox();
            this.btnSelectImg = new System.Windows.Forms.Button();
            this.btnClearImg = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHouse)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(820, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "新增房源";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // groupBox1
            //
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblCommunity);
            this.groupBox1.Controls.Add(this.txtCommunity);
            this.groupBox1.Controls.Add(this.lblArea);
            this.groupBox1.Controls.Add(this.txtArea);
            this.groupBox1.Controls.Add(this.lblDirection);
            this.groupBox1.Controls.Add(this.cboDirection);
            this.groupBox1.Controls.Add(this.lblRentSell);
            this.groupBox1.Controls.Add(this.cboRentSell);
            this.groupBox1.Controls.Add(this.lblHouseType);
            this.groupBox1.Controls.Add(this.cboHouseType);
            this.groupBox1.Controls.Add(this.lblFloor);
            this.groupBox1.Controls.Add(this.txtFloor);
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.txtPrice);
            this.groupBox1.Controls.Add(this.lblRemark);
            this.groupBox1.Controls.Add(this.txtRemark);
            this.groupBox1.Controls.Add(this.lblHouseStatus);
            this.groupBox1.Controls.Add(this.cboHouseStatus);
            this.groupBox1.Controls.Add(this.lblCustName);
            this.groupBox1.Controls.Add(this.cboCustName);
            this.groupBox1.Controls.Add(this.picHouse);
            this.groupBox1.Controls.Add(this.btnSelectImg);
            this.groupBox1.Controls.Add(this.btnClearImg);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.groupBox1.Location = new System.Drawing.Point(30, 75);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(760, 510);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "房源信息录入";
            //
            // lblCommunity
            //
            this.lblCommunity.Location = new System.Drawing.Point(35, 40);
            this.lblCommunity.Name = "lblCommunity";
            this.lblCommunity.Size = new System.Drawing.Size(100, 24);
            this.lblCommunity.TabIndex = 0;
            this.lblCommunity.Text = "小区名称：";
            this.lblCommunity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCommunity
            //
            this.txtCommunity.Location = new System.Drawing.Point(145, 37);
            this.txtCommunity.MaxLength = 50;
            this.txtCommunity.Name = "txtCommunity";
            this.txtCommunity.Size = new System.Drawing.Size(220, 28);
            this.txtCommunity.TabIndex = 1;
            //
            // lblArea
            //
            this.lblArea.Location = new System.Drawing.Point(35, 85);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(100, 24);
            this.lblArea.TabIndex = 2;
            this.lblArea.Text = "面积：";
            this.lblArea.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtArea
            //
            this.txtArea.Location = new System.Drawing.Point(145, 82);
            this.txtArea.MaxLength = 10;
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(220, 28);
            this.txtArea.TabIndex = 3;
            //
            // lblDirection
            //
            this.lblDirection.Location = new System.Drawing.Point(35, 130);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(100, 24);
            this.lblDirection.TabIndex = 4;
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
            this.cboDirection.Location = new System.Drawing.Point(145, 127);
            this.cboDirection.Name = "cboDirection";
            this.cboDirection.Size = new System.Drawing.Size(220, 28);
            this.cboDirection.TabIndex = 5;
            //
            // lblRentSell
            //
            this.lblRentSell.Location = new System.Drawing.Point(35, 175);
            this.lblRentSell.Name = "lblRentSell";
            this.lblRentSell.Size = new System.Drawing.Size(100, 24);
            this.lblRentSell.TabIndex = 6;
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
            this.cboRentSell.Location = new System.Drawing.Point(145, 172);
            this.cboRentSell.Name = "cboRentSell";
            this.cboRentSell.Size = new System.Drawing.Size(220, 28);
            this.cboRentSell.TabIndex = 7;
            this.cboRentSell.SelectedIndexChanged += new System.EventHandler(this.cboRentSell_SelectedIndexChanged);
            //
            // lblHouseType
            //
            this.lblHouseType.Location = new System.Drawing.Point(35, 220);
            this.lblHouseType.Name = "lblHouseType";
            this.lblHouseType.Size = new System.Drawing.Size(100, 24);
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
            this.cboHouseType.Location = new System.Drawing.Point(145, 217);
            this.cboHouseType.Name = "cboHouseType";
            this.cboHouseType.Size = new System.Drawing.Size(220, 28);
            this.cboHouseType.TabIndex = 9;
            //
            // lblFloor
            //
            this.lblFloor.Location = new System.Drawing.Point(35, 265);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(100, 24);
            this.lblFloor.TabIndex = 10;
            this.lblFloor.Text = "楼层：";
            this.lblFloor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtFloor
            //
            this.txtFloor.Location = new System.Drawing.Point(145, 262);
            this.txtFloor.MaxLength = 20;
            this.txtFloor.Name = "txtFloor";
            this.txtFloor.Size = new System.Drawing.Size(220, 28);
            this.txtFloor.TabIndex = 11;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(35, 310);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 24);
            this.lblPrice.TabIndex = 12;
            this.lblPrice.Text = "价格：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPrice
            //
            this.txtPrice.Location = new System.Drawing.Point(145, 307);
            this.txtPrice.MaxLength = 14;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(220, 28);
            this.txtPrice.TabIndex = 13;
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(35, 355);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(100, 24);
            this.lblRemark.TabIndex = 14;
            this.lblRemark.Text = "备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.Location = new System.Drawing.Point(145, 352);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(300, 110);
            this.txtRemark.TabIndex = 15;
            //
            // lblHouseStatus
            //
            this.lblHouseStatus.Location = new System.Drawing.Point(455, 310);
            this.lblHouseStatus.Name = "lblHouseStatus";
            this.lblHouseStatus.Size = new System.Drawing.Size(90, 24);
            this.lblHouseStatus.TabIndex = 16;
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
            this.cboHouseStatus.Location = new System.Drawing.Point(550, 307);
            this.cboHouseStatus.Name = "cboHouseStatus";
            this.cboHouseStatus.Size = new System.Drawing.Size(170, 28);
            this.cboHouseStatus.TabIndex = 17;
            //
            // lblCustName
            //
            this.lblCustName.Location = new System.Drawing.Point(455, 355);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(90, 24);
            this.lblCustName.TabIndex = 18;
            this.lblCustName.Text = "客户姓名：";
            this.lblCustName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustName
            //
            this.cboCustName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustName.DropDownWidth = 280;
            this.cboCustName.FormattingEnabled = true;
            this.cboCustName.Location = new System.Drawing.Point(550, 352);
            this.cboCustName.Name = "cboCustName";
            this.cboCustName.Size = new System.Drawing.Size(170, 28);
            this.cboCustName.TabIndex = 19;
            //
            // picHouse
            //
            this.picHouse.BackColor = System.Drawing.Color.White;
            this.picHouse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHouse.Location = new System.Drawing.Point(480, 35);
            this.picHouse.Name = "picHouse";
            this.picHouse.Size = new System.Drawing.Size(240, 180);
            this.picHouse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHouse.TabIndex = 20;
            this.picHouse.TabStop = false;
            //
            // btnSelectImg
            //
            this.btnSelectImg.Location = new System.Drawing.Point(480, 225);
            this.btnSelectImg.Name = "btnSelectImg";
            this.btnSelectImg.Size = new System.Drawing.Size(240, 32);
            this.btnSelectImg.TabIndex = 21;
            this.btnSelectImg.Text = "选择图片...";
            this.btnSelectImg.UseVisualStyleBackColor = true;
            this.btnSelectImg.Click += new System.EventHandler(this.btnSelectImg_Click);
            //
            // btnClearImg
            //
            this.btnClearImg.Location = new System.Drawing.Point(480, 262);
            this.btnClearImg.Name = "btnClearImg";
            this.btnClearImg.Size = new System.Drawing.Size(240, 28);
            this.btnClearImg.TabIndex = 22;
            this.btnClearImg.Text = "清除图片";
            this.btnClearImg.UseVisualStyleBackColor = true;
            this.btnClearImg.Click += new System.EventHandler(this.btnClearImg_Click);
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(265, 615);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(110, 38);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(445, 615);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmHouseAdd
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(820, 680);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(780, 640);
            this.Name = "FrmHouseAdd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "新增房源";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHouse)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblCommunity;
        private System.Windows.Forms.TextBox txtCommunity;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox cboDirection;
        private System.Windows.Forms.Label lblRentSell;
        private System.Windows.Forms.ComboBox cboRentSell;
        private System.Windows.Forms.Label lblHouseType;
        private System.Windows.Forms.ComboBox cboHouseType;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.TextBox txtFloor;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label lblHouseStatus;
        private System.Windows.Forms.ComboBox cboHouseStatus;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.ComboBox cboCustName;
        private System.Windows.Forms.PictureBox picHouse;
        private System.Windows.Forms.Button btnSelectImg;
        private System.Windows.Forms.Button btnClearImg;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}