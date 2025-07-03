using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace CustomAppLauncher
{
    public partial class UC_mytool : UserControl
    {
        private string appName;
        private string appPath;
        private string iconPath;
        private bool isValidPath; // 這個isValidPath現在表示的是：該項目是否可被啟動

        // 定義事件：當需要編輯或刪除時觸發，傳遞當前 UC_mytool 的路徑
        // 因為路徑是唯一標識，可以作為參數傳遞
        public event EventHandler<AppActionEventArgs> AppEditRequested;
        public event EventHandler<AppActionEventArgs> AppDeleteRequested;

        // 新增屬性：提供對 ToolConfig 的訪問，方便拖曳時傳遞數據
        public ToolConfig ToolConfig { get; private set; }

        private Color _originalbackcolor;


        public UC_mytool(string name, string a_path, string i_path, bool pathIsValid)
        {
            InitializeComponent();

            appName = name;
            appPath = a_path;
            iconPath = i_path;
            // 這裡的 pathIsValid 現在更準確地表示：這是從 UC_AppPage 判斷出來的文件/資料夾存在性。
            // 對於 URI Scheme，我們會在 SetupButtonAndVisuals 內部處理其可啟動性。
            // 這次我們直接使用 UC_AppPage 傳入的 pathIsValid，並在 SetupButtonAndVisuals 中根據 appPath 類型調整
            isValidPath = pathIsValid;

            // 初始化 ToolConfig 屬性
            ToolConfig = new ToolConfig { Name = name, Path = a_path, Icon = i_path };

            labelName.Text = name;
            labelName.TextAlign = ContentAlignment.MiddleCenter;

            // 根據路徑有效性設定按鈕狀態和視覺提示
            SetupButtonAndVisuals();
            _originalbackcolor = BackColor;

            EditToolStripMenuItem.Click += EditToolStripMenuItem_Click;
            DeleteToolStripMenuItem.Click += DeleteToolStripMenuItem_Click;
            OpenFileLocationToolStripMenuItem.Click += OpenFileLocationToolStripMenuItem_Click;

            // 綁定按鈕點擊事件，以及 Label 點擊事件 (使其行為與按鈕一致)
            appButton.Click += AppButton_Click;
            labelName.Click += AppButton_Click;

            labelName.MouseDown += UC_mytool_MouseDown; // 讓點擊 Label 也能觸發拖曳

            toolTip.SetToolTip(labelName, labelName.Text);
        }

        private void SetupButtonAndVisuals()
        {
            Icon appIcon = null; // 用於儲存提取的圖示
            Image customImage = null; // 用於儲存自定義圖片

            string exePath = null; // 儲存解析後的可執行檔路徑

            // 判斷 appPath 是否為 URI Scheme
            // 統一判斷是否為 URI Scheme
            bool isUriScheme = AppPathHelper.IsUriScheme(appPath);

            // =========================================================================================================
            // 根據 appPath 類型重新判斷 isValidPath，這將是最終影響圖示顯示的判斷依據
            // 優先處理 URI Scheme，因為它們不對應檔案系統路徑
            if (isUriScheme)
            {
                isValidPath = true; // URI Scheme 只要格式正確，就視為可啟動
            }
            else
            {
                // 如果不是 URI Scheme，則判斷是否為實際的檔案或資料夾存在
                // 這裡的邏輯與 UC_AppPage 保持一致，只檢查原始路徑，不處理參數分離
                (exePath, _) = AppPathHelper.ParseExecutableAndArgs(appPath);
                isValidPath = File.Exists(appPath) || Directory.Exists(appPath) || File.Exists(exePath);
            }
            // =========================================================================================================

            if (isValidPath)
            {
                // 恢復正常狀態的背景和文字顏色
                this.BackColor = _originalbackcolor;
                labelName.ForeColor = SystemColors.ControlText;
                appButton.Enabled = true; // 可啟動，啟用按鈕

                // 確保 iconPath 被初始化。如果沒有明確設置，則預設使用 appPath。
                // 由於 UC_AppPage 已經在處理 iconPath，這裡可以簡化為如果 config.Icon 為空，才使用 appPath
                if (string.IsNullOrWhiteSpace(iconPath))
                {
                    iconPath = appPath; // 預設使用應用程式路徑作為圖示路徑
                }

                // 清除之前的圖示，避免殘留
                appButton.Image = null;
                appButton.BackgroundImage = null;

                // =========================================================================================================
                // 優先處理自定義圖片，無論是否 URI Scheme
                // 只有當 iconPath 指向圖片檔案且 File.Exists 為真時才嘗試讀取圖片
                string[] imageExtensions = { ".png", ".jpeg", ".jpg", ".ico", ".bmp", ".gif" , ".ico"};

                string extension = null;

                // 檢查 iconPath 是否為有效的圖片路徑
                if (!string.IsNullOrWhiteSpace(iconPath) && iconPath.IndexOfAny(Path.GetInvalidPathChars()) < 0)
                {
                    try
                    {
                        extension = Path.GetExtension(iconPath)?.ToLower();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"UC_mytool: 解析副檔名失敗：{ex.Message}");
                    }
                }
                // 如果 iconPath 無效，則使用 exePath 作為圖示路徑
                else
                {
                    try
                    {
                        extension = Path.GetExtension(exePath)?.ToLower();
                        iconPath = exePath; // 如果 iconPath 無效，則使用 exePath 作為圖示路徑
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"UC_mytool: 解析副檔名失敗：{ex.Message}");
                    }
                }

                if (File.Exists(iconPath)) // 首先檢查檔案是否存在
                {
                    try
                    {
                        // =============================================================
                        // 特殊處理 .ico 檔案，使用 Icon 類
                        // =============================================================
                        if (extension == ".ico")
                        {

                            try
                            {
                                using (Icon icon = new Icon(iconPath)) // 直接從路徑載入 Icon
                                {
                                    customImage = icon.ToBitmap();
                                }

                                // ====== 在這裡加入針對 .ico 的專屬縮放邏輯 ======
                                // 定義一個新的、更小的目標尺寸，例如比 appButton 小更多，或直接定義一個固定尺寸
                                int icoTargetWidth = (int)(appButton.Width * 0.6); // 比如按鈕寬度的 60%
                                int icoTargetHeight = (int)(appButton.Height * 0.6); // 比如按鈕高度的 60%

                                // 確保尺寸不會小於等於0
                                if (icoTargetWidth <= 0) icoTargetWidth = 1;
                                if (icoTargetHeight <= 0) icoTargetHeight = 1;


                                // 這裡直接使用 customImage (已轉換為 Bitmap) 進行縮放
                                float imageRatio = (float)customImage.Width / customImage.Height;
                                float buttonRatio = (float)icoTargetWidth / icoTargetHeight; // 使用icoTargetWidth/Height

                                int finalWidth, finalHeight;

                                if (imageRatio > buttonRatio)
                                {
                                    finalWidth = icoTargetWidth;
                                    finalHeight = (int)(finalWidth / imageRatio);
                                }
                                else
                                {
                                    finalHeight = icoTargetHeight;
                                    finalWidth = (int)(finalHeight * imageRatio);
                                }

                                // 確保最終尺寸有效
                                if (finalWidth <= 0) finalWidth = 1;
                                if (finalHeight <= 0) finalHeight = 1;


                                Bitmap resizedImage = new Bitmap(finalWidth, finalHeight);
                                using (Graphics g = Graphics.FromImage(resizedImage))
                                {
                                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    g.DrawImage(customImage, 0, 0, finalWidth, finalHeight);
                                }

                                appButton.Image = resizedImage;
                                appButton.ImageAlign = ContentAlignment.MiddleCenter; // 圖示在按鈕中置中

                                // 處理完 .ico 後直接返回，不需要執行後續的通用縮放邏輯
                                return;
                                // ===========================================================
                            }
                            catch (Exception icoEx)
                            {
                                Console.WriteLine($"UC_mytool: 無法載入或縮放 ICO 檔案 '{iconPath}': {icoEx.Message}");
                                // 如果載入 .ico 失敗，可以考慮回退到 ExtractAssociatedIcon 或預設圖示
                                customImage = null; // 載入失敗，確保 customImage 為 null，以便後續邏輯處理
                                                    // 不在這裡返回，讓它繼續執行後續的通用圖示載入邏輯（如 ExtractAssociatedIcon）
                            }
                        }
                        else if (imageExtensions.Contains(extension)) // 處理其他圖片格式
                        {
                            using (FileStream fs = new FileStream(iconPath, FileMode.Open, FileAccess.Read))
                            {
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    fs.CopyTo(ms);
                                    customImage = Image.FromStream(ms);
                                }
                            }
                        }
                        // else 塊：如果擴展名不在列表內，customImage 保持為 null，後續會載入預設圖示
                    }
                    catch (Exception imgEx)
                    {
                        Console.WriteLine($"UC_mytool: 無法載入自定義圖片 '{iconPath}': {imgEx.Message}");
                        customImage = null; // 載入失敗，確保 customImage 為 null
                    }
                }

                // 只有在 customImage 成功載入時才進行縮放和設置
                if (customImage != null)
                {
                    int targetWidth = appButton.Width - 10;
                    int targetHeight = appButton.Height - 10;

                    float imageRatio = (float)customImage.Width / customImage.Height;
                    float buttonRatio = (float)targetWidth / targetHeight;

                    int finalWidth, finalHeight;

                    if (imageRatio > buttonRatio)
                    {
                        finalWidth = targetWidth;
                        finalHeight = (int)(finalWidth / imageRatio);
                    }
                    else
                    {
                        finalHeight = targetHeight;
                        finalWidth = (int)(finalHeight * imageRatio);
                    }

                    Bitmap resizedImage = new Bitmap(finalWidth, finalHeight);
                    using (Graphics g = Graphics.FromImage(resizedImage))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(customImage, 0, 0, finalWidth, finalHeight);
                    }

                    appButton.Image = resizedImage;
                    appButton.ImageAlign = ContentAlignment.MiddleCenter;

                    // 成功設置自定義圖片後直接返回
                    return;
                }
                // =========================================================================================================

                // 如果沒有自定義圖片，或者自定義圖片載入失敗，則嘗試其他圖示源
                if (isUriScheme) // 處理 URI Scheme 的圖示
                {
                    appButton.BackgroundImage = Properties.Resources.url;
                    appButton.BackgroundImageLayout = ImageLayout.Zoom;
                    appButton.ImageAlign = ContentAlignment.MiddleCenter;
                    appButton.Image = null; // 確保 Image 屬性為空
                }
                else if (Directory.Exists(iconPath)) // 如果是資料夾
                {
                    appButton.BackgroundImage = Properties.Resources.Folder; // 使用您的資料夾圖示資源 (確保存在)
                    appButton.BackgroundImageLayout = ImageLayout.Zoom;
                    appButton.ImageAlign = ContentAlignment.MiddleCenter;
                    appButton.Image = null; // 確保 Image 屬性為空
                }
                else if (File.Exists(iconPath)) // 如果是文件（非圖片檔或圖片載入失敗）
                {
                    try
                    {
                        appIcon = Icon.ExtractAssociatedIcon(iconPath);
                        if (appIcon != null)
                        {
                            appButton.Image = appIcon.ToBitmap();
                            appButton.BackgroundImage = null;
                            appButton.ImageAlign = ContentAlignment.MiddleCenter;
                            if (appButton.Image.Width > appButton.Width || appButton.Image.Height > appButton.Height)
                            {
                                appButton.Image = new Bitmap(appButton.Image, appButton.Width - 10, appButton.Height - 10);
                            }
                        }
                        else
                        {
                            appButton.BackgroundImageLayout = ImageLayout.Zoom;
                            appButton.ImageAlign = ContentAlignment.MiddleCenter;
                            appButton.Image = null;
                        }
                    }
                    catch (Exception iconEx)
                    {
                        Console.WriteLine($"UC_mytool: 無法提取 '{iconPath}' 的圖示: {iconEx.Message}");
                        // 提取失敗，回退到問號圖示
                        appButton.BackgroundImage = SystemIcons.Question.ToBitmap();
                        appButton.BackgroundImageLayout = ImageLayout.Zoom;
                        appButton.ImageAlign = ContentAlignment.MiddleCenter;
                        appButton.Image = null;
                    }
                }
                else // 最終回退：所有圖示載入/提取邏輯都失敗，且 iconPath 不是有效檔案/資料夾
                {
                    // 這種情況下，如果上面 URI Scheme 的判斷沒有處理到，我們就給個通用問號
                    appButton.BackgroundImage = SystemIcons.Question.ToBitmap();
                    appButton.BackgroundImageLayout = ImageLayout.Zoom;
                    appButton.ImageAlign = ContentAlignment.MiddleCenter;
                    appButton.Image = null;
                }

                this.BackColor = Color.Transparent; //預設背景色 避免拖動後 背景色蓋掉 AppPage 的 Panel 顏色 導致顏色覆蓋
            }
            else // 路徑無效（檔案或資料夾不存在，且不是 URI Scheme）
            {
                SetupInvalidPathVisuals(); // 呼叫輔助方法處理視覺錯誤
            }

            // 釋放 Icon 資源，如果它被成功提取
            if (appIcon != null)
            {
                appIcon.Dispose();
            }
        }

        /// <summary>
        /// 輔助方法：設置無效路徑時的視覺效果。
        /// </summary>
        private void SetupInvalidPathVisuals()
        {
            // 路徑無效時，禁用按鈕的啟動功能
            appButton.Enabled = false;

            // 視覺提示：
            appButton.Image = SystemIcons.Question.ToBitmap(); // 顯示一個「問號」圖示
            appButton.BackgroundImage = null; // 確保沒有背景圖示
            appButton.BackgroundImageLayout = ImageLayout.Zoom;
            appButton.ImageAlign = ContentAlignment.MiddleCenter;
            appButton.Text = ""; // 確保按鈕文字清空

            this.BorderStyle = BorderStyle.FixedSingle; // 顯示邊框
            this.BackColor = Color.LightGray; // 整個 UserControl 背景變灰
            labelName.ForeColor = Color.Red; // 名稱文字變紅
            labelName.Text = "Invalid path"; // 在名稱下方添加提示文字
        }

        // AppActionEventArgs 類別，用於傳遞事件參數
        public class AppActionEventArgs : EventArgs
        {
            public string AppPath { get; }
            public string IconPath { get; }
            public AppActionEventArgs(string a_path, string i_path)
            {
                AppPath = a_path;
                IconPath = i_path;
            }
        }

        // --- 新增點：MouseDown 事件，用於啟動拖曳操作 ---
        private void UC_mytool_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) // 只處理左鍵拖曳
            {
                ApplySelfDragVisualEffect(true);
                this.DoDragDrop(this, DragDropEffects.Move);
                ApplySelfDragVisualEffect(false);

            }
        }

        public void ApplySelfDragVisualEffect(bool apply)
        {
            if (apply)
            {
                this.BackColor = Color.MistyRose;
            }
            else
            {
                // 恢復原始背景色
                this.BackColor = _originalbackcolor;
            }
            this.Invalidate(); // 強制重繪以應用顏色變化
        }

        private void AppButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 先判斷是否為 URI Scheme
                bool isUriScheme = AppPathHelper.IsUriScheme(appPath);
                if (isUriScheme)
                {
                    // 直接啟動 URI
                    Process.Start(new ProcessStartInfo(appPath) { UseShellExecute = true });
                    return;
                }

                // 解析 exe 路徑和參數
                var (exePath, arguments) = AppPathHelper.ParseExecutableAndArgs(appPath);

                if (File.Exists(exePath))
                {
                    // 是檔案 (可執行檔或其他檔案)，執行exe時帶參數或不帶參數都支援
                    ProcessStartInfo psi = new ProcessStartInfo(exePath)
                    {
                        Arguments = arguments,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                else if (Directory.Exists(appPath))
                {
                    // 是資料夾路徑，直接開啟資料夾
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = appPath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    // 路徑不存在，顯示錯誤
                    MessageBox.Show($"找不到應用程式路徑或資料夾：\n{appPath}", "啟動錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"無法啟動應用程式/開啟資料夾：\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        // --- 右鍵選單事件處理器 ---

        // 開啟檔案位置
        private void OpenFileLocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isUriScheme = AppPathHelper.IsUriScheme(appPath);

            if (isUriScheme)
            {
                MessageBox.Show("這是網路連結或特殊 URI Scheme，無法打開檔案位置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 使用你寫好的解析方法，取得 exePath, arguments 與 hasArgs
                var (exePath, arguments) = AppPathHelper.ParseExecutableAndArgs(appPath);

                if (File.Exists(exePath))
                {
                    // 只開啟檔案所在資料夾並選取該檔案
                    Process.Start("explorer.exe", $"/select,\"{exePath}\"");
                }
                else if (Directory.Exists(exePath))
                {
                    // 直接開啟資料夾，不管有沒有參數
                    Process.Start(exePath);
                }
                else
                {
                    MessageBox.Show($"路徑無效或文件/資料夾不存在，無法開啟位置：\n{exePath}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"開啟檔案位置失敗：\n{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // 編輯
        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppEditRequested?.Invoke(this, new AppActionEventArgs(appPath, iconPath));
        }

        // 刪除
        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppDeleteRequested?.Invoke(this, new AppActionEventArgs(appPath, iconPath));
        }
    }
}