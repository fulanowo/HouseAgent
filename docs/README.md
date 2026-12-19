# 房屋中介管理系统 · 项目文档

> **记录对象**：HouseAgentSystem 数据访问层。界面包括登录、主界面、员工、客户、房源、合同、看房记录、综合查询、统计、业务员业绩查询。
> **依据**：数据层来自会话日志 [session.v4.jsonl](../session.v4.jsonl)（2026-11-25 19:48–20:52，共 6 轮对话）。员工界面按 [项目5房屋中介管理系统—主界面.pptx](../项目5房屋中介管理系统—主界面.pptx) 第 3–4、19–27 页实现（2026-12-02）。客户 / 房源界面按 [项目5房屋中介管理系统_8876b18e5fe60987.pptx](../项目5房屋中介管理系统_8876b18e5fe60987.pptx) 第 29–31、33、35、37 页实现（2026-12-09）。合同 / 房源综合查询界面按 [项目5房屋中介管理系统.pptx](../项目5房屋中介管理系统.pptx) 第 39–41、43–44、46–47 页实现（2026-12-16）。客户综合查询 / 成交合同查询按用户要求（2026-12-16）参考房源综合查询布局，依据 Customer / Contract 表实现。
> **整理日期**：2026-12-02。2026-12-09 更新字段、连接问题、客户 / 房源界面与多页面切换。2026-12-16 新增合同 / 房源综合查询及客户 / 成交合同综合查询界面。2026-12-19 新增看房记录、三个统计页、业务员业绩查询。2026-12-19 修复合同与房源状态不同步。
> **时区**：文中时间均为 Asia/Shanghai（UTC+8）

## 一句话概括

基于 **.NET Framework 4.7.2 + WinForms + SQL Server LocalDB** 的房屋中介管理系统。当前完成 **8 张表的实体类与 CRUD 服务**，以及 **共 19 个窗体**。窗体包括登录、主界面、员工、客户、房源、合同、看房记录。窗体还包括房源综合查询、客户综合查询、成交合同查询、业务员业绩查询。窗体还包括房源状态统计、业务员业绩统计、月度成交统计。数据层 18 个文件，界面层 42 个文件。2026-12-19 起提供 Roslyn 自动化测试脚本（`tests/run-tests.ps1`）。

## 当前状态

| 项目 | 状态 | 说明 |
|---|---|---|
| 数据库 | ✅ 就绪 | 8 张表、主外键与 CHECK 约束齐全，含少量演示数据。2026-12-09 新增 `House.CustId` / `Customer.CustType` |
| 连接层 | ✅ 完成 | `DBHelper`：连接创建 / 打开 / 关闭 / 事务 / 参数化执行 |
| 用户模块 | ✅ 完成 | `User` 实体 + `UserService` CRUD + 登录校验 |
| 其余 7 张表 | ✅ 完成 | 每表一个实体类 + 一个 Service，接口统一 |
| WinForms 界面 | ✅ 19 个窗体 | 登录、主界面、添加/列表员工、新增/列表客户、新增/管理房源。添加合同 / 合同信息管理、新增看房登记 / 所有看房记录。房源综合查询、客户综合查询、成交合同查询、业务员业绩查询。房源状态统计、业务员业绩统计、月度成交统计。主界面切换页面时只显示一个页面。显示的页面置顶。见 [08](08-界面实现.md)、[09](09-客户与房源界面.md)、[10](10-合同与房源查询界面.md)、[11](11-客户与合同综合查询.md)、[13](13-看房记录与统计业绩界面.md) |
| 其余业务界面 | ⚠️ 暂缓 / 未接入 | 客户跟进记录暂缓（FollowRecord 只有 Content 自由文本，缺字段，见 [13](13-看房记录与统计业绩界面.md)）。佣金模块暂未接入。业绩页佣金列固定显示“暂未接入”。修改密码仍缺对话框 |
| 业务查询 | ✅ 已支持 | 客户/房源列表、合同信息管理、房源综合查询均用 `DataView.RowFilter` 或 SQL 聚合做筛选（无分页）。客户综合查询、成交合同查询、业务员业绩查询也用 `DataView.RowFilter` 或 SQL 聚合做筛选（无分页） |
| 自动化测试 | ✅ 有测试脚本 | `tests/run-tests.ps1` 用 Roslyn csc 编译，`tests/HouseAgentSystem.Tests.cs` 无框架断言，连接真实 LocalDB。2026-12-19 运行 PASS 260 / FAIL 0。历史一次性自检见 [07-测试与验证](07-测试与验证.md) |

