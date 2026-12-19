using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// VisitRecord 表（带看记录表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：VisitId / HouseId / CustId / UserId / VisitTime / Remark
    /// </summary>
    public class VisitRecordService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "VisitId, HouseId, CustId, UserId, VisitTime, Remark";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "VisitId", "VisitId" },
                { "HouseId", "HouseId" },
                { "CustId", "CustId" },
                { "UserId", "UserId" },
                { "VisitTime", "VisitTime" },
                { "Remark", "Remark" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public VisitRecordService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public VisitRecordService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部带看记录（按 VisitId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.VisitRecord ORDER BY VisitId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 VisitId 查询带看记录。</summary>
        public DataTable GetByVisitId(int visitId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.VisitRecord WHERE VisitId = @VisitId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@VisitId", visitId));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 VisitId、HouseId、CustId、UserId、VisitTime、Remark）。
        /// 例如：GetByField("HouseId", 1);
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
                    string.Format("不支持的查询字段：{0}。可用字段：VisitId、HouseId、CustId、UserId、VisitTime、Remark。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.VisitRecord WHERE " + column + " = @Value ORDER BY VisitId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        /// <summary>
        /// 查询带看记录及显示所需的房源小区、客户姓名、业务员姓名，
        /// 按看房时间倒序（同一时间按 VisitId 倒序）。供所有看房记录页使用。
        /// </summary>
        public DataTable GetDetails()
        {
            const string sql = @"
SELECT v.VisitId, v.HouseId, h.Community, v.CustId, c.CustName,
       v.UserId, u.RealName, v.VisitTime, v.Remark
FROM dbo.VisitRecord AS v
INNER JOIN dbo.House AS h ON h.HouseId = v.HouseId
INNER JOIN dbo.Customer AS c ON c.CustId = v.CustId
INNER JOIN dbo.Users AS u ON u.UserId = v.UserId
ORDER BY v.VisitTime DESC, v.VisitId DESC;";
            return ExecuteTable(sql);
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>新增带看记录，返回新生成的 VisitId；插入失败返回 0。</summary>
        public int Add(int houseId, int custId, int userId, DateTime visitTime, string remark = null)
        {
            const string sql = @"
INSERT INTO dbo.VisitRecord (HouseId, CustId, UserId, VisitTime, Remark)
VALUES (@HouseId, @CustId, @UserId, @VisitTime, @Remark);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@HouseId", FieldCheck.Positive(houseId, "房源编号")),
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@VisitTime", visitTime),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新带看记录全部字段。</summary>
        public bool Update(int visitId, int houseId, int custId, int userId, DateTime visitTime, string remark = null)
        {
            const string sql = @"
UPDATE dbo.VisitRecord
   SET HouseId = @HouseId,
       CustId = @CustId,
       UserId = @UserId,
       VisitTime = @VisitTime,
       Remark = @Remark
 WHERE VisitId = @VisitId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@HouseId", FieldCheck.Positive(houseId, "房源编号")),
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@VisitTime", visitTime),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)),
                DBHelper.CreateParameter("@VisitId", FieldCheck.Positive(visitId, "带看编号")));

            return rows > 0;
        }

        /// <summary>按主键删除带看记录。</summary>
        public bool Delete(int visitId)
        {
            const string sql = "DELETE FROM dbo.VisitRecord WHERE VisitId = @VisitId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@VisitId", FieldCheck.Positive(visitId, "带看编号")));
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
