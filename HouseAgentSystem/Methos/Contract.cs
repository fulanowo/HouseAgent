using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 合同实体类，对应 dbo.Contract 表，并在类内部实现“新增合同”的功能。
    /// 表结构：ContractId / HouseId / CustId / UserId / DealPrice / DealDate / Remark
    /// </summary>
    public class Contract
    {
        /// <summary>合同编号（自增主键），新建成功后会回填。</summary>
        public int ContractId { get; set; }

        /// <summary>成交房源编号（House 表主键）。</summary>
        public int HouseId { get; set; }

        /// <summary>成交客户编号（Customer 表主键）。</summary>
        public int CustId { get; set; }

        /// <summary>经办业务员编号（Users 表主键）。</summary>
        public int UserId { get; set; }

        /// <summary>成交价（保留 2 位小数，不能为负）。</summary>
        public decimal DealPrice { get; set; }

        /// <summary>成交日期，空实体默认取当前时间。</summary>
        public DateTime DealDate { get; set; }

        /// <summary>备注（可空，最长 200 字符）。</summary>
        public string Remark { get; set; }

        /// <summary>创建空实体，日期字段取当前时间。</summary>
        public Contract()
        {
            DealDate = DateTime.Now;
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public Contract(int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate)
        {
            HouseId = houseId;
            CustId = custId;
            UserId = userId;
            DealPrice = dealPrice;
            DealDate = dealDate;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 Contract 表，返回新生成的 ContractId；插入失败返回 0。
        /// 成功后会回填 ContractId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new ContractService());
        }

        /// <summary>使用指定的 ContractService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(ContractService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(HouseId, CustId, UserId, DealPrice, DealDate, Remark);
            if (newId > 0)
            {
                ContractId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增合同，返回新生成的 ContractId，可空字段用命名参数传入。
        /// 例如：int id = Contract.Create(1, 1, 1, 1000m, DateTime.Now, "示例");
        /// </summary>
        public static int Create(int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate, string remark = null)
        {
            Contract entity = new Contract(houseId, custId, userId, dealPrice, dealDate);
            entity.Remark = remark;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("Contract[{0}] {1} · {2}", ContractId, HouseId, CustId);
        }
    }
}
