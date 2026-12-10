using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 新增房源窗体：录入房源基本信息和图片，客户姓名下拉实际保存 CustId。
    /// 保存成功后清空录入区，方便连续录入；房源列表可随后刷新。
    /// </summary>
    public partial class FrmHouseAdd : Form
    {
        private readonly HouseService _houseService = new HouseService();
        private readonly CustomerService _customerService = new CustomerService();
        private string _selectedImageSource;
        private bool _initializing = true;

        public FrmHouseAdd()
        {
            InitializeComponent();

            cboRentSell.SelectedIndex = 0;
            cboHouseType.SelectedIndex = 0;
            cboDirection.SelectedIndex = 0;
            UpdateHouseStatusItems();
            cboHouseStatus.SelectedIndex = 0;
            LoadCustomers();

            _initializing = false;
        }

        /// <summary>本次打开期间是否至少成功保存过一条记录，供主窗体决定是否刷新列表。</summary>
        public bool HasSaved { get; private set; }

        private void LoadCustomers()
        {
            try
            {
                DataTable table = _customerService.GetAll();
                table.Columns.Add("DisplayName", typeof(string));

                foreach (DataRow row in table.Rows)
                {
                    string name = Convert.ToString(row["CustName"]);
                    string type = Convert.ToString(row["CustType"]);
                    row["DisplayName"] = type.Length == 0 ? name : name + "（" + type + "）";
                }

                cboCustName.DataSource = table;
                cboCustName.DisplayMember = "DisplayName";
                cboCustName.ValueMember = "CustId";
                cboCustName.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "加载客户下拉列表失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateHouseStatusItems()
        {
            string currentStatus = UiHelper.SelectedText(cboHouseStatus);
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

        private void cboRentSell_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_initializing)
            {
                return;
            }

            UpdateHouseStatusItems();
        }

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
            ImageStore.SetPicture(picHouse, null);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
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

            decimal price;
            if (!UiHelper.TryParseMoney(txtPrice.Text, out price) || price <= 0)
            {
                UiHelper.ShowWarning(this, "价格必须是大于 0 的数字！", txtPrice);
                return;
            }
            if (remark.Length > 200)
            {
                UiHelper.ShowWarning(this, "备注长度不能超过 200 个字符！", txtRemark);
                return;
            }
            if (cboCustName.Items.Count == 0)
            {
                UiHelper.ShowWarning(this, "系统中还没有客户，请先在“客户管理”中添加客户！", null);
                return;
            }
            if (cboCustName.SelectedIndex < 0 || cboCustName.SelectedValue == null)
            {
                UiHelper.ShowWarning(this, "请选择客户姓名！", cboCustName);
                return;
            }

            int custId = Convert.ToInt32(cboCustName.SelectedValue);
            if (custId <= 0)
            {
                UiHelper.ShowWarning(this, "请选择客户姓名！", cboCustName);
                return;
            }

            string copiedImage = null;
            try
            {
                string imgPath = null;
                if (!string.IsNullOrEmpty(_selectedImageSource))
                {
                    copiedImage = ImageStore.SaveCopy(_selectedImageSource);
                    imgPath = copiedImage;
                }

                int newHouseId = _houseService.Add(
                    community, houseType, area, price, rentSell, houseStatus,
                    floor, direction, imgPath, remark, custId);

                if (newHouseId <= 0)
                {
                    if (copiedImage != null)
                    {
                        ImageStore.DeleteCopy(copiedImage);
                    }

                    MessageBox.Show(this, "添加失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HasSaved = true;
                MessageBox.Show(this, string.Format("房源信息添加成功！\n房源编号：{0}", newHouseId), "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                if (copiedImage != null)
                {
                    ImageStore.DeleteCopy(copiedImage);
                }

                MessageBox.Show(this, "保存失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ClearForm()
        {
            txtCommunity.Clear();
            txtArea.Clear();
            txtFloor.Clear();
            txtPrice.Clear();
            txtRemark.Clear();

            _initializing = true;
            cboHouseType.SelectedIndex = 0;
            cboDirection.SelectedIndex = 0;
            cboRentSell.SelectedIndex = 0;
            UpdateHouseStatusItems();
            cboHouseStatus.SelectedIndex = 0;
            cboCustName.SelectedIndex = -1;
            _initializing = false;

            _selectedImageSource = null;
            ImageStore.SetPicture(picHouse, null);
            txtCommunity.Focus();
        }
    }
}