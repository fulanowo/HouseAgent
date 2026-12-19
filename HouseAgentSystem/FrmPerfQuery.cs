using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 业务员业绩查询窗体（只读）：按业务员和签约日期区间筛选，
    /// 上方汇总每位业务员的成交笔数与成交总额，下方列出成交合同明细。
    /// 佣金模块暂未接入，佣金列固定显示“暂未接入”。
    /// </summary>
    public partial class FrmPerfQuery : Form
    {
        private readonly ContractService _contractService = new ContractService();
        private readonly UserService _userService = new UserService();

        public FrmPerfQuery()
        {
            InitializeComponent();
        }

        private void FrmPerfQuery_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重建业务员下拉（保持原选中）并按当前条件重新查询；主窗体在合同变动后可调用。</summary>
        public void ReloadData()
        {
            try
            {
                int selectedUserId = GetSelectedUserId();
                BindUserCombo(_userService.GetAll(), selectedUserId);
                Query();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(this, "加载业务员业绩查询失败：" + ex.Message, "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private int GetSelectedUserId()
        {
            if (cboUser.DataSource == null || cboUser.SelectedValue == null || cboUser.SelectedValue == DBNull.Value)
            {
                return 0;
            }

            int userId;
            return int.TryParse(Convert.ToString(cboUser.SelectedValue, CultureInfo.InvariantCulture),
                NumberStyles.Integer, CultureInfo.InvariantCulture, out userId) && userId > 0 ? userId : 0;
        }

        private void BindUserCombo(DataTable users, int selectedUserId)
        {
            DataTable choices = new DataTable();
            choices.Columns.Add("UserId", typeof(int));
            choices.Columns.Add("DisplayName", typeof(string));
            choices.Rows.Add(0, "全部业务员");
            if (users != null)
            {
                foreach (DataRow row in users.Rows)
                {
                    int userId = Convert.ToInt32(row["UserId"]);
                    string realName = Convert.ToString(row["RealName"]).Trim();
                    string userName = Convert.ToString(row["UserName"]).Trim();
                    choices.Rows.Add(userId, realName.Length == 0 ? userName : realName + "（" + userName + "）");
                }
            }

            cboUser.DataSource = choices;
            cboUser.DisplayMember = "DisplayName";
            cboUser.ValueMember = "UserId";

            int selectedIndex = 0;
            for (int i = 0; i < choices.Rows.Count; i++)
            {
                if (Convert.ToInt32(choices.Rows[i]["UserId"]) == selectedUserId)
                {
                    selectedIndex = i;
                    break;
                }
            }
            cboUser.SelectedIndex = selectedIndex;
        }

        #region 查询

        private void btnQuery_Click(object sender, EventArgs e)
        {
            try
            {
                Query();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void Query()
        {
            if (chkFrom.Checked && chkTo.Checked && dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                UiHelper.ShowWarning(this, "起始日期不能晚于结束日期，请重新选择！", dtpFrom);
                return;
            }

            int selectedUserId = GetSelectedUserId();
            int? userId = selectedUserId > 0 ? (int?)selectedUserId : null;
            DateTime? from = chkFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
            DateTime? to = chkTo.Checked ? (DateTime?)dtpTo.Value.Date : null;

            DataTable summary = _contractService.GetPerfStats(userId, from, to);
            DataTable details = _contractService.GetPerfDetails(userId, from, to);

            dgvSummary.DataSource = summary;
            foreach (DataGridViewRow row in dgvSummary.Rows)
            {
                row.Cells[colCommission.Index].Value = "暂未接入";
            }

            dgvDetail.DataSource = details;

            int count = details.Rows.Count;
            decimal total = 0m;
            foreach (DataRow row in details.Rows)
            {
                if (!row.IsNull("DealPrice"))
                {
                    total += Convert.ToDecimal(row["DealPrice"], CultureInfo.InvariantCulture);
                }
            }

            lblSummary.Text = string.Format(CultureInfo.InvariantCulture, "成交 {0} 笔，总额 {1} 元",
                count, total.ToString("N2", CultureInfo.InvariantCulture));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (cboUser.Items.Count > 0)
            {
                cboUser.SelectedIndex = 0;
            }
            chkFrom.Checked = false;
            chkTo.Checked = false;
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            btnQuery_Click(sender, e);
        }

        private void chkFrom_CheckedChanged(object sender, EventArgs e)
        {
            dtpFrom.Enabled = chkFrom.Checked;
        }

        private void chkTo_CheckedChanged(object sender, EventArgs e)
        {
            dtpTo.Enabled = chkTo.Checked;
        }

        #endregion
    }
}
