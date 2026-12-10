using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 佣金实体类，对应 dbo.Commission 表，并在类内部实现“新增佣金”的功能。
    /// 表结构：CommId / ContractId / CommMoney / ReceiveDate / Status / Remark
    /// </summary>
    public class Commission
    {
        /// <summary>佣金编号（自增主键），新建成功后会回填。</summary>
        public int CommId { get; set; }

        /// <summary>所属合同编号（Contract 表主键）。</summary>
        public int ContractId { get; set; }

        /// <summary>佣金金额（保留 2 位小数，不能为负）。</summary>
        public decimal CommMoney { get; set; }

        /// <summary>到账日期（可空，未到账时为 null）。</summary>
        public DateTime? ReceiveDate { get; set; }

        /// <summary>收取状态：“未收”或“已收”（最长 6 字符），默认“未收”。</summary>
        public string Status { get; set; }

        /// <summary>备注（可空，最长 200 字符）。</summary>
        public string Remark { get; set; }

        /// <summary>创建空实体，Status 取常用默认值。</summary>
        public Commission()
        {
            Status = "未收";
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public Commission(int contractId, decimal commMoney, string status = "未收")
        {
            ContractId = contractId;
            CommMoney = commMoney;
            Status = status;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 Commission 表，返回新生成的 CommId；插入失败返回 0。
        /// 成功后会回填 CommId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new CommissionService());
        }

        /// <summary>使用指定的 CommissionService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(CommissionService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(ContractId, CommMoney, Status, ReceiveDate, Remark);
            if (newId > 0)
            {
                CommId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增佣金，返回新生成的 CommId，可空字段用命名参数传入。
        /// 例如：int id = Commission.Create(1, 1000m, "未收", DateTime.Now, "示例");
        /// </summary>
        public static int Create(int contractId, decimal commMoney, string status = "未收", DateTime? receiveDate = null, string remark = null)
        {
            Commission entity = new Commission(contractId, commMoney, status);
            entity.ReceiveDate = receiveDate;
            entity.Remark = remark;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("Commission[{0}] {1} · {2}", CommId, ContractId, CommMoney);
        }
    }
}
