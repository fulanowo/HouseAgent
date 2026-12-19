# 04 · API 参考

> 命名空间：`HouseAgentSystem.Methos`。所有查询返回 `System.Data.DataTable`。列名与表字段一致。
> 行号链接指向当前源码。参数默认值按源码抄录。

## 4.1 公共约定

| 约定 | 说明 |
|---|---|
| 连接串 | 默认取 `App.config` 的 `HouseAgentSystemDB`。Service 构造可传自定义串 |
| 线程 | Service 无可变状态，可各自创建。DBHelper 持有连接，不要跨线程共享同一实例 |
| 异常 | 校验失败抛 `ArgumentException`，数据库出错时抛 `SqlException`，不吞异常 |
| 空结果 | 查询无记录返回**空 DataTable**（0 行），不返回 null |
| 写入返回 | `Add` 返回新主键（失败 0），`Update` / `Delete` 返回是否影响行 |

## 4.2 DBHelper

[DBHelper.cs](../HouseAgentSystem/Methos/DBHelper.cs) — `public sealed class DBHelper : IDisposable`

### 成员

| 成员 | 签名 | 说明 |
|---|---|---|
| 配置名 | `const string ConnectionName = "HouseAgentSystemDB"` | App.config 中的节点名 |
| 连接串 | `static string ConnectionString { get; set; }` | 懒加载配置。可显式覆盖（[L30](../HouseAgentSystem/Methos/DBHelper.cs#L30)） |
| 构造 | `DBHelper()` | 使用配置文件连接串（[L49](../HouseAgentSystem/Methos/DBHelper.cs#L49)） |
| 构造 | `DBHelper(string connectionString)` | 自定义连接串。空串抛 `ArgumentNullException`（[L55](../HouseAgentSystem/Methos/DBHelper.cs#L55)） |
| 连接 | `SqlConnection Connection { get; }` | 底层连接（[L66](../HouseAgentSystem/Methos/DBHelper.cs#L66)） |
| 状态 | `bool IsOpen { get; }` | 是否 Open（[L72](../HouseAgentSystem/Methos/DBHelper.cs#L72)） |
| 事务 | `SqlTransaction Transaction { get; }` | 当前事务或 null（[L78](../HouseAgentSystem/Methos/DBHelper.cs#L78)） |
| 打开 | `SqlConnection Open()` | 幂等。连接为 Broken 时先关闭再打开。返回连接（[L87](../HouseAgentSystem/Methos/DBHelper.cs#L87)） |
| 关闭 | `void Close()` | 回滚未提交事务。可重复调用（[L112](../HouseAgentSystem/Methos/DBHelper.cs#L112)） |
| 切库 | `void ChangeDatabase(string databaseName)` | 自动打开后切换（[L138](../HouseAgentSystem/Methos/DBHelper.cs#L138)） |
| 事务 | `SqlTransaction BeginTransaction()` | 已有事务时抛 `InvalidOperationException`（[L151](../HouseAgentSystem/Methos/DBHelper.cs#L151)） |
| 事务 | `void Commit()` / `void Rollback()` | 无事务时抛异常（[L166](../HouseAgentSystem/Methos/DBHelper.cs#L166)、[L179](../HouseAgentSystem/Methos/DBHelper.cs#L179)） |
| 执行 | `int ExecuteNonQuery(string sql, params SqlParameter[])` | 受影响行数（[L192](../HouseAgentSystem/Methos/DBHelper.cs#L192)） |
| 执行 | `object ExecuteScalar(string sql, params SqlParameter[])` | 首行首列（[L201](../HouseAgentSystem/Methos/DBHelper.cs#L201)） |
| 执行 | `DataTable ExecuteDataTable(...)` | 填充 DataTable（[L210](../HouseAgentSystem/Methos/DBHelper.cs#L210)） |
| 执行 | `DataSet ExecuteDataSet(...)` | 多结果集（[L222](../HouseAgentSystem/Methos/DBHelper.cs#L222)） |
| 执行 | `SqlDataReader ExecuteReader(...)` | 调用方负责关闭 Reader（[L237](../HouseAgentSystem/Methos/DBHelper.cs#L237)） |
| 命令 | `SqlCommand CreateCommand(...)` | 打开连接。绑定事务。命令超时 30 秒。null → DBNull（[L244](../HouseAgentSystem/Methos/DBHelper.cs#L244)） |
| 参数 | `static SqlParameter CreateParameter(string name, object value)` | 自动补 `@`。null → DBNull（[L284](../HouseAgentSystem/Methos/DBHelper.cs#L284)） |
| 参数 | `static SqlParameter CreateParameter(string name, SqlDbType type, object value)` | 指定类型（[L300](../HouseAgentSystem/Methos/DBHelper.cs#L300)） |
| 建库 | `static void EnsureDatabaseExists()` | 连 master 查询 `DB_ID`，不存在则 `CREATE DATABASE`（[L310](../HouseAgentSystem/Methos/DBHelper.cs#L310)） |
| 检测 | `static bool TestConnection(out string message)` | 成功消息含数据源与库名（[L346](../HouseAgentSystem/Methos/DBHelper.cs#L346)） |
| 释放 | `void Dispose()` | 关闭并释放连接。释放后调用方法抛 `ObjectDisposedException`（[L373](../HouseAgentSystem/Methos/DBHelper.cs#L373)） |

### 用法

```csharp
// 1. 打开 / 查询 / 关闭
using (DBHelper db = new DBHelper())
{
    db.Open();
    DataTable dt = db.ExecuteDataTable(
        "SELECT UserId, UserName FROM dbo.Users WHERE Role = @Role",
        DBHelper.CreateParameter("@Role", "管理员"));
    db.Close();                 // Dispose 也会关闭
}

// 2. 事务（成功提交，异常回滚）
using (DBHelper db = new DBHelper())
{
    try
    {
        db.BeginTransaction();
        db.ExecuteNonQuery("UPDATE dbo.House SET HouseStatus = @S WHERE HouseId = @Id",
            DBHelper.CreateParameter("@S", "已售"),
            DBHelper.CreateParameter("@Id", 2));
        db.Commit();
    }
    catch
    {
        db.Rollback();
        throw;
    }
}

// 3. 连通性检测
string message;
bool ok = DBHelper.TestConnection(out message);
```

## 4.3 FieldCheck

[FieldCheck.cs](../HouseAgentSystem/Methos/FieldCheck.cs) — `internal static class`，仅供 `Methos` 内部使用。

| 方法 | 签名 | 行为 |
|---|---|---|
| 必填 | `static string Required(string value, string fieldName, int maxLength)` | 空白抛异常。超长抛异常。返回 Trim 后值（[L12](../HouseAgentSystem/Methos/FieldCheck.cs#L12)） |
| 可空 | `static string Optional(string value, string fieldName, int maxLength)` | 空白返回 null。超长抛异常。返回 Trim 后值（[L26](../HouseAgentSystem/Methos/FieldCheck.cs#L26)） |
| 正数 | `static int Positive(int value, string fieldName)` | `value <= 0` 抛异常（[L40](../HouseAgentSystem/Methos/FieldCheck.cs#L40)） |
| 非负 | `static decimal NonNegative(decimal value, string fieldName)` | 负数抛异常（[L50](../HouseAgentSystem/Methos/FieldCheck.cs#L50)） |
| 可空非负 | `static decimal? NonNegative(decimal? value, string fieldName)` | null 原样返回。负数抛异常（[L60](../HouseAgentSystem/Methos/FieldCheck.cs#L60)） |

## 4.4 User（用户实体）

[User.cs](../HouseAgentSystem/Methos/User.cs)

| 成员 | 类型 / 签名 | 说明 |
|---|---|---|
| `UserId` | `int` | 自增主键，创建后回填 |
| `UserName` | `string` | 最长 20，唯一 |
| `Pwd` | `string` | 最长 50（明文） |
| `RealName` | `string` | 最长 20 |
| `Role` | `string` | `管理员` / `业务员`，默认 `业务员` |
| `User()` | 构造 | 角色默认 `业务员`（[L27](../HouseAgentSystem/Methos/User.cs#L27)） |
| `User(userName, pwd, realName, role = 业务员)` | 构造 | 空角色回退为 `业务员`（[L33](../HouseAgentSystem/Methos/User.cs#L33)） |
| `int Create()` | 方法 | 新增并回填 `UserId`。返回新 id（[L45](../HouseAgentSystem/Methos/User.cs#L45)） |
| `int Create(UserService service)` | 方法 | 指定 Service（自定义连接串）（[L53](../HouseAgentSystem/Methos/User.cs#L53)） |
| `static int Create(userName, pwd, realName, role = 业务员)` | 静态 | 一行新增（[L78](../HouseAgentSystem/Methos/User.cs#L78)） |
| `ToString()` | 方法 | 形如 `User[5] zhaoliu（赵六，业务员）` |

## 4.5 UserService（用户 CRUD）

[UserService.cs](../HouseAgentSystem/Methos/UserService.cs)

| 分类 | 方法 | 说明 |
|---|---|---|
| 常量 | `RoleAdmin = "管理员"`、`RoleSales = "业务员"` | [L16](../HouseAgentSystem/Methos/UserService.cs#L16)、[L19](../HouseAgentSystem/Methos/UserService.cs#L19) |
| 构造 | `UserService()` / `UserService(string connectionString)` | [L41](../HouseAgentSystem/Methos/UserService.cs#L41)、[L46](../HouseAgentSystem/Methos/UserService.cs#L46) |
| 查询 | `DataTable GetAll()` | 全部，按 UserId 升序（[L54](../HouseAgentSystem/Methos/UserService.cs#L54)） |
| 查询 | `DataTable GetByUserId(int)` | 主键（[L61](../HouseAgentSystem/Methos/UserService.cs#L61)） |
| 查询 | `DataTable GetByUserName(string)` | 精确（[L68](../HouseAgentSystem/Methos/UserService.cs#L68)） |
| 查询 | `DataTable GetByRealName(string)` | 精确（[L80](../HouseAgentSystem/Methos/UserService.cs#L80)） |
| 查询 | `DataTable GetByRole(string)` | 精确（[L92](../HouseAgentSystem/Methos/UserService.cs#L92)） |
| 查询 | `DataTable GetByField(string fieldName, object value)` | 白名单：UserId/UserName/Pwd/RealName/Role（[L107](../HouseAgentSystem/Methos/UserService.cs#L107)） |
| 查询 | `DataTable Search(string userName = null, string realName = null, string role = null)` | 姓名模糊、角色精确。空条件忽略（[L130](../HouseAgentSystem/Methos/UserService.cs#L130)） |
| 查询 | `bool Exists(string userName)` | 用户名是否存在（[L164](../HouseAgentSystem/Methos/UserService.cs#L164)） |
| 查询 | `bool Login(string userName, string pwd)` | 用户名 + 密码匹配（[L177](../HouseAgentSystem/Methos/UserService.cs#L177)） |
| 新增 | `int Add(string userName, string pwd, string realName, string role = 业务员)` | 返回新 UserId（[L200](../HouseAgentSystem/Methos/UserService.cs#L200)） |
| 修改 | `bool Update(int userId, string userName, string pwd, string realName, string role)` | 更新全部字段（[L221](../HouseAgentSystem/Methos/UserService.cs#L221)） |
| 修改 | `bool UpdatePassword(int userId, string newPwd)` | 只改密码（[L251](../HouseAgentSystem/Methos/UserService.cs#L251)） |
| 删除 | `bool Delete(int userId)` | 按主键（[L276](../HouseAgentSystem/Methos/UserService.cs#L276)） |
| 删除 | `bool DeleteByUserName(string userName)` | 按用户名（[L289](../HouseAgentSystem/Methos/UserService.cs#L289)） |

行为说明：

- `Add` 先校验（用户名 1–20、密码 1–50、姓名 1–20、角色枚举）。校验通过后插入记录。方法返回 `SCOPE_IDENTITY()`。
- 数据库对 `UserName` 有唯一约束。重复用户名会抛 `SqlException`。如需友好提示，先调 `Exists`。
- `Search` 全部参数为空等价于 `GetAll`。
- `Login` 只做明文比较。方法不记录失败次数。

## 4.6 其余 7 组实体与服务

7 个 Service 的方法集合一致。下面只列差异（参数与主键名）。

### 公共方法

| 方法 | 返回 | 说明 |
|---|---|---|
| `GetAll()` | `DataTable` | 按主键升序 |
| `GetByXxxId(int)` | `DataTable` | 主键名见下表 |
| `GetByField(string fieldName, object value)` | `DataTable` | 字段白名单校验 |
| `Add(...)` | `int` | 新主键，失败 0 |
| `Update(主键, ...)` | `bool` | 全字段更新 |
| `Delete(主键)` | `bool` | 按主键删除 |

| 表 | 主键 | 查询方法 | Service |
|---|---|---|---|
| House | HouseId | `GetByHouseId` | [HouseService](../HouseAgentSystem/Methos/HouseService.cs) |
| Customer | CustId | `GetByCustId` | [CustomerService](../HouseAgentSystem/Methos/CustomerService.cs) |
| VisitRecord | VisitId | `GetByVisitId` | [VisitRecordService](../HouseAgentSystem/Methos/VisitRecordService.cs) |
| Contract | ContractId | `GetByContractId` | [ContractService](../HouseAgentSystem/Methos/ContractService.cs) |
| Commission | CommId | `GetByCommId` | [CommissionService](../HouseAgentSystem/Methos/CommissionService.cs) |
| FollowRecord | FollowId | `GetByFollowId` | [FollowRecordService](../HouseAgentSystem/Methos/FollowRecordService.cs) |
| SysLog | LogId | `GetByLogId` | [SysLogService](../HouseAgentSystem/Methos/SysLogService.cs) |

### 4.6.1 House（房源）

实体 [House.cs](../HouseAgentSystem/Methos/House.cs)：12 个属性。空构造默认 `RentSell="出售"`、`HouseStatus="待售"`。`Create()`（[L70](../HouseAgentSystem/Methos/House.cs#L70)）、`Create(HouseService)`（[L76](../HouseAgentSystem/Methos/House.cs#L76)）、静态 `Create(...)`（[L97](../HouseAgentSystem/Methos/House.cs#L97)）。新增属性 `int? CustId`（所属客户，可空）。

```csharp
public int Add(string community, string houseType, decimal area, decimal price,
               string rentSell = "出售", string houseStatus = "待售",
               string floor = null, string direction = null,
               string imgPath = null, string remark = null, int? custId = null)

public bool Update(int houseId, string community, string houseType, decimal area, decimal price,
                   string rentSell = "出售", string houseStatus = "待售",
                   string floor = null, string direction = null,
                   string imgPath = null, string remark = null, int? custId = null)
```

校验：小区 ≤50、户型 ≤20、租售类型 ≤4、状态 ≤6。面积/价格非负。楼层 ≤20、朝向 ≤10、图片路径 ≤300、备注 ≤200。`custId` 可空。非空时必须 > 0，且必须指向已存在的 `Customer.CustId`（否则数据库抛 FK 异常）。

2026-12-19 新增只读统计方法：

```csharp
public DataTable GetStatusStats()
```

返回 `HouseStatus`、`HouseCount` 两列。待售 / 待租 / 已售 / 已租 四行固定出现（无数据为 0）。顺序固定为 待售、待租、已售、已租。结果供房源状态统计页使用。

### 4.6.2 Customer（客户）

实体 [Customer.cs](../HouseAgentSystem/Methos/Customer.cs)：7 个属性。空构造无默认值。`Create()`（[L48](../HouseAgentSystem/Methos/Customer.cs#L48)）、`Create(CustomerService)`（[L54](../HouseAgentSystem/Methos/Customer.cs#L54)）、静态 `Create(...)`（[L75](../HouseAgentSystem/Methos/Customer.cs#L75)）。新增属性 `string CustType`（客户类型，可空）。界面约定取值为 **求租 / 出租 / 求售 / 出售**。

```csharp
public int Add(string custName, string phone, string wantType = null,
               decimal? budget = null, string needRemark = null, string custType = null)

public bool Update(int custId, string custName, string phone, string wantType = null,
                   decimal? budget = null, string needRemark = null, string custType = null)
```

校验：姓名 ≤20、电话必填 ≤11、意向户型 ≤20。客户类型 ≤20，可空，新增界面必选四类之一。预算非负。需求说明 ≤200。
注意：数据库要求 `Phone` **恰好 11 位且唯一**。重复手机号/位数不足会抛 `SqlException`。

### 4.6.3 VisitRecord（带看记录）

实体 [VisitRecord.cs](../HouseAgentSystem/Methos/VisitRecord.cs)：空构造默认 `VisitTime = DateTime.Now`。`Create()`（[L48](../HouseAgentSystem/Methos/VisitRecord.cs#L48)）等。

```csharp
public int Add(int houseId, int custId, int userId, DateTime visitTime, string remark = null)

public bool Update(int visitId, int houseId, int custId, int userId, DateTime visitTime, string remark = null)
```

校验：三个外键编号 > 0，备注 ≤200。外键必须指向已存在的房源/客户/用户。

2026-12-19 新增只读明细方法：

```csharp
public DataTable GetDetails()
```

返回 `VisitId、HouseId、Community、CustId、CustName、UserId、RealName、VisitTime、Remark`。该方法对 House / Customer / Users 做 INNER JOIN。结果按 `VisitTime DESC, VisitId DESC` 排序。结果供所有看房记录页使用。

### 4.6.4 Contract（成交合同）

实体 [Contract.cs](../HouseAgentSystem/Methos/Contract.cs)：空构造默认 `DealDate = DateTime.Now`。`Create()`（[L52](../HouseAgentSystem/Methos/Contract.cs#L52)）等。

```csharp
public int Add(int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate, string remark = null)

public bool Update(int contractId, int houseId, int custId, int userId, decimal dealPrice, DateTime dealDate, string remark = null)
```

校验：外键 > 0、成交价非负、备注 ≤200。数据库要求成交价 > 0。

2026-12-19 起事务语义：`Add / Update / Delete` 均在 `DBHelper` 事务内执行。同一事务内调用私有 `SyncHouseStatus(db, houseId)` 同步 `House.HouseStatus`：

- 有合同（任意一份）→ `RentSell=出租` 则 `已租`，否则 `已售`。
- 无合同 → `出租` 则 `待租`，否则 `待售`。
- `Update` 改挂房源时先同步旧房源，再同步新房源。只改金额 / 客户 / 业务员 / 日期时，状态按 EXISTS 重算（结果不变）。
- `Commission` 外键阻止 `Delete` 时，整个事务回滚，房源状态不变。
- 同一房源允许存在多份合同，EXISTS 口径保证幂等。本次不新增唯一约束。

2026-12-16 新增只读联表方法 `DataTable GetDetails()`。该方法连接 House / Customer（买家与房东）/ Users。它返回 Contract 原字段以及 `Community、HouseType、ContractType（House.RentSell）、LandlordId（House.CustId）、BuyerName、BuyerType、LandlordName、UserName、LoginName`。结果供合同信息管理列表绑定。方法不改表结构。界面行为见 [10-合同与房源查询界面](10-合同与房源查询界面.md)。

2026-12-19 新增业绩 / 月度聚合方法（只读，不改表）：

```csharp
public DataTable GetPerfStats(int? userId = null, DateTime? from = null, DateTime? to = null)
public DataTable GetPerfDetails(int? userId = null, DateTime? from = null, DateTime? to = null)
public DataTable GetMonthlyStats()
```

| 方法 | 返回列 | 口径 |
|---|---|---|
| `GetPerfStats` | `UserId、RealName、DealCount、TotalDealPrice` | 成交金额口径：`COUNT(ContractId)`、`SUM(DealPrice)`。对象 = `Role='业务员'` 的用户 ∪ 有任何成交合同的用户。无成交也返回 0 笔 / 0 元。`ORDER BY TotalDealPrice DESC, DealCount DESC, UserId ASC` |
| `GetPerfDetails` | `ContractId、DealDate、HouseId、Community、CustId、CustName、UserId、RealName、DealPrice、Remark` | 与 `GetPerfStats` 相同的业务员与日期过滤。查询对 House / Customer / Users 做 INNER JOIN。`ORDER BY DealDate DESC, ContractId DESC` |
| `GetMonthlyStats` | `Month、DealCount、TotalDealPrice` | `Month = CONVERT(char(7), DealDate, 120)`（yyyy-MM）。按月份升序。无日期过滤 |

三个参数均为可选。`userId` 为空 / ≤0 表示全部。`from` 含当日 00:00，`to` 含当日全天（条件为 `DealDate < to.AddDays(1)`）。日期按 `Contract.DealDate` 计算。佣金列不查询 `Commission` 表。业绩页固定显示“暂未接入”。

### 4.6.5 Commission（佣金）

实体 [Commission.cs](../HouseAgentSystem/Methos/Commission.cs)：空构造默认 `Status = "未收"`。`Create()`（[L47](../HouseAgentSystem/Methos/Commission.cs#L47)）等。

```csharp
public int Add(int contractId, decimal commMoney, string status = "未收",
               DateTime? receiveDate = null, string remark = null)

public bool Update(int commId, int contractId, decimal commMoney, string status = "未收",
                   DateTime? receiveDate = null, string remark = null)
```

校验：合同编号 > 0、金额非负、状态 ≤6、备注 ≤200。状态只允许 `未收` / `已收`（数据库 CHECK）。

> 佣金模块本轮（2026-12-19）暂未接入：不新增佣金界面，业绩页面的佣金列固定显示“暂未接入”。`Commission` 仍受 `FK_Commission_Contract` 保护。有佣金引用时不能删除合同。

### 4.6.6 FollowRecord（跟进记录）

实体 [FollowRecord.cs](../HouseAgentSystem/Methos/FollowRecord.cs)：空构造默认 `FollowTime = DateTime.Now`。`Create()`（[L44](../HouseAgentSystem/Methos/FollowRecord.cs#L44)）等。

```csharp
public int Add(int custId, int userId, DateTime followTime, string content = null)

public bool Update(int followId, int custId, int userId, DateTime followTime, string content = null)
```

校验：客户/用户编号 > 0，内容 ≤500。

> 客户跟进记录本轮（2026-12-19）暂缓：`FollowRecordService` 的 CRUD 已存在。但 `FollowRecord` 只有 `Content` 一个自由文本字段，缺跟进方式、跟进结果、下次跟进时间等。本轮不做界面，详见 [13-看房记录与统计业绩界面](13-看房记录与统计业绩界面.md)。

### 4.6.7 SysLog（系统日志）

实体 [SysLog.cs](../HouseAgentSystem/Methos/SysLog.cs)：空构造默认 `OperateTime = DateTime.Now`。`Create()`（[L48](../HouseAgentSystem/Methos/SysLog.cs#L48)）等。

```csharp
public int Add(int userId, string operateType, string operateTable, DateTime operateTime, string detail = null)

public bool Update(int logId, int userId, string operateType, string operateTable, DateTime operateTime, string detail = null)
```

校验：用户编号 > 0，操作类型/操作表 ≤20，详情 ≤300。

## 4.7 常用调用示例

### 登录

```csharp
var users = new UserService();
if (users.Login("admin", "123456"))
{
    DataTable me = users.GetByUserName("admin");
    string role = me.Rows[0]["Role"].ToString();   // 管理员
}
```

### 录入房源并查询

```csharp
int id = House.Create("阳光花园", "三室二厅", 130m, 5000m,
                      rentSell: "出租", houseStatus: "待租", floor: "6/18", custId: 2);

var houses = new HouseService();
DataTable dt = houses.GetByField("HouseStatus", "待租");
```

### 签合同 → 登记佣金（注意删除顺序）

```csharp
var contracts = new ContractService();
int contractId = contracts.Add(houseId: 2, custId: 2, userId: 1,
                               dealPrice: 2000000m, dealDate: DateTime.Now);

var commissions = new CommissionService();
commissions.Add(contractId, 30000m, "未收");
commissions.Update(commId: 1, contractId: contractId, commMoney: 30000m,
                   status: "已收", receiveDate: DateTime.Now);

// 删除时先删佣金，再删合同
commissions.Delete(1);
contracts.Delete(contractId);
```

### 写系统日志

```csharp
SysLog.Create(userId: 1, operateType: "新增", operateTable: "House",
              operateTime: DateTime.Now, detail: "新增房源 湖畔花园");
```

### 使用自定义连接串

```csharp
var svc = new UserService(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HouseAgentDB;Integrated Security=True");
DataTable all = svc.GetAll();
```

## 4.8 异常速查

| 场景 | 异常 | 处理建议 |
|---|---|---|
| 必填为空 / 超长 / 编号 ≤0 / 负数 | `ArgumentException` | 界面提示用户修正 |
| 字段名不在白名单 | `ArgumentException` | 只用文档列出的字段 |
| 连接串为空 | `ArgumentNullException` | 检查 App.config |
| 重复用户名 / 重复手机号 | `SqlException`（唯一约束） | 先 `Exists` 或查询后提示 |
| 非法角色 / 状态 / 0 元金额 | `SqlException`（CHECK） | 提交前按枚举校验 |
| 外键不存在 | `SqlException`（FK） | 先建父记录 |
| 连接失败 / 库不存在 | `SqlException` | 检查 LocalDB、附加数据库 |
| 事务重复开启 / 未开就提交 | `InvalidOperationException` | 检查调用顺序 |
| 已 Dispose 后使用 | `ObjectDisposedException` | 不要复用已释放对象 |
