using System;
using System.Threading;
using System.Windows.Forms;
using HouseAgentSystem.Methos;

namespace HouseAgentSystem
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点：先显示登录窗体，登录成功后再进入主窗体。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);

            User user;
            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                user = login.LoginUser;
            }

            Application.Run(new FrmMain(user));
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                "程序发生未处理的错误：\n" + e.Exception.Message,
                "错误",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
