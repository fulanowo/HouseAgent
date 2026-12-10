using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;
using Microsoft.VisualBasic;

namespace HouseAgentSystem
{
    /// <summary>
    /// 客户列表窗体：按客户类型分页签显示，支持查找、修改、删除。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmCustList : Form
    {
        private readonly CustomerService _customerService = new CustomerService();
        private DataTable _table;
        private string _keyword = string.Empty;
        private bool _loading;

        public FrmCustList()
        {
            InitializeComponent();
            dgvCust.Visible = true;
        }

        private void FrmCustList_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询全部客户并刷新表格；主窗体在新增客户后可调用。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectCustId)
        {
            try
            {
                _loading = true;
                _table = _customerService.GetAll();
                dgvCust.DataSource = _table;
                _loading = false;
                ApplyFilter(selectCustId);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载客户信息失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region 页签与过滤

        private void tabCust_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabCust.SelectedTab != null && dgvCust.Parent != tabCust.SelectedTab)
            {
                tabCust.SelectedTab.Controls.Add(dgvCust);
                dgvCust.Dock = DockStyle.Fill;
                dgvCust.Visible = true;
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            ApplyFilter(0);
        }

        private void ApplyFilter(int selectCustId)
        {
            if (_table == null || _table.Columns.Count == 0)
            {
                ClearDetail();
                return;
            }

            string type = tabCust.SelectedTab == null ? string.Empty : Convert.ToString(tabCust.SelectedTab.Tag);
            string filter = string.Empty;

            if (!string.IsNullOrEmpty(type))
            {
                filter = "CustType = '" + type.Replace("'", "''") + "'";
            }

            if (!string.IsNullOrEmpty(_keyword))
            {
                string keyword = UiHelper.EscapeLike(_keyword);
                string keywordFilter = string.Format("CustName LIKE '%{0}%' OR Phone LIKE '%{0}%'", keyword);
                filter = filter.Length == 0
                    ? keywordFilter
                    : "(" + filter + ") AND (" + keywordFilter + ")";
            }

            _loading = true;
            _table.DefaultView.RowFilter = filter;
            _loading = false;

            if (dgvCust.Rows.Count == 0)
            {
                ClearDetail();
                return;
            }

            int rowIndex = FindRowIndex(selectCustId);
            if (rowIndex < 0)
            {
                rowIndex = 0;
            }

            dgvCust.ClearSelection();
            dgvCust.Rows[rowIndex].Selected = true;
            dgvCust.CurrentCell = dgvCust.Rows[rowIndex].Cells["colCustId"];
            ShowDetail(dgvCust.Rows[rowIndex]);
        }

        private int FindRowIndex(int custId)
        {
            if (custId <= 0)
            {
                return -1;
            }

            foreach (DataGridViewRow row in dgvCust.Rows)
            {
                if (Convert.ToInt32(row.Cells["colCustId"].Value) == custId)
                {
                    return row.Index;
                }
            }

            return -1;
        }

        private void SelectTab(string type)
        {
            foreach (TabPage page in tabCust.TabPages)
            {
                if (string.Equals(Convert.ToString(page.Tag), type, StringComparison.Ordinal))
                {
                    tabCust.SelectedTab = page;
                    return;
                }
            }
        }

        #endregion

        #region 表格与详情

        private void dgvCust_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            if (dgvCust.CurrentRow == null)
            {
                ClearDetail();
                return;
            }

            ShowDetail(dgvCust.CurrentRow);
        }

        private void ShowDetail(DataGridViewRow row)
        {
            if (row == null)
            {
                ClearDetail();
                return;
            }

            txtCustId.Text = Convert.ToString(row.Cells["colCustId"].Value);
            txtCustName.Text = Convert.ToString(row.Cells["colCustName"].Value);
            txtPhone.Text = Convert.ToString(row.Cells["colPhone"].Value);

            string custType = Convert.ToString(row.Cells["colCustType"].Value);
            UiHelper.SelectOrAddText(cboCustType, custType.Length == 0 ? "未分类" : custType);

            string wantType = Convert.ToString(row.Cells["colWantType"].Value);
            UiHelper.SelectOrAddText(cboWantType, wantType.Length == 0 ? "不限" : wantType);

            object budget = row.Cells["colBudget"].Value;
            txtBudget.Text = budget == null || budget == DBNull.Value
                ? string.Empty
                : Convert.ToDecimal(budget).ToString("0.00");

            txtNeedRemark.Text = Convert.ToString(row.Cells["colNeedRemark"].Value);
        }

