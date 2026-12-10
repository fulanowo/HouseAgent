using System;

namespace HouseAgentSystem.Methos
{
    /// <summary>
    /// 房源实体类，对应 dbo.House 表，并在类内部实现“新增房源”的功能。
    /// 表结构：HouseId / Community / HouseType / Area / Floor / Direction / Price / RentSell / HouseStatus / ImgPath / Remark / CustId
    /// </summary>
    public class House
    {
        /// <summary>房源编号（自增主键），新建成功后会回填。</summary>
        public int HouseId { get; set; }

        /// <summary>小区名称（最长 50 字符）。</summary>
        public string Community { get; set; }

        /// <summary>户型，如“三室二厅”（最长 20 字符）。</summary>
        public string HouseType { get; set; }

        /// <summary>面积（平方米，保留 1 位小数，不能为负）。</summary>
        public decimal Area { get; set; }

        /// <summary>楼层，如“6/18”（可空，最长 20 字符）。</summary>
        public string Floor { get; set; }

        /// <summary>朝向，如“南”（可空，最长 10 字符）。</summary>
        public string Direction { get; set; }

        /// <summary>价格（出售为总价、出租为月租，保留 2 位小数，不能为负）。</summary>
        public decimal Price { get; set; }

        /// <summary>租售类型：“出售”或“出租”（最长 4 字符），默认“出售”。</summary>
        public string RentSell { get; set; }

        /// <summary>房源状态：“待售”“待租”“已售”“已租”（最长 6 字符），默认“待售”。</summary>
        public string HouseStatus { get; set; }

        /// <summary>房源图片路径（可空，最长 300 字符）。</summary>
        public string ImgPath { get; set; }

        /// <summary>备注（可空，最长 200 字符）。</summary>
        public string Remark { get; set; }

        /// <summary>所属客户编号（外键 → Customer.CustId，可空）。</summary>
        public int? CustId { get; set; }

        /// <summary>创建空实体，RentSell、HouseStatus 取常用默认值。</summary>
        public House()
        {
            RentSell = "出售";
            HouseStatus = "待售";
        }

        /// <summary>用必填字段创建实体，其余可空字段可后续赋值。</summary>
        public House(string community, string houseType, decimal area, decimal price, string rentSell = "出售", string houseStatus = "待售", int? custId = null)
        {
            Community = community;
            HouseType = houseType;
            Area = area;
            Price = price;
            RentSell = rentSell;
            HouseStatus = houseStatus;
            CustId = custId;
        }

        /// <summary>
        /// 把当前对象作为新记录写入 House 表，返回新生成的 HouseId；插入失败返回 0。
        /// 成功后会回填 HouseId 属性。
        /// </summary>
        public int Create()
        {
            return Create(new HouseService());
        }

        /// <summary>使用指定的 HouseService（可传入自定义连接字符串）写入新记录。</summary>
        public int Create(HouseService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            int newId = service.Add(Community, HouseType, Area, Price, RentSell, HouseStatus, Floor, Direction, ImgPath, Remark, CustId);
            if (newId > 0)
            {
                HouseId = newId;
            }

            return newId;
        }

        /// <summary>
        /// 静态快捷方式：一行代码新增房源，返回新生成的 HouseId，可空字段用命名参数传入。
        /// 例如：int id = House.Create("示例", "示例", 1000m, 1000m, "出售", "待售", "示例", "示例", "示例", "示例", 1);
        /// 最后一个参数 custId 为所属客户编号，可空。
        /// </summary>
        public static int Create(string community, string houseType, decimal area, decimal price, string rentSell = "出售", string houseStatus = "待售", string floor = null, string direction = null, string imgPath = null, string remark = null, int? custId = null)
        {
            House entity = new House(community, houseType, area, price, rentSell, houseStatus, custId);
            entity.Floor = floor;
            entity.Direction = direction;
            entity.ImgPath = imgPath;
            entity.Remark = remark;
            return entity.Create();
        }

        /// <summary>返回便于调试显示的文本。</summary>
        public override string ToString()
        {
            return string.Format("House[{0}] {1} · {2}", HouseId, Community, HouseType);
        }
    }
}
