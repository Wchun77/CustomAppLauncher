using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomAppLauncher
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 先顯示專案選擇器
            using (FormConfigSelector selector = new FormConfigSelector())
            {
                if (selector.ShowDialog() == DialogResult.OK)
                {
                    // 使用者選擇了專案
                    string selectedJsonPath = selector.SelectedJsonPath;

                    // 建立 FormM 並設定配置檔路徑
                    FormM mainForm = new FormM();
                    mainForm.SetConfigPath(selectedJsonPath);

                    Application.Run(mainForm);
                }
                // 如果使用者取消，程式結束
            }
        }
    }

}
