using System;
using System.Data;
using System.Windows.Forms;
using HouseAgentSystem.Methos;
using HouseAgentSystem.UI;

namespace HouseAgentSystem
{
    /// <summary>
    /// 新增客户窗体：录入姓名、电话、客户类型、意向房型、预算和需求备注。
    /// 保存成功后清空录入区，方便连续录入；客户列表可随后刷新。
    /// </summary>
    public partial class FrmCustAdd : Form
    {
        private readonly CustomerService _customerService = new CustomerService();

        public FrmCustAdd()
        {
            InitializeComponent();
            cboCustType.SelectedIndex = 0;
            cboWantType.SelectedIndex = 0;
        }

        /// <summary>本次打开期间是否至少成功保存过一条记录，供主窗体决定是否刷新列表。</summary>
        public bool HasSaved { get; private set; }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string custName = txtCustName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string custType = UiHelper.SelectedText(cboCustType);
            string wantType = cboWantType.SelectedIndex <= 0 ? null : UiHelper.SelectedText(cboWantType);
            string needRemark = txtRemark.Text.Trim();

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
            if (phone.Length == 0)
            {
                UiHelper.ShowWarning(this, "请输入联系电话！", txtPhone);
                return;
            }
            if (!UiHelper.IsPhone(phone))
            {
                UiHelper.ShowWarning(this, "联系电话必须是 11 位数字！", txtPhone);
                return;
            }
            if (custType.Length == 0)
            {
                UiHelper.ShowWarning(this, "请选择客户类型！", cboCustType);
                return;
            }
            if (wantType != null && wantType.Length > 20)
            {
                UiHelper.ShowWarning(this, "意向房型长度不能超过 20 个字符！", cboWantType);
                return;
            }
            if (needRemark.Length > 200)
            {
                UiHelper.ShowWarning(this, "需求备注长度不能超过 200 个字符！", txtRemark);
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

            try
            {
                DataTable samePhone = _customerService.GetByField("Phone", phone);
                if (samePhone.Rows.Count > 0)
                {
                    UiHelper.ShowWarning(this, "联系电话“" + phone + "”已登记，请勿重复添加！", txtPhone);
                    return;
                }

                int newCustId = _customerService.Add(custName, phone, wantType, budget, needRemark, custType);
                if (newCustId <= 0)
                {
                    MessageBox.Show(this, "添加失败，请稍后重试！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HasSaved = true;
                MessageBox.Show(this, string.Format("客户信息添加成功！\n客户编号：{0}", newCustId), "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "保存失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ClearForm()
        {
            txtCustName.Clear();
            txtPhone.Clear();
            txtBudget.Clear();
            txtRemark.Clear();
            cboCustType.SelectedIndex = 0;
            cboWantType.SelectedIndex = 0;
            txtCustName.Focus();
        }
    }
}