## 文档索引

| 文档 | 内容 | 建议读者 |
|---|---|---|
| [01-项目概述](01-项目概述.md) | 背景、需求演进、范围、技术栈、代码清单 | 所有人 |
| [02-数据库设计](02-数据库设计.md) | 连接配置、ER 图、8 张表字段与约束、初始数据 | 后端 / 数据库 |
| [03-架构设计](03-架构设计.md) | 分层、类结构、统一 CRUD 契约、关键设计决策 | 开发者 |
| [04-API参考](04-API参考.md) | `DBHelper`、`FieldCheck`、8 组实体/服务的方法与异常 | 调用方 |
| [05-开发历程](05-开发历程.md) | 6 轮数据层 + 界面增补的时间线、产出与验证 | 复盘 / 答辩 |
| [06-问题与解决](06-问题与解决.md) | 15 个问题（含 1 处结论勘误）、根因与处理 | 维护者 |
| [07-测试与验证](07-测试与验证.md) | 验证方法、40 项自检 + 字段 10 项 + 界面 12 项 + 两轮 UI 224 项、回归清单 | 测试 / 维护 |
| [08-界面实现](08-界面实现.md) | 登录 / 主界面 / 员工 4 个窗体的控件表、布局、事件流程、与 PPT 的差异 | 前端 / 答辩 |
| [09-客户与房源界面](09-客户与房源界面.md) | 新增客户 / 客户列表 / 新增房源 / 房源管理 4 个页面的控件表、校验、图片与 PPT 差异 | 前端 / 答辩 |
| [10-合同与房源查询界面](10-合同与房源查询界面.md) | 添加合同 / 合同信息管理 / 房源综合查询 3 个页面的控件表、联动、筛选、字段对应关系与 PPT 差异 | 前端 / 答辩 |
| [11-客户与合同综合查询](11-客户与合同综合查询.md) | 客户综合查询 / 成交合同查询 2 个只读查询页的控件、筛选规则、跨表汇总、详情与验证 | 前端 / 答辩 |
| [12-补全功能开发计划](12-补全功能开发计划.md) | 2026-12-19 补全功能的范围、实现逻辑、SQL、提交拆分与测试用例 | 开发者 / 答辩 |
| [13-看房记录与统计业绩界面](13-看房记录与统计业绩界面.md) | 看房记录、三个统计页、业务员业绩查询的控件、口径、合同状态联动、FollowRecord 暂缓说明与验证 | 前端 / 答辩 |

## 快速开始

### 1. 环境要求

- Windows + Visual Studio 2022（或 MSBuild 2022）
- .NET Framework 4.7.2 开发工具
- SQL Server LocalDB 实例 `MSSQLLocalDB`

### 2. 附加数据库

仓库里的 [HouseAgentDB.mdf](../HouseAgentDB/HouseAgentDB.mdf) 是数据库文件副本。换机或重装 LocalDB 后需要先附加（若本机已存在 `HouseAgentDB` 库则跳过）：

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE [HouseAgentDB] ON (FILENAME = N'D:\房屋中介\HouseAgentDB\HouseAgentDB.mdf'), (FILENAME = N'D:\房屋中介\HouseAgentDB\HouseAgentDB.ldf') FOR ATTACH"
```

也可以用 SSMS 右键“附加”。附加后库名必须是 `HouseAgentDB`，否则 `App.config` 的连接串对不上（历史上就踩过这个坑，见 [06-问题与解决](06-问题与解决.md#2-数据库名是完整路径导致连不上)）。

### 3. 构建

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe" HouseAgentSystem\HouseAgentSystem.csproj /t:Rebuild /p:Configuration=Debug /v:minimal /nologo
```

