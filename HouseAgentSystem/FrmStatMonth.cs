using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 月度成交统计窗体（只读）：按签约月份（yyyy-MM）汇总成交笔数与成交总额，
    /// 并显示月份数、成交总笔数和总金额。
    /// </summary>
    public partial class FrmStatMonth : Form
    {
        private readonly ContractService _contractService = new ContractService();

        public FrmStatMonth()
        {
            InitializeComponent();
        }

        private void FrmStatMonth_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询月度成交统计并刷新列表和汇总标签。</summary>
        public void ReloadData()
        {
            try
            {
                DataTable table = _contractService.GetMonthlyStats();
                dgv.DataSource = table;

                int monthCount = table.Rows.Count;
                int dealCount = 0;
                decimal totalDealPrice = 0m;
                foreach (DataRow row in table.Rows)
                {
                    dealCount += Convert.ToInt32(row["DealCount"]);
                    if (!row.IsNull("TotalDealPrice"))
                    {
                        totalDealPrice += Convert.ToDecimal(row["TotalDealPrice"]);
                    }
                }

                lblSummary.Text = monthCount == 0
                    ? "暂无成交数据"
                    : string.Format("共 {0} 个月，成交 {1} 笔，总额 {2} 元", monthCount, dealCount,
                        totalDealPrice.ToString("N2", CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载月度成交统计失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
