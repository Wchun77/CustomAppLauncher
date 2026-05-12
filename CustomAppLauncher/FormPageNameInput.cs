using System;
using System.IO;
using System.Windows.Forms;

namespace CustomAppLauncher
{
    public partial class FormPageNameInput : Form
    {
        public string PageName { get; private set; }
        public bool BackgroundEnabled { get; private set; }
        public string BackgroundImagePath { get; private set; }
        public string PageBackgroundLayout { get; private set; }

        // 無參數建構子 (用於新增頁面)
        public FormPageNameInput()
        {
            InitializeComponent();
            this.Text = "新增頁面";
            PageName = "";
            BackgroundEnabled = false;
            BackgroundImagePath = "";
            PageBackgroundLayout = "Zoom";
            cboImageLayout.SelectedIndex = 0;
        }

        // 帶預設值的建構子 (用於編輯頁面)
        public FormPageNameInput(string defaultName, bool bgEnabled = false, string bgPath = "", string bgLayout = "Zoom")
        {
            InitializeComponent();
            this.Text = "編輯頁面";
            txtPageName.Text = defaultName;
            chkBackgroundEnabled.Checked = bgEnabled;
            txtBackgroundPath.Text = bgPath;

            PageName = defaultName;
            BackgroundEnabled = bgEnabled;
            BackgroundImagePath = bgPath;
            PageBackgroundLayout = bgLayout;

            SetImageLayoutComboBox(bgLayout);
        }

        private void SetImageLayoutComboBox(string layout)
        {
            switch (layout)
            {
                case "Zoom":
                    cboImageLayout.SelectedIndex = 0;
                    break;
                case "Cover":
                    cboImageLayout.SelectedIndex = 1;
                    break;
                case "Stretch":
                    cboImageLayout.SelectedIndex = 2;
                    break;
                case "Center":
                    cboImageLayout.SelectedIndex = 3;
                    break;
                case "Tile":
                    cboImageLayout.SelectedIndex = 4;
                    break;
                case "None":
                    cboImageLayout.SelectedIndex = 5;
                    break;
                default:
                    cboImageLayout.SelectedIndex = 0;
                    break;
            }
        }

        private string GetSelectedImageLayout()
        {
            switch (cboImageLayout.SelectedIndex)
            {
                case 0: return "Zoom";
                case 1: return "Cover";  // 新增
                case 2: return "Stretch";
                case 3: return "Center";
                case 4: return "Tile";
                case 5: return "None";
                default: return "Zoom";
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 驗證頁面名稱
            if (string.IsNullOrWhiteSpace(txtPageName.Text))
            {
                MessageBox.Show("頁面名稱不能為空！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPageName.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            // 如果啟用背景圖片，驗證路徑
            if (chkBackgroundEnabled.Checked)
            {
                // ===== 新增：移除頭尾雙引號 =====
                string bgPath = txtBackgroundPath.Text.Trim();
                if (bgPath.StartsWith("\"") && bgPath.EndsWith("\"") && bgPath.Length >= 2)
                {
                    bgPath = bgPath.Substring(1, bgPath.Length - 2);
                    txtBackgroundPath.Text = bgPath; // 更新顯示
                }
                // =================================

                if (string.IsNullOrWhiteSpace(txtBackgroundPath.Text))
                {
                    MessageBox.Show("請選擇背景圖片！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnBrowse.Focus();
                    this.DialogResult = DialogResult.None;
                    return;
                }

                if (!File.Exists(txtBackgroundPath.Text))
                {
                    MessageBox.Show("背景圖片檔案不存在！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnBrowse.Focus();
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }

            // 儲存結果
            PageName = txtPageName.Text.Trim();
            BackgroundEnabled = chkBackgroundEnabled.Checked;
            BackgroundImagePath = chkBackgroundEnabled.Checked ? txtBackgroundPath.Text : "";
            PageBackgroundLayout = chkBackgroundEnabled.Checked ? GetSelectedImageLayout() : "Zoom";

            this.DialogResult = DialogResult.OK;
        }

        private void chkBackgroundEnabled_CheckedChanged(object sender, EventArgs e)
        {
            // 當勾選/取消勾選時，啟用/禁用相關控制項
            bool enabled = chkBackgroundEnabled.Checked;
            txtBackgroundPath.Enabled = enabled;
            btnBrowse.Enabled = enabled;
            cboImageLayout.Enabled = enabled;

            // 如果取消勾選，清空路徑
            if (!enabled)
            {
                txtBackgroundPath.Text = "";
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "圖片檔案|*.jpg;*.jpeg;*.png;*.bmp;*.gif|所有檔案|*.*";
                ofd.Title = "選擇背景圖片";

                // 如果已有路徑，預設到該目錄
                if (!string.IsNullOrWhiteSpace(txtBackgroundPath.Text) && File.Exists(txtBackgroundPath.Text))
                {
                    ofd.InitialDirectory = Path.GetDirectoryName(txtBackgroundPath.Text);
                    ofd.FileName = Path.GetFileName(txtBackgroundPath.Text);
                }

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtBackgroundPath.Text = ofd.FileName;
                }
            }
        }

        private void TxtBackgroundPath_TextChanged(object sender, EventArgs e)
        {
            txtBackgroundPath.TextChanged -= TxtBackgroundPath_TextChanged;

            string cleanPath = RemoveQuotes(txtBackgroundPath.Text);
            if (cleanPath != txtBackgroundPath.Text)
            {
                int cursorPos = txtBackgroundPath.SelectionStart;
                txtBackgroundPath.Text = cleanPath;
                txtBackgroundPath.SelectionStart = Math.Max(0, Math.Min(cursorPos - 1, cleanPath.Length));
            }

            txtBackgroundPath.TextChanged += TxtBackgroundPath_TextChanged;
        }

        private static string RemoveQuotes(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return path;

            path = path.Trim();

            if (path.StartsWith("\"") && path.EndsWith("\"") && path.Length >= 2)
            {
                return path.Substring(1, path.Length - 2);
            }

            return path;
        }
    }
}