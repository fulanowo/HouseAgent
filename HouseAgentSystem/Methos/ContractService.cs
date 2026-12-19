using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// Contract 表（合同表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：ContractId / HouseId / CustId / UserId / DealPrice / DealDate / Remark
    /// </summary>
    public class ContractService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "ContractId, HouseId, CustId, UserId, DealPrice, DealDate, Remark";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ContractId", "ContractId" },
                { "HouseId", "HouseId" },
                { "CustId", "CustId" },
                { "UserId", "UserId" },
                { "DealPrice", "DealPrice" },
                { "DealDate", "DealDate" },
                { "Remark", "Remark" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public ContractService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public ContractService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部合同（按 ContractId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Contract ORDER BY ContractId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>
        /// 查询合同及其显示所需的关联字段：房源小区/户型/租售类型/房东、成交客户、经办业务员。
        /// 供合同信息管理界面直接绑定；ContractType 由 House.RentSell 派生，LandlordId 来自 House.CustId。
        /// </summary>
        public DataTable GetDetails()
        {
            const string sql = @"
SELECT c.ContractId, c.HouseId, c.CustId, c.UserId, c.DealPrice, c.DealDate, c.Remark,
       h.Community, h.HouseType, h.RentSell AS ContractType, h.CustId AS LandlordId,
       buyer.CustName AS BuyerName, buyer.CustType AS BuyerType,
       owner.CustName AS LandlordName,
       u.RealName AS UserName, u.UserName AS LoginName
FROM dbo.Contract AS c
INNER JOIN dbo.House AS h ON h.HouseId = c.HouseId
INNER JOIN dbo.Customer AS buyer ON buyer.CustId = c.CustId
INNER JOIN dbo.Users AS u ON u.UserId = c.UserId
LEFT JOIN dbo.Customer AS owner ON owner.CustId = h.CustId
ORDER BY c.ContractId ASC;";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 ContractId 查询合同。</summary>
        public DataTable GetByContractId(int contractId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Contract WHERE ContractId = @ContractId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@ContractId", contractId));
        }
        /// 根据任意一个字段查询（字段名限定为 ContractId、HouseId、CustId、UserId、DealPrice、DealDate、Remark）。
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
                    string.Format("不支持的查询字段：{0}。可用字段：ContractId、HouseId、CustId、UserId、DealPrice、DealDate、Remark。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Contract WHERE " + column + " = @Value ORDER BY ContractId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        /// <summary>
        /// 按业务员汇总业绩：成交笔数、成交总额（Contract.DealPrice 求和，时间按 DealDate）。
        /// 对象为 Role='业务员' 的用户，加上任何有成交合同的用户；无成交也返回 0 笔 / 0 元。
        /// </summary>
        public DataTable GetPerfStats(int? userId = null, DateTime? from = null, DateTime? to = null)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            List<string> dateConditions = new List<string>();
            AddPerfDateFilter(parameters, dateConditions, from, to, "c.DealDate");
            string joinFilter = dateConditions.Count == 0
                ? string.Empty
                : " AND " + string.Join(" AND ", dateConditions.ToArray());

            string userFilter = string.Empty;
            if (userId.HasValue && userId.Value > 0)
            {
                userFilter = " AND u.UserId = @UserId";
                parameters.Add(DBHelper.CreateParameter("@UserId", userId.Value));
            }

            string sql = @"
SELECT u.UserId, u.RealName,
       COUNT(c.ContractId) AS DealCount,
       ISNULL(SUM(c.DealPrice), 0) AS TotalDealPrice
FROM dbo.Users AS u
LEFT JOIN dbo.Contract AS c ON c.UserId = u.UserId" + joinFilter + @"
WHERE (u.Role = N'业务员' OR EXISTS (SELECT 1 FROM dbo.Contract AS x WHERE x.UserId = u.UserId))" + userFilter + @"
GROUP BY u.UserId, u.RealName
ORDER BY TotalDealPrice DESC, DealCount DESC, u.UserId ASC;";
            return ExecuteTable(sql, parameters.ToArray());
        }

        /// <summary>
        /// 合同明细：与 GetPerfStats 使用相同的业务员与日期过滤条件，
        /// 返回合同编号、签约日期、房源、成交客户、业务员、成交价与备注。
        /// </summary>
        public DataTable GetPerfDetails(int? userId = null, DateTime? from = null, DateTime? to = null)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            List<string> conditions = new List<string>();
            if (userId.HasValue && userId.Value > 0)
            {
                conditions.Add("c.UserId = @UserId");
                parameters.Add(DBHelper.CreateParameter("@UserId", userId.Value));
            }
            AddPerfDateFilter(parameters, conditions, from, to, "c.DealDate");
            string where = conditions.Count == 0
                ? string.Empty
                : "WHERE " + string.Join(" AND ", conditions.ToArray());

            string sql = @"
SELECT c.ContractId, c.DealDate, c.HouseId, h.Community, c.CustId, cust.CustName,
       c.UserId, u.RealName, c.DealPrice, c.Remark
FROM dbo.Contract AS c
INNER JOIN dbo.House AS h ON h.HouseId = c.HouseId
INNER JOIN dbo.Customer AS cust ON cust.CustId = c.CustId
INNER JOIN dbo.Users AS u ON u.UserId = c.UserId
" + where + @"
ORDER BY c.DealDate DESC, c.ContractId DESC;";
            return ExecuteTable(sql, parameters.ToArray());
        }

        /// <summary>按签约月份（yyyy-MM）汇总成交笔数与成交总额，按月份升序。</summary>
        public DataTable GetMonthlyStats()
        {
            const string sql = @"
SELECT CONVERT(char(7), DealDate, 120) AS Month,
       COUNT(*) AS DealCount,
       SUM(DealPrice) AS TotalDealPrice
FROM dbo.Contract
GROUP BY CONVERT(char(7), DealDate, 120)
ORDER BY Month ASC;";
            return ExecuteTable(sql);
        }

        /// <summary>业绩统计与明细共用的日期过滤：from 含当日，to 含当日全天（小于次日 0 点）。</summary>
        private static void AddPerfDateFilter(List<SqlParameter> parameters, List<string> conditions,
            DateTime? from, DateTime? to, string dateColumn)
        {
            if (from.HasValue)
            {
                conditions.Add(dateColumn + " >= @FromDate");
                parameters.Add(DBHelper.CreateParameter("@FromDate", from.Value.Date));
            }
            if (to.HasValue)
            {
                conditions.Add(dateColumn + " < @ToDate");
                parameters.Add(DBHelper.CreateParameter("@ToDate", to.Value.Date.AddDays(1)));
            }
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>
        /// 按房源是否有合同同步 HouseStatus：有合同 → 已租/已售；无合同 → 待租/待售。
        /// 在调用方的事务内执行，与合同增删改保持原子性。
        /// </summary>
        private static void SyncHouseStatus(DBHelper db, int houseId)
        {
            const string sql = @"
UPDATE dbo.House
   SET HouseStatus = CASE WHEN EXISTS (SELECT 1 FROM dbo.Contract WHERE HouseId = @HouseId)
                         THEN CASE RentSell WHEN N'出租' THEN N'已租' ELSE N'已售' END
                         ELSE CASE RentSell WHEN N'出租' THEN N'待租' ELSE N'待售' END
                    END
 WHERE HouseId = @HouseId";

            db.ExecuteNonQuery(sql, DBHelper.CreateParameter("@HouseId", houseId));
        }

        /// <summary>新增合同，返回新生成的 ContractId；插入失败返回 0。保存合同后在同一事务内同步房源状态。</summary>
        public int Add(int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate, string remark = null)
        {
            const string sql = @"
INSERT INTO dbo.Contract (HouseId, CustId, UserId, DealPrice, DealDate, Remark)
VALUES (@HouseId, @CustId, @UserId, @DealPrice, @DealDate, @Remark);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int validHouseId = FieldCheck.Positive(houseId, "房源编号");
            SqlParameter[] parameters = new SqlParameter[]
            {
                DBHelper.CreateParameter("@HouseId", validHouseId),
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@DealPrice", FieldCheck.NonNegative(dealPrice, "成交价")),
                DBHelper.CreateParameter("@DealDate", dealDate),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200))
            };

            using (DBHelper db = CreateHelper())
            {
                try
                {
                    db.BeginTransaction();
                    object result = db.ExecuteScalar(sql, parameters);
                    int newContractId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    if (newContractId <= 0)
                    {
                        db.Rollback();
                        return 0;
                    }

                    SyncHouseStatus(db, validHouseId);
                    db.Commit();
                    return newContractId;
                }
                catch
                {
                    if (db.Transaction != null)
                    {
                        db.Rollback();
                    }
                    throw;
                }
            }
        }

        /// <summary>按主键更新合同全部字段；在同一事务内同步旧房源与新房源的状态。</summary>
        public bool Update(int contractId, int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate, string remark = null)
        {
            const string sql = @"
UPDATE dbo.Contract
   SET HouseId = @HouseId,
       CustId = @CustId,
       UserId = @UserId,
       DealPrice = @DealPrice,
       DealDate = @DealDate,
       Remark = @Remark
 WHERE ContractId = @ContractId";

            int validContractId = FieldCheck.Positive(contractId, "合同编号");
            int validHouseId = FieldCheck.Positive(houseId, "房源编号");
            SqlParameter[] parameters = new SqlParameter[]
            {
                DBHelper.CreateParameter("@HouseId", validHouseId),
                DBHelper.CreateParameter("@CustId", FieldCheck.Positive(custId, "客户编号")),
                DBHelper.CreateParameter("@UserId", FieldCheck.Positive(userId, "业务员编号")),
                DBHelper.CreateParameter("@DealPrice", FieldCheck.NonNegative(dealPrice, "成交价")),
                DBHelper.CreateParameter("@DealDate", dealDate),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)),
                DBHelper.CreateParameter("@ContractId", validContractId)
            };

            using (DBHelper db = CreateHelper())
            {
                try
                {
                    db.BeginTransaction();
                    object oldHouse = db.ExecuteScalar(
                        "SELECT HouseId FROM dbo.Contract WHERE ContractId = @ContractId",
                        DBHelper.CreateParameter("@ContractId", validContractId));
                    if (oldHouse == null || oldHouse == DBNull.Value)
                    {
                        db.Rollback();
                        return false;
                    }

                    int oldHouseId = Convert.ToInt32(oldHouse);
                    int rows = db.ExecuteNonQuery(sql, parameters);
                    if (rows <= 0)
                    {
                        db.Rollback();
                        return false;
                    }

                    if (oldHouseId != validHouseId)
                    {
                        SyncHouseStatus(db, oldHouseId);
                    }
                    SyncHouseStatus(db, validHouseId);
                    db.Commit();
                    return true;
                }
                catch
                {
                    if (db.Transaction != null)
                    {
                        db.Rollback();
                    }
                    throw;
                }
            }
        }

        /// <summary>按主键删除合同；在同一事务内同步房源状态，被佣金外键阻止时整体回滚。</summary>
        public bool Delete(int contractId)
        {
            const string sql = "DELETE FROM dbo.Contract WHERE ContractId = @ContractId";
            int validContractId = FieldCheck.Positive(contractId, "合同编号");

            using (DBHelper db = CreateHelper())
            {
                try
                {
                    db.BeginTransaction();
                    object oldHouse = db.ExecuteScalar(
                        "SELECT HouseId FROM dbo.Contract WHERE ContractId = @ContractId",
                        DBHelper.CreateParameter("@ContractId", validContractId));
                    if (oldHouse == null || oldHouse == DBNull.Value)
                    {
                        db.Rollback();
                        return false;
                    }

                    int oldHouseId = Convert.ToInt32(oldHouse);
                    int rows = db.ExecuteNonQuery(sql, DBHelper.CreateParameter("@ContractId", validContractId));
                    if (rows <= 0)
                    {
                        db.Rollback();
                        return false;
                    }

                    SyncHouseStatus(db, oldHouseId);
                    db.Commit();
                    return true;
                }
                catch
                {
                    if (db.Transaction != null)
                    {
                        db.Rollback();
                    }
                    throw;
                }
            }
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
