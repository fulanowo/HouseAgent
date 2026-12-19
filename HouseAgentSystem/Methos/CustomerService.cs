using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// Customer 表（客户表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：CustId / CustName / Phone / WantType / CustType / Budget / NeedRemark
    /// </summary>
    public class CustomerService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "CustId, CustName, Phone, WantType, CustType, Budget, NeedRemark";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "CustId", "CustId" },
                { "CustName", "CustName" },
                { "Phone", "Phone" },
                { "WantType", "WantType" },
                { "CustType", "CustType" },
                { "Budget", "Budget" },
                { "NeedRemark", "NeedRemark" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public CustomerService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public CustomerService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部客户（按 CustId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Customer ORDER BY CustId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 CustId 查询客户。</summary>
        public DataTable GetByCustId(int custId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Customer WHERE CustId = @CustId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@CustId", custId));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 CustId、CustName、Phone、WantType、CustType、Budget、NeedRemark）。
        /// 例如：GetByField("CustName", "示例");
        /// </summary>
        public DataTable GetByField(string fieldName, object value)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                throw new ArgumentException("查询字段不能为空。", nameof(fieldName));
            }

            string column;
            if (!AllowedFields.TryGetValue(fieldName.Trim(), out column))
            {
                throw new ArgumentException(
                    string.Format("不支持的查询字段：{0}。可用字段：CustId、CustName、Phone、WantType、CustType、Budget、NeedRemark。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Customer WHERE " + column + " = @Value ORDER BY CustId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>新增客户，返回新生成的 CustId；插入失败返回 0。</summary>
        public int Add(string custName, string phone, string wantType = null, decimal? budget = null, string needRemark = null, string custType = null)
        {
            const string sql = @"
INSERT INTO dbo.Customer (CustName, Phone, WantType, CustType, Budget, NeedRemark)
VALUES (@CustName, @Phone, @WantType, @CustType, @Budget, @NeedRemark);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@CustName", FieldCheck.Required(custName, "客户姓名", 20)),
                DBHelper.CreateParameter("@Phone", FieldCheck.FixedLength(phone, "联系电话", 11)),
                DBHelper.CreateParameter("@WantType", FieldCheck.Optional(wantType, "意向户型", 20)),
                DBHelper.CreateParameter("@CustType", FieldCheck.Optional(custType, "客户类型", 20)),
                DBHelper.CreateParameter("@Budget", FieldCheck.NonNegative(budget, "意向预算")),
                DBHelper.CreateParameter("@NeedRemark", FieldCheck.Optional(needRemark, "需求说明", 200)));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新客户全部字段。</summary>
        public bool Update(int custId, string custName, string phone, string wantType = null, decimal? budget = null, string needRemark = null, string custType = null)
        {
            const string sql = @"
UPDATE dbo.Customer
   SET CustName = @CustName,
       Phone = @Phone,
       WantType = @WantType,
       CustType = @CustType,
       Budget = @Budget,
       NeedRemark = @NeedRemark
 WHERE CustId = @CustId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@CustName", FieldCheck.Required(custName, "客户姓名", 20)),
                DBHelper.CreateParameter("@Phone", FieldCheck.FixedLength(phone, "联系电话", 11)),
                DBHelper.CreateParameter("@WantType", FieldCheck.Optional(wantType, "意向户型", 20)),
                DBHelper.CreateParameter("@CustType", FieldCheck.Optional(custType, "客户类型", 20)),
                DBHelper.CreateParameter("@Budget", FieldCheck.NonNegative(budget, "意向预算")),
                DBHelper.CreateParameter("@NeedRemark", FieldCheck.Optional(needRemark, "需求说明", 200)),
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")));

            return rows > 0;
        }

        /// <summary>按主键删除客户。</summary>
        public bool Delete(int custId)
        {
            const string sql = "DELETE FROM dbo.Customer WHERE CustId = @CustId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")));
            return rows > 0;
        }

        #endregion

        #region 内部辅助

        private DBHelper CreateHelper()
        {
            return string.IsNullOrWhiteSpace(_connectionString)
                ? new DBHelper()
                : new DBHelper(_connectionString);
        }

        private DataTable ExecuteTable(string sql, params SqlParameter[] parameters)
        {
            using (DBHelper db = CreateHelper())
            {
                return db.ExecuteDataTable(sql, parameters);
            }
        }

        private int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (DBHelper db = CreateHelper())
            {
                return db.ExecuteNonQuery(sql, parameters);
            }
        }

        private object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (DBHelper db = CreateHelper())
            {
                return db.ExecuteScalar(sql, parameters);
            }
        }

        #endregion
    }
}
