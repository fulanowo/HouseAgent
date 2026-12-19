using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    /// <summary>
    /// 主窗体：菜单栏 + 工具栏 + 左侧功能树 + 右侧子窗体容器 + 状态栏。
    /// </summary>
    public partial class FrmMain : Form
    {
        private readonly User _loginUser;

        /// <summary>已打开的功能页面，按最近使用顺序排列。</summary>
        private readonly List<Form> _pageHistory = new List<Form>();

        /// <summary>当前显示的功能页面。</summary>
        private Form _activePage;

        public FrmMain()
            : this(null)
        {
        }

        public FrmMain(User loginUser)
        {
            InitializeComponent();
            _loginUser = loginUser;
            BuildTree();
            UpdateUserInfo();
            lblTime.Text = "当前时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            timerClock.Start();
        }

        #region 界面初始化

        /// <summary>构建左侧功能树，节点的 Tag 与菜单项、工具栏按钮保持一致。</summary>
        private void BuildTree()
        {
            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();

            treeView1.Nodes.Add(CreateGroup("员工管理",
                CreateLeaf("添加员工信息", "emp.add"),
                CreateLeaf("所有员工信息", "emp.list")));

            treeView1.Nodes.Add(CreateGroup("房源管理",
                CreateLeaf("新增房源信息", "house.add"),
                CreateLeaf("所有房源信息", "house.list")));

            treeView1.Nodes.Add(CreateGroup("客户管理",
                CreateLeaf("添加客户信息", "cust.add"),
                CreateLeaf("所有客户信息", "cust.list"),
                CreateLeaf("客户跟进记录", "cust.follow")));

            treeView1.Nodes.Add(CreateGroup("看房记录",
                CreateLeaf("新增看房登记", "visit.add"),
                CreateLeaf("所有看房记录", "visit.list")));

            treeView1.Nodes.Add(CreateGroup("成交合同",
                CreateLeaf("新建成交合同", "contract.add"),
                CreateLeaf("所有合同信息", "contract.list")));

            treeView1.Nodes.Add(CreateGroup("查询",
                CreateLeaf("房源综合查询", "query.house"),
                CreateLeaf("客户综合查询", "query.cust"),
                CreateLeaf("成交合同查询", "query.contract"),
                CreateLeaf("业务员业绩查询", "query.perf")));

            treeView1.Nodes.Add(CreateGroup("统计",
                CreateLeaf("房源状态统计", "stat.house"),
                CreateLeaf("业务员业绩统计", "stat.perf"),
                CreateLeaf("月度成交统计", "stat.month")));

            treeView1.Nodes.Add(CreateGroup("帮助",
                CreateLeaf("系统使用说明", "help.manual"),
                CreateLeaf("关于系统", "help.about")));

            treeView1.EndUpdate();
            treeView1.ExpandAll();
        }

        private static TreeNode CreateGroup(string text, params TreeNode[] children)
        {
            TreeNode node = new TreeNode(text);
            node.Nodes.AddRange(children);
            return node;
        }

        private static TreeNode CreateLeaf(string text, string key)
        {
            TreeNode node = new TreeNode(text);
            node.Tag = key;
            return node;
        }

        private void UpdateUserInfo()
        {
            string name = _loginUser == null ? "未登录" : _loginUser.RealName;
            string role = _loginUser == null ? "--" : _loginUser.Role;
            lblUserInfo.Text = string.Format("当前登录用户：{0} | 角色：{1}", name, role);
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = "当前时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        #endregion

        #region 功能导航

        private void functionItem_Click(object sender, EventArgs e)
        {
            ToolStripItem item = sender as ToolStripItem;
            if (item == null)
            {
                return;
            }

            OpenFunction(Convert.ToString(item.Tag), item.Text);
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.Node == null)
            {
                return;
            }

            OpenFunction(Convert.ToString(e.Node.Tag), e.Node.Text);
        }

        /// <summary>按功能编码打开对应界面。</summary>
        private void OpenFunction(string key, string title)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            switch (key)
            {
                case "file.exit":
                    Close();
                    break;
                case "file.relogin":
                    Relogin();
                    break;
                case "emp.add":
                    ShowAddEmployee();
                    break;
                case "emp.list":
                    ShowChildForm(new FrmEmpList(_loginUser));
                    break;
                case "house.add":
                    ShowAddHouse();
                    break;
                case "house.list":
                    ShowChildForm(new FrmHouseList());
                    break;
                case "contract.add":
                    ShowAddContract();
                    break;
                case "contract.list":
                    ShowChildForm(new FrmContractList());
                    break;
                case "visit.add":
                    ShowAddVisit();
                    break;
                case "visit.list":
                    ShowChildForm(new FrmVisitList());
                    break;
                case "query.house":
                    ShowChildForm(new FrmHouseSearch());
                    break;
                case "query.cust":
                    ShowChildForm(new FrmCustomerSearch());
                    break;
                case "query.contract":
                    ShowChildForm(new FrmContractSearch());
                    break;
                case "stat.house":
                    ShowChildForm(new FrmStatHouse());
                    break;
                case "stat.perf":
                    ShowChildForm(new FrmStatPerf());
                    break;
                case "stat.month":
                    ShowChildForm(new FrmStatMonth());
                    break;
                case "query.perf":
                    ShowChildForm(new FrmPerfQuery());
                    break;
                case "cust.follow":
                    ShowFollowDeferred();
                    break;
                case "cust.add":
                    ShowAddCustomer();
                    break;
                case "cust.list":
                    ShowChildForm(new FrmCustList());
                    break;
                case "help.manual":
                    ShowManual();
                    break;
                case "help.about":
                    ShowAbout();
                    break;
                default:
                    ShowNotImplemented(title);
                    break;
            }
        }

        private void ShowAddEmployee()
        {
            using (FrmEmpAdd frm = new FrmEmpAdd())
            {
                if (frm.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                FrmEmpList list = FindChildForm<FrmEmpList>();
                if (list != null)
                {
                    list.ReloadData();
                }

                FrmContractSearch contractSearch = FindChildForm<FrmContractSearch>();
                if (contractSearch != null)
                {
                    contractSearch.ReloadData();
                }
            }
        }

        private void ShowAddCustomer()
        {
            using (FrmCustAdd frm = new FrmCustAdd())
            {
                frm.ShowDialog(this);
                if (!frm.HasSaved)
                {
                    return;
                }

                FrmCustList list = FindChildForm<FrmCustList>();
                if (list != null)
                {
                    list.ReloadData();
                }

                FrmContractList contractList = FindChildForm<FrmContractList>();
                if (contractList != null)
                {
                    contractList.ReloadData();
                }

                FrmHouseSearch houseSearch = FindChildForm<FrmHouseSearch>();
                if (houseSearch != null)
                {
                    houseSearch.ReloadData();
                }

                FrmCustomerSearch customerSearch = FindChildForm<FrmCustomerSearch>();
                if (customerSearch != null)
                {
                    customerSearch.ReloadData();
                }

                FrmContractSearch contractSearch = FindChildForm<FrmContractSearch>();
                if (contractSearch != null)
                {
                    contractSearch.ReloadData();
                }
            }
        }

        private void ShowAddHouse()
        {
            using (FrmHouseAdd frm = new FrmHouseAdd())
            {
                frm.ShowDialog(this);
                if (!frm.HasSaved)
                {
                    return;
                }

                FrmHouseList list = FindChildForm<FrmHouseList>();
                if (list != null)
                {
                    list.ReloadData();
                }

                FrmHouseSearch houseSearch = FindChildForm<FrmHouseSearch>();
                if (houseSearch != null)
                {
                    houseSearch.ReloadData();
                }

                FrmContractList contractList = FindChildForm<FrmContractList>();
                if (contractList != null)
                {
                    contractList.ReloadData();
                }

                FrmContractSearch contractSearch = FindChildForm<FrmContractSearch>();
                if (contractSearch != null)
                {
                    contractSearch.ReloadData();
                }
            }
        }

        private void ShowAddContract()
        {
            using (FrmContractAdd frm = new FrmContractAdd(_loginUser))
            {
                frm.ShowDialog(this);
                if (!frm.HasSaved)
                {
                    return;
                }

                FrmContractList list = FindChildForm<FrmContractList>();
                if (list != null)
                {
                    list.ReloadData();
                }

                FrmContractSearch contractSearch = FindChildForm<FrmContractSearch>();
                if (contractSearch != null)
                {
                    contractSearch.ReloadData();
                }

                FrmCustomerSearch customerSearch = FindChildForm<FrmCustomerSearch>();
                if (customerSearch != null)
                {
                    customerSearch.ReloadData();
                }

                FrmHouseList houseList = FindChildForm<FrmHouseList>();
                if (houseList != null)
                {
                    houseList.ReloadData();
                }

                FrmHouseSearch houseSearch = FindChildForm<FrmHouseSearch>();
                if (houseSearch != null)
                {
                    houseSearch.ReloadData();
                }

                FrmStatHouse statHouse = FindChildForm<FrmStatHouse>();
                if (statHouse != null)
                {
                    statHouse.ReloadData();
                }

                FrmStatPerf statPerf = FindChildForm<FrmStatPerf>();
                if (statPerf != null)
                {
                    statPerf.ReloadData();
                }

                FrmStatMonth statMonth = FindChildForm<FrmStatMonth>();
                if (statMonth != null)
                {
                    statMonth.ReloadData();
                }

                FrmPerfQuery perfQuery = FindChildForm<FrmPerfQuery>();
                if (perfQuery != null)
                {
                    perfQuery.ReloadData();
                }
            }
        }

        private void ShowAddVisit()
        {
            using (FrmVisitAdd frm = new FrmVisitAdd(_loginUser))
            {
                frm.ShowDialog(this);
                if (!frm.HasSaved)
                {
                    return;
                }
            }

            FrmVisitList visitList = FindChildForm<FrmVisitList>();
            if (visitList != null)
            {
                visitList.ReloadData();
            }
        }

        /// <summary>
        /// 把子窗体嵌入右侧面板；同类窗体已打开时直接激活。
        /// 右侧同一时间只显示一个页面，避免多个 Dock=Fill 窗体叠在一起。
        /// </summary>
        private void ShowChildForm(Form child)
        {
            foreach (Control control in panelMain.Controls)
            {
                Form open = control as Form;
                if (open != null && !open.IsDisposed && open.GetType() == child.GetType())
                {
                    child.Dispose();
                    ReloadChildForm(open);
                    ShowChildPage(open);
                    return;
                }
            }

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            child.FormClosed += ChildForm_FormClosed;

            panelMain.Controls.Add(child);
            ShowChildPage(child);
        }

        /// <summary>重新激活已打开的页面时刷新数据，避免合同/看房记录变化后页面过期。</summary>
        private static void ReloadChildForm(Form form)
        {
            FrmVisitList visitList = form as FrmVisitList;
            if (visitList != null)
            {
                visitList.ReloadData();
            }

            FrmStatHouse statHouse = form as FrmStatHouse;
            if (statHouse != null)
            {
                statHouse.ReloadData();
            }

            FrmStatPerf statPerf = form as FrmStatPerf;
            if (statPerf != null)
            {
                statPerf.ReloadData();
            }

            FrmStatMonth statMonth = form as FrmStatMonth;
            if (statMonth != null)
            {
                statMonth.ReloadData();
            }

            FrmPerfQuery perfQuery = form as FrmPerfQuery;
            if (perfQuery != null)
            {
                perfQuery.ReloadData();
            }

            FrmHouseList houseList = form as FrmHouseList;
            if (houseList != null)
            {
                houseList.ReloadData();
            }

            FrmHouseSearch houseSearch = form as FrmHouseSearch;
            if (houseSearch != null)
            {
                houseSearch.ReloadData();
            }

            FrmCustomerSearch customerSearch = form as FrmCustomerSearch;
            if (customerSearch != null)
            {
                customerSearch.ReloadData();
            }

            FrmContractSearch contractSearch = form as FrmContractSearch;
            if (contractSearch != null)
            {
                contractSearch.ReloadData();
            }

            FrmCustList custList = form as FrmCustList;
            if (custList != null)
            {
                custList.ReloadData();
            }

            FrmContractList contractList = form as FrmContractList;
            if (contractList != null)
            {
                contractList.ReloadData();
            }

            FrmEmpList empList = form as FrmEmpList;
            if (empList != null)
            {
                empList.ReloadData();
            }
        }

        /// <summary>显示指定页面并置于最前，同时隐藏其他已打开的功能页面。</summary>
        private void ShowChildPage(Form page)
        {
            if (page == null || page.IsDisposed)
            {
                return;
            }

            foreach (Control control in panelMain.Controls)
            {
                Form form = control as Form;
                if (form != null && form != page && !form.IsDisposed)
                {
                    form.Visible = false;
                }
            }

            page.Show();
            page.BringToFront();
            page.Activate();
            lblHint.Visible = false;

            _activePage = page;
            _pageHistory.Remove(page);
            _pageHistory.Insert(0, page);
        }

        private T FindChildForm<T>() where T : Form
        {
            foreach (Control control in panelMain.Controls)
            {
                T form = control as T;
                if (form != null && !form.IsDisposed)
                {
                    return form;
                }
            }
            return null;
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form closed = sender as Form;
            _pageHistory.Remove(closed);

            if (IsDisposed || Disposing)
            {
                return;
            }

            if (closed != _activePage)
            {
                return;
            }

            _activePage = null;
            _pageHistory.RemoveAll(form => form == null || form.IsDisposed);

            if (_pageHistory.Count == 0)
            {
                lblHint.Visible = true;
                lblHint.BringToFront();
                return;
            }

            ReloadChildForm(_pageHistory[0]);
            ShowChildPage(_pageHistory[0]);
        }

        private void Relogin()
        {
            DialogResult result = MessageBox.Show(
                this,
                "确定要重新登录吗？当前未保存的输入将丢失。",
                "重新登录",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Application.Restart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "重新登录失败：" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowNotImplemented(string title)
        {
            MessageBox.Show(
                this,
                string.Format("【{0}】功能界面尚未实现。\n\n当前已完成：登录、主界面、员工管理、客户管理（新增/列表）、房源管理（新增/管理）、合同管理、看房记录（新增/列表）、房源综合查询、客户综合查询、成交合同查询、业务员业绩查询、房源状态统计、业务员业绩统计、月度成交统计。", title),
                "功能提示",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>客户跟进记录本轮暂缓，界面给出说明并指引到文档。</summary>
        private void ShowFollowDeferred()
        {
            MessageBox.Show(
                this,
                "【客户跟进记录】功能界面暂缓实现。\n\n" +
                "FollowRecord 表目前只有跟进时间与内容（FollowId、CustId、UserId、FollowTime、Content），" +
                "缺少跟进方式、跟进结果、下次跟进时间等字段；为避免信息不完整时强行做界面，本轮暂缓。" +
                "后续扩展需先改表结构再补界面，详见 docs/13-看房记录与统计业绩界面.md。",
                "功能提示",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowManual()
        {
            MessageBox.Show(
                this,
                "1. 登录：输入账号、密码和 4 位验证码，点击验证码图片可以换一张。\n" +
                "2. 主界面：左侧功能树或顶部菜单选择功能，右侧灰色区域显示子窗体。\n" +
                "3. 员工管理：添加员工信息、查看并维护所有员工信息。\n" +
                "4. 客户管理：添加客户信息，按求租/出租/求售/出售查看、修改、删除客户。\n" +
                "5. 房源管理：新增房源信息，按小区/房型/状态/租售类型查询并维护房源。\n" +
                "6. 成交合同：新建成交合同；在合同信息管理中查询、修改、删除合同；\n" +
                "   保存、修改或删除合同会自动同步房源状态（有合同 → 已售/已租，无合同 → 待售/待租）。\n" +
                "7. 看房记录：新增看房登记；所有看房记录可按房源、客户、业务员筛选并删除。\n" +
                "8. 查询：房源综合查询，按编号、小区、房型、租售、状态、价格、房东客户筛选并查看详情；\n" +
                "   客户综合查询，按编号、姓名、电话、类型、意向房型、预算上限、成交情况和需求说明筛选客户；\n" +
                "   成交合同查询，按编号、房源、成交客户、业务员、合同类型、金额、签约日期和备注筛选合同；\n" +
                "   业务员业绩查询，按业务员和签约日期区间查看成交汇总与合同明细。\n" +
                "9. 统计：房源状态统计、业务员业绩统计、月度成交统计；\n" +
                "   佣金模块暂未接入，业绩相关界面的佣金列固定显示“暂未接入”。\n" +
                "10. 状态栏：显示当前登录用户、角色和系统时间。\n" +
                "11. 退出：文件 → 退出系统。\n" +
                "12. 客户跟进记录本轮暂缓实现，详见 docs/13-看房记录与统计业绩界面.md。",
                "系统使用说明",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                this,
                "房屋中介管理系统 v1.0\n\n" +
                "运行环境：.NET Framework 4.7.2\n" +
                "数据库：SQL Server LocalDB / HouseAgentDB\n" +
                "开发语言：C# + WinForms + ADO.NET",
                "关于系统",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion
    }
}