或直接用 VS 打开 [HouseAgentSystem.sln](../HouseAgentSystem/HouseAgentSystem.sln) 生成。

### 4. 验证连通

```csharp
using System.Data;
using HouseAgentSystem.Methos;

string message;
bool ok = DBHelper.TestConnection(out message);   // True，message 形如“连接成功：(localdb)\MSSQLLocalDB / HouseAgentDB”

DataTable users = new UserService().GetAll();      // 默认 2 行：admin、wangli
```

### 5. 运行

启动 `HouseAgentSystem.exe` 后先出现登录窗体：

- 演示账号：`admin / 123456`（管理员）、`wangli / 123456`（业务员）。
- 验证码为 4 位，随机生成。看不清时，可点图片或“换一张”。
- 登录成功进入主界面。左侧功能树 / 顶部菜单打开员工、客户、房源、看房记录、成交合同、查询、统计下的 19 个页面。
- 客户类型为 **求租 / 出租 / 求售 / 出售** 四类。房源新增时客户姓名下拉实际保存 `CustId`。
- 成交合同下可新建 / 管理合同。保存、修改或删除合同时，系统会在同一事务内同步房源状态（有合同 → 已售 / 已租，无合同 → 待售 / 待租）。查询下可做房源综合查询、客户综合查询、成交合同查询、业务员业绩查询。
- 看房记录下可新增看房登记、筛选 / 删除看房记录。统计下可查看房源状态统计、业务员业绩统计、月度成交统计。佣金模块暂未接入。佣金列固定显示“暂未接入”。
- 客户跟进记录暂缓（点击弹出说明并指向 [13](13-看房记录与统计业绩界面.md)）。修改密码仍缺对话框。

