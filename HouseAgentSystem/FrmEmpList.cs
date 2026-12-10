using System;
using System.Data;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using Microsoft.VisualBasic;

namespace HouseAgentSystem
{
    /// <summary>
    /// 所有员工信息窗体：工具栏操作 + 选中员工详情 + 员工列表。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmEmpList : Form
    {
        private readonly UserService _userService = new UserService();
        private readonly User _currentUser;

        public FrmEmpList()
            : this(null)
        {
        }

        public FrmEmpList(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FrmEmpList_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询全部员工并刷新表格，供主窗体在新增员工后调用。</summary>
        public void ReloadData()
        {
            try
            {
                DataTable table = _userService.GetAll();
                dgvEmp.DataSource = table;

                if (dgvEmp.Rows.Count > 0)
                {
                    dgvEmp.ClearSelection();
                    dgvEmp.Rows[0].Selected = true;
                    dgvEmp.CurrentCell = dgvEmp.Rows[0].Cells["colUserId"];
                }
                else
                {
                    ClearDetail();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载员工信息失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region 表格与详情

        private void dgvEmp_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmp.CurrentRow == null)
            {
                ClearDetail();
                return;
            }

            DataGridViewRow row = dgvEmp.CurrentRow;
            txtUserId.Text = Convert.ToString(row.Cells["colUserId"].Value);
            txtUserName.Text = Convert.ToString(row.Cells["colUserName"].Value);
            txtPwd.Text = Convert.ToString(row.Cells["colPwd"].Value);
            txtRealName.Text = Convert.ToString(row.Cells["colRealName"].Value);

            string role = Convert.ToString(row.Cells["colRole"].Value);
            if (cboRole.Items.Contains(role))
            {
                cboRole.SelectedItem = role;
            }
            else
            {
                cboRole.SelectedIndex = -1;
            }
        }

        /// <summary>密码列不显示明文。</summary>
        private void dgvEmp_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvEmp.Columns[e.ColumnIndex].Name == "colPwd"
                && e.Value != null
                && e.Value != DBNull.Value)
            {
                e.Value = "******";
            }
        }

        private void ClearDetail()
        {
            txtUserId.Clear();
            txtUserName.Clear();
            txtPwd.Clear();
            txtRealName.Clear();
            cboRole.SelectedIndex = -1;
        }

        private int GetSelectedUserId()
        {
            if (dgvEmp.CurrentRow == null)
            {
                return 0;
            }

            int userId;
            return int.TryParse(txtUserId.Text, out userId) ? userId : 0;
        }

        private void SelectRow(int userId)
        {
            foreach (DataGridViewRow row in dgvEmp.Rows)
            {
                if (Convert.ToInt32(row.Cells["colUserId"].Value) == userId)
                {
                    row.Selected = true;
                    dgvEmp.CurrentCell = row.Cells["colUserId"];
                    return;
                }
            }
        }

        #endregion

        #region 工具栏

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            string keyword = Interaction.InputBox(
                "请输入登录账号或真实姓名的关键字（留空显示全部）：",
                "查找员工",
                string.Empty);

            keyword = keyword == null ? string.Empty : keyword.Trim();

            DataTable table = dgvEmp.DataSource as DataTable;
            if (table == null)
            {
                return;
            }

            if (keyword.Length == 0)
            {
                table.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = keyword.Replace("[", "[[]").Replace("'", "''");
            table.DefaultView.RowFilter = string.Format(
                "UserName LIKE '%{0}%' OR RealName LIKE '%{0}%'",
                escaped);
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedUserId();
            if (userId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要修改的员工！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userName = txtUserName.Text.Trim();
            string pwd = txtPwd.Text;
            string realName = txtRealName.Text.Trim();
            string role = cboRole.SelectedItem == null ? string.Empty : cboRole.SelectedItem.ToString();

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
                if (_userService.Update(userId, userName, pwd, realName, role))
                {
                    MessageBox.Show(this, "员工信息修改成功！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                    SelectRow(userId);
                }
                else
                {
                    MessageBox.Show(this, "修改失败：该员工可能已被删除，请刷新后重试。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "修改失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedUserId();
            if (userId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要删除的员工！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentUser != null && userId == _currentUser.UserId)
            {
                MessageBox.Show(this, "不能删除当前登录用户！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userName = txtUserName.Text.Trim();
            DialogResult result = MessageBox.Show(
                this,
                string.Format("确定要删除员工“{0}”吗？删除后不可恢复。", userName),
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (_userService.Delete(userId))
                {
                    MessageBox.Show(this, "员工信息已删除！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                }
                else
                {
                    MessageBox.Show(this, "删除失败：该员工可能已被删除。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "删除失败：" + ex.Message + "\n\n该员工可能已被看房记录、合同或日志引用。",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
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

        #endregion
    }
}
