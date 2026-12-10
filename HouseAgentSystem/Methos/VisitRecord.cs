using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 带看记录实体类，对应 dbo.VisitRecord 表，并在类内部实现“新增带看记录”的功能。
    /// 表结构：VisitId / HouseId / CustId / UserId / VisitTime / Remark
    /// </summary>
    public class VisitRecord
    {
        /// <summary>带看编号（自增主键），新建成功后会回填。</summary>
        public int VisitId { get; set; }

        /// <summary>带看房源编号（House 表主键）。</summary>
        public int HouseId { get; set; }

        /// <summary>带看客户编号（Customer 表主键）。</summary>
        public int CustId { get; set; }

        /// <summary>带看业务员编号（Users 表主键）。</summary>
        public int UserId { get; set; }

        /// <summary>带看时间，空实体默认取当前时间。</summary>
        public DateTime VisitTime { get; set; }

        /// <summary>备注（可空，最长 200 字符）。</summary>
        public string Remark { get; set; }

        /// <summary>创建空实体，日期字段取当前时间。</summary>
        public VisitRecord()
        {
            VisitTime = DateTime.Now;
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public VisitRecord(int houseId, int custId, int userId, DateTime visitTime)
        {
            HouseId = houseId;
            CustId = custId;
            UserId = userId;
            VisitTime = visitTime;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 VisitRecord 表，返回新生成的 VisitId；插入失败返回 0。
        /// 成功后会回填 VisitId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new VisitRecordService());
        }

        /// <summary>使用指定的 VisitRecordService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(VisitRecordService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(HouseId, CustId, UserId, VisitTime, Remark);
            if (newId > 0)
            {
                VisitId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增带看记录，返回新生成的 VisitId，可空字段用命名参数传入。
        /// 例如：int id = VisitRecord.Create(1, 1, 1, DateTime.Now, "示例");
        /// </summary>
        public static int Create(int houseId, int custId, int userId, DateTime visitTime, string remark = null)
        {
            VisitRecord entity = new VisitRecord(houseId, custId, userId, visitTime);
            entity.Remark = remark;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("VisitRecord[{0}] {1} · {2}", VisitId, HouseId, CustId);
        }
    }
}