若连不上库，先按第 2 节附加 `HouseAgentDB`。若提示“登录失败：不能打开数据库”，先执行 `SELECT name FROM sys.databases`。确认库名是 `HouseAgentDB` 而不是 mdf 完整路径（2026-12-09 又踩过一次，见 [06 #14](06-问题与解决.md#14-数据库名再次变成完整路径导致登录失败)）。

## 目录结构

```text
D:\房屋中介\
├─ HouseAgentSystem\               # VS 解决方案
│  ├─ App.config                  # 连接串（HouseAgentSystemDB）
│  ├─ HouseAgentSystem.csproj     # 已注册 Methos + 窗体文件
│  ├─ Program.cs                  # 登录 → 主窗体
│  ├─ FrmLogin.cs / .Designer.cs  # 登录窗体
│  ├─ FrmMain.cs / .Designer.cs   # 主界面
│  ├─ FrmEmpAdd.cs / .Designer.cs # 添加员工
│  ├─ FrmEmpList.cs / .Designer.cs# 所有员工信息
│  ├─ FrmCustAdd.cs / .Designer.cs# 新增客户
│  ├─ FrmCustList.cs / .Designer.cs# 客户列表
│  ├─ FrmHouseAdd.cs / .Designer.cs# 新增房源
│  ├─ FrmHouseList.cs / .Designer.cs# 房源信息管理
│  ├─ FrmContractAdd.cs / .Designer.cs# 添加合同
│  ├─ FrmContractList.cs / .Designer.cs# 合同信息管理
│  ├─ FrmHouseSearch.cs / .Designer.cs# 房源综合查询
│  ├─ FrmCustomerSearch.cs / .Designer.cs# 客户综合查询
│  ├─ FrmContractSearch.cs / .Designer.cs# 成交合同查询
│  ├─ FrmVisitAdd.cs / .Designer.cs   # 新增看房登记
│  ├─ FrmVisitList.cs / .Designer.cs  # 所有看房记录
│  ├─ FrmStatHouse.cs / .Designer.cs  # 房源状态统计
│  ├─ FrmStatPerf.cs / .Designer.cs   # 业务员业绩统计
│  ├─ FrmStatMonth.cs / .Designer.cs  # 月度成交统计
│  ├─ FrmPerfQuery.cs / .Designer.cs  # 业务员业绩查询
│  ├─ UI\UiIcons.cs               # 工具栏 GDI+ 图标（含 Clear 橡皮擦）
│  ├─ UI\ImageStore.cs            # 房源图片复制/读取
│  ├─ UI\UiHelper.cs              # 下拉框/校验/过滤小工具
│  ├─ app.ico                     # 应用图标
│  ├─ Methos\                     # ★ 全部业务代码
│  │  ├─ DBHelper.cs              # 连接与执行
│  │  ├─ FieldCheck.cs            # 写入前校验
│  │  ├─ User.cs / UserService.cs
│  │  ├─ House.cs / HouseService.cs
│  │  ├─ Customer.cs / CustomerService.cs
│  │  ├─ VisitRecord.cs / VisitRecordService.cs
│  │  ├─ Contract.cs / ContractService.cs
│  │  ├─ Commission.cs / CommissionService.cs
│  │  ├─ FollowRecord.cs / FollowRecordService.cs
│  │  └─ SysLog.cs / SysLogService.cs
│  └─ bin\Debug\                  # 构建产物
├─ HouseAgentDB\                  # 数据库文件（mdf / ldf）
├─ Resources\                     # 界面素材（查找/修改/删除/关闭、各查询页截图）
├─ docs\                          # 本文档
├─ tests\                         # 自动化测试（run-tests.ps1 + HouseAgentSystem.Tests.cs）
├─ 项目5房屋中介管理系统_*.pptx     # 教学参考 PPT（数据层/主界面/客户房源）
└─ session.v4.jsonl               # 数据层开发的会话日志
```

## 命名与阅读约定

| 约定 | 说明 |
|---|---|
| 命名空间 | 数据层 `HouseAgentSystem.Methos`。窗体 `HouseAgentSystem`。图标 `HouseAgentSystem.UI` |
| 表 ↔ 类 | 表 `dbo.House` ↔ 实体 `House` + 服务 `HouseService` |
| 查询返回 | 一律 `DataTable`，列名与表字段一致，便于 WinForms 直接绑定 |
| SQL | 全部参数化。字段名走白名单。不出现 `SELECT *` |
| 校验 | 写库前由 `FieldCheck` / 各 Service 校验，数据库约束兜底 |
| 注释 | 中文 XML 注释，与本文档同源 |

## 关于参考 PPT

三份 PPT 都是教学参考：

- [项目5房屋中介管理系统_数据库.pptx](../项目5房屋中介管理系统_数据库.pptx)：数据库设计，方法命名（`GetAllUsers`、`AddHouse`）与实际代码（`GetAll`、`Add`）不同。
- [项目5房屋中介管理系统—主界面.pptx](../项目5房屋中介管理系统—主界面.pptx)：员工界面样式与控件表。
- [项目5房屋中介管理系统_8876b18e5fe60987.pptx](../项目5房屋中介管理系统_8876b18e5fe60987.pptx)：第 29–31、33、35、37 页的客户 / 房源控件表与截图。代码里的类名、事件和校验按本项目重写。
- [项目5房屋中介管理系统.pptx](../项目5房屋中介管理系统.pptx)：第 39–41、43–44、46–47 页的合同与房源综合查询控件表与截图，对应 [10-合同与房源查询界面](10-合同与房源查询界面.md)。

**本文档只描述真实写出的代码**。

---

*文档由会话日志与源码逐条比对生成。数据库结构通过附加 mdf 副本读取系统视图确认。*
