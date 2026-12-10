using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 用户实体类，对应 dbo.Users 表，并在类内部实现“创建新用户”的功能。
    /// 表结构：UserId / UserName / Pwd / RealName / Role（管理员、业务员）。
    /// </summary>
    public class User
    {
        /// <summary>用户编号（自增主键），新建成功后会回填。</summary>
        public int UserId { get; set; }

        /// <summary>用户名（唯一，最长 20 字符）。</summary>
        public string UserName { get; set; }

        /// <summary>密码（最长 50 字符）。</summary>
        public string Pwd { get; set; }

        /// <summary>真实姓名（最长 20 字符）。</summary>
        public string RealName { get; set; }

        /// <summary>角色，只能是“管理员”或“业务员”，默认“业务员”。</summary>
        public string Role { get; set; }

        /// <summary>创建空实体，角色默认为“业务员”。</summary>
        public User()
        {
            Role = UserService.RoleSales;
        }

        /// <summary>用用户名、密码、真实姓名创建实体，角色默认“业务员”。</summary>
        public User(string userName, string pwd, string realName, string role = UserService.RoleSales)
        {
            UserName = userName;
            Pwd = pwd;
            RealName = realName;
            Role = string.IsNullOrWhiteSpace(role) ? UserService.RoleSales : role;
        }

        /// <summary>
        /// 把当前对象作为新用户写入 Users 表，返回新生成的 UserId；插入失败返回 0。
        /// 成功后会回填 UserId 属性。用户名重复、字段为空、角色非法等情况会抛出异常。
        /// </summary>
        public int Create()
        {
            return Create(new UserService());
        }

        /// <summary>
        /// 使用指定的 UserService（可传入自定义连接字符串）写入新用户，方便测试或复用连接配置。
        /// </summary>
        public int Create(UserService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            if (string.IsNullOrWhiteSpace(Role))
            {
                Role = UserService.RoleSales;
            }

            int newUserId = service.Add(UserName, Pwd, RealName, Role);
            if (newUserId > 0)
            {
                UserId = newUserId;
            }

            return newUserId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码创建新用户，返回新生成的 UserId。
        /// 例如：int id = User.Create("zhangsan", "123456", "张三");
        /// </summary>
        public static int Create(string userName, string pwd, string realName, string role = UserService.RoleSales)
        {
            User user = new User(userName, pwd, realName, role);
            return user.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("User[{0}] {1}（{2}，{3}）", UserId, UserName, RealName, Role);
        }
    }
}
