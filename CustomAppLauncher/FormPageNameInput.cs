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
    public partial class FormPageNameInput : Form
    {
        // 用於獲取或設定頁面名稱
        public string PageName { get; private set; }

        // 建構函式：用於新增模式
        public FormPageNameInput()
        {
            InitializeComponent();

            TopMost = FormM.GetTopMostStatus();

            this.Text = "新增頁面"; // 視窗標題
            // 讓輸入框獲得焦點
            this.Load += (s, e) => txtPageName.Focus();
        }

        // 建構函式：用於編輯模式，帶入舊名稱
        public FormPageNameInput(string currentName) : this() // 調用無參數建構函式進行共同初始化
        {
            TopMost = FormM.GetTopMostStatus();

            this.Text = "編輯頁面"; // 視窗標題
            txtPageName.Text = currentName; // 預填充舊名稱
            // 選中所有文字，方便使用者直接輸入新名稱
            txtPageName.SelectAll();
        }

        // 確定按鈕點擊事件
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPageName.Text))
            {
                MessageBox.Show("頁面名稱不能為空。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None; // 阻止對話框關閉
                return;
            }

            PageName = txtPageName.Text.Trim(); // 將輸入的名稱賦值給屬性
            this.DialogResult = DialogResult.OK; // 設定對話框結果為 OK
            this.Close(); // 關閉對話框
        }
    }
}
