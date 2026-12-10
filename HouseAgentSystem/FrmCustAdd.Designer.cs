namespace HouseAgentSystem
{
    partial class FrmCustAdd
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
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(720, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "新增客户";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // groupBox1
            //
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.groupBox1.Controls.Add(this.lblRemark);
            this.groupBox1.Controls.Add(this.txtRemark);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.groupBox1.Location = new System.Drawing.Point(60, 80);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(600, 430);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "客户信息录入区";
            //
            // lblCustName
            //
            this.lblCustName.Location = new System.Drawing.Point(70, 35);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(110, 24);
            this.lblCustName.TabIndex = 0;
            this.lblCustName.Text = "客户姓名：";
            this.lblCustName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtCustName
            //
            this.txtCustName.Location = new System.Drawing.Point(190, 32);
            this.txtCustName.MaxLength = 20;
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(320, 28);
            this.txtCustName.TabIndex = 1;
            //
            // lblPhone
            //
            this.lblPhone.Location = new System.Drawing.Point(70, 85);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(110, 24);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "联系电话：";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(190, 82);
            this.txtPhone.MaxLength = 11;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(320, 28);
            this.txtPhone.TabIndex = 3;
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            //
            // lblCustType
            //
            this.lblCustType.Location = new System.Drawing.Point(70, 135);
            this.lblCustType.Name = "lblCustType";
            this.lblCustType.Size = new System.Drawing.Size(110, 24);
            this.lblCustType.TabIndex = 4;
            this.lblCustType.Text = "客户类型：";
            this.lblCustType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboCustType
            //
            this.cboCustType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustType.FormattingEnabled = true;
            this.cboCustType.Items.AddRange(new object[] {
            "求租",
            "出租",
            "求售",
            "出售"});
            this.cboCustType.Location = new System.Drawing.Point(190, 132);
            this.cboCustType.Name = "cboCustType";
            this.cboCustType.Size = new System.Drawing.Size(320, 28);
            this.cboCustType.TabIndex = 5;
            //
            // lblWantType
            //
            this.lblWantType.Location = new System.Drawing.Point(70, 185);
            this.lblWantType.Name = "lblWantType";
            this.lblWantType.Size = new System.Drawing.Size(110, 24);
            this.lblWantType.TabIndex = 6;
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
            this.cboWantType.Location = new System.Drawing.Point(190, 182);
            this.cboWantType.Name = "cboWantType";
            this.cboWantType.Size = new System.Drawing.Size(320, 28);
            this.cboWantType.TabIndex = 7;
            //
            // lblBudget
            //
            this.lblBudget.Location = new System.Drawing.Point(70, 235);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(110, 24);
            this.lblBudget.TabIndex = 8;
            this.lblBudget.Text = "预算金额：";
            this.lblBudget.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtBudget
            //
            this.txtBudget.Location = new System.Drawing.Point(190, 232);
            this.txtBudget.MaxLength = 12;
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(250, 28);
            this.txtBudget.TabIndex = 9;
            //
            // lblBudgetUnit
            //
            this.lblBudgetUnit.AutoSize = true;
            this.lblBudgetUnit.Location = new System.Drawing.Point(450, 236);
            this.lblBudgetUnit.Name = "lblBudgetUnit";
            this.lblBudgetUnit.Size = new System.Drawing.Size(25, 19);
            this.lblBudgetUnit.TabIndex = 10;
            this.lblBudgetUnit.Text = "元";
            //
            // lblRemark
            //
            this.lblRemark.Location = new System.Drawing.Point(70, 285);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(110, 24);
            this.lblRemark.TabIndex = 11;
            this.lblRemark.Text = "需求备注：";
            this.lblRemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // txtRemark
            //
            this.txtRemark.Location = new System.Drawing.Point(190, 282);
            this.txtRemark.MaxLength = 200;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(320, 110);
            this.txtRemark.TabIndex = 12;
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(225, 535);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(110, 38);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(385, 535);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmCustAdd
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(720, 600);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(680, 560);
            this.Name = "FrmCustAdd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "新增客户";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBox1;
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
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}