        private void ClearDetail()
        {
            txtCustId.Clear();
            txtCustName.Clear();
            txtPhone.Clear();
            txtBudget.Clear();
            txtNeedRemark.Clear();
            cboCustType.SelectedIndex = 0;
            cboWantType.SelectedIndex = 0;
        }

        private int GetSelectedCustId()
        {
            int custId;
            return int.TryParse(txtCustId.Text, out custId) ? custId : 0;
        }

        #endregion

        #region 工具栏

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            string keyword = Interaction.InputBox(
                "请输入客户姓名或联系电话的关键字（留空显示当前页签全部）：",
                "查找客户",
                _keyword);

            _keyword = keyword == null ? string.Empty : keyword.Trim();
            ApplyFilter();
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            int custId = GetSelectedCustId();
            if (custId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要修改的客户！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string custName = txtCustName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string custType = UiHelper.SelectedText(cboCustType);
            string wantType = cboWantType.SelectedIndex <= 0 ? null : UiHelper.SelectedText(cboWantType);
            string needRemark = txtNeedRemark.Text.Trim();

            if (custName.Length == 0)
            {
                UiHelper.ShowWarning(this, "请输入客户姓名！", txtCustName);
                return;
            }
            if (custName.Length > 20)
            {
                UiHelper.ShowWarning(this, "客户姓名长度不能超过 20 个字符！", txtCustName);
                return;
            }
            if (!UiHelper.IsPhone(phone))
            {
                UiHelper.ShowWarning(this, "联系电话必须是 11 位数字！", txtPhone);
                return;
            }
            if (needRemark.Length > 200)
            {
                UiHelper.ShowWarning(this, "需求备注长度不能超过 200 个字符！", txtNeedRemark);
                return;
            }

            decimal? budget;
            if (!UiHelper.TryParseOptionalMoney(txtBudget.Text, out budget))
            {
                UiHelper.ShowWarning(this, "预算金额格式不正确，请输入数字！", txtBudget);
                return;
            }
            if (budget.HasValue && budget.Value < 0)
            {
                UiHelper.ShowWarning(this, "预算金额不能为负数！", txtBudget);
                return;
            }

            if (string.Equals(custType, "未分类", StringComparison.Ordinal))
            {
                custType = null;
            }

            try
            {
                DataTable samePhone = _customerService.GetByField("Phone", phone);
                foreach (DataRow row in samePhone.Rows)
                {
                    if (Convert.ToInt32(row["CustId"]) != custId)
                    {
                        UiHelper.ShowWarning(this, "联系电话“" + phone + "”已被其他客户使用！", txtPhone);
                        return;
                    }
                }

                if (_customerService.Update(custId, custName, phone, wantType, budget, needRemark, custType))
                {
                    MessageBox.Show(this, "客户信息修改成功！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    string currentType = tabCust.SelectedTab == null
                        ? string.Empty
                        : Convert.ToString(tabCust.SelectedTab.Tag);
                    if (!string.IsNullOrEmpty(currentType)
                        && !string.Equals(currentType, custType ?? string.Empty, StringComparison.Ordinal))
                    {
                        SelectTab(string.IsNullOrEmpty(custType) ? string.Empty : custType);
                    }

                    ReloadData(custId);
                }
                else
                {
                    MessageBox.Show(this, "修改失败：该客户可能已被删除，请刷新后重试。", "提示",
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
            int custId = GetSelectedCustId();
            if (custId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要删除的客户！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string custName = txtCustName.Text.Trim();
            DialogResult result = MessageBox.Show(
                this,
                string.Format("确定要删除客户“{0}”吗？删除后不可恢复。", custName),
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (_customerService.Delete(custId))
                {
                    MessageBox.Show(this, "客户信息已删除！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                }
                else
                {
                    MessageBox.Show(this, "删除失败：该客户可能已被删除。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "删除失败：该客户已被房源、看房记录、合同或跟进记录引用，请先处理关联数据。",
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

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion
    }
}