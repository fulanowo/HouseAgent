namespace HouseAgentSystem
{
    partial class FrmLogin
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
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.picCode = new System.Windows.Forms.PictureBox();
            this.btnRefreshCode = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picCode)).BeginInit();
            this.SuspendLayout();
            //
            // lblUser
            //
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(88, 96);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(59, 20);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "账号：";
            //
            // lblPwd
            //
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(88, 144);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(59, 20);
            this.lblPwd.TabIndex = 2;
            this.lblPwd.Text = "密码：";
            //
            // lblCode
            //
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(74, 192);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(73, 20);
            this.lblCode.TabIndex = 4;
            this.lblCode.Text = "验证码：";
            //
            // txtUser
            //
            this.txtUser.Location = new System.Drawing.Point(150, 92);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(340, 26);
            this.txtUser.TabIndex = 1;
            //
            // txtPwd
            //
            this.txtPwd.Location = new System.Drawing.Point(150, 140);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(340, 26);
            this.txtPwd.TabIndex = 3;
            //
            // txtCode
            //
            this.txtCode.Location = new System.Drawing.Point(150, 188);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(340, 26);
            this.txtCode.TabIndex = 5;
            //
            // picCode
            //
            this.picCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCode.Location = new System.Drawing.Point(500, 184);
            this.picCode.Name = "picCode";
            this.picCode.Size = new System.Drawing.Size(150, 38);
            this.picCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCode.TabIndex = 6;
            this.picCode.TabStop = false;
            this.picCode.Click += new System.EventHandler(this.picCode_Click);
            //
            // btnRefreshCode
            //
            this.btnRefreshCode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshCode.FlatAppearance.BorderSize = 0;
            this.btnRefreshCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(111)))), ((int)(((byte)(186)))));
            this.btnRefreshCode.Location = new System.Drawing.Point(500, 224);
            this.btnRefreshCode.Name = "btnRefreshCode";
            this.btnRefreshCode.Size = new System.Drawing.Size(150, 24);
            this.btnRefreshCode.TabIndex = 7;
            this.btnRefreshCode.Text = "换一张";
            this.btnRefreshCode.UseVisualStyleBackColor = false;
            this.btnRefreshCode.Click += new System.EventHandler(this.btnRefreshCode_Click);
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(176, 292);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(96, 34);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "登录";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // btnExit
            //
            this.btnExit.Location = new System.Drawing.Point(376, 292);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(96, 34);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "退出";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // FrmLogin
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(680, 392);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnRefreshCode);
            this.Controls.Add(this.picCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.lblPwd);
            this.Controls.Add(this.lblUser);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "房屋中介管理系统登录";
            ((System.ComponentModel.ISupportInitialize)(this.picCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.PictureBox picCode;
        private System.Windows.Forms.Button btnRefreshCode;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
    }
}