using System;
using System.Threading;
using System.Windows.Forms;
using QuickTaskPro.Forms;

namespace QuickTaskPro
{
    static class Program
    {
        // 全局互斥体，用于防止多开
        private static Mutex mutex = null;
        private const string MUTEX_NAME = "QuickTaskPro_SingleInstance_Mutex_{B8E5C8F2-8D4A-4E5B-9C3A-1F2E3D4C5B6A}";

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 创建互斥体，确保单实例运行
            bool createdNew;
            mutex = new Mutex(true, MUTEX_NAME, out createdNew);

            if (!createdNew)
            {
                // 程序已经在运行
                MessageBox.Show(
                    "QuickTask Pro 已经在运行中！\n\n" +
                    "请在系统托盘查找程序图标，或按 Ctrl+Shift+Q 唤醒窗口。",
                    "QuickTask Pro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                
                // 释放互斥体并退出
                mutex.Close();
                return;
            }

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            finally
            {
                // 程序退出时释放互斥体
                if (mutex != null)
                {
                    mutex.ReleaseMutex();
                    mutex.Close();
                }
            }
        }
    }
}
