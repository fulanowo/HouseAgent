using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// Commission 表（佣金表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：CommId / ContractId / CommMoney / ReceiveDate / Status / Remark
    /// </summary>
    public class CommissionService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "CommId, ContractId, CommMoney, ReceiveDate, Status, Remark";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "CommId", "CommId" },
                { "ContractId", "ContractId" },
                { "CommMoney", "CommMoney" },
                { "ReceiveDate", "ReceiveDate" },
                { "Status", "Status" },
                { "Remark", "Remark" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public CommissionService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public CommissionService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部佣金（按 CommId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Commission ORDER BY CommId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 CommId 查询佣金。</summary>
        public DataTable GetByCommId(int commId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Commission WHERE CommId = @CommId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@CommId", commId));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 CommId、ContractId、CommMoney、ReceiveDate、Status、Remark）。
        /// 例如：GetByField("ContractId", 1);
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
                    string.Format("不支持的查询字段：{0}。可用字段：CommId、ContractId、CommMoney、ReceiveDate、Status、Remark。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Commission WHERE " + column + " = @Value ORDER BY CommId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>新增佣金，返回新生成的 CommId；插入失败返回 0。</summary>
        public int Add(int contractId, decimal commMoney, string status = "未收", DateTime? receiveDate = null, string remark = null)
        {
            const string sql = @"
INSERT INTO dbo.Commission (ContractId, CommMoney, Status, ReceiveDate, Remark)
VALUES (@ContractId, @CommMoney, @Status, @ReceiveDate, @Remark);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@ContractId", FieldCheck.Positive(contractId, "合同编号")),
                DBHelper.CreateParameter("@CommMoney", FieldCheck.NonNegative(commMoney, "佣金金额")),
                DBHelper.CreateParameter("@Status", FieldCheck.Required(status, "收取状态", 6)),
                DBHelper.CreateParameter("@ReceiveDate", receiveDate),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新佣金全部字段。</summary>
        public bool Update(int commId, int contractId, decimal commMoney, string status = "未收", DateTime? receiveDate = null, string remark = null)
        {
            const string sql = @"
UPDATE dbo.Commission
   SET ContractId = @ContractId,
       CommMoney = @CommMoney,
       Status = @Status,
       ReceiveDate = @ReceiveDate,
       Remark = @Remark
 WHERE CommId = @CommId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@ContractId", FieldCheck.Positive(contractId, "合同编号")),
                DBHelper.CreateParameter("@CommMoney", FieldCheck.NonNegative(commMoney, "佣金金额")),
                DBHelper.CreateParameter("@Status", FieldCheck.Required(status, "收取状态", 6)),
                DBHelper.CreateParameter("@ReceiveDate", receiveDate),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)),
                DBHelper.CreateParameter("@CommId", FieldCheck.Positive(commId, "佣金编号")));

            return rows > 0;
        }

        /// <summary>按主键删除佣金。</summary>
        public bool Delete(int commId)
        {
            const string sql = "DELETE FROM dbo.Commission WHERE CommId = @CommId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@CommId", FieldCheck.Positive(commId, "佣金编号")));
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