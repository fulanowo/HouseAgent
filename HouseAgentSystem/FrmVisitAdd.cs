using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 新增看房登记窗体：选择房源、客户、业务员和看房时间并填写备注。
    /// 保存成功后清空录入区，方便连续登记。
    /// </summary>
    public partial class FrmVisitAdd : Form
    {
        private readonly VisitRecordService _visitRecordService = new VisitRecordService();
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly UserService _userService = new UserService();
        private readonly User _loginUser;

        private DataTable _houses;
        private DataTable _customers;
        private DataTable _users;

        public FrmVisitAdd()
            : this(null)
        {
        }

        /// <summary>用当前登录用户初始化“业务员”默认选项。</summary>
        public FrmVisitAdd(User loginUser)
        {
            InitializeComponent();
            _loginUser = loginUser;

            try
            {
                _houses = _houseService.GetAll();
                _customers = _customerService.GetAll();
                _users = _userService.GetAll();
                BindHouseChoices();
                BindCustomerChoices();
                BindUserChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载看房登记所需数据失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ResetForm();
        }

        /// <summary>本次打开期间是否至少成功保存过一条看房记录，供主窗体决定是否刷新列表。</summary>
        public bool HasSaved { get; private set; }

        #region 下拉数据

        private void BindHouseChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("HouseId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "请选择房源");
            if (_houses != null)
            {
                foreach (DataRow row in _houses.Rows)
                {
                    int houseId = Convert.ToInt32(row["HouseId"]);
                    choices.Rows.Add(houseId,
                        houseId + " - " + Convert.ToString(row["Community"]) + "（" + Convert.ToString(row["RentSell"]) + "）");
                }
            }

            cboHouse.DataSource = choices;
            cboHouse.DisplayMember = "DisplayName";
            cboHouse.ValueMember = "HouseId";
        }

        private void BindCustomerChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("CustId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "请选择客户");
            if (_customers != null)
            {
                foreach (DataRow row in _customers.Rows)
                {
                    string name = Convert.ToString(row["CustName"]).Trim();
                    string type = Convert.ToString(row["CustType"]).Trim();
                    choices.Rows.Add(Convert.ToInt32(row["CustId"]),
                        type.Length == 0 ? name + "（未分类）" : name + "（" + type + "）");
                }
            }

            cboCustomer.DataSource = choices;
            cboCustomer.DisplayMember = "DisplayName";
            cboCustomer.ValueMember = "CustId";
        }

        private void BindUserChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("UserId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "请选择业务员");
            if (_users != null)
            {
                foreach (DataRow row in _users.Rows)
                {
                    string realName = Convert.ToString(row["RealName"]).Trim();
                    string role = Convert.ToString(row["Role"]).Trim();
                    choices.Rows.Add(Convert.ToInt32(row["UserId"]),
                        realName + "（" + (role.Length == 0 ? "未分类" : role) + "）");
                }
            }

            cboUser.DataSource = choices;
            cboUser.DisplayMember = "DisplayName";
            cboUser.ValueMember = "UserId";
        }

        private void SelectDefaultUser()
        {
            int loginUserId = _loginUser == null ? 0 : _loginUser.UserId;
            if (loginUserId > 0 && SelectByValue(cboUser, "UserId", loginUserId))
            {
                return;
            }

            cboUser.SelectedIndex = cboUser.Items.Count > 0 ? 0 : -1;
        }

        private static bool SelectByValue(ComboBox combo, string valueMember, int value)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                DataRowView view = combo.Items[i] as DataRowView;
                if (view == null || !view.DataView.Table.Columns.Contains(valueMember))
                {
                    continue;
                }

                object cell = view[valueMember];
                if (cell == null || cell == DBNull.Value)
                {
                    continue;
                }

                int current;
                if (int.TryParse(Convert.ToString(cell), out current) && current == value)
                {
                    combo.SelectedIndex = i;
                    return true;
                }
            }

            return false;
        }

        private static int GetComboId(ComboBox combo, string valueMember)
        {
            if (combo.SelectedIndex < 0 || combo.SelectedItem == null)
            {
                return 0;
            }

            DataRowView view = combo.SelectedItem as DataRowView;
            if (view == null || !view.DataView.Table.Columns.Contains(valueMember))
            {
                return 0;
            }

            object cell = view[valueMember];
            if (cell == null || cell == DBNull.Value)
            {
                return 0;
            }

            int id;
            return int.TryParse(Convert.ToString(cell), out id) ? id : 0;
        }

        #endregion

        #region 保存与清空

        private void btnSave_Click(object sender, EventArgs e)
        {
            int houseId = GetComboId(cboHouse, "HouseId");
            if (houseId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择房源！", cboHouse);
                return;
            }

            int custId = GetComboId(cboCustomer, "CustId");
            if (custId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择客户！", cboCustomer);
                return;
            }

            int userId = GetComboId(cboUser, "UserId");
            if (userId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择业务员！", cboUser);
                return;
            }

            string remark = txtRemark.Text.Trim();
            if (remark.Length > 200)
            {
                UiHelper.ShowWarning(this, "备注长度不能超过 200 个字符！", txtRemark);
                return;
            }

            try
            {
                int visitId = _visitRecordService.Add(houseId, custId, userId, dtpVisitTime.Value, remark);
                if (visitId <= 0)
                {
                    MessageBox.Show(this, "添加失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HasSaved = true;
                MessageBox.Show(this, string.Format("看房登记添加成功！\n看房编号：{0}", visitId), "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "保存失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "保存失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        /// <summary>清空录入并恢复默认值：房源/客户未选择、业务员为当前登录用户、看房时间为当前时间。</summary>
        public void ResetForm()
        {
            cboHouse.SelectedIndex = cboHouse.Items.Count > 0 ? 0 : -1;
            cboCustomer.SelectedIndex = cboCustomer.Items.Count > 0 ? 0 : -1;
            SelectDefaultUser();
            dtpVisitTime.Value = DateTime.Now;
            txtRemark.Clear();
            cboHouse.Focus();
        }

        #endregion
    }
}
