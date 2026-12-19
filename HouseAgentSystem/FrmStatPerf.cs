using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 业务员业绩统计窗体（只读）：按业务员汇总成交笔数与成交总额，
    /// 按成交总额降序显示排名；佣金列固定显示“暂未接入”，不查询佣金数据。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmStatPerf : Form
    {
        private readonly ContractService _contractService = new ContractService();

        public FrmStatPerf()
        {
            InitializeComponent();
        }

        private void FrmStatPerf_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询业务员业绩并刷新表格与合计；主窗体在合同新增/修改/删除后可调用。</summary>
        public void ReloadData()
        {
            try
            {
                DataTable stats = _contractService.GetPerfStats();
                AddDisplayColumns(stats);

                int totalCount = 0;
                decimal totalPrice = 0m;
                foreach (DataRow row in stats.Rows)
                {
                    totalCount += Convert.ToInt32(row["DealCount"], CultureInfo.InvariantCulture);
                    totalPrice += Convert.ToDecimal(row["TotalDealPrice"], CultureInfo.InvariantCulture);
                }

                dgv.DataSource = stats;
                lblSummary.Text = "合计：" + totalCount.ToString(CultureInfo.InvariantCulture)
                    + " 笔，成交总额 " + totalPrice.ToString("N2", CultureInfo.InvariantCulture) + " 元";
            }
            catch (Exception ex)
            {
                dgv.DataSource = null;
                lblSummary.Text = "合计：0 笔，成交总额 0.00 元";
                MessageBox.Show(this, "加载业务员业绩统计失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 补充显示列：排名按返回顺序（服务已按成交总额降序）生成 1..n，
        /// 佣金列固定为“暂未接入”，不查库。
        /// </summary>
        private static void AddDisplayColumns(DataTable table)
        {
            table.Columns.Add("Rank", typeof(int));
            table.Columns.Add("Commission", typeof(string));

            int rank = 1;
            foreach (DataRow row in table.Rows)
            {
                row["Rank"] = rank++;
                row["Commission"] = "暂未接入";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
        }
    }
}
