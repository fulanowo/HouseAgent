using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 跟进记录实体类，对应 dbo.FollowRecord 表，并在类内部实现“新增跟进记录”的功能。
    /// 表结构：FollowId / CustId / UserId / FollowTime / Content
    /// </summary>
    public class FollowRecord
    {
        /// <summary>跟进编号（自增主键），新建成功后会回填。</summary>
        public int FollowId { get; set; }

        /// <summary>跟进客户编号（Customer 表主键）。</summary>
        public int CustId { get; set; }

        /// <summary>跟进业务员编号（Users 表主键）。</summary>
        public int UserId { get; set; }

        /// <summary>跟进时间，空实体默认取当前时间。</summary>
        public DateTime FollowTime { get; set; }

        /// <summary>跟进内容（可空，最长 500 字符）。</summary>
        public string Content { get; set; }

        /// <summary>创建空实体，日期字段取当前时间。</summary>
        public FollowRecord()
        {
            FollowTime = DateTime.Now;
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public FollowRecord(int custId, int userId, DateTime followTime)
        {
            CustId = custId;
            UserId = userId;
            FollowTime = followTime;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 FollowRecord 表，返回新生成的 FollowId；插入失败返回 0。
        /// 成功后会回填 FollowId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new FollowRecordService());
        }

        /// <summary>使用指定的 FollowRecordService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(FollowRecordService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(CustId, UserId, FollowTime, Content);
            if (newId > 0)
            {
                FollowId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增跟进记录，返回新生成的 FollowId，可空字段用命名参数传入。
        /// 例如：int id = FollowRecord.Create(1, 1, DateTime.Now, "示例");
        /// </summary>
        public static int Create(int custId, int userId, DateTime followTime, string content = null)
        {
            FollowRecord entity = new FollowRecord(custId, userId, followTime);
            entity.Content = content;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("FollowRecord[{0}] {1} · {2}", FollowId, CustId, UserId);
        }
    }
}
