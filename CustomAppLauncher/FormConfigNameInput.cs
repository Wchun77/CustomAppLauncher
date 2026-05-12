using System;
using System.IO;
using System.Windows.Forms;

namespace CustomAppLauncher
{
    public partial class FormConfigNameInput : Form
    {
        public string ConfigName { get; private set; }
        public bool IsOverwrite { get; private set; }

        private string configFolderPath;
        private bool checkDuplicate;
        private string originalFileName;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="defaultName">預設名稱</param>
        /// <param name="checkDuplicate">是否檢查重複</param>
        /// <param name="originalFileName">原始檔名（重新命名時使用）</param>
        public FormConfigNameInput(string defaultName = "", bool checkDuplicate = false, string originalFileName = null)
        {
            InitializeComponent();

            this.checkDuplicate = checkDuplicate;
            this.originalFileName = originalFileName;
            configFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");

            if (!string.IsNullOrWhiteSpace(defaultName))
            {
                txtConfigName.Text = Path.GetFileNameWithoutExtension(defaultName);
            }

            txtConfigName.Focus();
            txtConfigName.SelectAll();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string inputName = txtConfigName.Text.Trim();

            // 驗證名稱
            if (string.IsNullOrWhiteSpace(inputName))
            {
                MessageBox.Show("配置檔名稱不能為空！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfigName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            // 檢查是否包含非法字元
            char[] invalidChars = Path.GetInvalidFileNameChars();
            if (inputName.IndexOfAny(invalidChars) >= 0)
            {
                MessageBox.Show("配置檔名稱包含非法字元！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfigName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            // 自動加上 .json 副檔名
            if (!inputName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                inputName += ".json";
            }

            ConfigName = inputName;

            // 如果需要檢查重複
            if (checkDuplicate)
            {
                string fullPath = Path.Combine(configFolderPath, ConfigName);

                // === 重新命名模式 ===
                if (!string.IsNullOrEmpty(originalFileName))
                {
                    string originalFullPath = Path.Combine(configFolderPath, originalFileName);

                    // 檢查是否只是大小寫改變
                    bool isSameFileIgnoreCase = fullPath.Equals(originalFullPath, StringComparison.OrdinalIgnoreCase);
                    bool isSameFileExactly = fullPath.Equals(originalFullPath, StringComparison.Ordinal);

                    // 如果檔名完全相同，不做任何事
                    if (isSameFileExactly)
                    {
                        MessageBox.Show("檔名沒有變更。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.None;
                        return;
                    }

                    // 如果只是大小寫改變，允許通過
                    if (isSameFileIgnoreCase && !isSameFileExactly)
                    {
                        IsOverwrite = false;
                        this.DialogResult = DialogResult.OK;
                        return;
                    }

                    // 檢查新檔名是否與其他檔案衝突
                    if (File.Exists(fullPath))
                    {
                        DialogResult overwriteResult = MessageBox.Show(
                            $"配置檔 '{ConfigName}' 已存在。\n是否覆蓋？",
                            "檔案已存在",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (overwriteResult == DialogResult.Yes)
                        {
                            IsOverwrite = true;
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            this.DialogResult = DialogResult.Cancel;
                        }
                    }
                    else
                    {
                        // 新檔名不存在，可以直接改名
                        IsOverwrite = false;
                        this.DialogResult = DialogResult.OK;
                    }
                }
                // === 新建/複製模式 ===
                else
                {
                    // 檢查檔案是否存在
                    if (File.Exists(fullPath))
                    {
                        // 直接拒絕，不詢問覆蓋
                        MessageBox.Show(
                            $"配置檔 '{ConfigName}' 已存在，請使用其他名稱。",
                            "檔案已存在",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        txtConfigName.Focus();
                        txtConfigName.SelectAll();
                        this.DialogResult = DialogResult.None;  // 不關閉對話框
                    }
                    else
                    {
                        // 檔案不存在，可以建立
                        IsOverwrite = false;
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            else
            {
                // 不檢查重複
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}