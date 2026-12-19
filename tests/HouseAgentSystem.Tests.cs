using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem.Tests
{
    /// <summary>
    /// 本轮补全功能的无框架测试：直接编译 HouseAgentSystem 源码后运行，
    /// 连接真实的 LocalDB HouseAgentDB，覆盖状态同步、统计查询、窗体冒烟与清理基线。
    /// </summary>
    internal static class Program
    {
        private const string Cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HouseAgentDB;Integrated Security=True;Connect Timeout=15";

        private static int _pass;
        private static int _fail;
        private static readonly List<string> _failures = new List<string>();
        private static readonly object _dialogLock = new object();
        private static readonly List<string> _dialogs = new List<string>();
        private static readonly object _watchLock = new object();
        private static readonly List<string> _watchTitles = new List<string>();
        private static bool _sawWatch;

        [STAThread]
        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                Fail("未捕获异常：" + ex.GetType().Name + ": " + ex.Message);
            }
            finally
            {
                try
                {
                    ResetToBaseline();
                }
                catch (Exception ex)
                {
                    Fail("清理失败：" + ex.Message);
                }
            }

            AssertBaseline("测试结束后基线");
            Console.WriteLine();
            Console.WriteLine("PASS " + _pass + "  FAIL " + _fail);
            foreach (string failure in _failures)
            {
                Console.WriteLine("FAIL: " + failure);
            }
            return _fail == 0 ? 0 : 1;
        }

        private static void Run()
        {
            AssertBaseline("测试开始前基线");

            string message;
            Check("数据库可连接", DBHelper.TestConnection(out message));

            Test("房源状态统计", TestStatusStats);
            Test("看房记录明细与新增", TestVisitDetails);
            Test("合同生命周期同步房源状态", TestContractStatusSync);
            Test("合同事务回滚", TestContractRollback);
            Test("业绩统计与明细", TestPerfStatsAndDetails);
            Test("月度成交统计", TestMonthlyStats);
            Test("空数据窗体与基础回归", TestEmptyFormsAndRegression);
            Test("有数据窗体冒烟", TestFormsWithData);
            Test("看房登记窗体保存", TestVisitAddForm);
            Test("业绩查询日期校验", TestPerfQueryDateGuard);
            Test("主窗体路由", TestMainRouting);
            Test("合同变更后房源列表刷新", TestHouseListRefreshOnContractChange);
            Test("看房列表筛选", TestVisitListFilter);
        }

        private static void Test(string name, Action body)
        {
            try
            {
                ResetToBaseline();
                body();
            }
            catch (Exception ex)
            {
                Fail(name + " 异常：" + ex.GetType().Name + ": " + ex.Message);
            }
            finally
            {
                try
                {
                    ResetToBaseline();
                }
                catch (Exception ex)
                {
                    Fail(name + " 清理异常：" + ex.Message);
                }
            }
        }

        #region 数据准备与清理

        private static void ResetToBaseline()
        {
            Exec("DELETE FROM dbo.Commission WHERE ContractId IN (SELECT ContractId FROM dbo.Contract WHERE Remark LIKE N'AUTO_TEST%')");
            Exec("DELETE FROM dbo.Contract WHERE Remark LIKE N'AUTO_TEST%'");
            Exec("DELETE FROM dbo.VisitRecord WHERE Remark LIKE N'AUTO_TEST%'");
            Exec("UPDATE dbo.House SET HouseStatus = CASE RentSell WHEN N'出租' THEN N'待租' ELSE N'待售' END WHERE HouseId IN (2, 3, 14)");
        }

        private static void CreatePerfFixture(out int a, out int b, out int c, out int d)
        {
            ContractService service = new ContractService();
            a = service.Add(14, 12, 2, 1000m, new DateTime(2026, 10, 15), "AUTO_TEST perf a");
            b = service.Add(3, 2, 1, 500000m, new DateTime(2026, 11, 20), "AUTO_TEST perf b");
            c = service.Add(14, 12, 1, 3000m, new DateTime(2026, 11, 25), "AUTO_TEST perf c");
            d = service.Add(14, 2, 2, 200m, new DateTime(2027, 1, 5), "AUTO_TEST perf d");
            Check("业绩夹具合同创建成功", a > 0 && b > 0 && c > 0 && d > 0);
        }

        private static void AssertBaseline(string label)
        {
            Check(label + " Users=2", CountRows("Users") == 2);
            Check(label + " House=3", CountRows("House") == 3);
            Check(label + " Customer=3", CountRows("Customer") == 3);
            Check(label + " VisitRecord=2", CountRows("VisitRecord") == 2);
            Check(label + " Contract=0", CountRows("Contract") == 0);
            Check(label + " Commission=0", CountRows("Commission") == 0);
            Check(label + " FollowRecord=0", CountRows("FollowRecord") == 0);
            Check(label + " SysLog=8", CountRows("SysLog") == 8);
            Check(label + " 房源2=待租", GetHouseStatus(2) == "待租");
            Check(label + " 房源3=待售", GetHouseStatus(3) == "待售");
            Check(label + " 房源14=待租", GetHouseStatus(14) == "待租");
        }

        private static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(Cs);
            connection.Open();
            return connection;
        }

        private static int Exec(string sql)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                return command.ExecuteNonQuery();
            }
        }

        private static object Scalar(string sql)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                return command.ExecuteScalar();
            }
        }

        private static int CountRows(string table)
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo." + table));
        }

        private static string GetHouseStatus(int houseId)
        {
            return Convert.ToString(Scalar("SELECT HouseStatus FROM dbo.House WHERE HouseId = " + houseId));
        }

        #endregion

        #region 服务与 SQL 测试

        private static void TestStatusStats()
        {
            DataTable stats = new HouseService().GetStatusStats();
            CheckEqual("状态统计返回 4 行", 4, stats.Rows.Count);

            string[] order = { "待售", "待租", "已售", "已租" };
            for (int i = 0; i < order.Length && i < stats.Rows.Count; i++)
            {
                CheckEqual("状态统计顺序 " + i, order[i], Convert.ToString(stats.Rows[i]["HouseStatus"]));
                int expected = Convert.ToInt32(Scalar(
                    "SELECT COUNT(*) FROM dbo.House WHERE HouseStatus = N'" + order[i] + "'"));
                CheckEqual("状态统计 " + order[i] + " 套数", expected, Convert.ToInt32(stats.Rows[i]["HouseCount"]));
            }

            CheckEqual("状态统计待售=1", 1, Convert.ToInt32(stats.Rows[0]["HouseCount"]));
            CheckEqual("状态统计待租=2", 2, Convert.ToInt32(stats.Rows[1]["HouseCount"]));

            int sum = 0;
            foreach (DataRow row in stats.Rows)
            {
                sum += Convert.ToInt32(row["HouseCount"]);
            }
            CheckEqual("状态统计合计=房源总数", CountRows("House"), sum);
        }

        private static void TestVisitDetails()
        {
            VisitRecordService service = new VisitRecordService();

            DataTable details = service.GetDetails();
            CheckEqual("看房明细基线行数", 2, details.Rows.Count);
            CheckEqual("看房明细按时间倒序第一行", 1, Convert.ToInt32(details.Rows[0]["VisitId"]));
            CheckEqual("看房明细按时间倒序第二行", 2, Convert.ToInt32(details.Rows[1]["VisitId"]));
            Check("看房明细带出小区", Convert.ToString(details.Rows[0]["Community"]).Length > 0);
            Check("看房明细带出客户姓名", Convert.ToString(details.Rows[0]["CustName"]).Length > 0);
            Check("看房明细带出业务员姓名", Convert.ToString(details.Rows[0]["RealName"]).Length > 0);

            int visitId = service.Add(14, 12, 2, new DateTime(2026, 12, 10, 10, 30, 0), "AUTO_TEST visit");
            Check("新增看房返回编号", visitId > 0);

            DataTable after = service.GetDetails();
            CheckEqual("新增看房后明细行数", 3, after.Rows.Count);
            DataRow first = after.Rows[0];
            CheckEqual("新增看房排最前", visitId, Convert.ToInt32(first["VisitId"]));
            CheckEqual("新增看房小区", "JHKGU", Convert.ToString(first["Community"]));
            CheckEqual("新增看房客户", "DR", Convert.ToString(first["CustName"]));
            CheckEqual("新增看房业务员", "王丽", Convert.ToString(first["RealName"]));
            CheckEqual("新增看房备注", "AUTO_TEST visit", Convert.ToString(first["Remark"]));
            CheckEqual("新增看房时间", new DateTime(2026, 12, 10, 10, 30, 0), Convert.ToDateTime(first["VisitTime"]));

            bool fkThrown = false;
            try
            {
                service.Add(999999, 12, 2, DateTime.Today, "AUTO_TEST bad visit");
            }
            catch (SqlException)
            {
                fkThrown = true;
            }
            Check("看房非法房源抛 SqlException", fkThrown);

            Check("删除临时看房记录", service.Delete(visitId));
            CheckEqual("删除后看房明细行数", 2, service.GetDetails().Rows.Count);
            CheckEqual("删除后看房总数", 2, CountRows("VisitRecord"));
        }

        private static void TestContractStatusSync()
        {
            ContractService service = new ContractService();

            int c1 = service.Add(14, 12, 2, 2000m, new DateTime(2026, 10, 15), "AUTO_TEST sync c1");
            Check("租房签约成功", c1 > 0);
            CheckEqual("租房签约后房源14=已租", "已租", GetHouseStatus(14));

            int c2 = service.Add(3, 2, 1, 500000m, new DateTime(2026, 11, 20), "AUTO_TEST sync c2");
            Check("售房签约成功", c2 > 0);
            CheckEqual("售房签约后房源3=已售", "已售", GetHouseStatus(3));

            int c3 = service.Add(14, 12, 2, 1500m, new DateTime(2026, 11, 25), "AUTO_TEST sync c3");
            CheckEqual("同房源多份合同仍=已租", "已租", GetHouseStatus(14));
            Check("删除同房源第一份合同", service.Delete(c3));
            CheckEqual("同房源仍有合同保持=已租", "已租", GetHouseStatus(14));
            Check("删除房源14最后一份合同", service.Delete(c1));
            CheckEqual("房源14无合同回=待租", "待租", GetHouseStatus(14));

            int c4 = service.Add(14, 12, 2, 1200m, new DateTime(2026, 12, 1), "AUTO_TEST sync c4");
            Check("改挂前签约成功", c4 > 0);
            Check("合同改挂到房源3", service.Update(c4, 3, 2, 1, 1300m, new DateTime(2026, 12, 1), "AUTO_TEST sync c4 moved"));
            CheckEqual("改挂后旧房源回=待租", "待租", GetHouseStatus(14));
            CheckEqual("改挂后新房源=已售", "已售", GetHouseStatus(3));

            Check("合同改回房源14", service.Update(c4, 14, 12, 2, 999m, new DateTime(2026, 12, 1), "AUTO_TEST sync c4 moved"));
            CheckEqual("改回后房源14=已租", "已租", GetHouseStatus(14));
            CheckEqual("改回后房源3仍=已售", "已售", GetHouseStatus(3));
            CheckEqual("只改金额状态不变", "已租", GetHouseStatus(14));

            Check("删除改挂测试合同", service.Delete(c4));
            CheckEqual("删除后房源14=待租", "待租", GetHouseStatus(14));
            Check("删除房源3测试合同", service.Delete(c2));
            CheckEqual("删除后房源3=待售", "待售", GetHouseStatus(3));
        }

        private static void TestContractRollback()
        {
            ContractService service = new ContractService();
            int beforeContracts = CountRows("Contract");

            bool addThrown = false;
            try
            {
                service.Add(999999, 12, 2, 100m, DateTime.Today, "AUTO_TEST bad contract");
            }
            catch (SqlException)
            {
                addThrown = true;
            }
            Check("非法房源签约抛 SqlException", addThrown);
            CheckEqual("非法签约无残留合同", beforeContracts, CountRows("Contract"));
            CheckEqual("非法签约不改房源14状态", "待租", GetHouseStatus(14));

            int c5 = service.Add(14, 12, 2, 1000m, new DateTime(2026, 12, 2), "AUTO_TEST rollback c5");
            Check("回滚测试合同创建成功", c5 > 0);
            CheckEqual("c5签约后房源14=已租", "已租", GetHouseStatus(14));
            Exec("INSERT INTO dbo.Commission (ContractId, CommMoney, Status) VALUES (" + c5 + ", 100, N'未收')");

            bool deleteThrown = false;
            try
            {
                service.Delete(c5);
            }
            catch (SqlException)
            {
                deleteThrown = true;
            }
            Check("被佣金引用时删合同抛 SqlException", deleteThrown);
            CheckEqual("删除失败后房源14仍=已租", "已租", GetHouseStatus(14));
            CheckEqual("删除失败后合同仍在", 1, CountRows("Contract"));

            Exec("DELETE FROM dbo.Commission WHERE ContractId = " + c5);
            Check("清掉佣金后删除合同成功", service.Delete(c5));
            CheckEqual("删除成功后房源14=待租", "待租", GetHouseStatus(14));
        }

        private static void TestPerfStatsAndDetails()
        {
            int a;
            int b;
            int c;
            int d;
            CreatePerfFixture(out a, out b, out c, out d);
            ContractService service = new ContractService();

            DataTable stats = service.GetPerfStats();
            CheckEqual("业绩统计返回 2 人", 2, stats.Rows.Count);
            CheckEqual("业绩第一名编号", 1, Convert.ToInt32(stats.Rows[0]["UserId"]));
            CheckEqual("业绩第一名姓名", "张三45", Convert.ToString(stats.Rows[0]["RealName"]));
            CheckEqual("业绩第一名笔数", 2, Convert.ToInt32(stats.Rows[0]["DealCount"]));
            CheckEqual("业绩第一名总额", 503000m, Convert.ToDecimal(stats.Rows[0]["TotalDealPrice"]));
            CheckEqual("业绩第二名编号", 2, Convert.ToInt32(stats.Rows[1]["UserId"]));
            CheckEqual("业绩第二名姓名", "王丽", Convert.ToString(stats.Rows[1]["RealName"]));
            CheckEqual("业绩第二名笔数", 2, Convert.ToInt32(stats.Rows[1]["DealCount"]));
            CheckEqual("业绩第二名总额", 1200m, Convert.ToDecimal(stats.Rows[1]["TotalDealPrice"]));

            DataTable wangli = service.GetPerfStats(2, null, null);
            CheckEqual("按业务员筛选行数", 1, wangli.Rows.Count);
            CheckEqual("按业务员筛选姓名", "王丽", Convert.ToString(wangli.Rows[0]["RealName"]));
            CheckEqual("按业务员筛选笔数", 2, Convert.ToInt32(wangli.Rows[0]["DealCount"]));
            CheckEqual("按业务员筛选总额", 1200m, Convert.ToDecimal(wangli.Rows[0]["TotalDealPrice"]));

            DataTable nov = service.GetPerfStats(null, new DateTime(2026, 11, 20), new DateTime(2026, 11, 25));
            CheckEqual("11月区间统计人数", 2, nov.Rows.Count);
            CheckEqual("11月区间管理员笔数", 2, Convert.ToInt32(nov.Rows[0]["DealCount"]));
            CheckEqual("11月区间管理员总额", 503000m, Convert.ToDecimal(nov.Rows[0]["TotalDealPrice"]));
            CheckEqual("11月区间业务员笔数为0仍出现", 0, Convert.ToInt32(nov.Rows[1]["DealCount"]));
            CheckEqual("11月区间业务员总额为0", 0m, Convert.ToDecimal(nov.Rows[1]["TotalDealPrice"]));

            DataTable until19 = service.GetPerfStats(1, null, new DateTime(2026, 11, 19));
            CheckEqual("结束日不含次日合同行数", 1, until19.Rows.Count);
            CheckEqual("结束日不含次日金额", 0m, Convert.ToDecimal(until19.Rows[0]["TotalDealPrice"]));

            DataTable on20 = service.GetPerfStats(1, new DateTime(2026, 11, 20), new DateTime(2026, 11, 20));
            CheckEqual("起止日含当日笔数", 1, Convert.ToInt32(on20.Rows[0]["DealCount"]));
            CheckEqual("起止日含当日金额", 500000m, Convert.ToDecimal(on20.Rows[0]["TotalDealPrice"]));

            DataTable from20 = service.GetPerfStats(1, new DateTime(2026, 11, 20), new DateTime(2026, 12, 31));
            CheckEqual("起始日含当日笔数", 2, Convert.ToInt32(from20.Rows[0]["DealCount"]));

            DataTable toInclusive = service.GetPerfStats(2, null, new DateTime(2027, 1, 5));
            CheckEqual("结束日含次日全天笔数", 2, Convert.ToInt32(toInclusive.Rows[0]["DealCount"]));
            CheckEqual("结束日含次日全天总额", 1200m, Convert.ToDecimal(toInclusive.Rows[0]["TotalDealPrice"]));
            DataTable toExclusive = service.GetPerfStats(2, null, new DateTime(2027, 1, 4));
            CheckEqual("结束日前一天排除次日合同", 1, Convert.ToInt32(toExclusive.Rows[0]["DealCount"]));
            CheckEqual("结束日前一天金额", 1000m, Convert.ToDecimal(toExclusive.Rows[0]["TotalDealPrice"]));

            DataTable details = service.GetPerfDetails();
            CheckEqual("业绩明细总行数", 4, details.Rows.Count);
            CheckEqual("明细第一行合同", d, Convert.ToInt32(details.Rows[0]["ContractId"]));
            CheckEqual("明细第二行合同", c, Convert.ToInt32(details.Rows[1]["ContractId"]));
            CheckEqual("明细第三行合同", b, Convert.ToInt32(details.Rows[2]["ContractId"]));
            CheckEqual("明细第四行合同", a, Convert.ToInt32(details.Rows[3]["ContractId"]));
            DataRow row = details.Rows[0];
            CheckEqual("明细房源编号", 14, Convert.ToInt32(row["HouseId"]));
            CheckEqual("明细小区", "JHKGU", Convert.ToString(row["Community"]));
            CheckEqual("明细客户编号", 2, Convert.ToInt32(row["CustId"]));
            CheckEqual("明细客户姓名", "张三", Convert.ToString(row["CustName"]));
            CheckEqual("明细业务员编号", 2, Convert.ToInt32(row["UserId"]));
            CheckEqual("明细业务员姓名", "王丽", Convert.ToString(row["RealName"]));
            CheckEqual("明细成交价", 200m, Convert.ToDecimal(row["DealPrice"]));
            CheckEqual("明细签约日期", new DateTime(2027, 1, 5), Convert.ToDateTime(row["DealDate"]).Date);
            CheckEqual("明细备注", "AUTO_TEST perf d", Convert.ToString(row["Remark"]));

            DataTable detAdminNov = service.GetPerfDetails(1, new DateTime(2026, 11, 20), new DateTime(2026, 11, 25));
            CheckEqual("明细组合过滤行数", 2, detAdminNov.Rows.Count);
            CheckEqual("明细组合过滤第一行", c, Convert.ToInt32(detAdminNov.Rows[0]["ContractId"]));
            CheckEqual("明细组合过滤第二行", b, Convert.ToInt32(detAdminNov.Rows[1]["ContractId"]));

            DataTable detWangNov = service.GetPerfDetails(2, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));
            CheckEqual("明细无结果行数", 0, detWangNov.Rows.Count);

            DataTable statusStats = new HouseService().GetStatusStats();
            CheckEqual("合同夹具后待售", 0, Convert.ToInt32(statusStats.Rows[0]["HouseCount"]));
            CheckEqual("合同夹具后待租", 1, Convert.ToInt32(statusStats.Rows[1]["HouseCount"]));
            CheckEqual("合同夹具后已售", 1, Convert.ToInt32(statusStats.Rows[2]["HouseCount"]));
            CheckEqual("合同夹具后已租", 1, Convert.ToInt32(statusStats.Rows[3]["HouseCount"]));
        }

        private static void TestMonthlyStats()
        {
            int a;
            int b;
            int c;
            int d;
            CreatePerfFixture(out a, out b, out c, out d);
            DataTable months = new ContractService().GetMonthlyStats();
            CheckEqual("月度统计行数", 3, months.Rows.Count);

            CheckEqual("月度第一行月份", "2026-10", Convert.ToString(months.Rows[0]["Month"]));
            CheckEqual("月度第一行笔数", 1, Convert.ToInt32(months.Rows[0]["DealCount"]));
            CheckEqual("月度第一行总额", 1000m, Convert.ToDecimal(months.Rows[0]["TotalDealPrice"]));
            CheckEqual("月度第二行月份", "2026-11", Convert.ToString(months.Rows[1]["Month"]));
            CheckEqual("月度第二行笔数", 2, Convert.ToInt32(months.Rows[1]["DealCount"]));
            CheckEqual("月度第二行总额", 503000m, Convert.ToDecimal(months.Rows[1]["TotalDealPrice"]));
            CheckEqual("月度第三行月份", "2027-01", Convert.ToString(months.Rows[2]["Month"]));
            CheckEqual("月度第三行笔数", 1, Convert.ToInt32(months.Rows[2]["DealCount"]));
            CheckEqual("月度第三行总额", 200m, Convert.ToDecimal(months.Rows[2]["TotalDealPrice"]));
        }

        #endregion

        #region 窗体测试

        private static void TestEmptyFormsAndRegression()
        {
            CheckEqual("回归 Users.GetAll", 2, new UserService().GetAll().Rows.Count);
            CheckEqual("回归 Customer.GetAll", 3, new CustomerService().GetAll().Rows.Count);
            CheckEqual("回归 House.GetAll", 3, new HouseService().GetAll().Rows.Count);
            CheckEqual("回归 VisitRecord.GetAll", 2, new VisitRecordService().GetAll().Rows.Count);
            CheckEqual("回归 Contract.GetAll", 0, new ContractService().GetAll().Rows.Count);

            using (FrmStatHouse form = ShowForm(new FrmStatHouse()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label total = Field<Label>(form, "lblTotal");
                CheckEqual("空数据房源统计总套数", "房源总数：3 套", total.Text);
                CheckEqual("空数据房源统计行数", 4, dgv.Rows.Count);
                CheckEqual("空数据待售套数", 1, Convert.ToInt32(dgv.Rows[0].Cells["colCount"].Value));
                CheckEqual("空数据待租套数", 2, Convert.ToInt32(dgv.Rows[1].Cells["colCount"].Value));
                CheckEqual("空数据已售套数", 0, Convert.ToInt32(dgv.Rows[2].Cells["colCount"].Value));
                CheckEqual("空数据已租套数", 0, Convert.ToInt32(dgv.Rows[3].Cells["colCount"].Value));
                CheckEqual("占比待售", "33.3%", Convert.ToString(dgv.Rows[0].Cells["colRatio"].Value));
                CheckEqual("占比待租", "66.7%", Convert.ToString(dgv.Rows[1].Cells["colRatio"].Value));
                CheckEqual("占比已售", "0.0%", Convert.ToString(dgv.Rows[2].Cells["colRatio"].Value));
                CheckEqual("占比已租", "0.0%", Convert.ToString(dgv.Rows[3].Cells["colRatio"].Value));
                form.Close();
            }

            using (FrmStatPerf form = ShowForm(new FrmStatPerf()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label summary = Field<Label>(form, "lblSummary");
                CheckEqual("空业绩统计行数（仅业务员）", 1, dgv.Rows.Count);
                CheckEqual("空业绩统计排名", 1, Convert.ToInt32(dgv.Rows[0].Cells["colRank"].Value));
                CheckEqual("空业绩统计姓名", "王丽", Convert.ToString(dgv.Rows[0].Cells["colRealName"].Value));
                CheckEqual("空业绩统计笔数", 0, Convert.ToInt32(dgv.Rows[0].Cells["colDealCount"].Value));
                CheckEqual("空业绩统计总额", 0m, Convert.ToDecimal(dgv.Rows[0].Cells["colTotalDealPrice"].Value));
                CheckEqual("空业绩统计佣金列", "暂未接入", Convert.ToString(dgv.Rows[0].Cells["colCommission"].Value));
                CheckEqual("空业绩统计合计", "合计：0 笔，成交总额 0.00 元", summary.Text);
                form.Close();
            }

            using (FrmStatMonth form = ShowForm(new FrmStatMonth()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label summary = Field<Label>(form, "lblSummary");
                CheckEqual("空月度统计行数", 0, dgv.Rows.Count);
                CheckEqual("空月度统计提示", "暂无成交数据", summary.Text);
                form.Close();
            }

            using (FrmPerfQuery form = ShowForm(new FrmPerfQuery()))
            {
                DataGridView summaryGrid = Field<DataGridView>(form, "dgvSummary");
                DataGridView detailGrid = Field<DataGridView>(form, "dgvDetail");
                Label summary = Field<Label>(form, "lblSummary");
                CheckEqual("空业绩查询汇总行数", 1, summaryGrid.Rows.Count);
                CheckEqual("空业绩查询明细行数", 0, detailGrid.Rows.Count);
                CheckEqual("空业绩查询合计", "成交 0 笔，总额 0.00 元", summary.Text);
                CheckEqual("空业绩查询佣金列", "暂未接入", Convert.ToString(summaryGrid.Rows[0].Cells["colCommission"].Value));
                Check("业绩查询汇总列存在", summaryGrid.Columns.Contains("colRealName")
                    && summaryGrid.Columns.Contains("colDealCount")
                    && summaryGrid.Columns.Contains("colTotalDealPrice"));
                Check("业绩查询明细列存在", detailGrid.Columns.Contains("colContractId")
                    && detailGrid.Columns.Contains("colDealDate")
                    && detailGrid.Columns.Contains("colCommunity")
                    && detailGrid.Columns.Contains("colCustName")
                    && detailGrid.Columns.Contains("colDealPrice")
                    && detailGrid.Columns.Contains("colRemark"));
                form.Close();
            }

            using (FrmVisitList form = ShowForm(new FrmVisitList()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label count = Field<Label>(form, "lblCount");
                CheckEqual("看房列表基线行数", 2, dgv.Rows.Count);
                CheckEqual("看房列表基线计数", "共 2 条", count.Text);
                CheckEqual("看房列表第一行编号", 1, Convert.ToInt32(dgv.Rows[0].Cells["colVisitId"].Value));
                Check("看房列表列存在", dgv.Columns.Contains("colCommunity")
                    && dgv.Columns.Contains("colCustName")
                    && dgv.Columns.Contains("colRealName")
                    && dgv.Columns.Contains("colVisitTime")
                    && dgv.Columns.Contains("colRemark"));
                CheckEqual("看房列表时间格式", "yyyy-MM-dd HH:mm", dgv.Columns["colVisitTime"].DefaultCellStyle.Format);
                form.Close();
            }

            User loginUser = new User { UserId = 2, UserName = "wangli", RealName = "王丽", Role = "业务员" };
            using (FrmVisitAdd form = new FrmVisitAdd(loginUser))
            {
                ComboBox cboHouse = Field<ComboBox>(form, "cboHouse");
                ComboBox cboCustomer = Field<ComboBox>(form, "cboCustomer");
                ComboBox cboUser = Field<ComboBox>(form, "cboUser");
                DateTimePicker dtp = Field<DateTimePicker>(form, "dtpVisitTime");
                TextBox remark = Field<TextBox>(form, "txtRemark");
                Check("看房登记房源选项", cboHouse.Items.Count == 1 + CountRows("House"));
                Check("看房登记客户选项", cboCustomer.Items.Count == 1 + CountRows("Customer"));
                Check("看房登记业务员选项", cboUser.Items.Count == 1 + CountRows("Users"));
                CheckEqual("看房登记默认业务员为登录用户", 2, GetComboSelectedId(cboUser, "UserId"));
                Check("看房登记时间默认接近当前时间", Math.Abs((DateTime.Now - dtp.Value).TotalMinutes) < 2);
                CheckEqual("看房登记备注上限", 200, remark.MaxLength);
                Check("看房登记窗体包含保存按钮", Field<Button>(form, "btnSave") != null);
            }
        }

        private static void TestFormsWithData()
        {
            int a;
            int b;
            int c;
            int d;
            CreatePerfFixture(out a, out b, out c, out d);

            using (FrmStatHouse form = ShowForm(new FrmStatHouse()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label total = Field<Label>(form, "lblTotal");
                CheckEqual("有数据房源统计总套数", "房源总数：3 套", total.Text);
                CheckEqual("有数据待售", 0, Convert.ToInt32(dgv.Rows[0].Cells["colCount"].Value));
                CheckEqual("有数据待租", 1, Convert.ToInt32(dgv.Rows[1].Cells["colCount"].Value));
                CheckEqual("有数据已售", 1, Convert.ToInt32(dgv.Rows[2].Cells["colCount"].Value));
                CheckEqual("有数据已租", 1, Convert.ToInt32(dgv.Rows[3].Cells["colCount"].Value));
                CheckEqual("有数据占比已售", "33.3%", Convert.ToString(dgv.Rows[2].Cells["colRatio"].Value));
                form.Close();
            }

            using (FrmStatPerf form = ShowForm(new FrmStatPerf()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label summary = Field<Label>(form, "lblSummary");
                CheckEqual("有数据业绩统计行数", 2, dgv.Rows.Count);
                CheckEqual("有数据业绩统计第一名编号", 1, Convert.ToInt32(dgv.Rows[0].Cells["colRank"].Value));
                CheckEqual("有数据业绩统计第一名姓名", "张三45", Convert.ToString(dgv.Rows[0].Cells["colRealName"].Value));
                CheckEqual("有数据业绩统计第一名笔数", 2, Convert.ToInt32(dgv.Rows[0].Cells["colDealCount"].Value));
                CheckEqual("有数据业绩统计第一名总额", 503000m, Convert.ToDecimal(dgv.Rows[0].Cells["colTotalDealPrice"].Value));
                CheckEqual("有数据业绩统计第一名佣金", "暂未接入", Convert.ToString(dgv.Rows[0].Cells["colCommission"].Value));
                CheckEqual("有数据业绩统计第二名姓名", "王丽", Convert.ToString(dgv.Rows[1].Cells["colRealName"].Value));
                CheckEqual("有数据业绩统计第二名佣金", "暂未接入", Convert.ToString(dgv.Rows[1].Cells["colCommission"].Value));
                CheckEqual("有数据业绩统计合计", "合计：4 笔，成交总额 504,200.00 元", summary.Text);
                form.Close();
            }

            using (FrmStatMonth form = ShowForm(new FrmStatMonth()))
            {
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label summary = Field<Label>(form, "lblSummary");
                CheckEqual("有数据月度统计行数", 3, dgv.Rows.Count);
                CheckEqual("有数据月度统计第一行", "2026-10", Convert.ToString(dgv.Rows[0].Cells["colMonth"].Value));
                CheckEqual("有数据月度统计第二行", "2026-11", Convert.ToString(dgv.Rows[1].Cells["colMonth"].Value));
                CheckEqual("有数据月度统计合计", "共 3 个月，成交 4 笔，总额 504,200.00 元", summary.Text);
                form.Close();
            }

            using (FrmPerfQuery form = ShowForm(new FrmPerfQuery()))
            {
                ComboBox cboUser = Field<ComboBox>(form, "cboUser");
                CheckBox chkFrom = Field<CheckBox>(form, "chkFrom");
                CheckBox chkTo = Field<CheckBox>(form, "chkTo");
                DateTimePicker dtpFrom = Field<DateTimePicker>(form, "dtpFrom");
                DateTimePicker dtpTo = Field<DateTimePicker>(form, "dtpTo");
                DataGridView summaryGrid = Field<DataGridView>(form, "dgvSummary");
                DataGridView detailGrid = Field<DataGridView>(form, "dgvDetail");
                Label summary = Field<Label>(form, "lblSummary");

                CheckEqual("业绩查询默认汇总行数", 2, summaryGrid.Rows.Count);
                CheckEqual("业绩查询默认明细行数", 4, detailGrid.Rows.Count);
                CheckEqual("业绩查询默认合计", "成交 4 笔，总额 504,200.00 元", summary.Text);
                CheckEqual("业绩查询默认佣金列", "暂未接入", Convert.ToString(summaryGrid.Rows[0].Cells["colCommission"].Value));
                CheckEqual("业绩查询明细首行日期", "2027-01-05", Convert.ToString(detailGrid.Rows[0].Cells["colDealDate"].FormattedValue));
                CheckEqual("业绩查询明细首行房源", "JHKGU", Convert.ToString(detailGrid.Rows[0].Cells["colCommunity"].Value));

                SelectComboById(cboUser, "UserId", 2);
                InvokePrivate(form, "btnQuery_Click", form, EventArgs.Empty);
                CheckEqual("按王丽查询汇总行数", 1, summaryGrid.Rows.Count);
                CheckEqual("按王丽查询明细行数", 2, detailGrid.Rows.Count);
                CheckEqual("按王丽查询汇总姓名", "王丽", Convert.ToString(summaryGrid.Rows[0].Cells["colRealName"].Value));
                CheckEqual("按王丽查询汇总总额", 1200m, Convert.ToDecimal(summaryGrid.Rows[0].Cells["colTotalDealPrice"].Value));
                CheckEqual("按王丽查询合计", "成交 2 笔，总额 1,200.00 元", summary.Text);
                CheckEqual("按王丽查询明细首行合同", d, Convert.ToInt32(detailGrid.Rows[0].Cells["colContractId"].Value));

                SelectComboById(cboUser, "UserId", 0);
                chkFrom.Checked = true;
                dtpFrom.Value = new DateTime(2026, 11, 20);
                chkTo.Checked = true;
                dtpTo.Value = new DateTime(2026, 11, 25);
                InvokePrivate(form, "btnQuery_Click", form, EventArgs.Empty);
                CheckEqual("按日期查询汇总行数", 2, summaryGrid.Rows.Count);
                CheckEqual("按日期查询明细行数", 2, detailGrid.Rows.Count);
                CheckEqual("按日期查询合计", "成交 2 笔，总额 503,000.00 元", summary.Text);
                CheckEqual("按日期查询明细首行合同", c, Convert.ToInt32(detailGrid.Rows[0].Cells["colContractId"].Value));
                CheckEqual("按日期查询明细日期格式", "2026-11-25", Convert.ToString(detailGrid.Rows[0].Cells["colDealDate"].FormattedValue));

                SelectComboById(cboUser, "UserId", 2);
                InvokePrivate(form, "btnQuery_Click", form, EventArgs.Empty);
                CheckEqual("按业务员加日期无结果汇总行数", 1, summaryGrid.Rows.Count);
                CheckEqual("按业务员加日期无结果明细行数", 0, detailGrid.Rows.Count);
                CheckEqual("按业务员加日期无结果合计", "成交 0 笔，总额 0.00 元", summary.Text);
                form.Close();
            }
        }

        private static void TestVisitAddForm()
        {
            User loginUser = new User { UserId = 2, UserName = "wangli", RealName = "王丽", Role = "业务员" };
            string remark = "AUTO_TEST ui visit";

            RunStaWithDialogs(delegate
            {
                using (FrmVisitAdd form = new FrmVisitAdd(loginUser))
                {
                    ShowForm(form);
                    ComboBox cboHouse = Field<ComboBox>(form, "cboHouse");
                    ComboBox cboCustomer = Field<ComboBox>(form, "cboCustomer");
                    ComboBox cboUser = Field<ComboBox>(form, "cboUser");
                    DateTimePicker dtp = Field<DateTimePicker>(form, "dtpVisitTime");
                    TextBox txtRemark = Field<TextBox>(form, "txtRemark");

                    CheckEqual("看房登记保存前默认业务员", 2, GetComboSelectedId(cboUser, "UserId"));
                    SelectComboById(cboHouse, "HouseId", 14);
                    SelectComboById(cboCustomer, "CustId", 12);
                    SelectComboById(cboUser, "UserId", 2);
                    dtp.Value = new DateTime(2026, 12, 11, 15, 30, 0);
                    txtRemark.Text = remark;

                    InvokePrivate(form, "btnSave_Click", form, EventArgs.Empty);
                    Check("看房登记保存后 HasSaved=True", form.HasSaved);
                    CheckEqual("看房登记保存后备注清空", string.Empty, txtRemark.Text);
                    form.Close();
                }
            });

            DataTable details = new VisitRecordService().GetDetails();
            DataRow found = null;
            foreach (DataRow row in details.Rows)
            {
                if (Convert.ToString(row["Remark"]) == remark)
                {
                    found = row;
                    break;
                }
            }
            Check("看房登记窗体写入数据库", found != null);
            if (found != null)
            {
                CheckEqual("窗体新增房源", 14, Convert.ToInt32(found["HouseId"]));
                CheckEqual("窗体新增客户", 12, Convert.ToInt32(found["CustId"]));
                CheckEqual("窗体新增业务员", 2, Convert.ToInt32(found["UserId"]));
                CheckEqual("窗体新增看房时间", new DateTime(2026, 12, 11, 15, 30, 0), Convert.ToDateTime(found["VisitTime"]));
                CheckEqual("窗体新增小区", "JHKGU", Convert.ToString(found["Community"]));
                CheckEqual("窗体新增客户姓名", "DR", Convert.ToString(found["CustName"]));
                CheckEqual("窗体新增业务员姓名", "王丽", Convert.ToString(found["RealName"]));
            }
        }

        private static void TestPerfQueryDateGuard()
        {
            RunStaWithDialogs(delegate
            {
                using (FrmPerfQuery form = new FrmPerfQuery())
                {
                    ShowForm(form);
                    ComboBox cboUser = Field<ComboBox>(form, "cboUser");
                    CheckBox chkFrom = Field<CheckBox>(form, "chkFrom");
                    CheckBox chkTo = Field<CheckBox>(form, "chkTo");
                    DateTimePicker dtpFrom = Field<DateTimePicker>(form, "dtpFrom");
                    DateTimePicker dtpTo = Field<DateTimePicker>(form, "dtpTo");
                    DataGridView summaryGrid = Field<DataGridView>(form, "dgvSummary");
                    DataGridView detailGrid = Field<DataGridView>(form, "dgvDetail");

                    SelectComboById(cboUser, "UserId", 2);
                    chkFrom.Checked = true;
                    dtpFrom.Value = new DateTime(2026, 12, 1);
                    chkTo.Checked = true;
                    dtpTo.Value = new DateTime(2026, 11, 1);

                    lock (_dialogLock)
                    {
                        _dialogs.Clear();
                    }
                    InvokePrivate(form, "btnQuery_Click", form, EventArgs.Empty);
                    Check("日期反了弹出提示", SawDialog("提示"));
                    CheckEqual("日期反了汇总行数不变", 1, summaryGrid.Rows.Count);
                    CheckEqual("日期反了明细为空", 0, detailGrid.Rows.Count);
                    form.Close();
                }
            });
        }

        private static void TestMainRouting()
        {
            RunStaWithDialogs(delegate
            {
                using (FrmMain main = new FrmMain(null))
                {
                    ShowForm(main);
                    InvokePrivate(main, "OpenFunction", "visit.list", "所有看房记录");
                    InvokePrivate(main, "OpenFunction", "stat.house", "房源状态统计");
                    InvokePrivate(main, "OpenFunction", "stat.perf", "业务员业绩统计");
                    InvokePrivate(main, "OpenFunction", "stat.month", "月度成交统计");
                    InvokePrivate(main, "OpenFunction", "query.perf", "业务员业绩查询");

                    Panel panel = Field<Panel>(main, "panelMain");
                    Check("路由打开所有看房记录", HasChildForm(panel, typeof(FrmVisitList)));
                    Check("路由打开房源状态统计", HasChildForm(panel, typeof(FrmStatHouse)));
                    Check("路由打开业务员业绩统计", HasChildForm(panel, typeof(FrmStatPerf)));
                    Check("路由打开月度成交统计", HasChildForm(panel, typeof(FrmStatMonth)));
                    Check("路由打开业务员业绩查询", HasChildForm(panel, typeof(FrmPerfQuery)));
                    CheckEqual("子页面总数为 5", 5, CountChildForms(panel));

                    InvokePrivate(main, "OpenFunction", "visit.list", "所有看房记录");
                    CheckEqual("重复打开不新建实例", 5, CountChildForms(panel));

                    lock (_watchLock)
                    {
                        _watchTitles.Clear();
                        _watchTitles.Add("新增看房登记");
                        _sawWatch = false;
                    }
                    InvokePrivate(main, "OpenFunction", "visit.add", "新增看房登记");
                    Check("路由打开新增看房登记", _sawWatch);
                    lock (_watchLock)
                    {
                        _watchTitles.Clear();
                    }
                    main.Close();
                }
            });
        }

        private static void TestVisitListFilter()
        {
            using (FrmVisitList form = ShowForm(new FrmVisitList()))
            {
                ComboBox cboHouse = Field<ComboBox>(form, "cboHouse");
                ComboBox cboCustomer = Field<ComboBox>(form, "cboCustomer");
                DataGridView dgv = Field<DataGridView>(form, "dgv");
                Label count = Field<Label>(form, "lblCount");

                SelectComboById(cboHouse, "HouseId", 14);
                CheckEqual("按房源14筛选无记录", 0, dgv.Rows.Count);
                CheckEqual("筛选后计数为0", "共 0 条", count.Text);

                SelectComboById(cboHouse, "HouseId", 2);
                CheckEqual("按房源2筛选1条", 1, dgv.Rows.Count);
                CheckEqual("筛选结果编号", 1, Convert.ToInt32(dgv.Rows[0].Cells["colVisitId"].Value));

                SelectComboById(cboCustomer, "CustId", 3);
                CheckEqual("房源客户组合筛选0条", 0, dgv.Rows.Count);

                SelectComboById(cboHouse, "HouseId", 0);
                SelectComboById(cboCustomer, "CustId", 0);
                CheckEqual("重置筛选恢复2条", 2, dgv.Rows.Count);
                CheckEqual("重置筛选后计数", "共 2 条", count.Text);
                form.Close();
            }
        }

        private static void TestHouseListRefreshOnContractChange()
        {
            RunStaWithDialogs(delegate
            {
                using (FrmMain main = new FrmMain(null))
                {
                    ShowForm(main);
                    InvokePrivate(main, "OpenFunction", "house.list", "所有房源信息");
                    Panel panel = Field<Panel>(main, "panelMain");
                    FrmHouseList houseList = FindChildForm<FrmHouseList>(panel);
                    Check("打开房源列表", houseList != null);
                    if (houseList == null)
                    {
                        main.Close();
                        return;
                    }

                    DataGridView grid = Field<DataGridView>(houseList, "dgvHouse");
                    CheckEqual("合同变更前房源14状态", "待租", FindHouseStatusCell(grid, 14));

                    int contractId = new ContractService().Add(14, 12, 2, 1000m, new DateTime(2026, 12, 3), "AUTO_TEST house list refresh");
                    Check("刷新测试合同创建成功", contractId > 0);

                    InvokePrivate(main, "OpenFunction", "house.list", "所有房源信息");
                    houseList = FindChildForm<FrmHouseList>(panel);
                    grid = Field<DataGridView>(houseList, "dgvHouse");
                    CheckEqual("合同变更后房源列表重新激活刷新", "已租", FindHouseStatusCell(grid, 14));
                    main.Close();
                }
            });
        }

        private static string FindHouseStatusCell(DataGridView grid, int houseId)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                object id = row.Cells["colHouseId"].Value;
                if (id != null && id != DBNull.Value && Convert.ToInt32(id) == houseId)
                {
                    return Convert.ToString(row.Cells["colHouseStatus"].Value);
                }
            }
            return null;
        }

        private static T FindChildForm<T>(Panel panel) where T : Form
        {
            foreach (Control control in panel.Controls)
            {
                T form = control as T;
                if (form != null && !form.IsDisposed)
                {
                    return form;
                }
            }
            return null;
        }

        #endregion

        #region 测试辅助

        private static void Check(string name, bool condition)
        {
            if (condition)
            {
                _pass++;
                return;
            }
            Fail(name);
        }

        private static void CheckEqual(string name, object expected, object actual)
        {
            if (object.Equals(expected, actual))
            {
                _pass++;
                return;
            }
            Fail(name + "：期望 [" + (expected == null ? "null" : Convert.ToString(expected, CultureInfo.InvariantCulture))
                + "]，实际 [" + (actual == null ? "null" : Convert.ToString(actual, CultureInfo.InvariantCulture)) + "]");
        }

        private static void Fail(string message)
        {
            _fail++;
            _failures.Add(message);
            Console.WriteLine("  [FAIL] " + message);
        }

        private static T Field<T>(object instance, string name) where T : class
        {
            FieldInfo field = instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field == null)
            {
                throw new InvalidOperationException("未找到控件字段：" + name);
            }
            return field.GetValue(instance) as T;
        }

        private static object InvokePrivate(object instance, string name, params object[] args)
        {
            MethodInfo method = instance.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (method == null)
            {
                throw new InvalidOperationException("未找到方法：" + name);
            }
            return method.Invoke(instance, args);
        }

        private static T ShowForm<T>(T form) where T : Form
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new System.Drawing.Point(-3000, -3000);
            form.ShowInTaskbar = false;
            form.Show();
            return form;
        }

        private static void SelectComboById(ComboBox combo, string valueMember, int value)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                DataRowView view = combo.Items[i] as DataRowView;
                if (view == null || !view.DataView.Table.Columns.Contains(valueMember))
                {
                    continue;
                }
                object cell = view[valueMember];
                if (cell != null && cell != DBNull.Value && Convert.ToInt32(cell) == value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            throw new InvalidOperationException("未找到下拉选项：" + valueMember + "=" + value);
        }

        private static int GetComboSelectedId(ComboBox combo, string valueMember)
        {
            DataRowView view = combo.SelectedItem as DataRowView;
            if (view == null || !view.DataView.Table.Columns.Contains(valueMember))
            {
                return 0;
            }
            object cell = view[valueMember];
            return cell == null || cell == DBNull.Value ? 0 : Convert.ToInt32(cell);
        }

        private static bool HasChildForm(Panel panel, Type type)
        {
            foreach (Control control in panel.Controls)
            {
                Form form = control as Form;
                if (form != null && !form.IsDisposed && form.GetType() == type)
                {
                    return true;
                }
            }
            return false;
        }

        private static int CountChildForms(Panel panel)
        {
            int count = 0;
            foreach (Control control in panel.Controls)
            {
                if (control is Form)
                {
                    count++;
                }
            }
            return count;
        }

        private static bool SawDialog(string title)
        {
            lock (_dialogLock)
            {
                return _dialogs.Contains(title);
            }
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        /// <summary>模态窗体/消息框测试：在 STA 线程执行动作，主线程轮询并自动关闭进程内对话框。</summary>
        private static void RunStaWithDialogs(Action action)
        {
            Exception error = null;
            Thread thread = new Thread(delegate()
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            DateTime deadline = DateTime.Now.AddSeconds(25);
            while (thread.IsAlive && DateTime.Now < deadline)
            {
                CloseTopLevelDialogs();
                Thread.Sleep(50);
            }
            if (thread.IsAlive)
            {
                Fail("自动关闭对话框超时");
                return;
            }
            thread.Join();
            if (error != null)
            {
                throw new Exception(error.Message, error);
            }
        }

        private static void CloseTopLevelDialogs()
        {
            uint processId = (uint)Process.GetCurrentProcess().Id;
            EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                uint windowProcessId;
                GetWindowThreadProcessId(hWnd, out windowProcessId);
                if (windowProcessId != processId || !IsWindowVisible(hWnd))
                {
                    return true;
                }

                StringBuilder titleBuilder = new StringBuilder(256);
                GetWindowText(hWnd, titleBuilder, titleBuilder.Capacity);
                string title = titleBuilder.ToString();
                StringBuilder classBuilder = new StringBuilder(128);
                GetClassName(hWnd, classBuilder, classBuilder.Capacity);
                string className = classBuilder.ToString();

                bool watched;
                lock (_watchLock)
                {
                    watched = _watchTitles.Contains(title);
                }

                if (className == "#32770")
                {
                    lock (_dialogLock)
                    {
                        _dialogs.Add(title);
                    }
                    PostMessage(hWnd, 0x0010, IntPtr.Zero, IntPtr.Zero);
                }
                else if (watched)
                {
                    _sawWatch = true;
                    PostMessage(hWnd, 0x0010, IntPtr.Zero, IntPtr.Zero);
                }
                return true;
            }, IntPtr.Zero);
        }

        #endregion
    }
}
