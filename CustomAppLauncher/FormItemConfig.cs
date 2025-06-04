using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomAppLauncher
{
    public partial class FormItemConfig : Form
    {
        // 用於傳遞和接收編輯或新增後的 ToolConfig
        public ToolConfig ResultToolConfig { get; private set; } // 將之前的 EditedTool 更名為 ResultToolConfig，更通用

        public FormItemConfig()
        {
            InitializeComponent();

            TopMost = FormM.GetTopMostStatus();

            this.Text = "新增應用程式";
            ResultToolConfig = new ToolConfig(); // 確保有一個空的 ToolConfig 物件可以操作
        }

        public FormItemConfig(ToolConfig initialConfig , bool iconindependent) : this()
        {
            TopMost = FormM.GetTopMostStatus();


            // 編輯模式
            this.Text = "編輯應用程式";
            // 預填充現有數據
            txtName.Text = initialConfig.Name;
            txtPath.Text = initialConfig.Path;
            cbIconSetting.Checked = iconindependent;
            txtIconPath.Text = iconindependent ? initialConfig.Icon : "";
            // 將傳入的 ToolConfig 設定為結果對象，這樣如果用戶不修改，就返回原對象的引用
            // 如果用戶修改了文本框，ResultToolConfig 的屬性會被更新
            ResultToolConfig = initialConfig;
        }

        // 確定按鈕點擊事件
        private void btnOK_Click(object sender, EventArgs e)
        {
            // 檢查名稱和路徑是否為空 (這部分保持不變)
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("名稱和路徑不能為空。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // 阻止對話框關閉
                return;
            }

            // --- 關鍵修正點：處理路徑的雙引號 ---
            string processedPath = txtPath.Text.Trim(); // 先去除首尾空白

            // 檢查路徑是否以雙引號開頭和結尾
            if (processedPath.StartsWith("\"") && processedPath.EndsWith("\""))
            {
                // 如果有，則去除首尾的雙引號
                processedPath = processedPath.Substring(1, processedPath.Length - 2);
            }

            string IconPath = null;

            if (cbIconSetting.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtIconPath.Text))
                {
                    MessageBox.Show("Icon 路徑不能為空。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None; // 阻止對話框關閉
                    return;
                }

                IconPath = txtIconPath.Text.Trim();

                // 檢查路徑是否以雙引號開頭和結尾
                if (IconPath.StartsWith("\"") && IconPath.EndsWith("\""))
                {
                    // 如果有，則去除首尾的雙引號
                    IconPath = IconPath.Substring(1, IconPath.Length - 2);
                }
            }


            // 如果 app 路徑與 icon 路徑相同 將 icon 路徑設為 null 避免重複儲存
            if (processedPath == IconPath)
            {
                IconPath = null;
            }


            // 更新或創建 ToolConfig 對象
            ResultToolConfig.Name = txtName.Text;
            ResultToolConfig.Path = processedPath; // 使用處理過的路徑
            ResultToolConfig.Icon = IconPath;

            this.DialogResult = DialogResult.OK; // 設定對話框結果為 OK
            this.Close();
        }

        private void cbIconSetting_CheckedChanged(object sender, EventArgs e)
        {
            txtIconPath.Enabled = !txtIconPath.Enabled;
        }

        public void SetPath(string path)
        {
            this.txtPath.Text = path;
        }
    }
}
