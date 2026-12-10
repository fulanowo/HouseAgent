using System;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 添加员工信息窗体：录入账号、密码、真实姓名和角色，保存到 Users 表。
    /// </summary>
    public partial class FrmEmpAdd : Form
    {
        private readonly UserService _userService = new UserService();

        public FrmEmpAdd()
        {
            InitializeComponent();
            cboRole.SelectedIndex = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string pwd = txtPwd.Text;
            string realName = txtRealName.Text.Trim();
            string role = cboRole.SelectedItem == null ? string.Empty : cboRole.SelectedItem.ToString();

            // 前端校验与 UserService 的写入校验保持一致，提前给出提示。
            if (userName.Length == 0)
            {
                ShowWarning("请输入登录账号！", txtUserName);
                return;
            }
            if (userName.Length > 20)
            {
                ShowWarning("登录账号长度不能超过 20 个字符！", txtUserName);
                return;
            }
            if (pwd.Length == 0)
            {
                ShowWarning("请输入登录密码！", txtPwd);
                return;
            }
            if (pwd.Length > 50)
            {
                ShowWarning("登录密码长度不能超过 50 个字符！", txtPwd);
                return;
            }
            if (realName.Length == 0)
            {
                ShowWarning("请输入真实姓名！", txtRealName);
                return;
            }
            if (realName.Length > 20)
            {
                ShowWarning("真实姓名长度不能超过 20 个字符！", txtRealName);
                return;
            }
            if (role.Length == 0)
            {
                ShowWarning("请选择角色！", cboRole);
                return;
            }

            try
            {
                if (_userService.Exists(userName))
                {
                    MessageBox.Show(this, "登录账号“" + userName + "”已存在，请更换。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUserName.Focus();
                    txtUserName.SelectAll();
                    return;
                }

                int newUserId = _userService.Add(userName, pwd, realName, role);
                if (newUserId <= 0)
                {
                    MessageBox.Show(this, "添加失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(this, string.Format("员工信息添加成功！\n员工编号：{0}", newUserId), "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "保存失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowWarning(string message, Control focus)
        {
            MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focus == null)
            {
                return;
            }

            focus.Focus();
            TextBox textBox = focus as TextBox;
            if (textBox != null)
            {
                textBox.SelectAll();
            }
        }
    }
}