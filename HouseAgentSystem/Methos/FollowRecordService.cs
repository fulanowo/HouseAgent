using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// FollowRecord 表（跟进记录表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：FollowId / CustId / UserId / FollowTime / Content
    /// </summary>
    public class FollowRecordService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "FollowId, CustId, UserId, FollowTime, Content";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "FollowId", "FollowId" },
                { "CustId", "CustId" },
                { "UserId", "UserId" },
                { "FollowTime", "FollowTime" },
                { "Content", "Content" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public FollowRecordService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public FollowRecordService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部跟进记录（按 FollowId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.FollowRecord ORDER BY FollowId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 FollowId 查询跟进记录。</summary>
        public DataTable GetByFollowId(int followId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.FollowRecord WHERE FollowId = @FollowId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@FollowId", followId));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 FollowId、CustId、UserId、FollowTime、Content）。
        /// 例如：GetByField("CustId", 1);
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
                    string.Format("不支持的查询字段：{0}。可用字段：FollowId、CustId、UserId、FollowTime、Content。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.FollowRecord WHERE " + column + " = @Value ORDER BY FollowId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>新增跟进记录，返回新生成的 FollowId；插入失败返回 0。</summary>
        public int Add(int custId, int userId, DateTime followTime, string content = null)
        {
            const string sql = @"
INSERT INTO dbo.FollowRecord (CustId, UserId, FollowTime, Content)
VALUES (@CustId, @UserId, @FollowTime, @Content);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@FollowTime", followTime),
                DBHelper.CreateParameter("@Content", FieldCheck.Optional(content, "跟进内容", 500)));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新跟进记录全部字段。</summary>
        public bool Update(int followId, int custId, int userId, DateTime followTime, string content = null)
        {
            const string sql = @"
UPDATE dbo.FollowRecord
   SET CustId = @CustId,
       UserId = @UserId,
       FollowTime = @FollowTime,
       Content = @Content
 WHERE FollowId = @FollowId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@FollowTime", followTime),
                DBHelper.CreateParameter("@Content", FieldCheck.Optional(content, "跟进内容", 500)),
                DBHelper.CreateParameter("@FollowId", FieldCheck.Positive(followId, "跟进编号")));

            return rows > 0;
        }

        /// <summary>按主键删除跟进记录。</summary>
        public bool Delete(int followId)
        {
            const string sql = "DELETE FROM dbo.FollowRecord WHERE FollowId = @FollowId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@FollowId", FieldCheck.Positive(followId, "跟进编号")));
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