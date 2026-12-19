using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 所有看房记录窗体：按房源、客户、业务员筛选看房记录，支持刷新和删除。
    /// 查询结果来自 VisitRecordService.GetDetails()，筛选在内存 DataView.RowFilter 中完成。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmVisitList : Form
    {
        private readonly VisitRecordService _visitRecordService = new VisitRecordService();
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private readonly UserService _userService = new UserService();

        private DataTable _visits;
        private DataTable _houses;
        private DataTable _customers;
        private DataTable _users;
        private bool _loading;

        public FrmVisitList()
        {
            InitializeComponent();
        }

        private void FrmVisitList_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>
        /// 重新查询全部看房记录并重建房源、客户、业务员下拉框，尽量保持原选中项，
        /// 然后按当前条件重新筛选。主窗体在新增看房记录或重新激活页签时调用。
        /// </summary>
        public void ReloadData()
        {
            int houseId = GetComboId(cboHouse);
            int custId = GetComboId(cboCustomer);
            int userId = GetComboId(cboUser);

            try
            {
                _loading = true;

                _houses = _houseService.GetAll();
                _customers = _customerService.GetAll();
                _users = _userService.GetAll();
                _visits = _visitRecordService.GetDetails();

                dgv.DataSource = _visits;
                BindHouseChoices();
                BindCustomerChoices();
                BindUserChoices();
                SelectComboValue(cboHouse, houseId);
                SelectComboValue(cboCustomer, custId);
                SelectComboValue(cboUser, userId);

                _loading = false;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                _loading = false;
                _visits = null;
                dgv.DataSource = null;
                lblCount.Text = "共 0 条";
                MessageBox.Show(this, "加载看房记录失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region 下拉数据

        private void BindHouseChoices()
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("HouseId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "全部房源");
            if (_houses != null)
            {
                foreach (DataRow row in _houses.Rows)
                {
                    int houseId = Convert.ToInt32(row["HouseId"]);
                    choices.Rows.Add(houseId, houseId + " - " + Convert.ToString(row["Community"]));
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
            choices.Rows.Add(0, "全部客户");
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
            choices.Rows.Add(0, "全部业务员");
            if (_users != null)
            {
                foreach (DataRow row in _users.Rows)
                {
                    string realName = Convert.ToString(row["RealName"]).Trim();
                    string userName = Convert.ToString(row["UserName"]).Trim();
                    string role = Convert.ToString(row["Role"]).Trim();
                    string display = realName.Length == 0 ? userName : realName;
                    if (display.Length == 0)
                    {
                        display = "（未命名）";
                    }
                    else if (role.Length > 0)
                    {
                        display = display + "（" + role + "）";
                    }
                    choices.Rows.Add(Convert.ToInt32(row["UserId"]), display);
                }
            }

            cboUser.DataSource = choices;
            cboUser.DisplayMember = "DisplayName";
            cboUser.ValueMember = "UserId";
        }

        /// <summary>按 ValueMember 重新选中指定编号；找不到时回到第一项（“全部”）。</summary>
        private static void SelectComboValue(ComboBox combo, int value)
        {
            if (combo.Items.Count == 0)
            {
                combo.SelectedIndex = -1;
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

                int current;
                if (TryReadId(view, member, out current) && current == value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.SelectedIndex = 0;
        }

        /// <summary>读取下拉框当前选中项的编号；未选中或“全部”时返回 0。</summary>
        private static int GetComboId(ComboBox combo)
        {
            if (combo == null || combo.SelectedIndex < 0 || combo.SelectedItem == null)
            {
                return 0;
            }

            DataRowView view = combo.SelectedItem as DataRowView;
            int id;
            return view != null && TryReadId(view, combo.ValueMember, out id) ? id : 0;
        }

        private static bool TryReadId(DataRowView view, string member, out int id)
        {
            id = 0;
            if (view == null || string.IsNullOrEmpty(member) || !view.DataView.Table.Columns.Contains(member))
            {
                return false;
            }

            object cell = view[member];
            return cell != null && cell != DBNull.Value && int.TryParse(Convert.ToString(cell), out id);
        }

        #endregion

        #region 筛选与计数

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            ApplyFilter();
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _loading = true;
            try
            {
                SelectComboValue(cboHouse, 0);
                SelectComboValue(cboCustomer, 0);
                SelectComboValue(cboUser, 0);
            }
            finally
            {
                _loading = false;
            }

            ApplyFilter();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>按当前三个下拉框的条件过滤内存中的看房记录，并刷新条数标签。</summary>
        private void ApplyFilter()
        {
            if (_visits == null)
            {
                lblCount.Text = "共 0 条";
                return;
            }

            try
            {
                _visits.DefaultView.RowFilter = BuildFilterExpression();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "筛选条件有误：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int count = _visits.DefaultView.Count;
            lblCount.Text = "共 " + count.ToString(CultureInfo.InvariantCulture) + " 条";

            // 保证 CurrentRow 始终指向可见行，删除按钮据此取 VisitId。
            dgv.ClearSelection();
            if (count == 0)
            {
                dgv.CurrentCell = null;
            }
            else
            {
                dgv.CurrentCell = dgv.Rows[0].Cells["colVisitId"];
                dgv.Rows[0].Selected = true;
            }
        }

        private string BuildFilterExpression()
        {
            List<string> conditions = new List<string>();

            int houseId = GetComboId(cboHouse);
            if (houseId > 0)
            {
                conditions.Add("HouseId = " + houseId.ToString(CultureInfo.InvariantCulture));
            }

            int custId = GetComboId(cboCustomer);
            if (custId > 0)
            {
                conditions.Add("CustId = " + custId.ToString(CultureInfo.InvariantCulture));
            }

            int userId = GetComboId(cboUser);
            if (userId > 0)
            {
                conditions.Add("UserId = " + userId.ToString(CultureInfo.InvariantCulture));
            }

            return string.Join(" AND ", conditions.ToArray());
        }

        #endregion

        #region 删除

        /// <summary>取当前行的 VisitId；优先读编号列，取不到时回退到绑定的数据行。</summary>
        private int GetSelectedVisitId()
        {
            DataGridViewRow row = dgv.CurrentRow;
            if (row == null)
            {
                return 0;
            }

            int visitId;
            if (int.TryParse(Convert.ToString(row.Cells["colVisitId"].Value), out visitId) && visitId > 0)
            {
                return visitId;
            }

            DataRowView view = row.DataBoundItem as DataRowView;
            if (view != null && TryReadId(view, "VisitId", out visitId) && visitId > 0)
            {
                return visitId;
            }

            return 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int visitId = GetSelectedVisitId();
            if (visitId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要删除的看房记录！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                string.Format("确定要删除编号为 {0} 的看房记录吗？删除后不可恢复。", visitId),
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (_visitRecordService.Delete(visitId))
                {
                    MessageBox.Show(this, "看房记录已删除！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                }
                else
                {
                    MessageBox.Show(this, "删除失败：该看房记录可能已被删除，请刷新后重试。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "删除失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "删除失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
