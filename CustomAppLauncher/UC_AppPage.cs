using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomAppLauncher
{
    public partial class UC_AppPage : UserControl
    {
        // 定義事件：當 AppPage 內部有應用程式需要編輯或刪除時，向上層傳遞
        public event EventHandler<UC_mytool.AppActionEventArgs> AppEditRequested;
        public event EventHandler<UC_mytool.AppActionEventArgs> AppDeleteRequested;

        // 這個事件用於通知父級 (FormM) 應用程式列表發生了變化（排序或新增）
        public event EventHandler<AppOrderChangedEventArgs> AppOrderChanged; // 用於排序
        public event EventHandler<AppAddedFromDragDropEventArgs> AppAddedFromDragDrop; // 用於從拖放新增

        // 定義每個 Panel 格子的尺寸，讓它們保持一致
        private const int APP_PANEL_WIDTH = 75; // 寬度
        private const int APP_PANEL_HEIGHT = 75; // 高度

        // --- Drag & Drop 相關的私有字段，用於高亮狀態管理 ---
        private Panel _highlightedPanel1 = null; // 用於第一個高亮的 Panel
        private Panel _highlightedPanel2 = null; // 用於第二個高亮的 Panel
        private Color _originalBackColor1 = SystemColors.Control; // 儲存第一個 Panel 的原始背景色
        private Color _originalBackColor2 = SystemColors.Control; // 儲存第二個 Panel 的原始背景色

        // _currentlyDraggedUC 儲存的是被拖曳的 UC_mytool 實例
        private UC_mytool _currentlyDraggedUC = null;

        // --- 可調整的拖曳參數 ---
        // 判斷插入點在中線的閾值，佔 Panel 寬度/高度的百分比 (例如 0.5 代表中線)
        private float _dragMidpointThreshold = 0.5f;
        // 拖曳到邊緣時的額外緩衝區 (像素)，用於擴展感應區，讓拖曳更流暢
        private int _dragBuffer = 10;
        // 拖曳到 FlowLayoutPanel 底部空白區域時，高亮最後一個 Panel 的垂直感應範圍
        // 這個參數可以讓最末尾的空白區域也觸發高亮，指示追加
        private int _tailAppendSensitivity = 40; // 調整這個值來控制尾部追加的感應範圍

        private string _backgroundImagePath;
        private bool _backgroundEnabled;
        private string _backgroundLayout;
        public bool IsBackgroundLoaded = false;

        public UC_AppPage()
        {
            InitializeComponent();

            flowLayoutPanelApps.AutoScroll = true;

            // --- 啟用 flowLayoutPanelApps 的拖曳功能 ---
            flowLayoutPanelApps.AllowDrop = true; // 允許其成為拖曳目標

            // 綁定拖曳事件處理器
            flowLayoutPanelApps.DragEnter += FlowLayoutPanelApps_DragEnter;
            flowLayoutPanelApps.DragDrop += FlowLayoutPanelApps_DragDrop;
            flowLayoutPanelApps.DragOver += FlowLayoutPanelApps_DragOver;
            flowLayoutPanelApps.DragLeave += FlowLayoutPanelApps_DragLeave;
        }

        // --- LoadApps 方法 (保持不變) ---
        public void LoadApps(List<ToolConfig> apps)
        {
            flowLayoutPanelApps.Controls.Clear(); // 清空現有控制項

            if (apps == null || !apps.Any())
            {
                return;
            }

            foreach (var config in apps)
            {
                // =========================================================================================================
                // 這裡是被修改的核心邏輯：統一使用 AppPathHelper 判斷路徑是否可啟動
                bool pathIsValid = AppPathHelper.IsPathLaunchable(config.Path);
                // =========================================================================================================

                Panel appContainerPanel = new Panel();
                appContainerPanel.Size = new Size(APP_PANEL_WIDTH, APP_PANEL_HEIGHT);
                appContainerPanel.BorderStyle = BorderStyle.FixedSingle;
                appContainerPanel.Margin = new Padding(5);

                UC_mytool uctool = new UC_mytool(config.Name, config.Path, config.Icon, pathIsValid); // 傳遞 pathIsValid 參數
                uctool.Dock = DockStyle.Fill;

                uctool.AppEditRequested += Uctool_AppEditRequested;
                uctool.AppDeleteRequested += Uctool_AppDeleteRequested;

                appContainerPanel.Controls.Add(uctool);
                flowLayoutPanelApps.Controls.Add(appContainerPanel);
            }
        }

        /// <summary>
        /// 設定背景圖資訊（不立即載入）
        /// </summary>
        public void SetBackgroundInfo(string imagePath, bool enabled, string layoutMode = "Zoom")
        {
            _backgroundImagePath = imagePath;
            _backgroundEnabled = enabled;
            _backgroundLayout = layoutMode;
            IsBackgroundLoaded = false;
        }

        /// <summary>
        /// 從儲存的資訊載入背景圖
        /// </summary>
        public void LoadBackgroundFromInfo()
        {
            if (IsBackgroundLoaded) return;

            string layout = _backgroundLayout;
            SetBackgroundImage(_backgroundImagePath, _backgroundEnabled, layout);
            IsBackgroundLoaded = true;
        }

        /// <summary>
        /// 設定頁面背景圖片（同步載入）
        /// </summary>
        /// <returns>是否成功載入</returns>
        public bool SetBackgroundImage(string imagePath, bool enabled, string layoutMode = "Zoom")
        {
            // 清除舊的背景
            if (flowLayoutPanelApps.BackgroundImage != null)
            {
                var oldImage = flowLayoutPanelApps.BackgroundImage;
                flowLayoutPanelApps.BackgroundImage = null;
                oldImage.Dispose();
            }

            // 如果未啟用背景圖
            if (!enabled || string.IsNullOrWhiteSpace(imagePath))
            {
                flowLayoutPanelApps.BackColor = SystemColors.Control;
                Console.WriteLine("背景圖片未啟用");
                IsBackgroundLoaded = true;
                return false;
            }

            // 檢查檔案是否存在（容錯處理）
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"背景圖片不存在（路徑可能失效）：{imagePath}");
                flowLayoutPanelApps.BackColor = SystemColors.Control;
                IsBackgroundLoaded = true;
                return false;  // 路徑不存在，不卡住，直接返回
            }

            try
            {
                Image originalImage;

                // 載入圖片（同步，會卡一下）
                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    originalImage = Image.FromStream(fs);
                }

                // 預先縮小圖片（避免太大）
                Image processedImage = ResizeImageIfNeeded(originalImage, 2000, 2000);

                // 根據佈局模式處理
                switch (layoutMode)
                {
                    case "Cover":
                        flowLayoutPanelApps.BackgroundImage = CropImageToCover(processedImage, flowLayoutPanelApps.Size);
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Stretch;
                        processedImage.Dispose();
                        break;

                    case "Zoom":
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Zoom;
                        break;

                    case "Stretch":
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Stretch;
                        break;

                    case "Center":
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Center;
                        break;

                    case "Tile":
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Tile;
                        break;

                    case "None":
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.None;
                        break;

                    default:
                        flowLayoutPanelApps.BackgroundImage = processedImage;
                        flowLayoutPanelApps.BackgroundImageLayout = ImageLayout.Zoom;
                        break;
                }

                Console.WriteLine($"背景圖片已載入：{imagePath}");
                IsBackgroundLoaded = true;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"載入背景圖片失敗：{ex.Message}");
                flowLayoutPanelApps.BackColor = SystemColors.Control;
                IsBackgroundLoaded = true;
                return false;  // 載入失敗，不卡住，直接返回
            }
        }

        /// <summary>
        /// 如果圖片太大，預先縮小
        /// </summary>
        private Image ResizeImageIfNeeded(Image original, int maxWidth, int maxHeight)
        {
            if (original.Width <= maxWidth && original.Height <= maxHeight)
            {
                return original;
            }

            float ratio = Math.Min((float)maxWidth / original.Width, (float)maxHeight / original.Height);
            int newWidth = (int)(original.Width * ratio);
            int newHeight = (int)(original.Height * ratio);

            Bitmap resized = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, newWidth, newHeight);
            }

            original.Dispose();
            return resized;
        }

        /// <summary>
        /// 將圖片裁切並縮放以填滿目標尺寸（類似 CSS background-size: cover）
        /// 保持比例，放大到無白邊，超出部分會被裁切
        /// </summary>
        private Image CropImageToCover(Image originalImage, Size targetSize)
        {
            if (targetSize.Width == 0 || targetSize.Height == 0)
            {
                return new Bitmap(originalImage);
            }

            float targetRatio = (float)targetSize.Width / targetSize.Height;
            float imageRatio = (float)originalImage.Width / originalImage.Height;

            int cropWidth, cropHeight;
            int cropX = 0, cropY = 0;

            if (imageRatio > targetRatio)
            {
                // 圖片較寬（比目標容器更寬），裁切左右兩側
                cropHeight = originalImage.Height;
                cropWidth = (int)(cropHeight * targetRatio);
                cropX = (originalImage.Width - cropWidth) / 2; // 水平置中裁切
                cropY = 0;
            }
            else
            {
                // 圖片較高（比目標容器更高），裁切上下兩側
                cropWidth = originalImage.Width;
                cropHeight = (int)(cropWidth / targetRatio);
                cropX = 0;
                cropY = (originalImage.Height - cropHeight) / 2; // 垂直置中裁切
            }

            // 建立裁切後的圖片
            Bitmap croppedImage = new Bitmap(targetSize.Width, targetSize.Height);
            using (Graphics g = Graphics.FromImage(croppedImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                // 從原圖的裁切區域繪製到新圖
                g.DrawImage(originalImage,
                    new Rectangle(0, 0, targetSize.Width, targetSize.Height),  // 目標矩形（新圖的全部）
                    new Rectangle(cropX, cropY, cropWidth, cropHeight),        // 來源矩形（原圖的裁切區域）
                    GraphicsUnit.Pixel);
            }

            return croppedImage;
        }

        // UC_mytool.AppEditRequested 事件的處理器
        private void Uctool_AppEditRequested(object sender, UC_mytool.AppActionEventArgs e)
        {
            AppEditRequested?.Invoke(sender, e); // 將事件向上傳遞
        }

        // UC_mytool.AppDeleteRequested 事件的處理器
        private void Uctool_AppDeleteRequested(object sender, UC_mytool.AppActionEventArgs e)
        {
            AppDeleteRequested?.Invoke(sender, e); // 將事件向上傳遞
        }

        private void FlowLayoutPanelApps_DragEnter(object sender, DragEventArgs e)
        {
            ClearHighlight(); // 進入時先清除所有舊分隔處高亮

            // 判斷是否為內部應用程式拖曳 (UC_mytool 類型)
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                e.Effect = DragDropEffects.Move;
                UC_mytool draggedUC = e.Data.GetData(typeof(UC_mytool)) as UC_mytool;
                if (draggedUC != null)
                {
                    Panel draggedPanelContainer = draggedUC.Parent as Panel;
                    if (draggedPanelContainer != null)
                    {
                        draggedPanelContainer.Tag = "IsBeingDragged"; // 標記其父 Panel
                        _currentlyDraggedUC = draggedUC; // 儲存 UC_mytool 引用
                    }
                }
            }
            // 修正：增強對 URL 數據的識別，包括 System.Uri, UniformResourceLocator 和普通文本形式的 URL
            else if (e.Data.GetDataPresent(typeof(Uri)) ||                 // 標準 Uri 對象
                     e.Data.GetDataPresent("UniformResourceLocator") || // 網際網路捷徑格式
                     e.Data.GetDataPresent(DataFormats.Text) && IsLikelyUrl(e.Data.GetData(DataFormats.Text) as string)) // 普通文本但內容是 URL
            {
                e.Effect = DragDropEffects.Copy; // 顯示複製游標
            }
            // 判斷是否為外部檔案拖曳
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy; // 顯示複製游標
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void FlowLayoutPanelApps_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                e.Effect = DragDropEffects.Move;
                Point clientPoint = flowLayoutPanelApps.PointToClient(new Point(e.X, e.Y));

                // ===== 自動捲動邏輯 =====
                if (flowLayoutPanelApps.AutoScroll)
                {
                    int scrollZone = 50;      // 滑鼠距離邊緣 50px 內觸發捲動
                    int scrollStep = 20;      // 每次捲動 20px

                    // 接近上邊緣，向上捲動
                    if (clientPoint.Y < scrollZone && flowLayoutPanelApps.VerticalScroll.Value > 0)
                    {
                        int newValue = Math.Max(0, flowLayoutPanelApps.VerticalScroll.Value - scrollStep);
                        flowLayoutPanelApps.VerticalScroll.Value = newValue;
                        flowLayoutPanelApps.PerformLayout();
                    }
                    // 接近下邊緣，向下捲動
                    else if (clientPoint.Y > flowLayoutPanelApps.Height - scrollZone &&
                             flowLayoutPanelApps.VerticalScroll.Value < flowLayoutPanelApps.VerticalScroll.Maximum)
                    {
                        int newValue = Math.Min(flowLayoutPanelApps.VerticalScroll.Maximum,
                                               flowLayoutPanelApps.VerticalScroll.Value + scrollStep);
                        flowLayoutPanelApps.VerticalScroll.Value = newValue;
                        flowLayoutPanelApps.PerformLayout();
                    }
                }

                UC_mytool draggedUC = _currentlyDraggedUC;
                Panel draggedPanel = draggedUC?.Parent as Panel;

                // 確保 draggedUC 和其父 Panel 存在且父 Panel 被標記為正在拖曳
                if (draggedUC == null || draggedPanel == null || !(draggedPanel.Tag as string == "IsBeingDragged"))
                {
                    e.Effect = DragDropEffects.None;
                    ClearHighlight();
                    e.Data.SetData("InsertIndex", -1); // 傳遞 -1 表示無效
                    return;
                }

                int calculatedInsertIndex = -1; // 預設為無效插入點
                Panel panelToHighlight1 = null;
                Panel panelToHighlight2 = null;

                bool isHorizontalFlow = flowLayoutPanelApps.FlowDirection == FlowDirection.LeftToRight ||
                                        flowLayoutPanelApps.FlowDirection == FlowDirection.RightToLeft;
                bool isVerticalFlow = flowLayoutPanelApps.FlowDirection == FlowDirection.TopDown ||
                                      flowLayoutPanelApps.FlowDirection == FlowDirection.BottomUp;

                // --- 情況 1: FlowLayoutPanel 中只有被拖曳的 Panel (或沒有 Panel) ---
                if (flowLayoutPanelApps.Controls.Count == 0 || (flowLayoutPanelApps.Controls.Count == 1 && flowLayoutPanelApps.Controls[0] == draggedPanel))
                {
                    calculatedInsertIndex = 0;
                }
                else
                {
                    // --- 情況 2: 遍歷所有 Panel 尋找插入點 ---
                    for (int i = 0; i < flowLayoutPanelApps.Controls.Count; i++)
                    {
                        Panel p = flowLayoutPanelApps.Controls[i] as Panel;

                        // 跳過被拖曳的 Panel 自身
                        if (p == null || p == draggedPanel)
                        {
                            continue;
                        }

                        Rectangle pBounds = p.Bounds;

                        if (isHorizontalFlow)
                        {
                            // 判斷滑鼠是否在當前 Panel 的垂直範圍內（考慮其 Margin 和 _dragBuffer）
                            // 這裡的 Y 軸範圍判斷應更精確地限定在 Panel 之間或 Panel 的邊緣
                            if (clientPoint.Y >= pBounds.Top - p.Margin.Top - _dragBuffer &&
                                clientPoint.Y <= pBounds.Bottom + p.Margin.Bottom + _dragBuffer)
                            {
                                int pMidX = pBounds.Left + (int)(pBounds.Width * _dragMidpointThreshold);

                                if (clientPoint.X < pMidX) // 拖曳到 Panel 的左半部分 (插入到當前 Panel 前)
                                {
                                    calculatedInsertIndex = i;
                                    panelToHighlight1 = p;
                                    break;
                                }
                                else // 拖曳到 Panel 的右半部分
                                {
                                    Panel nextP = null;
                                    // 尋找同行的下一個非被拖曳的 Panel
                                    for (int j = i + 1; j < flowLayoutPanelApps.Controls.Count; j++)
                                    {
                                        Panel potentialNextP = flowLayoutPanelApps.Controls[j] as Panel;
                                        if (potentialNextP != null && potentialNextP.Top == p.Top && potentialNextP != draggedPanel)
                                        {
                                            nextP = potentialNextP;
                                            break;
                                        }
                                    }

                                    if (nextP != null)
                                    {
                                        // 判斷是否在兩個 Panel 之間的間隙 (X 軸上)
                                        int gapRightX = p.Right + p.Margin.Right;
                                        int gapLeftX = nextP.Left;

                                        // 如果鼠標在當前 Panel 的右半部分，且在兩個 Panel 之間的間隙中
                                        if (clientPoint.X >= pMidX && clientPoint.X <= gapLeftX + _dragBuffer)
                                        {
                                            calculatedInsertIndex = i + 1;
                                            panelToHighlight1 = p;
                                            panelToHighlight2 = nextP;
                                            break;
                                        }
                                    }
                                    else // 如果沒有同行的下一個 Panel (當前 Panel 是行尾)
                                    {
                                        // 判斷是否在 Panel 右側的空白區域，指示插入到行尾
                                        if (clientPoint.X > pMidX && clientPoint.X <= p.Right + p.Margin.Right + _dragBuffer)
                                        {
                                            calculatedInsertIndex = i + 1;
                                            panelToHighlight1 = p;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else if (isVerticalFlow) // 垂直流向的邏輯
                        {
                            // 判斷滑鼠是否在當前 Panel 的水平範圍內（考慮其 Margin 和 _dragBuffer）
                            if (clientPoint.X >= pBounds.Left - p.Margin.Left - _dragBuffer &&
                                clientPoint.X <= pBounds.Right + p.Margin.Right + _dragBuffer)
                            {
                                int pMidY = pBounds.Top + (int)(pBounds.Height * _dragMidpointThreshold);

                                if (clientPoint.Y < pMidY) // 拖曳到 Panel 的上半部分 (插入到當前 Panel 前)
                                {
                                    calculatedInsertIndex = i;
                                    panelToHighlight1 = p;
                                    break;
                                }
                                else // 拖曳到 Panel 的下半部分
                                {
                                    Panel nextP = null;
                                    // 尋找同列的下一個非被拖曳的 Panel
                                    for (int j = i + 1; j < flowLayoutPanelApps.Controls.Count; j++)
                                    {
                                        Panel potentialNextP = flowLayoutPanelApps.Controls[j] as Panel;
                                        if (potentialNextP != null && potentialNextP.Left == p.Left && potentialNextP != draggedPanel)
                                        {
                                            nextP = potentialNextP;
                                            break;
                                        }
                                    }

                                    if (nextP != null)
                                    {
                                        // 判斷是否在兩個 Panel 之間的間隙 (Y 軸上)
                                        int gapBottomY = p.Bottom + p.Margin.Bottom;
                                        int gapTopY = nextP.Top;

                                        // 如果鼠標在當前 Panel 的下半部分，且在兩個 Panel 之間的間隙中
                                        if (clientPoint.Y >= pMidY && clientPoint.Y <= gapTopY + _dragBuffer)
                                        {
                                            calculatedInsertIndex = i + 1;
                                            panelToHighlight1 = p;
                                            panelToHighlight2 = nextP;
                                            break;
                                        }
                                    }
                                    else // 如果沒有同列的下一個 Panel (當前 Panel 是列尾)
                                    {
                                        // 判斷是否在 Panel 下方的空白區域，指示插入到列尾
                                        if (clientPoint.Y > pMidY && clientPoint.Y <= p.Bottom + p.Margin.Bottom + _dragBuffer)
                                        {
                                            calculatedInsertIndex = i + 1;
                                            panelToHighlight1 = p;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // --- 情況 3: 如果上述遍歷沒有找到插入點，檢查是否在 FlowLayoutPanel 的最末尾空白處 ---
                    // 為了確保「拖到範圍外自動補在最後面」的效果，此處的判斷要足夠寬鬆，但又不至於太遠
                    if (calculatedInsertIndex == -1 && flowLayoutPanelApps.Controls.Count > 0)
                    {
                        Panel lastNonDraggedP = null;
                        for (int i = flowLayoutPanelApps.Controls.Count - 1; i >= 0; i--)
                        {
                            Panel potentialLastP = flowLayoutPanelApps.Controls[i] as Panel;
                            if (potentialLastP != null && potentialLastP != draggedPanel)
                            {
                                lastNonDraggedP = potentialLastP;
                                break;
                            }
                        }

                        if (lastNonDraggedP != null)
                        {
                            Rectangle lastPBounds = lastNonDraggedP.Bounds;

                            if (isHorizontalFlow)
                            {
                                // 判斷鼠標是否在最後一個 Panel 的右側或其下方合理範圍內（可接受的空白區域）
                                // 這裡的判斷會更傾向於「追加到末尾」：
                                // - 如果在最後一個 Panel 右側且Y軸合理對齊
                                // - 或者在最後一個 Panel 下方，且X軸在FlowLayoutPanel的合理範圍內，且Y軸在擴展的尾部感應範圍內
                                if ((clientPoint.X > lastPBounds.Right + lastPBounds.Width * 0.1 &&
                                     clientPoint.Y >= lastPBounds.Top - _dragBuffer &&
                                     clientPoint.Y <= flowLayoutPanelApps.Height + _dragBuffer) || // Y軸限制到容器底部加緩衝
                                    (clientPoint.Y > lastPBounds.Bottom + lastPBounds.Height * 0.1 && // 在最後一個Panel下方，且Y軸有一段距離
                                     clientPoint.X >= flowLayoutPanelApps.Padding.Left - _dragBuffer &&
                                     clientPoint.X <= flowLayoutPanelApps.Width - flowLayoutPanelApps.Padding.Right + _dragBuffer && // X軸在容器範圍內
                                     clientPoint.Y <= flowLayoutPanelApps.Height + _tailAppendSensitivity // 垂直感應範圍
                                    ))
                                {
                                    calculatedInsertIndex = flowLayoutPanelApps.Controls.Count;
                                    panelToHighlight1 = lastNonDraggedP;
                                }
                            }
                            else if (isVerticalFlow)
                            {
                                // 類似地，為垂直流向調整判斷
                                if ((clientPoint.Y > lastPBounds.Bottom + lastPBounds.Height * 0.1 &&
                                     clientPoint.X >= lastPBounds.Left - _dragBuffer &&
                                     clientPoint.X <= flowLayoutPanelApps.Width + _dragBuffer) || // X軸限制到容器右側加緩衝
                                    (clientPoint.X > lastPBounds.Right + lastPBounds.Width * 0.1 && // 在最後一個Panel右側，且X軸有一段距離
                                     clientPoint.Y >= flowLayoutPanelApps.Padding.Top - _dragBuffer &&
                                     clientPoint.Y <= flowLayoutPanelApps.Height - flowLayoutPanelApps.Padding.Bottom + _dragBuffer && // Y軸在容器範圍內
                                     clientPoint.X <= flowLayoutPanelApps.Width + _tailAppendSensitivity // 水平感應範圍
                                    ))
                                {
                                    calculatedInsertIndex = flowLayoutPanelApps.Controls.Count;
                                    panelToHighlight1 = lastNonDraggedP;
                                }
                            }
                        }
                    }
                }

                // --- 最終判斷：如果沒有找到任何有效的插入點，則不允許拖曳 ---
                if (calculatedInsertIndex == -1)
                {
                    e.Effect = DragDropEffects.None;
                    ClearHighlight();
                    e.Data.SetData("InsertIndex", -1); // 傳遞 -1，讓 DragDrop 知道無效
                }
                else
                {
                    e.Effect = DragDropEffects.Move;

                    // 只有在高亮目標改變時才重新應用高亮
                    if (panelToHighlight1 != _highlightedPanel1 || panelToHighlight2 != _highlightedPanel2)
                    {
                        ApplyHighlight(panelToHighlight1, panelToHighlight2);
                    }
                    e.Data.SetData("InsertIndex", calculatedInsertIndex);
                }

            }
            // 修正：增強對 URL 數據的識別，包括 System.Uri, UniformResourceLocator 和普通文本形式的 URL
            else if (e.Data.GetDataPresent(typeof(Uri)) ||                 // 標準 Uri 對象
                     e.Data.GetDataPresent("UniformResourceLocator") || // 網際網路捷徑格式
                     e.Data.GetDataPresent(DataFormats.Text) && IsLikelyUrl(e.Data.GetData(DataFormats.Text) as string)) // 普通文本但內容是 URL
            {
                e.Effect = DragDropEffects.Copy; // 顯示複製游標
            }
            // 處理從外部檔案拖曳
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                ClearHighlight();
            }
            else
            {
                e.Effect = DragDropEffects.None;
                ClearHighlight();
            }
        }

        private void FlowLayoutPanelApps_DragDrop(object sender, DragEventArgs e)
        {
            ClearHighlight(); // 拖曳結束，清除所有高亮

            // 處理內部拖曳排序
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                UC_mytool draggedUC = e.Data.GetData(typeof(UC_mytool)) as UC_mytool;
                if (draggedUC == null) return;

                Panel draggedPanelContainer = draggedUC.Parent as Panel;
                if (draggedPanelContainer == null) return;

                // --- 拖曳結束時重置 Panel 的 Tag 屬性 ---
                if (draggedPanelContainer.Tag as string == "IsBeingDragged")
                {
                    draggedPanelContainer.Tag = null;
                }
                _currentlyDraggedUC = null; // 清除引用

                // 從 DragOver 事件中獲取計算出的插入索引
                int newIndex = (int)e.Data.GetData("InsertIndex");

                // 如果 newIndex 是 -1，表示沒有有效的拖放位置，則不執行排序
                if (newIndex == -1)
                {
                    return; // 直接返回，項目將自動回到原位
                }

                // 獲取被拖曳 Panel 的舊索引
                int oldIndex = flowLayoutPanelApps.Controls.GetChildIndex(draggedPanelContainer);

                if (oldIndex != -1) // 確保被拖曳的 Panel 確實存在於 Controls 集合中
                {
                    // 1. 從 Controls 集合中移除被拖曳的 Panel
                    flowLayoutPanelApps.Controls.Remove(draggedPanelContainer);

                    // 2. 調整 newIndex 以考慮到 draggedPanelContainer 被移除後 Controls 集合的變化
                    // 如果新的插入點在舊的拖曳物體之後，那麼移除操作會導致其後面的元素索引前移一位
                    if (newIndex > oldIndex)
                    {
                        newIndex--;
                    }

                    // 3. 確保 newIndex 不會超出有效範圍
                    newIndex = Math.Max(0, Math.Min(newIndex, flowLayoutPanelApps.Controls.Count));

                    // 4. 使用 SetChildIndex 直接插入
                    flowLayoutPanelApps.Controls.Add(draggedPanelContainer); // 重新添加到 Controls 集合中
                    flowLayoutPanelApps.Controls.SetChildIndex(draggedPanelContainer, newIndex); // 設置新的索引

                    // 通知 FormM 更新數據模型和保存
                    string movedAppPath = draggedUC.ToolConfig?.Path;
                    if (oldIndex != newIndex && movedAppPath != null)
                    {
                        OnAppOrderChanged(movedAppPath, oldIndex, newIndex);
                    }

                    // 強制重新佈局和繪製
                    flowLayoutPanelApps.Invalidate();
                    flowLayoutPanelApps.Refresh();
                }
            }
            else
            {
                string droppedPath = null;

                // 優先從 Uri 對象獲取 URL (最標準)
                if (e.Data.GetDataPresent(typeof(Uri)))
                {
                    Uri uri = e.Data.GetData(typeof(Uri)) as Uri;
                    if (uri != null)
                    {
                        droppedPath = uri.AbsoluteUri;
                    }
                }
                // 其次嘗試從 UniformResourceLocator 格式獲取 URL (需要特殊處理)
                else if (e.Data.GetDataPresent("UniformResourceLocator"))
                {
                    // 嘗試以 MemoryStream 方式獲取數據
                    MemoryStream ms = e.Data.GetData("UniformResourceLocator") as MemoryStream;
                    if (ms != null)
                    {
                        // UniformResourceLocator 格式通常以 URL 的字節流形式存在
                        // 需要讀取這個流並轉換為字符串
                        byte[] buffer = new byte[ms.Length];
                        ms.Read(buffer, 0, (int)ms.Length);
                        // URL 通常是 ASCII 或 UTF8，但由於它來自系統拖放，通常沒有BOM
                        // 嘗試使用 ASCII 或 UTF8 解碼
                        droppedPath = Encoding.ASCII.GetString(buffer).TrimEnd('\0');
                        if (string.IsNullOrEmpty(droppedPath))
                        {
                            droppedPath = Encoding.UTF8.GetString(buffer).TrimEnd('\0');
                        }
                    }
                    // 如果 MemoryStream 為 null，它可能以其他形式存在，例如 string[] (極少見)
                    else
                    {
                        // 這裡也可以加一個斷點或 log 來看 GetData("UniformResourceLocator") 到底返回什麼類型
                        // object rawData = e.Data.GetData("UniformResourceLocator");
                        // Console.WriteLine($"UniformResourceLocator raw type: {rawData?.GetType().Name}");
                    }
                }
                // 如果以上都不是，嘗試從純文本獲取 URL
                else if (e.Data.GetDataPresent(DataFormats.Text))
                {
                    string textData = e.Data.GetData(DataFormats.Text) as string;
                    if (IsLikelyUrl(textData)) // 使用輔助方法再次確認是否為 URL
                    {
                        droppedPath = textData;
                    }
                }
                // 最後，處理文件/資料夾拖放
                else if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files != null && files.Length > 0)
                    {
                        droppedPath = files[0]; // 只取第一個
                    }
                }

                // 如果成功獲取到拖放的路徑，並且拖放效果允許複製 (由 DragEnter/Over 設定)
                if (!string.IsNullOrEmpty(droppedPath) && e.Effect == DragDropEffects.Copy)
                {
                    OnAppAddedFromDragDrop(droppedPath); // 將路徑字符串傳遞給事件
                }
                else
                {
                    // 如果沒有可處理的數據類型，或者效果不允許，則不執行任何操作
                    e.Effect = DragDropEffects.None;
                }
            }
        }

        private void FlowLayoutPanelApps_DragLeave(object sender, EventArgs e)
        {
            ClearHighlight();
            // 如果有 UC_mytool 正在被拖曳，則重置其父 Panel 的 Tag
            if (_currentlyDraggedUC != null)
            {
                Panel draggedPanelContainer = _currentlyDraggedUC.Parent as Panel;
                if (draggedPanelContainer != null && draggedPanelContainer.Tag as string == "IsBeingDragged")
                {
                    draggedPanelContainer.Tag = null;
                }
            }
            _currentlyDraggedUC = null; // 清除引用
        }

        private void ApplyHighlight(Panel panel1, Panel panel2)
        {
            ClearHighlight();

            if (panel1 != null)
            {
                _originalBackColor1 = panel1.BackColor;
                panel1.BackColor = Color.AliceBlue;
                _highlightedPanel1 = panel1;
            }
            if (panel2 != null)
            {
                _originalBackColor2 = panel2.BackColor;
                panel2.BackColor = Color.AliceBlue;
                _highlightedPanel2 = panel2;
            }

            flowLayoutPanelApps.Invalidate(true);
            flowLayoutPanelApps.Update();
        }

        private void ClearHighlight()
        {
            if (_highlightedPanel1 != null)
            {
                _highlightedPanel1.BackColor = _originalBackColor1;
                _highlightedPanel1 = null;
            }
            if (_highlightedPanel2 != null)
            {
                _highlightedPanel2.BackColor = _originalBackColor2;
                _highlightedPanel2 = null;
            }
        }

        private bool IsLikelyUrl(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            // 簡單判斷是否包含常見的 URL 開頭或域名
            // 這裡可以根據需要調整或使用更嚴格的 Regex 判斷
            text = text.ToLowerInvariant();
            return text.StartsWith("http://") ||
                   text.StartsWith("https://") ||
                   text.StartsWith("ftp://") ||
                   text.StartsWith("steam://") ||
                   text.StartsWith("com.epicgames.launcher://") ||
                   text.Contains(".com/") ||
                   text.Contains(".org/") ||
                   text.Contains(".net/") ||
                   text.Contains(".io/");
        }

        // 觸發 AppOrderChanged 事件的方法
        protected virtual void OnAppOrderChanged(string appPath, int oldIndex, int newIndex)
        {
            AppOrderChanged?.Invoke(this, new AppOrderChangedEventArgs(appPath, oldIndex, newIndex));
        }

        // 觸發 AppAddedFromDragDrop 事件的方法 (更新參數)
        protected virtual void OnAppAddedFromDragDrop(string appPath)
        {
            AppAddedFromDragDrop?.Invoke(this, new AppAddedFromDragDropEventArgs(appPath));
        }

        // 修正後的 AppOrderChangedEventArgs 類別
        public class AppOrderChangedEventArgs : EventArgs
        {
            public string AppPath { get; }
            public int OldIndex { get; }
            public int NewIndex { get; }

            public AppOrderChangedEventArgs(string appPath, int oldIndex, int newIndex)
            {
                AppPath = appPath;
                OldIndex = oldIndex;
                NewIndex = newIndex;
            }
        }

        // 這個新的事件參數類別，專門用於處理從外部拖放新增應用程式
        public class AppAddedFromDragDropEventArgs : EventArgs
        {
            public string AppPath { get; }

            public AppAddedFromDragDropEventArgs(string appPath)
            {
                AppPath = appPath;
            }
        }
    }
}