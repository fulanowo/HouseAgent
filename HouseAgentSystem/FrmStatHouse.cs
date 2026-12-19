using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 房源状态统计窗体（只读）：按待售、待租、已售、已租四种状态统计房源套数，
    /// 并计算各状态套数占房源总数的比例。由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmStatHouse : Form
    {
        private readonly HouseService _houseService = new HouseService();

        public FrmStatHouse()
        {
            InitializeComponent();
        }

        private void FrmStatHouse_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新统计房源状态并刷新表格；主窗体在房源/合同变化后可调用。</summary>
        public void ReloadData()
        {
            try
            {
                DataTable stats = _houseService.GetStatusStats();
                int total = 0;
                foreach (DataRow row in stats.Rows)
                {
                    total += GetCount(row);
                }

                lblTotal.Text = "房源总数：" + total + " 套";
                dgv.DataSource = stats;

                // colRatio 不绑定数据列，绑定后逐行按当前总套数计算占比。
                foreach (DataGridViewRow gridRow in dgv.Rows)
                {
                    object value = gridRow.Cells["colCount"].Value;
                    int count = value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
                    gridRow.Cells["colRatio"].Value = total == 0
                        ? "-"
                        : (count * 100.0 / total).ToString("F1", CultureInfo.InvariantCulture) + "%";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载房源状态统计失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadData();
        }

        private static int GetCount(DataRow row)
        {
            return row.IsNull("HouseCount") ? 0 : Convert.ToInt32(row["HouseCount"]);
        }
    }
}
