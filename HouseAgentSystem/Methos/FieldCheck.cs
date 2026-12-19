using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 写入前的字段校验：必填、长度上限、编号为正、数值非负。
    /// 长度按 nvarchar 列的实际字符数给出，避免超长内容到数据库才报错。
    /// </summary>
    internal static class FieldCheck
    {
        /// <summary>必填字符串，返回去掉首尾空格后的值。</summary>
        public static string Required(string value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(fieldName + "不能为空。");
            }
            if (value.Trim().Length > maxLength)
            {
                throw new ArgumentException(string.Format("{0}长度不能超过 {1} 个字符。", fieldName, maxLength));
            }
            return value.Trim();
        }

        /// <summary>可空字符串，空字符串按 null 写入，返回去掉首尾空格后的值。</summary>
        public static string Optional(string value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            if (value.Trim().Length > maxLength)
            {
                throw new ArgumentException(string.Format("{0}长度不能超过 {1} 个字符。", fieldName, maxLength));
            }
            return value.Trim();
        }

        /// <summary>主键、外键编号必须为正数。</summary>
        public static int Positive(int value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ArgumentException(fieldName + "必须大于 0。");
            }
            return value;
        }

        /// <summary>金额、面积等数值不能为负。</summary>
        public static decimal NonNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new ArgumentException(fieldName + "不能为负数。");
            }
            return value;
        }

        /// <summary>面积、房价、成交价等必须大于零的数值。</summary>
        public static decimal Positive(decimal value, string fieldName)
        {
            if (value <= 0)
            {
                throw new ArgumentException(fieldName + "必须大于 0。");
            }
            return value;
        }

        /// <summary>必填且长度固定的字符串，返回去掉首尾空格后的值。</summary>
        public static string FixedLength(string value, string fieldName, int length)
        {
            string trimmed = Required(value, fieldName, length);
            if (trimmed.Length != length)
            {
                throw new ArgumentException(string.Format("{0}长度必须为 {1} 位。", fieldName, length));
            }
            return trimmed;
        }

        /// <summary>可空数值：null 原样返回，非 null 时不能为负。</summary>
        public static decimal? NonNegative(decimal? value, string fieldName)
        {
            if (value.HasValue && value.Value < 0)
            {
                throw new ArgumentException(fieldName + "不能为负数。");
            }
            return value;
        }
    }
}
