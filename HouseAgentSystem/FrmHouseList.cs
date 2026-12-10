using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 房源信息管理窗体：按小区/房型/状态/租售类型筛选，查看并修改房源详情。
    /// 由主窗体嵌入右侧面板显示，也可以单独打开。
    /// </summary>
    public partial class FrmHouseList : Form
    {
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private DataTable _table;
        private bool _loading;
        private string _selectedImgPath;
        private string _selectedImageSource;

        public FrmHouseList()
        {
            InitializeComponent();

            _loading = true;
            cboQueryHouseType.SelectedIndex = 0;
            cboQueryHouseStatus.SelectedIndex = 0;
            cboQueryRentSell.SelectedIndex = 0;
            cboHouseType.SelectedIndex = 0;
            cboDirection.SelectedIndex = 0;
            cboRentSell.SelectedIndex = 0;
            UpdateStatusItems("待售");
            _loading = false;
        }

        private void FrmHouseList_Load(object sender, EventArgs e)
        {
            ReloadData();
        }

        /// <summary>重新查询全部房源并刷新表格；主窗体在新增房源后可调用。</summary>
        public void ReloadData()
        {
            ReloadData(0);
        }

        private void ReloadData(int selectHouseId)
        {
            try
            {
                int currentCustId = GetSelectedCustId() ?? 0;

                _loading = true;
                DataTable houses = _houseService.GetAll();
                DataTable customers = _customerService.GetAll();

                Dictionary<int, string> customerNames = new Dictionary<int, string>();
                foreach (DataRow row in customers.Rows)
                {
                    customerNames[Convert.ToInt32(row["CustId"])] = Convert.ToString(row["CustName"]);
                }

                houses.Columns.Add("CustName", typeof(string));
                foreach (DataRow row in houses.Rows)
                {
                    object custId = row["CustId"];
                    string name = string.Empty;
                    if (custId != DBNull.Value)
                    {
                        customerNames.TryGetValue(Convert.ToInt32(custId), out name);
                    }
                    row["CustName"] = string.IsNullOrEmpty(name) ? "（未关联）" : name;
                }

                _table = houses;
                dgvHouse.DataSource = houses;
                LoadCustomerChoices(customers, currentCustId);
                _loading = false;

                ApplyFilter(selectHouseId);
            }
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show(this, "加载房源信息失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomerChoices(DataTable customers, int selectedCustId)
        {
            DataTable choices = customers.Clone();
            choices.Columns.Add("DisplayName", typeof(string));

            DataRow blank = choices.NewRow();
            blank["CustId"] = 0;
            blank["CustName"] = "（不关联客户）";
            blank["DisplayName"] = "（不关联客户）";
            choices.Rows.Add(blank);

            foreach (DataRow source in customers.Rows)
            {
                DataRow row = choices.NewRow();
                foreach (DataColumn column in customers.Columns)
                {
                    row[column.ColumnName] = source[column.ColumnName];
                }

                string name = Convert.ToString(source["CustName"]);
                string type = Convert.ToString(source["CustType"]);
                row["DisplayName"] = type.Length == 0 ? name : name + "（" + type + "）";
                choices.Rows.Add(row);
            }

            cboCustName.DataSource = choices;
            cboCustName.DisplayMember = "DisplayName";
            cboCustName.ValueMember = "CustId";
            SelectCustomer(selectedCustId);
        }

        private void SelectCustomer(int custId)
        {
            if (cboCustName.Items.Count == 0)
            {
                return;
            }

            cboCustName.SelectedValue = custId > 0 ? custId : 0;
            if (cboCustName.SelectedIndex < 0)
            {
                cboCustName.SelectedIndex = 0;
            }
        }

        private int? GetSelectedCustId()
        {
            if (cboCustName.SelectedIndex <= 0)
            {
                return null;
            }

            int custId;
            if (!int.TryParse(Convert.ToString(cboCustName.SelectedValue), out custId) || custId <= 0)
            {
                return null;
            }

            return custId;
        }

        #region 查询与表格

        private void ApplyFilter(int selectHouseId)
        {
            if (_table == null || _table.Columns.Count == 0)
            {
                ClearDetail();
                return;
            }

            List<string> conditions = new List<string>();
            string community = txtQueryCommunity.Text.Trim();
            if (community.Length > 0)
            {
                conditions.Add("Community LIKE '%" + UiHelper.EscapeLike(community) + "%'");
            }

            if (cboQueryHouseType.SelectedIndex > 0)
            {
                conditions.Add("HouseType = '" + UiHelper.SelectedText(cboQueryHouseType).Replace("'", "''") + "'");
            }
            if (cboQueryHouseStatus.SelectedIndex > 0)
            {
                conditions.Add("HouseStatus = '" + UiHelper.SelectedText(cboQueryHouseStatus).Replace("'", "''") + "'");
            }
            if (cboQueryRentSell.SelectedIndex > 0)
            {
                conditions.Add("RentSell = '" + UiHelper.SelectedText(cboQueryRentSell).Replace("'", "''") + "'");
            }

            _loading = true;
            _table.DefaultView.RowFilter = string.Join(" AND ", conditions.ToArray());
            _loading = false;

            if (dgvHouse.Rows.Count == 0)
            {
                ClearDetail();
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
            ShowDetail(dgvHouse.Rows[rowIndex]);
        }

        private int FindRowIndex(int houseId)
        {
            if (houseId <= 0)
            {
                return -1;
            }

            foreach (DataGridViewRow row in dgvHouse.Rows)
            {
                if (Convert.ToInt32(row.Cells["colHouseId"].Value) == houseId)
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
                ? houseId
                : 0;
        }

        private void dgvHouse_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            if (dgvHouse.CurrentRow == null)
            {
                ClearDetail();
                return;
            }

            ShowDetail(dgvHouse.CurrentRow);
        }

        private void ShowDetail(DataGridViewRow row)
        {
            if (row == null)
            {
                ClearDetail();
                return;
            }

            _selectedImageSource = null;
            _selectedImgPath = Convert.ToString(row.Cells["colImgPath"].Value);

            txtCommunity.Text = Convert.ToString(row.Cells["colCommunity"].Value);
            txtArea.Text = FormatNumber(row.Cells["colArea"].Value, "0.##");
            txtFloor.Text = Convert.ToString(row.Cells["colFloor"].Value);
            txtPrice.Text = FormatNumber(row.Cells["colPrice"].Value, "0.00");
            txtRemark.Text = Convert.ToString(row.Cells["colRemark"].Value);

            string houseType = Convert.ToString(row.Cells["colHouseType"].Value);
            string direction = Convert.ToString(row.Cells["colDirection"].Value);
            string rentSell = Convert.ToString(row.Cells["colRentSell"].Value);
            string houseStatus = Convert.ToString(row.Cells["colHouseStatus"].Value);

            bool oldLoading = _loading;
            _loading = true;
            UiHelper.SelectOrAddText(cboHouseType, houseType);
            UiHelper.SelectOrAddText(cboDirection, direction.Length == 0 ? "（不填）" : direction);
            UiHelper.SelectText(cboRentSell, rentSell);
            UpdateStatusItems(houseStatus);
            _loading = oldLoading;

            object custId = row.Cells["colCustId"].Value;
            SelectCustomer(custId == null || custId == DBNull.Value ? 0 : Convert.ToInt32(custId));
            ImageStore.SetPicture(picHouse, _selectedImgPath);
        }

        private void ClearDetail()
        {
            _loading = true;
            txtCommunity.Clear();
            txtArea.Clear();
            txtFloor.Clear();
            txtPrice.Clear();
            txtRemark.Clear();
            cboHouseType.SelectedIndex = -1;
            cboDirection.SelectedIndex = 0;
            cboRentSell.SelectedIndex = -1;
            cboHouseStatus.Items.Clear();
            cboHouseStatus.SelectedIndex = -1;
            if (cboCustName.Items.Count > 0)
            {
                cboCustName.SelectedIndex = 0;
            }
            _loading = false;

            _selectedImageSource = null;
            _selectedImgPath = null;
            ImageStore.SetPicture(picHouse, null);
        }

        private static string FormatNumber(object value, string format)
        {
            return value == null || value == DBNull.Value
                ? string.Empty
                : Convert.ToDecimal(value).ToString(format);
        }

        #endregion

        #region 详情联动

        private void cboRentSell_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            UpdateStatusItems(null);
        }

        private void UpdateStatusItems(string preferredStatus)
        {
            string currentStatus = preferredStatus ?? UiHelper.SelectedText(cboHouseStatus);
            bool isRent = string.Equals(UiHelper.SelectedText(cboRentSell), "出租", StringComparison.Ordinal);

            cboHouseStatus.Items.Clear();
            if (isRent)
            {
                cboHouseStatus.Items.AddRange(new object[] { "待租", "已租" });
            }
            else
            {
                cboHouseStatus.Items.AddRange(new object[] { "待售", "已售" });
            }

            if (!UiHelper.SelectText(cboHouseStatus, currentStatus))
            {
                cboHouseStatus.SelectedIndex = 0;
            }
        }

        private void txtQueryCommunity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApplyFilter(GetSelectedHouseId());
            }
        }

        #endregion

        #region 工具栏

        private void tsbSearch_Click(object sender, EventArgs e)
        {
            ApplyFilter(GetSelectedHouseId());
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            int houseId = GetSelectedHouseId();
            if (houseId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要修改的房源！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string community = txtCommunity.Text.Trim();
            string houseType = UiHelper.SelectedText(cboHouseType);
            string rentSell = UiHelper.SelectedText(cboRentSell);
            string houseStatus = UiHelper.SelectedText(cboHouseStatus);
            string floor = txtFloor.Text.Trim();
            string direction = cboDirection.SelectedIndex <= 0 ? null : UiHelper.SelectedText(cboDirection);
            string remark = txtRemark.Text.Trim();

            if (community.Length == 0)
            {
                UiHelper.ShowWarning(this, "请输入小区名称！", txtCommunity);
                return;
            }
            if (community.Length > 50)
            {
                UiHelper.ShowWarning(this, "小区名称长度不能超过 50 个字符！", txtCommunity);
                return;
            }
            if (houseType.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择房型！", cboHouseType);
                return;
            }

            decimal area;
            if (!UiHelper.TryParseMoney(txtArea.Text, out area) || area <= 0)
            {
                UiHelper.ShowWarning(this, "面积必须是大于 0 的数字！", txtArea);
                return;
            }
            if (floor.Length > 20)
            {
                UiHelper.ShowWarning(this, "楼层长度不能超过 20 个字符！", txtFloor);
                return;
            }
            if (direction != null && direction.Length > 10)
            {
                UiHelper.ShowWarning(this, "朝向长度不能超过 10 个字符！", cboDirection);
                return;
            }

            decimal price;
            if (!UiHelper.TryParseMoney(txtPrice.Text, out price) || price <= 0)
            {
                UiHelper.ShowWarning(this, "价格必须是大于 0 的数字！", txtPrice);
                return;
            }
            if (rentSell.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择租售类型！", cboRentSell);
                return;
            }
            if (houseStatus.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择房源状态！", cboHouseStatus);
                return;
            }
            if (remark.Length > 200)
            {
                UiHelper.ShowWarning(this, "备注长度不能超过 200 个字符！", txtRemark);
                return;
            }

            int? custId = GetSelectedCustId();
            string copiedImage = null;
            string oldImage = _selectedImgPath;
            string imgPath = _selectedImgPath;
            try
            {
                if (!string.IsNullOrEmpty(_selectedImageSource))
                {
                    copiedImage = ImageStore.SaveCopy(_selectedImageSource);
                    imgPath = copiedImage;
                }

                if (_houseService.Update(houseId, community, houseType, area, price, rentSell, houseStatus,
                    floor, direction, imgPath, remark, custId))
                {
                    if (!string.Equals(oldImage, imgPath, StringComparison.OrdinalIgnoreCase))
                    {
                        ImageStore.DeleteCopy(oldImage);
                    }

                    MessageBox.Show(this, "房源信息修改成功！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _selectedImageSource = null;
                    ReloadData(houseId);
                }
                else
                {
                    if (copiedImage != null)
                    {
                        ImageStore.DeleteCopy(copiedImage);
                    }

                    MessageBox.Show(this, "修改失败：该房源可能已被删除，请刷新后重试。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (copiedImage != null)
                {
                    ImageStore.DeleteCopy(copiedImage);
                }

                MessageBox.Show(this, "修改失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            int houseId = GetSelectedHouseId();
            if (houseId <= 0)
            {
                MessageBox.Show(this, "请先在表格中选择要删除的房源！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string community = txtCommunity.Text.Trim();
            DialogResult result = MessageBox.Show(
                this,
                string.Format("确定要删除房源“{0}”吗？删除后不可恢复。", community),
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (_houseService.Delete(houseId))
                {
                    ImageStore.DeleteCopy(_selectedImgPath);
                    MessageBox.Show(this, "房源信息已删除！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ReloadData();
                }
                else
                {
                    MessageBox.Show(this, "删除失败：该房源可能已被删除。", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "删除失败：该房源已被看房记录或成交合同引用，请先处理关联数据。",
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

        #endregion

        #region 图片

        private void btnSelectImg_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择房源图片";
                dialog.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp;*.gif|所有文件|*.*";
                dialog.Multiselect = false;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (Image image = Image.FromFile(dialog.FileName))
                    {
                        Image old = picHouse.Image;
                        picHouse.Image = new Bitmap(image);
                        if (old != null)
                        {
                            old.Dispose();
                        }
                    }

                    _selectedImageSource = dialog.FileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "图片无法打开：" + ex.Message, "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearImg_Click(object sender, EventArgs e)
        {
            _selectedImageSource = null;
            _selectedImgPath = null;
            ImageStore.SetPicture(picHouse, null);
        }

        #endregion
    }
}