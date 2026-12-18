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
    /// 房源综合查询窗体：按编号、小区、房型、租售类型、状态、价格和房东客户筛选房源。
    /// 选中房源后只读显示面积、楼层、朝向、备注和图片。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmHouseSearch : Form
    {
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();

        private DataTable _table;
        private DataTable _customers;
        private HouseFilter _filter = new HouseFilter();
        private bool _loading;

        public FrmHouseSearch()
        {
            InitializeComponent();
        }

        private void FrmHouseSearch_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新读取房源和房东客户数据，按当前查询条件刷新。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectHouseId)
        {
            try
            {
                _loading = true;

                _customers = _customerService.GetAll();
                DataTable houses = _houseService.GetAll();
                AddOwnerNameColumn(houses, _customers);
                _table = houses;

                dgvHouse.DataSource = _table;
                BindLandlordChoices();
                SyncFilterControls();

                _loading = false;
                ApplyFilter(selectHouseId);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载房源查询数据失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddOwnerNameColumn(DataTable houses, DataTable customers)
        {
            Dictionary<int, string> names = new Dictionary<int, string>();
            if (customers != null)
            {
                foreach (DataRow customer in customers.Rows)
                {
                    names[Convert.ToInt32(customer["CustId"])] = Convert.ToString(customer["CustName"]);
                }
            }

            houses.Columns.Add("OwnerName", typeof(string));
            foreach (DataRow house in houses.Rows)
            {
                string name;
                if (house["CustId"] == DBNull.Value)
                {
                    house["OwnerName"] = "（未登记）";
                }
                else if (names.TryGetValue(Convert.ToInt32(house["CustId"]), out name))
                {
                    house["OwnerName"] = name;
                }
                else
                {
                    house["OwnerName"] = "（未登记）";
                }
            }
        }

        private void BindLandlordChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("CustId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(-1, "全部房东");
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

            cboLandlord.DataSource = choices;
            cboLandlord.DisplayMember = "DisplayName";
            cboLandlord.ValueMember = "CustId";
        }

        private void SyncFilterControls()
        {
            bool oldLoading = _loading;
            _loading = true;

            txtHouseId.Text = _filter.HouseId > 0
                ? _filter.HouseId.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtCommunity.Text = _filter.Community ?? string.Empty;
            txtPrice.Text = _filter.Price.HasValue
                ? _filter.Price.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;

            SelectFixedComboText(cboHouseType, _filter.HouseType);
            SelectFixedComboText(cboRentSell, _filter.RentSell);
            SelectFixedComboText(cboHouseStatus, _filter.HouseStatus);
            SelectComboValue(cboLandlord, _filter.LandlordId.HasValue ? _filter.LandlordId.Value : -1);

            _loading = oldLoading;
        }

        private static void SelectFixedComboText(ComboBox combo, string text)
        {
            if (combo.Items.Count == 0)
            {
                return;
            }

            if (string.IsNullOrEmpty(text))
            {
                combo.SelectedIndex = 0;
                return;
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.GetItemText(combo.Items[i]), text, StringComparison.Ordinal))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.SelectedIndex = 0;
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

        #region 查询

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            HouseFilter filter = ReadFilterFromControls();
            if (filter == null)
            {
                return;
            }

            _filter = filter;
            ApplyFilter(GetSelectedHouseId());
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

        /// <summary>读取并校验当前查询控件；条件非法时给出提示并返回 null。</summary>
        private HouseFilter ReadFilterFromControls()
        {
            HouseFilter filter = new HouseFilter();

            string idText = txtHouseId.Text.Trim();
            if (idText.Length > 0)
            {
                int houseId;
                if (!int.TryParse(idText, NumberStyles.None, CultureInfo.InvariantCulture, out houseId)
                    || houseId <= 0)
                {
                    UiHelper.ShowWarning(this, "房源编号必须是大于 0 的整数！", txtHouseId);
                    return null;
                }

                filter.HouseId = houseId;
            }

            if (txtPrice.Text.Trim().Length > 0)
            {
                decimal price;
                if (!UiHelper.TryParseMoney(txtPrice.Text, out price) || price <= 0)
                {
                    UiHelper.ShowWarning(this, "价格必须是大于 0 的数字！", txtPrice);
                    return null;
                }

                filter.Price = price;
            }

            filter.Community = txtCommunity.Text.Trim();
            filter.HouseType = cboHouseType.SelectedIndex > 0
                ? Convert.ToString(cboHouseType.SelectedItem) : string.Empty;
            filter.RentSell = cboRentSell.SelectedIndex > 0
                ? Convert.ToString(cboRentSell.SelectedItem) : string.Empty;
            filter.HouseStatus = cboHouseStatus.SelectedIndex > 0
                ? Convert.ToString(cboHouseStatus.SelectedItem) : string.Empty;

            int landlordValue = GetComboValue(cboLandlord);
            filter.LandlordId = landlordValue < 0 ? (int?)null : landlordValue;

            return filter;
        }

        private void ApplyFilter(int selectHouseId)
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
            lblCount.Text = "共 " + count + " 条房源";

            if (count == 0)
            {
                dgvHouse.ClearSelection();
                dgvHouse.CurrentCell = null;
                _loading = false;
                ClearDetails();
                SyncFilterControls();
                return;
            }

            int rowIndex = FindRowIndex(selectHouseId);
            if (rowIndex < 0)
            {
                rowIndex = 0;
            }

            dgvHouse.ClearSelection();
            dgvHouse.Rows[rowIndex].Selected = true;
            dgvHouse.CurrentCell = dgvHouse.Rows[rowIndex].Cells["colHouseId"];
            _loading = false;

            ShowDetail(dgvHouse.Rows[rowIndex]);
        }

        private static string BuildFilterExpression(HouseFilter filter)
        {
            List<string> conditions = new List<string>();

            if (filter.HouseId > 0)
            {
                conditions.Add("HouseId = " + filter.HouseId.ToString(CultureInfo.InvariantCulture));
            }

            if (!string.IsNullOrEmpty(filter.Community))
            {
                conditions.Add("Community LIKE '%" + UiHelper.EscapeLike(filter.Community) + "%'");
            }

            if (!string.IsNullOrEmpty(filter.HouseType))
            {
                conditions.Add("HouseType = '" + filter.HouseType.Replace("'", "''") + "'");
            }

            if (!string.IsNullOrEmpty(filter.RentSell))
            {
                conditions.Add("RentSell = '" + filter.RentSell.Replace("'", "''") + "'");
            }

            if (!string.IsNullOrEmpty(filter.HouseStatus))
            {
                conditions.Add("HouseStatus = '" + filter.HouseStatus.Replace("'", "''") + "'");
            }

            if (filter.Price.HasValue)
            {
                conditions.Add("Price = " + filter.Price.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.LandlordId.HasValue)
            {
                conditions.Add(filter.LandlordId.Value == 0
                    ? "CustId IS NULL"
                    : "CustId = " + filter.LandlordId.Value.ToString(CultureInfo.InvariantCulture));
            }

            return string.Join(" AND ", conditions.ToArray());
        }

        private int FindRowIndex(int houseId)
        {
            if (houseId <= 0)
            {
                return -1;
            }

            foreach (DataGridViewRow row in dgvHouse.Rows)
            {
                int current;
                if (int.TryParse(Convert.ToString(row.Cells["colHouseId"].Value), out current)
                    && current == houseId)
                {
                    return row.Index;
                }
            }

            return -1;
        }

        private int GetSelectedHouseId()
        {
            if (dgvHouse.CurrentRow == null)
            {
                return 0;
            }

            int houseId;
            return int.TryParse(Convert.ToString(dgvHouse.CurrentRow.Cells["colHouseId"].Value), out houseId)
                ? houseId : 0;
        }

        #endregion

        #region 详情

        private void dgvHouse_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            DataGridViewRow row = dgvHouse.CurrentRow;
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
            txtArea.Text = FormatNumber(data["Area"], "0.##");
            txtFloor.Text = Convert.ToString(data["Floor"]);
            txtDirection.Text = Convert.ToString(data["Direction"]);
            txtRemark.Text = Convert.ToString(data["Remark"]);
            ImageStore.SetPicture(pboxImg, Convert.ToString(data["ImgPath"]));
        }

        private void ClearDetails()
        {
            txtArea.Clear();
            txtFloor.Clear();
            txtDirection.Clear();
            txtRemark.Clear();
            ImageStore.SetPicture(pboxImg, null);
        }

        private static string FormatNumber(object value, string format)
        {
            return value == null || value == DBNull.Value
                ? string.Empty
                : Convert.ToDecimal(value).ToString(format);
        }

        #endregion

        #region 工具栏

        private void tsbClear_Click(object sender, EventArgs e)
        {
            _loading = true;
            _filter = new HouseFilter();
            SyncFilterControls();

            if (_table != null)
            {
                _table.DefaultView.RowFilter = string.Empty;
            }

            dgvHouse.ClearSelection();
            dgvHouse.CurrentCell = null;
            ClearDetails();
            lblCount.Text = "共 " + dgvHouse.Rows.Count + " 条房源";
            _loading = false;

            txtHouseId.Focus();
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        /// <summary>保存一次“查找”时生效的查询条件，选中行后显示的详情不参与查询。</summary>
        private sealed class HouseFilter
        {
            public int HouseId;
            public string Community = string.Empty;
            public string HouseType = string.Empty;
            public string RentSell = string.Empty;
            public string HouseStatus = string.Empty;
            public int? LandlordId;
            public decimal? Price;
        }
    }
}
