namespace HouseAgentSystem
{
    partial class FrmContractAdd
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
            this.lblConType = new System.Windows.Forms.Label();
            this.cboConType = new System.Windows.Forms.ComboBox();
            this.lblHouse = new System.Windows.Forms.Label();
            this.cboHouse = new System.Windows.Forms.ComboBox();
            this.lblOwnerCust = new System.Windows.Forms.Label();
            this.cboOwnerCust = new System.Windows.Forms.ComboBox();
            this.lblBuyRentCust = new System.Windows.Forms.Label();
            this.cboDealCust = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtDealPrice = new System.Windows.Forms.TextBox();
            this.lblDealDate = new System.Windows.Forms.Label();
            this.dtpDealDate = new System.Windows.Forms.DateTimePicker();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblConType
            //
            this.lblConType.Location = new System.Drawing.Point(150, 34);
            this.lblConType.Name = "lblConType";
            this.lblConType.Size = new System.Drawing.Size(110, 26);
            this.lblConType.TabIndex = 0;
            this.lblConType.Text = "合同类型：";
            this.lblConType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboConType
            //
            this.cboConType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboConType.FormattingEnabled = true;
            this.cboConType.Items.AddRange(new object[] {
            "出租",
            "出售"});
            this.cboConType.Location = new System.Drawing.Point(270, 30);
            this.cboConType.MaxDropDownItems = 2;
            this.cboConType.Name = "cboConType";
            this.cboConType.Size = new System.Drawing.Size(300, 29);
            this.cboConType.TabIndex = 1;
            this.cboConType.SelectedIndexChanged += new System.EventHandler(this.cboConType_SelectedIndexChanged);
            //
            // lblHouse
            //
            this.lblHouse.Location = new System.Drawing.Point(150, 79);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(110, 26);
            this.lblHouse.TabIndex = 2;
            this.lblHouse.Text = "房源：";
            this.lblHouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboHouse
            //
            this.cboHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHouse.DropDownWidth = 420;
            this.cboHouse.FormattingEnabled = true;
            this.cboHouse.Location = new System.Drawing.Point(270, 75);
            this.cboHouse.Name = "cboHouse";
            this.cboHouse.Size = new System.Drawing.Size(300, 29);
            this.cboHouse.TabIndex = 3;
            this.cboHouse.SelectedIndexChanged += new System.EventHandler(this.cboHouse_SelectedIndexChanged);
            //
            // lblOwnerCust
            //
            this.lblOwnerCust.Location = new System.Drawing.Point(150, 124);
            this.lblOwnerCust.Name = "lblOwnerCust";
            this.lblOwnerCust.Size = new System.Drawing.Size(110, 26);
            this.lblOwnerCust.TabIndex = 4;
            this.lblOwnerCust.Text = "房东客户：";
            this.lblOwnerCust.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboOwnerCust
            //
            this.cboOwnerCust.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOwnerCust.FormattingEnabled = true;
            this.cboOwnerCust.Location = new System.Drawing.Point(270, 120);
            this.cboOwnerCust.Name = "cboOwnerCust";
            this.cboOwnerCust.Size = new System.Drawing.Size(300, 29);
            this.cboOwnerCust.TabIndex = 5;
            //
            // lblBuyRentCust
            //
            this.lblBuyRentCust.Location = new System.Drawing.Point(150, 169);
            this.lblBuyRentCust.Name = "lblBuyRentCust";
            this.lblBuyRentCust.Size = new System.Drawing.Size(110, 26);
            this.lblBuyRentCust.TabIndex = 6;
            this.lblBuyRentCust.Text = "成交客户：";
            this.lblBuyRentCust.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboDealCust
            //
            this.cboDealCust.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDealCust.FormattingEnabled = true;
            this.cboDealCust.Location = new System.Drawing.Point(270, 165);
            this.cboDealCust.Name = "cboDealCust";
            this.cboDealCust.Size = new System.Drawing.Size(300, 29);
            this.cboDealCust.TabIndex = 7;
            //
            // lblUser
            //
            this.lblUser.Location = new System.Drawing.Point(150, 214);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(110, 26);
            this.lblUser.TabIndex = 8;
            this.lblUser.Text = "经办业务员：";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboUser
            //
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.Location = new System.Drawing.Point(270, 210);
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(300, 29);
            this.cboUser.TabIndex = 9;
            //
            // lblPrice
            //
            this.lblPrice.Location = new System.Drawing.Point(150, 259);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(110, 26);
            this.lblPrice.TabIndex = 10;
            this.lblPrice.Text = "成交价格：";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtDealPrice
            //
            this.txtDealPrice.Location = new System.Drawing.Point(270, 255);
            this.txtDealPrice.MaxLength = 14;
            this.txtDealPrice.Name = "txtDealPrice";
            this.txtDealPrice.Size = new System.Drawing.Size(300, 29);
            this.txtDealPrice.TabIndex = 11;
            //
            // lblDealDate
            //
            this.lblDealDate.Location = new System.Drawing.Point(150, 304);
            this.lblDealDate.Name = "lblDealDate";
            this.lblDealDate.Size = new System.Drawing.Size(110, 26);
            this.lblDealDate.TabIndex = 12;
            this.lblDealDate.Text = "成交日期：";
            this.lblDealDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dtpDealDate
            //
            this.dtpDealDate.CustomFormat = "yyyy年M月d日";
            this.dtpDealDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDealDate.Location = new System.Drawing.Point(270, 300);
            this.dtpDealDate.Name = "dtpDealDate";
            this.dtpDealDate.Size = new System.Drawing.Size(300, 29);
            this.dtpDealDate.TabIndex = 13;
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(150, 349);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(110, 26);
            this.lblRemark.TabIndex = 14;
            this.lblRemark.Text = "备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.Location = new System.Drawing.Point(270, 345);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(300, 105);
            this.txtRemark.TabIndex = 15;
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(270, 463);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 40);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(440, 463);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 40);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "清空";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(150, 516);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(470, 17);
            this.lblHint.TabIndex = 18;
            this.lblHint.Text = "提示：切换合同类型后，房源和成交客户下拉会按租售类型联动。";
            //
            // FrmContractAdd
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(760, 550);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtRemark);
            this.Controls.Add(this.lblRemark);
            this.Controls.Add(this.dtpDealDate);
            this.Controls.Add(this.lblDealDate);
            this.Controls.Add(this.txtDealPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cboUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.cboDealCust);
            this.Controls.Add(this.lblBuyRentCust);
            this.Controls.Add(this.cboOwnerCust);
            this.Controls.Add(this.lblOwnerCust);
            this.Controls.Add(this.cboHouse);
            this.Controls.Add(this.lblHouse);
            this.Controls.Add(this.cboConType);
            this.Controls.Add(this.lblConType);
            this.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(720, 500);
            this.Name = "FrmContractAdd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "添加合同";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblConType;
        private System.Windows.Forms.ComboBox cboConType;
        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.ComboBox cboHouse;
        private System.Windows.Forms.Label lblOwnerCust;
        private System.Windows.Forms.ComboBox cboOwnerCust;
        private System.Windows.Forms.Label lblBuyRentCust;
        private System.Windows.Forms.ComboBox cboDealCust;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtDealPrice;
        private System.Windows.Forms.Label lblDealDate;
        private System.Windows.Forms.DateTimePicker dtpDealDate;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHint;
    }
}
