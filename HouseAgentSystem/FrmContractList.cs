using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 合同信息管理窗体：按编号、合同类型、房源、金额、签约日期、业务员、房东客户、
    /// 求租/求售客户和备注查询合同，并可修改、删除合同。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmContractList : Form
    {
        private readonly ContractService _contractService = new ContractService();
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly UserService _userService = new UserService();

        private DataTable _table;
        private DataTable _houses;
        private DataTable _customers;
        private DataTable _users;
        private ContractFilter _filter = new ContractFilter();
        private bool _loading;

        public FrmContractList()
        {
            InitializeComponent();
        }

        private void FrmContractList_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询合同并刷新表格；主窗体在新增合同后可调用。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectContractId)
        {
            try
            {
                _loading = true;

                DataTable contracts = _contractService.GetDetails();
                AddDisplayColumns(contracts);
                _customers = _customerService.GetAll();
                _users = _userService.GetAll();
                _houses = _houseService.GetAll();
                _table = contracts;

                dgvContract.DataSource = _table;
                BindFilterCombos();
                SyncFilterControls();

                _loading = false;
                // 初次进入/新增后不自动选中行，合同编号输入框保持可输入；
                // 查找、修改后仍按 selectContractId 重新选中。
                ApplyFilter(selectContractId, selectContractId > 0);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载合同信息失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddDisplayColumns(DataTable table)
        {
            table.Columns.Add("DealDay", typeof(string));
            table.Columns.Add("HouseDisplay", typeof(string));

            foreach (DataRow row in table.Rows)
            {
                DateTime dealDate = Convert.ToDateTime(row["DealDate"]);
                row["DealDay"] = dealDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                row["HouseDisplay"] = Convert.ToString(row["HouseId"]) + " - " + Convert.ToString(row["Community"]);

                if (row.IsNull("LandlordName") || Convert.ToString(row["LandlordName"]).Length == 0)
                {
                    row["LandlordName"] = "（未登记）";
                }
            }
        }

        #region 查询条件

        private void BindFilterCombos()
        {
            DataTable houseChoices = new DataTable();
            houseChoices.Columns.Add("HouseId", typeof(int));
            houseChoices.Columns.Add("DisplayName", typeof(string));
            houseChoices.Rows.Add(0, "全部房源");
            if (_houses != null)
            {
                foreach (DataRow row in _houses.Rows)
                {
                    int houseId = Convert.ToInt32(row["HouseId"]);
                    houseChoices.Rows.Add(houseId, houseId + " - " + Convert.ToString(row["Community"]));
                }
            }

            cboHouse.DataSource = houseChoices;
            cboHouse.DisplayMember = "DisplayName";
            cboHouse.ValueMember = "HouseId";

            DataTable userChoices = new DataTable();
            userChoices.Columns.Add("UserId", typeof(int));
            userChoices.Columns.Add("DisplayName", typeof(string));
            userChoices.Rows.Add(0, "全部业务员");
            if (_users != null)
            {
                foreach (DataRow row in _users.Rows)
                {
                    int userId = Convert.ToInt32(row["UserId"]);
                    string realName = Convert.ToString(row["RealName"]).Trim();
                    string userName = Convert.ToString(row["UserName"]).Trim();
                    userChoices.Rows.Add(userId,
                        realName.Length == 0 ? userName : realName + "（" + userName + "）");
                }
            }

            cboUser.DataSource = userChoices;
            cboUser.DisplayMember = "DisplayName";
            cboUser.ValueMember = "UserId";

            DataTable buyerChoices = new DataTable();
            buyerChoices.Columns.Add("CustId", typeof(int));
            buyerChoices.Columns.Add("DisplayName", typeof(string));
            buyerChoices.Rows.Add(0, "全部客户");
            AddCustomerChoices(buyerChoices);

            cboBuyer.DataSource = buyerChoices;
            cboBuyer.DisplayMember = "DisplayName";
            cboBuyer.ValueMember = "CustId";

            DataTable landlordChoices = new DataTable();
            landlordChoices.Columns.Add("CustId", typeof(int));
            landlordChoices.Columns.Add("DisplayName", typeof(string));
            landlordChoices.Rows.Add(-1, "全部房东");
            landlordChoices.Rows.Add(0, "（未登记房东）");
            AddCustomerChoices(landlordChoices);

            cboLandlord.DataSource = landlordChoices;
            cboLandlord.DisplayMember = "DisplayName";
            cboLandlord.ValueMember = "CustId";
        }

        private void AddCustomerChoices(DataTable choices)
        {
            if (_customers == null)
            {
                return;
            }

            foreach (DataRow row in _customers.Rows)
            {
                string name = Convert.ToString(row["CustName"]).Trim();
                string type = Convert.ToString(row["CustType"]).Trim();
                choices.Rows.Add(Convert.ToInt32(row["CustId"]),
                    type.Length == 0 ? name + "（未分类）" : name + "（" + type + "）");
            }
        }

        /// <summary>下拉框数据源重建后，把上一次生效的查询条件重新选回控件。</summary>
        private void SyncFilterControls()
        {
            bool oldLoading = _loading;
            _loading = true;

            cboConType.SelectedIndex = _filter.ContractType == "出租" ? 1
                : _filter.ContractType == "出售" ? 2 : 0;
            SelectComboValue(cboHouse, _filter.HouseId);
            SelectComboValue(cboUser, _filter.UserId);
            SelectComboValue(cboBuyer, _filter.BuyerId);
            SelectComboValue(cboLandlord, _filter.LandlordId.HasValue ? _filter.LandlordId.Value : -1);

            txtContractId.Text = _filter.ContractId > 0
                ? _filter.ContractId.ToString(CultureInfo.InvariantCulture) : string.Empty;
            SetContractIdReadOnly(false);
            txtPrice.Text = _filter.Price.HasValue
                ? _filter.Price.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtRemark.Text = _filter.Remark ?? string.Empty;

            DateTime targetDate = _filter.Date.HasValue ? _filter.Date.Value.Date : DateTime.Today;
            if (targetDate < dtpSignDate.MinDate)
            {
                targetDate = dtpSignDate.MinDate;
            }
            else if (targetDate > dtpSignDate.MaxDate)
            {
                targetDate = dtpSignDate.MaxDate;
            }

            dtpSignDate.Value = targetDate;
            dtpSignDate.Checked = _filter.Date.HasValue;

            _loading = oldLoading;
        }

        private static void SelectComboValue(ComboBox combo, int value)
        {
            if (combo.Items.Count == 0)
            {
                return;
            }

            string member = combo.ValueMember;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                DataRowView view = combo.Items[i] as DataRowView;
                if (view == null)
                {
                    continue;
                }

                object cell = view[member];
                if (cell != null && cell != DBNull.Value && Convert.ToInt32(cell) == value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.SelectedIndex = 0;
        }

        private static int GetComboValue(ComboBox combo)
        {
            if (combo.SelectedIndex < 0 || combo.SelectedItem == null)
            {
                return 0;
            }

            DataRowView view = combo.SelectedItem as DataRowView;
            if (view == null)
            {
                return 0;
            }

            object cell = view[combo.ValueMember];
            return cell == null || cell == DBNull.Value ? 0 : Convert.ToInt32(cell);
        }

        private void SetContractIdReadOnly(bool readOnly)
        {
            txtContractId.ReadOnly = readOnly;
            txtContractId.BackColor = readOnly ? System.Drawing.SystemColors.Control : System.Drawing.SystemColors.Window;
        }

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            ContractFilter filter = ReadFilterFromControls();
            if (filter == null)
            {
                return;
            }

            _filter = filter;
            ApplyFilter(GetSelectedContractId());
        }

        /// <summary>读取并校验当前查询控件；条件非法时给出提示并返回 null。</summary>
        private ContractFilter ReadFilterFromControls()
        {
            ContractFilter filter = new ContractFilter();

            string idText = txtContractId.Text.Trim();
            if (idText.Length > 0)
            {
                int contractId;
                if (!int.TryParse(idText, NumberStyles.None, CultureInfo.InvariantCulture, out contractId)
                    || contractId <= 0)
                {
                    UiHelper.ShowWarning(this, "合同编号必须是大于 0 的整数！", txtContractId);
                    return null;
                }

                filter.ContractId = contractId;
            }

            if (txtPrice.Text.Trim().Length > 0)
            {
                decimal price;
                if (!UiHelper.TryParseMoney(txtPrice.Text, out price) || price < 0)
                {
                    UiHelper.ShowWarning(this, "合同金额必须是非负数字！", txtPrice);
                    return null;
                }

                filter.Price = price;
            }

            filter.ContractType = cboConType.SelectedIndex > 0
                ? Convert.ToString(cboConType.SelectedItem) : string.Empty;

            int houseId = GetComboValue(cboHouse);
            filter.HouseId = houseId > 0 ? houseId : 0;

            int userId = GetComboValue(cboUser);
            filter.UserId = userId > 0 ? userId : 0;

            int buyerId = GetComboValue(cboBuyer);
            filter.BuyerId = buyerId > 0 ? buyerId : 0;

            int landlordValue = GetComboValue(cboLandlord);
            filter.LandlordId = landlordValue < 0 ? (int?)null : landlordValue;

            filter.Date = dtpSignDate.Checked ? (DateTime?)dtpSignDate.Value.Date : null;
            filter.Remark = txtRemark.Text.Trim();

            return filter;
        }

        private void ApplyFilter(int selectContractId, bool selectFirst = true)
        {
            if (_table == null)
            {
                return;
            }

            _loading = true;
            try
            {
                _table.DefaultView.RowFilter = BuildFilterExpression(_filter);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "查询条件有误：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int count = _table.DefaultView.Count;
            lblCount.Text = "共 " + count + " 条合同";

            if (count == 0)
            {
                dgvContract.ClearSelection();
                dgvContract.CurrentCell = null;
                _loading = false;
                SyncFilterControls();
                return;
            }

            int rowIndex = selectContractId > 0 ? FindRowIndex(selectContractId) : -1;
            if (rowIndex < 0 && selectFirst)
            {
                rowIndex = 0;
            }

            if (rowIndex < 0)
            {
                dgvContract.ClearSelection();
                dgvContract.CurrentCell = null;
                _loading = false;
                SyncFilterControls();
                return;
            }

            dgvContract.ClearSelection();
            dgvContract.Rows[rowIndex].Selected = true;
            dgvContract.CurrentCell = dgvContract.Rows[rowIndex].Cells["colContractId"];
            _loading = false;

            ShowDetail(dgvContract.Rows[rowIndex]);
        }

        private static string BuildFilterExpression(ContractFilter filter)
        {
            List<string> conditions = new List<string>();

            if (filter.ContractId > 0)
            {
                conditions.Add("ContractId = " + filter.ContractId.ToString(CultureInfo.InvariantCulture));
            }

            if (!string.IsNullOrEmpty(filter.ContractType))
            {
                conditions.Add("ContractType = '" + filter.ContractType.Replace("'", "''") + "'");
            }

            if (filter.HouseId > 0)
            {
                conditions.Add("HouseId = " + filter.HouseId.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.UserId > 0)
            {
                conditions.Add("UserId = " + filter.UserId.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.BuyerId > 0)
            {
                conditions.Add("CustId = " + filter.BuyerId.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.LandlordId.HasValue)
            {
                conditions.Add(filter.LandlordId.Value == 0
                    ? "LandlordId IS NULL"
                    : "LandlordId = " + filter.LandlordId.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.Price.HasValue)
            {
                conditions.Add("DealPrice = " + filter.Price.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.Date.HasValue)
            {
                conditions.Add("DealDay = '" + filter.Date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "'");
            }

            if (!string.IsNullOrEmpty(filter.Remark))
            {
                conditions.Add("Remark LIKE '%" + UiHelper.EscapeLike(filter.Remark) + "%'");
            }

            return string.Join(" AND ", conditions.ToArray());
        }

        private int FindRowIndex(int contractId)
        {
            if (contractId <= 0)
            {
                return -1;
            }

            foreach (DataGridViewRow row in dgvContract.Rows)
            {
                int current;
                if (int.TryParse(Convert.ToString(row.Cells["colContractId"].Value), out current)
                    && current == contractId)
                {
                    return row.Index;
                }
            }

            return -1;
        }

        private int GetSelectedContractId()
        {
            if (dgvContract.CurrentRow == null)
            {
                return 0;
            }

            int contractId;
            return int.TryParse(Convert.ToString(dgvContract.CurrentRow.Cells["colContractId"].Value), out contractId)
                ? contractId : 0;
        }

        private DataRow FindHouse(int houseId)
        {
            if (_houses == null)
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

        #endregion

        #region 详情联动

        private void dgvContract_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            DataGridViewRow row = dgvContract.CurrentRow;
            if (row == null)
            {
                return;
            }

            ShowDetail(row);
        }

        private void ShowDetail(DataGridViewRow row)
        {
            DataRowView view = row == null ? null : row.DataBoundItem as DataRowView;
            if (view == null)
            {
                return;
            }

            DataRow data = view.Row;
            bool oldLoading = _loading;
            _loading = true;
            try
            {
                txtContractId.Text = Convert.ToString(data["ContractId"]);
                SetContractIdReadOnly(true);

                UiHelper.SelectText(cboConType, Convert.ToString(data["ContractType"]));
                SelectComboValue(cboHouse, Convert.ToInt32(data["HouseId"]));
                SelectComboValue(cboUser, Convert.ToInt32(data["UserId"]));
                SelectComboValue(cboBuyer, Convert.ToInt32(data["CustId"]));
                SelectComboValue(cboLandlord,
                    data.IsNull("LandlordId") ? 0 : Convert.ToInt32(data["LandlordId"]));

                txtPrice.Text = Convert.ToDecimal(data["DealPrice"]).ToString("0.00");
                dtpSignDate.Value = Convert.ToDateTime(data["DealDate"]);
                txtRemark.Text = Convert.ToString(data["Remark"]);
            }
            finally
            {
                _loading = oldLoading;
            }
        }

        #endregion

        #region 工具栏

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            int contractId = GetSelectedContractId();
            if (contractId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要修改的合同！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string contractType = cboConType.SelectedIndex > 0
                ? Convert.ToString(cboConType.SelectedItem) : string.Empty;
            if (contractType.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择合同类型！", cboConType);
                return;
            }

            int houseId = GetComboValue(cboHouse);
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
                UiHelper.ShowWarning(this, "合同类型与所选房源的租售类型不一致，请选择匹配的房源！", cboHouse);
                return;
            }

            int custId = GetComboValue(cboBuyer);
            if (custId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择求租/求售客户！", cboBuyer);
                return;
            }

            int userId = GetComboValue(cboUser);
            if (userId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择业务员！", cboUser);
                return;
            }

            int ownerId = GetComboValue(cboLandlord);
            if (ownerId < 0)
            {
                UiHelper.ShowWarning(this, "请选择房东客户！", cboLandlord);
                return;
            }

            decimal dealPrice;
            if (!UiHelper.TryParseMoney(txtPrice.Text, out dealPrice) || dealPrice <= 0)
            {
                UiHelper.ShowWarning(this, "合同金额必须是大于 0 的数字！", txtPrice);
                return;
            }

            if (dealPrice > 99999999.99m)
            {
                UiHelper.ShowWarning(this, "合同金额不能超过 99999999.99！", txtPrice);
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
                bool updated = _contractService.Update(
                    contractId, houseId, custId, userId, dealPrice,
                    dtpSignDate.Value.Date, remark);

                if (!updated)
                {
                    MessageBox.Show(this, "修改失败：该合同可能已被删除，请刷新后重试。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SyncHouseOwner(houseId, ownerId);
                MessageBox.Show(this, "合同信息修改成功！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadData(contractId);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "修改失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "修改失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>修改合同时若改选了房东客户，同步更新所选房源的 House.CustId。</summary>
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

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            int contractId = GetSelectedContractId();
            if (contractId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要删除的合同！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                string.Format("确定要删除合同编号 {0} 吗？删除后不可恢复。", contractId),
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (_contractService.Delete(contractId))
                {
                    MessageBox.Show(this, "合同信息已删除！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                }
                else
                {
                    MessageBox.Show(this, "删除失败：该合同可能已被删除。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "删除失败：该合同已被佣金记录引用，请先处理关联数据。",
                    "无法删除",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "删除失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            _loading = true;
            _filter = new ContractFilter();
            SyncFilterControls();

            if (_table != null)
            {
                _table.DefaultView.RowFilter = string.Empty;
            }

            dgvContract.ClearSelection();
            dgvContract.CurrentCell = null;
            lblCount.Text = "共 " + dgvContract.Rows.Count + " 条合同";
            _loading = false;

            SetContractIdReadOnly(false);
            txtContractId.Focus();
        }

        #endregion

        /// <summary>保存一次“查找”时生效的查询条件；选中行后详情写回控件不影响该快照。</summary>
        private sealed class ContractFilter
        {
            public int ContractId;
            public string ContractType = string.Empty;
            public int HouseId;
            public int UserId;
            public int BuyerId;
            public int? LandlordId;
            public decimal? Price;
            public DateTime? Date;
            public string Remark = string.Empty;
        }
    }
}
