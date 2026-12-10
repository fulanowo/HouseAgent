using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 登录窗体：验证码生成、非空校验、账号密码数据库校验，登录成功后把用户信息交给主窗体。
    /// </summary>
    public partial class FrmLogin : Form
    {
        /// <summary>验证码字符池，去掉了 0/O、1/I 等容易混淆的字符。</summary>
        private const string CodeChars = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

        private static readonly Random Random = new Random();

        private readonly UserService _userService = new UserService();

        /// <summary>当前验证码（4 位）。</summary>
        private string validCode = string.Empty;

        /// <summary>登录成功后得到的用户信息；登录失败或取消时为 null。</summary>
        public User LoginUser { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
            CreateCode();
        }

        #region 验证码

        /// <summary>随机生成 4 位验证码并绘制到 picCode 上。</summary>
        private void CreateCode()
        {
            validCode = string.Empty;
            for (int i = 0; i < 4; i++)
            {
                validCode += CodeChars[Random.Next(CodeChars.Length)];
            }

            int width = Math.Max(120, picCode.Width);
            int height = Math.Max(32, picCode.Height);
            Bitmap bmp = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.Clear(Color.FromArgb(246, 247, 249));

                // 背景噪点
                for (int i = 0; i < 40; i++)
                {
                    using (SolidBrush dot = new SolidBrush(RandomLightColor()))
                    {
                        g.FillEllipse(dot, Random.Next(width), Random.Next(height), 2, 2);
                    }
                }

                // 干扰线
                for (int i = 0; i < 5; i++)
                {
                    using (Pen pen = new Pen(RandomLightColor(), 1f))
                    {
                        g.DrawLine(pen,
                            Random.Next(width), Random.Next(height),
                            Random.Next(width), Random.Next(height));
                    }
                }

                // 逐字绘制，每个字符随机颜色、字号和倾斜角度
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;

                    float step = width / 4f;
                    for (int i = 0; i < validCode.Length; i++)
                    {
                        using (Font font = new Font("Arial", 17f + Random.Next(0, 3), FontStyle.Bold))
                        using (SolidBrush brush = new SolidBrush(RandomDarkColor()))
                        {
                            GraphicsState state = g.Save();
                            g.TranslateTransform(step * i + step / 2f, height / 2f);
                            g.RotateTransform(Random.Next(-20, 21));
                            g.DrawString(
                                validCode[i].ToString(),
                                font,
                                brush,
                                new RectangleF(-step / 2f, -height / 2f, step, height),
                                format);
                            g.Restore(state);
                        }
                    }
                }
            }

            Image old = picCode.Image;
            picCode.Image = bmp;
            if (old != null)
            {
                old.Dispose();
            }
        }

        private static Color RandomDarkColor()
        {
            return Color.FromArgb(
                Random.Next(0, 110),
                Random.Next(0, 110),
                Random.Next(0, 110));
        }

        private static Color RandomLightColor()
        {
            return Color.FromArgb(
                Random.Next(150, 220),
                Random.Next(150, 220),
                Random.Next(150, 220));
        }

        private void picCode_Click(object sender, EventArgs e)
        {
            CreateCode();
        }

        private void btnRefreshCode_Click(object sender, EventArgs e)
        {
            CreateCode();
        }

        #endregion

        #region 登录

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUser.Text.Trim();
            string pwd = txtPwd.Text;
            string code = txtCode.Text.Trim();

            // 1. 账号、密码非空
            if (userName.Length == 0)
            {
                ShowWarning("请输入账号！", txtUser);
                return;
            }

            if (pwd.Length == 0)
            {
                ShowWarning("请输入密码！", txtPwd);
                return;
            }

            // 2. 验证码非空、比对
            if (code.Length == 0)
            {
                ShowWarning("请输入验证码！", txtCode);
                return;
            }

            if (!string.Equals(code, validCode, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "验证码不正确，请重新输入！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Clear();
                CreateCode();
                txtCode.Focus();
                return;
            }

            // 3. 数据库校验
            try
            {
                if (!_userService.Login(userName, pwd))
                {
                    MessageBox.Show(this, "账号或密码错误，请重新输入！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPwd.SelectAll();
                    txtPwd.Focus();
                    txtCode.Clear();
                    CreateCode();
                    return;
                }

                DataTable table = _userService.GetByUserName(userName);
                if (table.Rows.Count == 0)
                {
                    MessageBox.Show(this, "读取用户信息失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow row = table.Rows[0];
                User user = new User
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    UserName = Convert.ToString(row["UserName"]),
                    Pwd = Convert.ToString(row["Pwd"]),
                    RealName = Convert.ToString(row["RealName"]),
                    Role = Convert.ToString(row["Role"])
                };

                LoginUser = user;
                WriteLoginLog(user);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "登录失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                CreateCode();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowWarning(string message, Control focus)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focus != null)
            {
                focus.Focus();
                TextBox textBox = focus as TextBox;
                if (textBox != null)
                {
                    textBox.SelectAll();
                }
            }
        }

        /// <summary>写登录日志；日志失败不影响登录流程。</summary>
        private static void WriteLoginLog(User user)
        {
            try
            {
                SysLog.Create(
                    user.UserId,
                    "登录",
                    "Users",
                    DateTime.Now,
                    string.Format("账号 {0} 登录系统", user.UserName));
            }
            catch
            {
                // 日志表不可用时忽略，保证登录可用。
            }
        }

        #endregion
    }
}
