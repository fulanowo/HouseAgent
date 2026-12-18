using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 添加合同窗体：合同类型联动房源（按租售类型）与成交客户（求租/求售），
    /// 选择房源后带出房东客户；保存成功后清空录入区，方便连续录入。
    /// </summary>
    public partial class FrmContractAdd : Form
    {
        private readonly ContractService _contractService = new ContractService();
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly UserService _userService = new UserService();
        private readonly User _loginUser;

        private DataTable _houses;
        private DataTable _customers;
        private DataTable _users;
        private bool _loading = true;

        public FrmContractAdd()
            : this(null)
        {
        }

        /// <summary>用当前登录用户初始化“经办业务员”默认选项。</summary>
        public FrmContractAdd(User loginUser)
        {
            InitializeComponent();
            _loginUser = loginUser;

            _loading = true;
            try
            {
                _houses = _houseService.GetAll();
                _customers = _customerService.GetAll();
                _users = _userService.GetAll();
                BindUserChoices();
                BindOwnerChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载合同录入所需数据失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _loading = false;

            ResetForm();
        }

        /// <summary>本次打开期间是否至少成功保存过一条合同，供主窗体决定是否刷新列表。</summary>
        public bool HasSaved { get; private set; }

        #region 下拉数据与联动

        private void BindUserChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("UserId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));

            if (_users != null)
            {
                foreach (DataRow row in _users.Rows)
                {
                    int userId = Convert.ToInt32(row["UserId"]);
                    string realName = Convert.ToString(row["RealName"]).Trim();
                    string userName = Convert.ToString(row["UserName"]).Trim();
                    string display = realName.Length == 0 ? userName : realName + "（" + userName + "）";
                    choices.Rows.Add(userId, display);
                }
            }

            cboUser.DataSource = choices;
            cboUser.DisplayMember = "DisplayName";
            cboUser.ValueMember = "UserId";
            SelectDefaultUser();
        }

        private void SelectDefaultUser()
        {
            if (cboUser.Items.Count == 0)
            {
                return;
            }

            int loginUserId = _loginUser == null ? 0 : _loginUser.UserId;
            if (loginUserId > 0 && SelectByValue(cboUser, "UserId", loginUserId))
            {
                return;
            }

            cboUser.SelectedIndex = 0;
        }

        private void BindOwnerChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("CustId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "（未登记房东）");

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

            cboOwnerCust.DataSource = choices;
            cboOwnerCust.DisplayMember = "DisplayName";
            cboOwnerCust.ValueMember = "CustId";
            cboOwnerCust.SelectedIndex = 0;
        }

        /// <summary>合同类型切换时，重新按租售类型筛选房源和对应的成交客户。</summary>
        private void UpdateLinkedCombos()
        {
            string contractType = UiHelper.SelectedText(cboConType);

            cboHouse.DataSource = BuildHouseChoices(contractType);
            cboHouse.DisplayMember = "DisplayName";
            cboHouse.ValueMember = "HouseId";
            cboHouse.SelectedIndex = -1;

            cboDealCust.DataSource = BuildDealCustomerChoices(contractType);
            cboDealCust.DisplayMember = "DisplayName";
            cboDealCust.ValueMember = "CustId";
            cboDealCust.SelectedIndex = -1;

            if (cboOwnerCust.Items.Count > 0)
            {
                cboOwnerCust.SelectedIndex = 0;
            }
        }

        private DataTable BuildHouseChoices(string contractType)
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("HouseId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));

            if (_houses == null || contractType.Length == 0)
            {
                return choices;
            }

            foreach (DataRow row in _houses.Rows)
            {
                if (!string.Equals(Convert.ToString(row["RentSell"]), contractType, StringComparison.Ordinal))
                {
                    continue;
                }

                int houseId = Convert.ToInt32(row["HouseId"]);
                string community = Convert.ToString(row["Community"]);
                choices.Rows.Add(houseId, houseId + " - " + community);
            }

            return choices;
        }

        private DataTable BuildDealCustomerChoices(string contractType)
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("CustId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));

            if (_customers == null)
            {
                return choices;
            }

            string wantedType = contractType == "出租" ? "求租" : contractType == "出售" ? "求售" : string.Empty;
            if (wantedType.Length == 0)
            {
                return choices;
            }

            // 先放类型完全匹配的客户，再放早期未分类（CustType 为 NULL）的客户作为兼容。
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (DataRow row in _customers.Rows)
                {
                    string custType = Convert.ToString(row["CustType"]).Trim();
                    bool isMatch = pass == 0
                        ? string.Equals(custType, wantedType, StringComparison.Ordinal)
                        : custType.Length == 0;
                    if (!isMatch)
                    {
                        continue;
                    }

                    string name = Convert.ToString(row["CustName"]).Trim();
                    choices.Rows.Add(Convert.ToInt32(row["CustId"]),
                        name + "（" + (custType.Length == 0 ? "未分类" : custType) + "）");
                }
            }

            return choices;
        }

        private void cboConType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            _loading = true;
            UpdateLinkedCombos();
            _loading = false;
        }

        private void cboHouse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            int houseId = GetComboId(cboHouse, "HouseId");
            int ownerId = 0;
            DataRow house = FindHouse(houseId);
            if (house != null && house["CustId"] != DBNull.Value)
            {
                ownerId = Convert.ToInt32(house["CustId"]);
            }

            if (!SelectByValue(cboOwnerCust, "CustId", ownerId) && cboOwnerCust.Items.Count > 0)
            {
                cboOwnerCust.SelectedIndex = 0;
            }
        }

        private DataRow FindHouse(int houseId)
        {
            if (_houses == null || houseId <= 0)
            {
                return null;
            }

            foreach (DataRow row in _houses.Rows)
            {
                if (Convert.ToInt32(row["HouseId"]) == houseId)
                {
                    return row;
                }
            }

            return null;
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
            string contractType = UiHelper.SelectedText(cboConType);
            if (contractType.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择合同类型！", cboConType);
                return;
            }

            int houseId = GetComboId(cboHouse, "HouseId");
            if (houseId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择房源！", cboHouse);
                return;
            }

            DataRow house = FindHouse(houseId);
            if (house == null)
            {
                UiHelper.ShowWarning(this, "所选房源不存在，请重新选择！", cboHouse);
                return;
            }

            if (!string.Equals(Convert.ToString(house["RentSell"]), contractType, StringComparison.Ordinal))
            {
                UiHelper.ShowWarning(this, "所选房源的租售类型与合同类型不一致，请重新选择房源！", cboHouse);
                return;
            }

            int custId = GetComboId(cboDealCust, "CustId");
            if (custId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择成交客户！", cboDealCust);
                return;
            }

            int userId = GetComboId(cboUser, "UserId");
            if (userId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择经办业务员！", cboUser);
                return;
            }

            decimal dealPrice;
            if (!UiHelper.TryParseMoney(txtDealPrice.Text, out dealPrice) || dealPrice <= 0)
            {
                UiHelper.ShowWarning(this, "成交价格必须是大于 0 的数字！", txtDealPrice);
                return;
            }

            if (dealPrice > 99999999.99m)
            {
                UiHelper.ShowWarning(this, "成交价格不能超过 99999999.99！", txtDealPrice);
                return;
            }

            string remark = txtRemark.Text.Trim();
            if (remark.Length > 200)
            {
                UiHelper.ShowWarning(this, "备注长度不能超过 200 个字符！", txtRemark);
                return;
            }

            int ownerId = GetComboId(cboOwnerCust, "CustId");
            try
            {
                int newContractId = _contractService.Add(
                    houseId, custId, userId, dealPrice, dtpDealDate.Value.Date, remark);

                if (newContractId <= 0)
                {
                    MessageBox.Show(this, "添加失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HasSaved = true;
                SyncHouseOwner(houseId, ownerId);

                MessageBox.Show(this, string.Format("合同信息添加成功！\n合同编号：{0}", newContractId), "提示",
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

        /// <summary>
        /// Contract 表不保存房东字段，房东客户对应 House.CustId。
        /// 如果用户在本次录入中改选了房东客户，同时更新所选房源的所属客户。
        /// </summary>
        private void SyncHouseOwner(int houseId, int ownerId)
        {
            try
            {
                DataTable table = _houseService.GetByHouseId(houseId);
                if (table.Rows.Count == 0)
                {
                    return;
                }

                DataRow house = table.Rows[0];
                int oldOwnerId = house["CustId"] == DBNull.Value ? 0 : Convert.ToInt32(house["CustId"]);
                if (oldOwnerId == ownerId)
                {
                    return;
                }

                bool updated = _houseService.Update(
                    houseId,
                    Convert.ToString(house["Community"]),
                    Convert.ToString(house["HouseType"]),
                    Convert.ToDecimal(house["Area"]),
                    Convert.ToDecimal(house["Price"]),
                    Convert.ToString(house["RentSell"]),
                    Convert.ToString(house["HouseStatus"]),
                    Convert.ToString(house["Floor"]),
                    Convert.ToString(house["Direction"]),
                    Convert.ToString(house["ImgPath"]),
                    Convert.ToString(house["Remark"]),
                    ownerId > 0 ? (int?)ownerId : null);

                if (!updated)
                {
                    MessageBox.Show(this, "合同已保存，但房东客户关联未能更新，请到房源管理中处理。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow cachedHouse = FindHouse(houseId);
                if (cachedHouse != null)
                {
                    cachedHouse["CustId"] = ownerId > 0 ? (object)ownerId : DBNull.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "合同已保存，但房东客户关联更新失败：" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        /// <summary>清空录入并恢复默认值：合同类型出租、经办业务员为当前登录用户、成交日期为今天。</summary>
        private void ResetForm()
        {
            _loading = true;
            if (cboConType.Items.Count > 0)
            {
                cboConType.SelectedIndex = 0;
            }

            SelectDefaultUser();
            txtDealPrice.Clear();
            txtRemark.Clear();
            dtpDealDate.Value = DateTime.Today;
            UpdateLinkedCombos();
            _loading = false;

            cboHouse.Focus();
        }

        #endregion
    }
}
