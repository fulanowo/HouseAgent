using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 成交合同查询窗体（只读）：按合同编号、房源、成交客户、业务员、合同类型、
    /// 成交金额、签约日期和备注筛选成交合同。选中合同后只读显示房屋信息、
    /// 房东、成交客户、业务员、备注和房屋图片。布局参考 FrmHouseSearch。
    /// </summary>
    public partial class FrmContractSearch : Form
    {
        private readonly ContractService _contractService = new ContractService();
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly UserService _userService = new UserService();

        private DataTable _table;
        private DataTable _houses;
        private DataTable _customers;
        private DataTable _users;
        private readonly Dictionary<int, string> _houseImages = new Dictionary<int, string>();
        private ContractFilter _filter = new ContractFilter();
        private bool _loading;

        public FrmContractSearch()
        {
            InitializeComponent();
        }

        private void FrmContractSearch_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新读取合同及下拉数据，按当前生效的查询条件刷新。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectContractId)
        {
            try
            {
                _loading = true;

                _houses = _houseService.GetAll();
                _customers = _customerService.GetAll();
                _users = _userService.GetAll();
                LoadHouseImagePaths();

                DataTable contracts = _contractService.GetDetails();
                AddDisplayColumns(contracts);
                _table = contracts;

                dgvContract.DataSource = _table;
                BindFilterCombos();
                SyncFilterControls();

                _loading = false;
                ApplyFilter(selectContractId);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载合同查询数据失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHouseImagePaths()
        {
            _houseImages.Clear();
            if (_houses == null)
            {
                return;
            }

            foreach (DataRow house in _houses.Rows)
            {
                _houseImages[Convert.ToInt32(house["HouseId"])] = Convert.ToString(house["ImgPath"]);
            }
        }

        private static void AddDisplayColumns(DataTable contracts)
        {
            contracts.Columns.Add("DealDay", typeof(string));
            contracts.Columns.Add("HouseDisplay", typeof(string));

            foreach (DataRow row in contracts.Rows)
            {
                DateTime dealDate = Convert.ToDateTime(row["DealDate"]);
                row["DealDay"] = dealDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                row["HouseDisplay"] = Convert.ToString(row["HouseId"]) + " - " + Convert.ToString(row["Community"]);

                if (row.IsNull("LandlordName") || Convert.ToString(row["LandlordName"]).Trim().Length == 0)
                {
                    row["LandlordName"] = "（未登记）";
                }
            }
        }

        #region 查询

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

            DataTable buyerChoices = new DataTable();
            buyerChoices.Columns.Add("CustId", typeof(int));
            buyerChoices.Columns.Add("DisplayName", typeof(string));
            buyerChoices.Rows.Add(0, "全部成交客户");
            if (_customers != null)
            {
                foreach (DataRow row in _customers.Rows)
                {
                    string name = Convert.ToString(row["CustName"]).Trim();
                    string type = Convert.ToString(row["CustType"]).Trim();
                    buyerChoices.Rows.Add(Convert.ToInt32(row["CustId"]),
                        type.Length == 0 ? name + "（未分类）" : name + "（" + type + "）");
                }
            }

            cboBuyer.DataSource = buyerChoices;
            cboBuyer.DisplayMember = "DisplayName";
            cboBuyer.ValueMember = "CustId";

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
        }

        private void SyncFilterControls()
        {
            bool oldLoading = _loading;
            _loading = true;

            txtContractId.Text = _filter.ContractId > 0
                ? _filter.ContractId.ToString(CultureInfo.InvariantCulture) : string.Empty;
            SelectComboValue(cboHouse, _filter.HouseId);
            SelectComboValue(cboBuyer, _filter.BuyerId);
            SelectComboValue(cboUser, _filter.UserId);
            cboConType.SelectedIndex = _filter.ContractType == "出租" ? 1
                : _filter.ContractType == "出售" ? 2 : 0;

            txtPrice.Text = _filter.DealPrice.HasValue
                ? _filter.DealPrice.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtRemarkFilter.Text = _filter.Remark ?? string.Empty;

            DateTime targetDate = _filter.DealDate.HasValue ? _filter.DealDate.Value.Date : DateTime.Today;
            if (targetDate < dtpDealDate.MinDate)
            {
                targetDate = dtpDealDate.MinDate;
            }
            else if (targetDate > dtpDealDate.MaxDate)
            {
                targetDate = dtpDealDate.MaxDate;
            }

            dtpDealDate.Value = targetDate;
            dtpDealDate.Checked = _filter.DealDate.HasValue;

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

        private void QueryControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            tsbSearch_Click(sender, e);
        }

        /// <summary>读取并校验当前查询控件；条件非法时提示并返回 null。</summary>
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
                if (!UiHelper.TryParseMoney(txtPrice.Text, out price) || price <= 0)
                {
                    UiHelper.ShowWarning(this, "成交金额必须是大于 0 的数字！", txtPrice);
                    return null;
                }

                filter.DealPrice = price;
            }

            filter.HouseId = GetComboValue(cboHouse);
            filter.BuyerId = GetComboValue(cboBuyer);
            filter.UserId = GetComboValue(cboUser);
            filter.ContractType = cboConType.SelectedIndex > 0
                ? Convert.ToString(cboConType.SelectedItem) : string.Empty;
            filter.DealDate = dtpDealDate.Checked ? (DateTime?)dtpDealDate.Value.Date : null;
            filter.Remark = txtRemarkFilter.Text.Trim();

            return filter;
        }

        private void ApplyFilter(int selectContractId)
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
                ClearDetails();
                SyncFilterControls();
                return;
            }

            int rowIndex = FindRowIndex(selectContractId);
            if (rowIndex < 0)
            {
                rowIndex = 0;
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

            if (filter.HouseId > 0)
            {
                conditions.Add("HouseId = " + filter.HouseId.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.BuyerId > 0)
            {
                conditions.Add("CustId = " + filter.BuyerId.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.UserId > 0)
            {
                conditions.Add("UserId = " + filter.UserId.ToString(CultureInfo.InvariantCulture));
            }

            if (!string.IsNullOrEmpty(filter.ContractType))
            {
                conditions.Add("ContractType = '" + filter.ContractType.Replace("'", "''") + "'");
            }

            if (filter.DealPrice.HasValue)
            {
                conditions.Add("DealPrice = " + filter.DealPrice.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.DealDate.HasValue)
            {
                conditions.Add("DealDay = '" +
                    filter.DealDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "'");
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

        #endregion

        #region 详情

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
            string community = Convert.ToString(data["Community"]);
            string houseType = Convert.ToString(data["HouseType"]);
            string contractType = Convert.ToString(data["ContractType"]);
            txtHouseInfo.Text = community + "（" + houseType + " · " + contractType + "）";
            txtLandlordName.Text = Convert.ToString(data["LandlordName"]);

            string buyerName = Convert.ToString(data["BuyerName"]);
            string buyerType = Convert.ToString(data["BuyerType"]).Trim();
            txtBuyerInfo.Text = buyerType.Length == 0
                ? buyerName + "（未分类）"
                : buyerName + "（" + buyerType + "）";

            string userName = Convert.ToString(data["UserName"]).Trim();
            string loginName = Convert.ToString(data["LoginName"]).Trim();
            txtUserInfo.Text = loginName.Length == 0
                ? userName
                : userName + "（" + loginName + "）";

            txtRemarkDetail.Text = Convert.ToString(data["Remark"]);

            int houseId = Convert.ToInt32(data["HouseId"]);
            string imagePath;
            _houseImages.TryGetValue(houseId, out imagePath);
            ImageStore.SetPicture(pboxImg, imagePath);
        }

        private void ClearDetails()
        {
            txtHouseInfo.Clear();
            txtLandlordName.Clear();
            txtBuyerInfo.Clear();
            txtUserInfo.Clear();
            txtRemarkDetail.Clear();
            ImageStore.SetPicture(pboxImg, null);
        }

        #endregion

        #region 工具栏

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
            ClearDetails();
            lblCount.Text = "共 " + (_table == null ? 0 : _table.Rows.Count) + " 条合同";
            _loading = false;

            txtContractId.Focus();
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        /// <summary>保存一次“查找”时生效的查询条件；选中行的详情不参与查询。</summary>
        private sealed class ContractFilter
        {
            public int ContractId;
            public int HouseId;
            public int BuyerId;
            public int UserId;
            public string ContractType = string.Empty;
            public decimal? DealPrice;
            public DateTime? DealDate;
            public string Remark = string.Empty;
        }
    }
}
