using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 系统日志实体类，对应 dbo.SysLog 表，并在类内部实现“新增系统日志”的功能。
    /// 表结构：LogId / UserId / OperateType / OperateTable / OperateTime / Detail
    /// </summary>
    public class SysLog
    {
        /// <summary>日志编号（自增主键），新建成功后会回填。</summary>
        public int LogId { get; set; }

        /// <summary>操作人编号（Users 表主键）。</summary>
        public int UserId { get; set; }

        /// <summary>操作类型，如“登录”“新增”（最长 20 字符）。</summary>
        public string OperateType { get; set; }

        /// <summary>被操作的数据表名（最长 20 字符）。</summary>
        public string OperateTable { get; set; }

        /// <summary>操作时间，空实体默认取当前时间。</summary>
        public DateTime OperateTime { get; set; }

        /// <summary>操作详情（可空，最长 300 字符）。</summary>
        public string Detail { get; set; }

        /// <summary>创建空实体，日期字段取当前时间。</summary>
        public SysLog()
        {
            OperateTime = DateTime.Now;
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public SysLog(int userId, string operateType, string operateTable, DateTime operateTime)
        {
            UserId = userId;
            OperateType = operateType;
            OperateTable = operateTable;
            OperateTime = operateTime;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 SysLog 表，返回新生成的 LogId；插入失败返回 0。
        /// 成功后会回填 LogId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new SysLogService());
        }

        /// <summary>使用指定的 SysLogService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(SysLogService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(UserId, OperateType, OperateTable, OperateTime, Detail);
            if (newId > 0)
            {
                LogId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增系统日志，返回新生成的 LogId，可空字段用命名参数传入。
        /// 例如：int id = SysLog.Create(1, "示例", "示例", DateTime.Now, "示例");
        /// </summary>
        public static int Create(int userId, string operateType, string operateTable, DateTime operateTime, string detail = null)
        {
            SysLog entity = new SysLog(userId, operateType, operateTable, operateTime);
            entity.Detail = detail;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("SysLog[{0}] {1} · {2}", LogId, UserId, OperateType);
        }
    }
}
