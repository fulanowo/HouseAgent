using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// Users 表（用户表）的数据访问服务，实现增、删、改、查。
    /// 所有查询方法统一返回 DataTable。
    /// 表结构：UserId / UserName / Pwd / RealName / Role（管理员、业务员）
    /// </summary>
    public class UserService
    {
        /// <summary>角色：管理员。</summary>
        public const string RoleAdmin = "管理员";

        /// <summary>角色：业务员（默认角色）。</summary>
        public const string RoleSales = "业务员";

        /// <summary>查询时统一返回的列，避免 SELECT *。</summary>
        private const string SelectColumns = "UserId, UserName, Pwd, RealName, Role";

        /// <summary>
        /// 允许作为查询条件的字段白名单（忽略大小写）。
        /// 由于字段名不能用参数传值，必须做白名单校验，防止 SQL 注入。
        /// </summary>
        private static readonly Dictionary<string, string> AllowedFields =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "UserId", "UserId" },
                { "UserName", "UserName" },
                { "Pwd", "Pwd" },
                { "RealName", "RealName" },
                { "Role", "Role" }
            };

        private readonly string _connectionString;

        /// <summary>使用 App.config 中的连接字符串。</summary>
        public UserService()
        {
        }

        /// <summary>使用指定的连接字符串。</summary>
        public UserService(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region 查询

        /// <summary>查询全部用户（按 UserId 排序）。</summary>
        public DataTable GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Users ORDER BY UserId ASC";
            return ExecuteTable(sql);
        }

        /// <summary>根据主键 UserId 查询用户。</summary>
        public DataTable GetByUserId(int userId)
        {
            string sql = "SELECT " + SelectColumns + " FROM dbo.Users WHERE UserId = @UserId";
            return ExecuteTable(sql, DBHelper.CreateParameter("@UserId", userId));
        }

        /// <summary>根据用户名查询用户（精确匹配）。</summary>
        public DataTable GetByUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("用户名不能为空。", nameof(userName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Users WHERE UserName = @UserName";
            return ExecuteTable(sql, DBHelper.CreateParameter("@UserName", userName.Trim()));
        }

        /// <summary>根据真实姓名查询用户（精确匹配）。</summary>
        public DataTable GetByRealName(string realName)
        {
            if (string.IsNullOrWhiteSpace(realName))
            {
                throw new ArgumentException("真实姓名不能为空。", nameof(realName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Users WHERE RealName = @RealName";
            return ExecuteTable(sql, DBHelper.CreateParameter("@RealName", realName.Trim()));
        }

        /// <summary>根据角色查询用户（管理员 / 业务员）。</summary>
        public DataTable GetByRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                throw new ArgumentException("角色不能为空。", nameof(role));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Users WHERE Role = @Role ORDER BY UserId ASC";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Role", role.Trim()));
        }

        /// <summary>
        /// 根据任意一个字段查询（字段名限定为 UserId、UserName、Pwd、RealName、Role）。
        /// 例如：GetByField("Role", RoleAdmin)。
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
                    string.Format("不支持的查询字段：{0}。可用字段：UserId、UserName、Pwd、RealName、Role。", fieldName),
                    nameof(fieldName));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Users WHERE " + column + " = @Value";
            return ExecuteTable(sql, DBHelper.CreateParameter("@Value", value));
        }

        /// <summary>
        /// 组合条件查询：用户名、真实姓名支持模糊匹配，角色精确匹配。
        /// 参数为 null 或空字符串时该条件不参与查询，全部为空等价于 GetAll()。
        /// </summary>
        public DataTable Search(string userName = null, string realName = null, string role = null)
        {
            List<string> conditions = new List<string>();
            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(userName))
            {
                conditions.Add("UserName LIKE @UserName");
                parameters.Add(DBHelper.CreateParameter("@UserName", "%" + userName.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(realName))
            {
                conditions.Add("RealName LIKE @RealName");
                parameters.Add(DBHelper.CreateParameter("@RealName", "%" + realName.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                conditions.Add("Role = @Role");
                parameters.Add(DBHelper.CreateParameter("@Role", role.Trim()));
            }

            string sql = "SELECT " + SelectColumns + " FROM dbo.Users";
            if (conditions.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", conditions);
            }
            sql += " ORDER BY UserId ASC";

            return ExecuteTable(sql, parameters.ToArray());
        }

        /// <summary>判断用户名是否已存在（唯一约束校验）。</summary>
        public bool Exists(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return false;
            }

            const string sql = "SELECT COUNT(*) FROM dbo.Users WHERE UserName = @UserName";
            object result = ExecuteScalar(sql, DBHelper.CreateParameter("@UserName", userName.Trim()));
            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        /// <summary>登录校验：用户名和密码同时匹配返回 true。</summary>
        public bool Login(string userName, string pwd)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(pwd))
            {
                return false;
            }

            const string sql = "SELECT COUNT(*) FROM dbo.Users WHERE UserName = @UserName AND Pwd = @Pwd";
            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@UserName", userName.Trim()),
                DBHelper.CreateParameter("@Pwd", pwd));
            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        #endregion

        #region 新增 / 修改 / 删除

        /// <summary>
        /// 新增用户，返回新生成的 UserId；插入失败返回 0。
        /// 若数据库中对 UserName 建了唯一约束，重复用户名会抛出 SqlException。
        /// </summary>
        public int Add(string userName, string pwd, string realName, string role = RoleSales)
        {
            ValidateForWrite(userName, pwd, realName);
            ValidateRole(role);

            const string sql = @"
INSERT INTO dbo.Users (UserName, Pwd, RealName, Role)
VALUES (@UserName, @Pwd, @RealName, @Role);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object result = ExecuteScalar(
                sql,
                DBHelper.CreateParameter("@UserName", userName.Trim()),
                DBHelper.CreateParameter("@Pwd", pwd),
                DBHelper.CreateParameter("@RealName", realName.Trim()),
                DBHelper.CreateParameter("@Role", role));

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>按主键更新用户全部字段（用户名、密码、真实姓名、角色）。</summary>
        public bool Update(int userId, string userName, string pwd, string realName, string role)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("用户编号必须大于 0。", nameof(userId));
            }

            ValidateForWrite(userName, pwd, realName);
            ValidateRole(role);

            const string sql = @"
UPDATE dbo.Users
   SET UserName = @UserName,
       Pwd      = @Pwd,
       RealName = @RealName,
       Role     = @Role
 WHERE UserId = @UserId";

            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@UserName", userName.Trim()),
                DBHelper.CreateParameter("@Pwd", pwd),
                DBHelper.CreateParameter("@RealName", realName.Trim()),
                DBHelper.CreateParameter("@Role", role),
                DBHelper.CreateParameter("@UserId", userId));

            return rows > 0;
        }

        /// <summary>修改指定用户的密码。</summary>
        public bool UpdatePassword(int userId, string newPwd)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("用户编号必须大于 0。", nameof(userId));
            }
            if (string.IsNullOrEmpty(newPwd))
            {
                throw new ArgumentException("密码不能为空。", nameof(newPwd));
            }
            if (newPwd.Length > 50)
            {
                throw new ArgumentException("密码长度不能超过 50 个字符。", nameof(newPwd));
            }

            const string sql = "UPDATE dbo.Users SET Pwd = @Pwd WHERE UserId = @UserId";
            int rows = ExecuteNonQuery(
                sql,
                DBHelper.CreateParameter("@Pwd", newPwd),
                DBHelper.CreateParameter("@UserId", userId));

            return rows > 0;
        }

        /// <summary>按主键删除用户。</summary>
        public bool Delete(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("用户编号必须大于 0。", nameof(userId));
            }

            const string sql = "DELETE FROM dbo.Users WHERE UserId = @UserId";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@UserId", userId));
            return rows > 0;
        }

        /// <summary>按用户名删除用户。</summary>
        public bool DeleteByUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("用户名不能为空。", nameof(userName));
            }

            const string sql = "DELETE FROM dbo.Users WHERE UserName = @UserName";
            int rows = ExecuteNonQuery(sql, DBHelper.CreateParameter("@UserName", userName.Trim()));
            return rows > 0;
        }

        #endregion

        #region 内部辅助

        /// <summary>写入前的字段校验，避免拼写错误直接打到数据库。</summary>
        private static void ValidateForWrite(string userName, string pwd, string realName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("用户名不能为空。", nameof(userName));
            }
            if (userName.Trim().Length > 20)
            {
                throw new ArgumentException("用户名长度不能超过 20 个字符。", nameof(userName));
            }
            if (string.IsNullOrEmpty(pwd))
            {
                throw new ArgumentException("密码不能为空。", nameof(pwd));
            }
            if (pwd.Length > 50)
            {
                throw new ArgumentException("密码长度不能超过 50 个字符。", nameof(pwd));
            }
            if (string.IsNullOrWhiteSpace(realName))
            {
                throw new ArgumentException("真实姓名不能为空。", nameof(realName));
            }
            if (realName.Trim().Length > 20)
            {
                throw new ArgumentException("真实姓名长度不能超过 20 个字符。", nameof(realName));
            }
        }

        /// <summary>角色只能是“管理员”或“业务员”，与表上的 CHECK 约束保持一致。</summary>
        private static void ValidateRole(string role)
        {
            if (role != RoleAdmin && role != RoleSales)
            {
                throw new ArgumentException(
                    string.Format("角色只能是“{0}”或“{1}”。", RoleAdmin, RoleSales),
                    nameof(role));
            }
        }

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
