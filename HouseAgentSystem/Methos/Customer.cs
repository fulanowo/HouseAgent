using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 客户实体类，对应 dbo.Customer 表，并在类内部实现“新增客户”的功能。
    /// 表结构：CustId / CustName / Phone / WantType / CustType / Budget / NeedRemark
    /// </summary>
    public class Customer
    {
        /// <summary>客户编号（自增主键），新建成功后会回填。</summary>
        public int CustId { get; set; }

        /// <summary>客户姓名（最长 20 字符）。</summary>
        public string CustName { get; set; }

        /// <summary>联系电话（最长 11 字符）。</summary>
        public string Phone { get; set; }

        /// <summary>意向户型，如“两室一厅”（可空，最长 20 字符）。</summary>
        public string WantType { get; set; }

        /// <summary>客户类型：求租 / 出租 / 求售 / 出售（可空，最长 20 字符）。</summary>
        public string CustType { get; set; }

        /// <summary>意向预算（可空，保留 2 位小数，不能为负）。</summary>
        public decimal? Budget { get; set; }

        /// <summary>需求说明（可空，最长 200 字符）。</summary>
        public string NeedRemark { get; set; }

        /// <summary>创建空实体，各字段需自行赋值。</summary>
        public Customer()
        {
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public Customer(string custName, string phone)
        {
            CustName = custName;
            Phone = phone;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 Customer 表，返回新生成的 CustId；插入失败返回 0。
        /// 成功后会回填 CustId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new CustomerService());
        }

        /// <summary>使用指定的 CustomerService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(CustomerService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(CustName, Phone, WantType, Budget, NeedRemark, CustType);
            if (newId > 0)
            {
                CustId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增客户，返回新生成的 CustId，可空字段用命名参数传入。
        /// 例如：int id = Customer.Create("示例", "示例", "示例", 1000m, "示例", "客户");
        /// 最后一个参数 custType 为客户类型，可空。
        /// </summary>
        public static int Create(string custName, string phone, string wantType = null, decimal? budget = null, string needRemark = null, string custType = null)
        {
            Customer entity = new Customer(custName, phone);
            entity.WantType = wantType;
            entity.Budget = budget;
            entity.NeedRemark = needRemark;
            entity.CustType = custType;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("Customer[{0}] {1} · {2}", CustId, CustName, Phone);
        }
    }
}
