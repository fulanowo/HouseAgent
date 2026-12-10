using System;
using System.Globalization;
using System.Windows.Forms;

namespace HouseAgentSystem.UI
{
    /// <summary>几个窗体共用的输入校验、下拉框和 DataView 过滤小工具。</summary>
    internal static class UiHelper
    {
        /// <summary>取下拉框当前显示文本；未选中时返回空字符串。</summary>
        public static string SelectedText(ComboBox combo)
        {
            return combo == null ? string.Empty : combo.Text.Trim();
        }

        /// <summary>按显示文本选中下拉项；找不到时把该文本补进列表再选中。</summary>
        public static bool SelectOrAddText(ComboBox combo, string text)
        {
            if (SelectText(combo, text))
            {
                return true;
            }

            if (combo == null || string.IsNullOrEmpty(text))
            {
                return false;
            }

            combo.Items.Add(text);
            combo.SelectedIndex = combo.Items.Count - 1;
            return true;
        }

        /// <summary>按显示文本选中下拉项；找不到时清空选择。</summary>
        public static bool SelectText(ComboBox combo, string text)
        {
            if (combo == null)
            {
                return false;
            }

            string target = text == null ? string.Empty : text.Trim();
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.GetItemText(combo.Items[i]), target, StringComparison.Ordinal))
                {
                    combo.SelectedIndex = i;
                    return true;
                }
            }

            combo.SelectedIndex = -1;
            return false;
        }

        /// <summary>统一提示框；有焦点控件时顺便聚焦，文本框内容全选。</summary>
        public static void ShowWarning(IWin32Window owner, string message, Control focus = null)
        {
            MessageBox.Show(owner, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focus == null)
            {
                return;
            }

            focus.Focus();
            TextBox textBox = focus as TextBox;
            if (textBox != null)
            {
                textBox.SelectAll();
            }
        }

        /// <summary>转义 DataView.RowFilter 的 LIKE 通配符和单引号。</summary>
        public static string EscapeLike(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value
                .Replace("[", "[[]")
                .Replace("'", "''")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        /// <summary>解析金额/面积，允许千分位；空字符串由调用方另行处理。</summary>
        public static bool TryParseMoney(string text, out decimal value)
        {
            return decimal.TryParse(
                (text ?? string.Empty).Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out value);
        }

        /// <summary>解析可空金额：空字符串返回 true 且 value 为 null。</summary>
        public static bool TryParseOptionalMoney(string text, out decimal? value)
        {
            value = null;
            string input = (text ?? string.Empty).Trim();
            if (input.Length == 0)
            {
                return true;
            }

            decimal number;
            if (!TryParseMoney(input, out number))
            {
                return false;
            }

            value = number;
            return true;
        }

        /// <summary>联系电话按数据库约定校验为 11 位数字。</summary>
        public static bool IsPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone) || phone.Length != 11)
            {
                return false;
            }

            foreach (char c in phone)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return true;
        }
    }
}