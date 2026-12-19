using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// House 表（房源表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：HouseId / Community / HouseType / Area / Floor / Direction / Price / RentSell / HouseStatus / ImgPath / Remark / CustId
    /// </summary>
    public class HouseService
    {
        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "HouseId, Community, HouseType, Area, Floor, Direction, Price, RentSell, HouseStatus, ImgPath, Remark, CustId";

        /// <summary>允许作为查询条件的字段白名单（忽略大小写），防止字段名注入。</summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "HouseId", "HouseId" },
                { "Community", "Community" },
                { "HouseType", "HouseType" },
                { "Area", "Area" },
                { "Floor", "Floor" },
                { "Direction", "Direction" },
                { "Price", "Price" },
                { "RentSell", "RentSell" },
                { "HouseStatus", "HouseStatus" },
                { "ImgPath", "ImgPath" },
                { "Remark", "Remark" },
                { "CustId", "CustId" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public HouseService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public HouseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部房源（按 HouseId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.House ORDER BY HouseId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 HouseId 查询房源。</summary>
        public DataTable GetByHouseId(int houseId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.House WHERE HouseId = @HouseId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@HouseId", houseId));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 HouseId、Community、HouseType、Area、Floor、Direction、Price、RentSell、HouseStatus、ImgPath、Remark、CustId）。
        /// 例如：GetByField("Community", "示例");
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
                    string.Format("不支持的查询字段：{0}。可用字段：HouseId、Community、HouseType、Area、Floor、Direction、Price、RentSell、HouseStatus、ImgPath、Remark、CustId。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.House WHERE " + column + " = @Value ORDER BY HouseId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        /// <summary>
        /// 按状态统计房源套数：待售、待租、已售、已租 四行固定出现，无数据时为 0。
        /// 供房源状态统计页使用。
        /// </summary>
        public DataTable GetStatusStats()
        {
            const string sql = @"
SELECT s.HouseStatus, COUNT(h.HouseId) AS HouseCount
FROM (VALUES (N'待售'), (N'待租'), (N'已售'), (N'已租')) AS s(HouseStatus)
LEFT JOIN dbo.House AS h ON h.HouseStatus = s.HouseStatus
GROUP BY s.HouseStatus
ORDER BY CASE s.HouseStatus
             WHEN N'待售' THEN 1
             WHEN N'待租' THEN 2
             WHEN N'已售' THEN 3
             ELSE 4
         END;";
            return ExecuteTable(sql);
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>新增房源，返回新生成的 HouseId；插入失败返回 0。</summary>
        public int Add(string community, string houseType, decimal area, decimal price, string rentSell = "出售", string houseStatus = "待售", string floor = null, string direction = null, string imgPath = null, string remark = null, int? custId = null)
        {
            const string sql = @"
INSERT INTO dbo.House (Community, HouseType, Area, Price, RentSell, HouseStatus, Floor, Direction, ImgPath, Remark, CustId)
VALUES (@Community, @HouseType, @Area, @Price, @RentSell, @HouseStatus, @Floor, @Direction, @ImgPath, @Remark, @CustId);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@Community", FieldCheck.Required(community, "小区名称", 50)),
                DBHelper.CreateParameter("@HouseType", FieldCheck.Required(houseType, "户型", 20)),
                DBHelper.CreateParameter("@Area", FieldCheck.NonNegative(area, "面积")),
                DBHelper.CreateParameter("@Price", FieldCheck.NonNegative(price, "价格")),
                DBHelper.CreateParameter("@RentSell", FieldCheck.Required(rentSell, "租售类型", 4)),
                DBHelper.CreateParameter("@HouseStatus", FieldCheck.Required(houseStatus, "房源状态", 6)),
                DBHelper.CreateParameter("@Floor", FieldCheck.Optional(floor, "楼层", 20)),
                DBHelper.CreateParameter("@Direction", FieldCheck.Optional(direction, "朝向", 10)),
                DBHelper.CreateParameter("@ImgPath", FieldCheck.Optional(imgPath, "图片路径", 300)),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)),
                DBHelper.CreateParameter("@CustId", custId.HasValue ? (object)FieldCheck.Positive(custId.Value, "客户编号") : DBNull.Value));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新房源全部字段。</summary>
        public bool Update(int houseId, string community, string houseType, decimal area, decimal price, string rentSell = "出售", string houseStatus = "待售", string floor = null, string direction = null, string imgPath = null, string remark = null, int? custId = null)
        {
            const string sql = @"
UPDATE dbo.House
   SET Community = @Community,
       HouseType = @HouseType,
       Area = @Area,
       Price = @Price,
       RentSell = @RentSell,
       HouseStatus = @HouseStatus,
       Floor = @Floor,
       Direction = @Direction,
       ImgPath = @ImgPath,
       Remark = @Remark,
       CustId = @CustId
 WHERE HouseId = @HouseId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@Community", FieldCheck.Required(community, "小区名称", 50)),
                DBHelper.CreateParameter("@HouseType", FieldCheck.Required(houseType, "户型", 20)),
                DBHelper.CreateParameter("@Area", FieldCheck.NonNegative(area, "面积")),
                DBHelper.CreateParameter("@Price", FieldCheck.NonNegative(price, "价格")),
                DBHelper.CreateParameter("@RentSell", FieldCheck.Required(rentSell, "租售类型", 4)),
                DBHelper.CreateParameter("@HouseStatus", FieldCheck.Required(houseStatus, "房源状态", 6)),
                DBHelper.CreateParameter("@Floor", FieldCheck.Optional(floor, "楼层", 20)),
                DBHelper.CreateParameter("@Direction", FieldCheck.Optional(direction, "朝向", 10)),
                DBHelper.CreateParameter("@ImgPath", FieldCheck.Optional(imgPath, "图片路径", 300)),
                DBHelper.CreateParameter("@Remark", FieldCheck.Optional(remark, "备注", 200)),
                DBHelper.CreateParameter("@CustId", custId.HasValue ? (object)FieldCheck.Positive(custId.Value, "客户编号") : DBNull.Value),
                DBHelper.CreateParameter("@HouseId", FieldCheck.Positive(houseId, "房源编号")));

            return rows > 0;
        }

        /// <summary>按主键删除房源。</summary>
        public bool Delete(int houseId)
        {
            const string sql = "DELETE FROM dbo.House WHERE HouseId = @HouseId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@HouseId", FieldCheck.Positive(houseId, "房源编号")));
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
