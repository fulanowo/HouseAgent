using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 客户综合查询窗体：按客户编号、姓名、电话、类型、意向房型、预算上限、成交情况
    /// 和需求说明筛选客户。选中客户后只读显示需求说明、成交笔数、成交总额、
    /// 最近签约日期以及关联成交合同摘要。由主窗体嵌入右侧面板显示，也可单独打开。
    /// </summary>
    public partial class FrmCustomerSearch : Form
    {
        private readonly CustomerService _customerService = new CustomerService();
        private readonly ContractService _contractService = new ContractService();

        private DataTable _table;
        private CustomerFilter _filter = new CustomerFilter();
        private bool _loading;

        public FrmCustomerSearch()
        {
            InitializeComponent();
        }

        private void FrmCustomerSearch_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新读取客户和合同数据，按当前生效的查询条件刷新。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectCustId)
        {
            try
            {
                _loading = true;

                DataTable customers = _customerService.GetAll();
                DataTable contracts = _contractService.GetDetails();
                AddDerivedColumns(customers, contracts);
                _table = customers;

                dgvCustomer.DataSource = _table;
                SyncFilterControls();

                _loading = false;
                ApplyFilter(selectCustId);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载客户查询数据失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>补充界面显示所需的派生列：未分类、不限、成交笔数、成交金额及关联合同摘要。</summary>
        private static void AddDerivedColumns(DataTable customers, DataTable contracts)
        {
            Dictionary<int, CustomerDealSummary> summaries =
                new Dictionary<int, CustomerDealSummary>();

            if (contracts != null)
            {
                foreach (DataRow contract in contracts.Rows)
                {
                    int custId = Convert.ToInt32(contract["CustId"]);
                    CustomerDealSummary summary;
                    if (!summaries.TryGetValue(custId, out summary))
                    {
                        summary = new CustomerDealSummary();
                        summaries.Add(custId, summary);
                    }

                    DateTime dealDate = Convert.ToDateTime(contract["DealDate"]);
                    decimal dealPrice = Convert.ToDecimal(contract["DealPrice"]);
                    summary.Count++;
                    summary.Total += dealPrice;
                    if (!summary.LastDate.HasValue || dealDate.Date > summary.LastDate.Value)
                    {
                        summary.LastDate = dealDate.Date;
                    }

                    summary.Lines.Append("#")
                        .Append(Convert.ToInt32(contract["ContractId"]).ToString(CultureInfo.InvariantCulture))
                        .Append("  ")
                        .Append(dealDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                        .Append("  ")
                        .Append(Convert.ToString(contract["Community"]))
                        .AppendLine();
                    summary.Lines.Append("    ")
                        .Append(dealPrice.ToString("N2", CultureInfo.InvariantCulture))
                        .Append(" 元 · ")
                        .Append(Convert.ToString(contract["UserName"]))
                        .AppendLine();
                }
            }

            customers.Columns.Add("CustTypeDisplay", typeof(string));
            customers.Columns.Add("WantTypeDisplay", typeof(string));
            customers.Columns.Add("ContractCount", typeof(int));
            customers.Columns.Add("DealTotal", typeof(decimal));
            customers.Columns.Add("LastDealDate", typeof(string));
            customers.Columns.Add("ContractSummary", typeof(string));

            foreach (DataRow customer in customers.Rows)
            {
                string custType = Convert.ToString(customer["CustType"]).Trim();
                string wantType = Convert.ToString(customer["WantType"]).Trim();
                customer["CustTypeDisplay"] = custType.Length == 0 ? "未分类" : custType;
                customer["WantTypeDisplay"] = wantType.Length == 0 ? "不限" : wantType;

                CustomerDealSummary summary;
                if (!summaries.TryGetValue(Convert.ToInt32(customer["CustId"]), out summary))
                {
                    customer["ContractCount"] = 0;
                    customer["DealTotal"] = 0m;
                    customer["LastDealDate"] = string.Empty;
                    customer["ContractSummary"] = "暂无成交合同";
                    continue;
                }

                customer["ContractCount"] = summary.Count;
                customer["DealTotal"] = summary.Total;
                customer["LastDealDate"] = summary.LastDate.HasValue
                    ? summary.LastDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : string.Empty;
                customer["ContractSummary"] = summary.Lines.ToString().TrimEnd();
            }
        }

        #region 查询

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            CustomerFilter filter = ReadFilterFromControls();
            if (filter == null)
            {
                return;
            }

            _filter = filter;
            ApplyFilter(GetSelectedCustId());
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
        private CustomerFilter ReadFilterFromControls()
        {
            CustomerFilter filter = new CustomerFilter();

            string idText = txtCustId.Text.Trim();
            if (idText.Length > 0)
            {
                int custId;
                if (!int.TryParse(idText, NumberStyles.None, CultureInfo.InvariantCulture, out custId)
                    || custId <= 0)
                {
                    UiHelper.ShowWarning(this, "客户编号必须是大于 0 的整数！", txtCustId);
                    return null;
                }

                filter.CustId = custId;
            }

            filter.CustName = txtCustName.Text.Trim();
            filter.Phone = txtPhone.Text.Trim();
            filter.CustType = cboCustType.SelectedIndex > 0
                ? Convert.ToString(cboCustType.SelectedItem) : string.Empty;
            filter.WantType = cboWantType.SelectedIndex > 0
                ? Convert.ToString(cboWantType.SelectedItem) : string.Empty;

            string budgetText = txtBudget.Text.Trim();
            if (budgetText.Length > 0)
            {
                decimal budget;
                if (!UiHelper.TryParseMoney(budgetText, out budget) || budget < 0)
                {
                    UiHelper.ShowWarning(this, "预算上限必须是大于或等于 0 的数字！", txtBudget);
                    return null;
                }

                filter.BudgetMax = budget;
            }

            filter.DealState = cboDealState.SelectedIndex > 0
                ? Convert.ToString(cboDealState.SelectedItem) : string.Empty;
            filter.NeedRemark = txtNeedRemark.Text.Trim();

            return filter;
        }

        private void ApplyFilter(int selectCustId)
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
            lblCount.Text = "共 " + count + " 条客户";

            if (count == 0)
            {
                dgvCustomer.ClearSelection();
                dgvCustomer.CurrentCell = null;
                _loading = false;
                ClearDetails();
                SyncFilterControls();
                return;
            }

            int rowIndex = FindRowIndex(selectCustId);
            if (rowIndex < 0)
            {
                rowIndex = 0;
            }

            dgvCustomer.ClearSelection();
            dgvCustomer.Rows[rowIndex].Selected = true;
            dgvCustomer.CurrentCell = dgvCustomer.Rows[rowIndex].Cells["colCustId"];
            _loading = false;

            ShowDetail(dgvCustomer.Rows[rowIndex]);
        }

        private static string BuildFilterExpression(CustomerFilter filter)
        {
            List<string> conditions = new List<string>();

            if (filter.CustId > 0)
            {
                conditions.Add("CustId = " + filter.CustId.ToString(CultureInfo.InvariantCulture));
            }

            if (!string.IsNullOrEmpty(filter.CustName))
            {
                conditions.Add("CustName LIKE '%" + UiHelper.EscapeLike(filter.CustName) + "%'");
            }

            if (!string.IsNullOrEmpty(filter.Phone))
            {
                conditions.Add("Phone LIKE '%" + UiHelper.EscapeLike(filter.Phone) + "%'");
            }

            if (!string.IsNullOrEmpty(filter.CustType))
            {
                if (filter.CustType == "未分类")
                {
                    conditions.Add("(CustType IS NULL OR CustType = '')");
                }
                else
                {
                    conditions.Add("CustType = '" + filter.CustType.Replace("'", "''") + "'");
                }
            }

            if (!string.IsNullOrEmpty(filter.WantType))
            {
                conditions.Add("WantType = '" + filter.WantType.Replace("'", "''") + "'");
            }

            if (filter.BudgetMax.HasValue)
            {
                conditions.Add("Budget <= " + filter.BudgetMax.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (filter.DealState == "已成交")
            {
                conditions.Add("ContractCount > 0");
            }
            else if (filter.DealState == "未成交")
            {
                conditions.Add("ContractCount = 0");
            }

            if (!string.IsNullOrEmpty(filter.NeedRemark))
            {
                conditions.Add("NeedRemark LIKE '%" + UiHelper.EscapeLike(filter.NeedRemark) + "%'");
            }

            return string.Join(" AND ", conditions.ToArray());
        }

        private int FindRowIndex(int custId)
        {
            if (custId <= 0)
            {
                return -1;
            }

            foreach (DataGridViewRow row in dgvCustomer.Rows)
            {
                int current;
                if (int.TryParse(Convert.ToString(row.Cells["colCustId"].Value), out current)
                    && current == custId)
                {
                    return row.Index;
                }
            }

            return -1;
        }

        private int GetSelectedCustId()
        {
            if (dgvCustomer.CurrentRow == null)
            {
                return 0;
            }

            int custId;
            return int.TryParse(Convert.ToString(dgvCustomer.CurrentRow.Cells["colCustId"].Value), out custId)
                ? custId : 0;
        }

        private void SyncFilterControls()
        {
            bool oldLoading = _loading;
            _loading = true;

            txtCustId.Text = _filter.CustId > 0
                ? _filter.CustId.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtCustName.Text = _filter.CustName ?? string.Empty;
            txtPhone.Text = _filter.Phone ?? string.Empty;
            SelectFixedComboText(cboCustType, _filter.CustType);
            SelectFixedComboText(cboWantType, _filter.WantType);
            txtBudget.Text = _filter.BudgetMax.HasValue
                ? _filter.BudgetMax.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            SelectFixedComboText(cboDealState, _filter.DealState);
            txtNeedRemark.Text = _filter.NeedRemark ?? string.Empty;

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

        #endregion

        #region 详情

        private void dgvCustomer_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            DataGridViewRow row = dgvCustomer.CurrentRow;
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
            txtDealCount.Text = Convert.ToString(data["ContractCount"], CultureInfo.InvariantCulture);
            txtDealTotal.Text = Convert.ToDecimal(data["DealTotal"]).ToString("N2", CultureInfo.InvariantCulture);
            txtLastDeal.Text = Convert.ToString(data["LastDealDate"]);
            txtNeedRemarkDetail.Text = Convert.ToString(data["NeedRemark"]);
            txtContractSummary.Text = Convert.ToString(data["ContractSummary"]);
        }

        private void ClearDetails()
        {
            txtDealCount.Clear();
            txtDealTotal.Clear();
            txtLastDeal.Clear();
            txtNeedRemarkDetail.Clear();
            txtContractSummary.Clear();
        }

        #endregion

        #region 工具栏

        private void tsbClear_Click(object sender, EventArgs e)
        {
            _loading = true;
            _filter = new CustomerFilter();
            SyncFilterControls();

            if (_table != null)
            {
                _table.DefaultView.RowFilter = string.Empty;
            }

            dgvCustomer.ClearSelection();
            dgvCustomer.CurrentCell = null;
            ClearDetails();
            lblCount.Text = "共 " + (_table == null ? 0 : _table.Rows.Count) + " 条客户";
            _loading = false;

            txtCustId.Focus();
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        /// <summary>保存一次“查找”时生效的查询条件；选中行的详情不参与查询。</summary>
        private sealed class CustomerFilter
        {
            public int CustId;
            public string CustName = string.Empty;
            public string Phone = string.Empty;
            public string CustType = string.Empty;
            public string WantType = string.Empty;
            public decimal? BudgetMax;
            public string DealState = string.Empty;
            public string NeedRemark = string.Empty;
        }

        /// <summary>客户在 Contract 表中已成交记录的汇总（仅在界面内存中计算）。</summary>
        private sealed class CustomerDealSummary
        {
            public int Count;
            public decimal Total;
            public DateTime? LastDate;
            public readonly StringBuilder Lines = new StringBuilder();
        }
    }
}
