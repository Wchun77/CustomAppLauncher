using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using Newtonsoft.Json;
using CustomAppLauncher.Properties;


namespace CustomAppLauncher
{
    public partial class FormM : Form
    {
        // 用來儲存所有已載入的頁面控制項，鍵是頁面名稱，值是對應的 UC_AppPage 實例
        private Dictionary<string, UC_AppPage> loadedAppPages = new Dictionary<string, UC_AppPage>();
        
        // 用來儲存從 JSON 載入的原始頁面配置 (方便未來新增/刪除時修改)
        private List<AppPageConfig> allPageConfigs;

        private string currentJsonFilePath;

        private bool islistboxAdjust = true;

        private static bool TopMostStatus = false; // 用來記錄當前是否為 TopMost 狀態

        private bool _isDragging = false;
        private int _originalSelectedIndex = -1;
        private int _dragSourcePageIndex = -1;

        public FormM()
        {
            InitializeComponent();
            Icon = Resources.application;
        }

        private void FormM_Load(object sender, EventArgs e)
        {
            listBoxPages.SelectionMode = SelectionMode.One;
            listBoxPages.SelectedIndexChanged += new EventHandler(this.listBoxPages_SelectedIndexChanged);
            listBoxPages.MouseDown += ListBoxPages_MouseDown;

            addPageToolStripMenuItem.Click += AddPageToolStripMenuItem_Click;
            editPageToolStripMenuItem.Click += EditPageToolStripMenuItem_Click;
            deleltePageToolStripMenuItem.Click += DeletePageToolStripMenuItem_Click;

            //KeyPreview = true;
            //KeyDown += FormM_DetectKey;

            //MouseDown += FormM_DetectMouseButton;
            listboxAdjustable();
            LoadAndSetupPages();

            TopMostStatus = this.TopMost;
        }

        public static bool GetTopMostStatus()
        {
            return TopMostStatus;
        }

        /// <summary>
        /// 設定要載入的配置檔路徑
        /// </summary>
        /// <param name="jsonPath">配置檔完整路徑</param>
        public void SetConfigPath(string jsonPath)
        {
            currentJsonFilePath = jsonPath;
        }

        private void LoadAndSetupPages()
        {
            string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config", "default.json");

            if (string.IsNullOrWhiteSpace(currentJsonFilePath))
            {
                currentJsonFilePath = defaultPath;
            }

            Console.WriteLine($"嘗試載入配置檔：{currentJsonFilePath}");

            try
            {
                if (File.Exists(currentJsonFilePath))
                {
                    string jsonString = File.ReadAllText(currentJsonFilePath);
                    allPageConfigs = JsonConvert.DeserializeObject<List<AppPageConfig>>(jsonString);
                    Console.WriteLine($"成功載入配置檔：{currentJsonFilePath}");
                }
                else
                {
                    MessageBox.Show($"配置檔不存在：\n{currentJsonFilePath}\n\n程式將關閉。",
                        "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"載入配置檔失敗：{ex.Message}\n\n程式將關閉。",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            if (allPageConfigs == null || !allPageConfigs.Any())
            {
                MessageBox.Show("配置檔內容無效，程式將關閉。",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // 清空舊的頁面控制項
            DisposeAllAppPages();

            Console.WriteLine($"開始載入 {allPageConfigs.Count} 個頁面...");

            // 為每個頁面配置創建 UC_AppPage 控制項（但不載入背景圖）
            for (int i = 0; i < allPageConfigs.Count; i++)
            {
                var pageConfig = allPageConfigs[i];

                UC_AppPage appPageControl = new UC_AppPage();
                appPageControl.Dock = DockStyle.Fill;
                appPageControl.LoadApps(pageConfig.Apps);

                // ===== 關鍵修改：只載入第一個頁面的背景圖 =====
                if (i == 0)
                {
                    // 第一個頁面：同步載入背景圖（會卡一下）
                    Console.WriteLine($"載入第一個頁面背景圖：{pageConfig.PageName}");
                    string layout = string.IsNullOrWhiteSpace(pageConfig.BackgroundImageLayout) ? "Zoom" : pageConfig.BackgroundImageLayout;
                    bool backgroundLoaded = appPageControl.SetBackgroundImage(
                        pageConfig.BackgroundImagePath,
                        pageConfig.BackgroundEnabled,
                        layout);

                    if (backgroundLoaded)
                    {
                        Console.WriteLine($"第一個頁面背景圖載入成功");
                    }
                    else
                    {
                        Console.WriteLine($"第一個頁面背景圖載入失敗或未啟用");
                    }
                }
                else
                {
                    // 其他頁面：只儲存背景圖資訊，不立即載入
                    Console.WriteLine($"頁面 {pageConfig.PageName} 已建立（背景圖待載入）");
                    string layout = string.IsNullOrWhiteSpace(pageConfig.BackgroundImageLayout) ? "Zoom" : pageConfig.BackgroundImageLayout;
                    appPageControl.SetBackgroundInfo(pageConfig.BackgroundImagePath, pageConfig.BackgroundEnabled, layout);
                }

                // 綁定事件
                appPageControl.AppAddedFromDragDrop += AppAddedFromDragDrop;
                appPageControl.AppEditRequested += AppEditHandler;
                appPageControl.AppDeleteRequested += AppDeleteHandler;
                appPageControl.AppOrderChanged += AppOrderChangedHandler;

                if (!loadedAppPages.ContainsKey(pageConfig.PageName))
                {
                    loadedAppPages.Add(pageConfig.PageName, appPageControl);
                }
                else
                {
                    Console.WriteLine($"警告: 存在重複的頁面名稱 '{pageConfig.PageName}'。將只載入第一個。");
                }
            }

            Console.WriteLine($"頁面載入完成");

            UpdatePageListUI();
            UpdateFormTitle();

            // 預設選中第一頁
            if (listBoxPages.Items.Count > 0)
            {
                if (listBoxPages.SelectedIndex == -1 || !listBoxPages.Items.Contains(listBoxPages.SelectedItem?.ToString()))
                {
                    listBoxPages.SelectedIndex = 0;
                }
            }

            // ===== 在背景載入其他頁面的背景圖 =====
            LoadRemainingBackgroundsAsync();
        }

        /// <summary>
        /// 在背景載入剩餘頁面的背景圖
        /// </summary>
        private async void LoadRemainingBackgroundsAsync()
        {
            await Task.Run(() =>
            {
                Console.WriteLine("開始在背景載入其他頁面背景圖...");

                for (int i = 1; i < allPageConfigs.Count; i++)
                {
                    var pageConfig = allPageConfigs[i];
                    string pageName = pageConfig.PageName;

                    if (loadedAppPages.TryGetValue(pageName, out UC_AppPage appPage))
                    {
                        Console.WriteLine($"載入頁面 {pageName} 的背景圖...");

                        // 在背景執行緒載入
                        appPage.LoadBackgroundFromInfo();
                    }
                }

                Console.WriteLine("所有背景圖載入完成");
            });
        }

        /// <summary>
        /// 切換到新的配置檔
        /// </summary>
        /// <param name="jsonPath">配置檔路徑</param>
        public void SwitchToConfig(string jsonPath)
        {
            if (string.IsNullOrWhiteSpace(jsonPath) || !File.Exists(jsonPath))
            {
                MessageBox.Show("配置檔不存在。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            currentJsonFilePath = jsonPath;
            LoadAndSetupPages();
        }

        private void UpdateFormTitle()
        {
            if (string.IsNullOrWhiteSpace(currentJsonFilePath))
            {
                this.Text = "Custom App Launcher";
            }
            else
            {
                // 選擇你想要的方案
                string fileName = Path.GetFileNameWithoutExtension(currentJsonFilePath);
                this.Text = $"Custom App Launcher - {fileName}";
            }
        }

        #region listboxPages 相關

        private void listBoxPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 拖動中不處理頁面切換
            if (_isDragging) return;

            if (listBoxPages.SelectedItem == null)
            {
                // 如果沒有選中任何項目，清空內容面板
                mainContentPanel.Controls.Clear();
                return;
            }

            string selectedPageName = listBoxPages.SelectedItem.ToString();

            // 確保內容面板是空的，以便載入新的 UC_AppPage
            mainContentPanel.Controls.Clear();

            // 從字典中取出對應的 UC_AppPage 並添加到面板
            if (loadedAppPages.TryGetValue(selectedPageName, out UC_AppPage selectedAppPage))
            {
                mainContentPanel.Controls.Add(selectedAppPage);
                selectedAppPage.BringToFront(); // 確保它在最前面顯示

                // ===== 檢查背景圖是否已載入 =====
                if (!selectedAppPage.IsBackgroundLoaded)
                {
                    Console.WriteLine($"載入頁面 {selectedPageName} 的背景圖...");
                    selectedAppPage.LoadBackgroundFromInfo();
                }
            }
        }

        private void ListBoxPages_MouseDown(object sender, MouseEventArgs e)
        {
            // 只有在右鍵點擊時才處理
            if (e.Button == MouseButtons.Right)
            {
                // 根據點擊的位置獲取項目索引
                int index = listBoxPages.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches) // 如果點擊在一個項目上
                {
                    listBoxPages.SelectedIndex = index; // 選中該項目
                }
            }
            else if (e.Button == MouseButtons.XButton1)
            {
                BtnPageDown_Click(null, null);
            }
            else if (e.Button == MouseButtons.XButton2)
            {
                BtnPageUp_Click(null, null);
            }
        }

        private void BtnPageUp_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBoxPages.SelectedIndex;
            if (selectedIndex > 0) // 確保不是第一個頁面，才能向上移動
            {
                // 獲取當前選中的頁面配置
                AppPageConfig pageToMove = allPageConfigs[selectedIndex];

                // 從列表中移除
                allPageConfigs.RemoveAt(selectedIndex);

                // 插入到新位置 (selected Index - 1)
                allPageConfigs.Insert(selectedIndex - 1, pageToMove);

                // 更新 UI (ListBox)
                UpdatePageListUI();

                // 保持選中移動後的頁面
                listBoxPages.SelectedIndex = selectedIndex - 1;

                // 保存配置到 JSON 檔案
                SaveConfigsToJson();

                Console.WriteLine($"頁面 '{pageToMove.PageName}' 已向上移動。");
            }
        }

        private void BtnPageDown_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBoxPages.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < allPageConfigs.Count - 1) // 確保不是最後一個頁面，才能向下移動
            {
                // 獲取當前選中的頁面配置
                AppPageConfig pageToMove = allPageConfigs[selectedIndex];

                // 從列表中移除
                allPageConfigs.RemoveAt(selectedIndex);

                // 插入到新位置 (selected Index + 1)
                allPageConfigs.Insert(selectedIndex + 1, pageToMove);

                // 更新 UI (ListBox)
                UpdatePageListUI();

                // 保持選中移動後的頁面
                listBoxPages.SelectedIndex = selectedIndex + 1;

                // 保存配置到 JSON 檔案
                SaveConfigsToJson();

                Console.WriteLine($"頁面 '{pageToMove.PageName}' 已向下移動。");
            }
        }

        private void AddPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var (newPageName, bgEnabled, bgPath, bgLayout) = PromptForPageSettings();

            if (!string.IsNullOrWhiteSpace(newPageName))
            {
                // 檢查頁面名稱是否重複
                if (allPageConfigs.Any(p => p.PageName.Equals(newPageName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show($"頁面名稱 '{newPageName}' 已存在，請使用不同的名稱。", "新增頁面失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. 創建新的 AppPageConfig（包含背景設定）
                AppPageConfig newPageConfig = new AppPageConfig
                {
                    PageName = newPageName,
                    Apps = new List<ToolConfig>(),
                    BackgroundEnabled = bgEnabled,
                    BackgroundImagePath = bgPath,
                    BackgroundImageLayout = bgLayout
                };

                // 2. 將新的配置添加到 allPageConfigs 列表中
                allPageConfigs.Add(newPageConfig);

                // 3. 保存配置到 JSON 檔案
                SaveConfigsToJson();

                // 4. 更新 UI (ListBox)
                UpdatePageListUI();

                // 5. 創建並載入對應的 UC_AppPage 控制項
                UC_AppPage newAppPageControl = new UC_AppPage();
                newAppPageControl.Dock = DockStyle.Fill;
                newAppPageControl.LoadApps(newPageConfig.Apps);

                // ===== 設定背景圖片 =====
                newAppPageControl.SetBackgroundImage(newPageConfig.BackgroundImagePath, newPageConfig.BackgroundEnabled, newPageConfig.BackgroundImageLayout);

                // 綁定事件
                newAppPageControl.AppAddedFromDragDrop += AppAddedFromDragDrop;
                newAppPageControl.AppEditRequested += AppEditHandler;
                newAppPageControl.AppDeleteRequested += AppDeleteHandler;
                newAppPageControl.AppOrderChanged += AppOrderChangedHandler;

                // 6. 將新的 UC_AppPage 控制項添加到 loadedAppPages 字典
                if (!loadedAppPages.ContainsKey(newPageConfig.PageName))
                {
                    loadedAppPages.Add(newPageConfig.PageName, newAppPageControl);
                }

                // 7. 選中新添加的頁面
                listBoxPages.SelectedItem = newPageName;
                MessageBox.Show($"頁面 '{newPageName}' 已成功新增。", "新增頁面", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listBoxPages.SelectedItem == null)
            {
                MessageBox.Show("請先選擇一個頁面來編輯。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string oldPageName = listBoxPages.SelectedItem.ToString();
            AppPageConfig pageToEdit = allPageConfigs.FirstOrDefault(p => p.PageName == oldPageName);

            if (pageToEdit == null) return;

            // 呼叫對話框，傳入目前的設定
            var (newPageName, bgEnabled, bgPath, bgLayout) = PromptForPageSettings(
                    pageToEdit.PageName,
                    pageToEdit.BackgroundEnabled,
                    pageToEdit.BackgroundImagePath,
                    pageToEdit.BackgroundImageLayout);

            if (!string.IsNullOrWhiteSpace(newPageName))
            {
                // 如果名稱改變，檢查是否重複
                if (newPageName != oldPageName &&
                    allPageConfigs.Any(p => p.PageName.Equals(newPageName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show($"頁面名稱 '{newPageName}' 已存在，請使用不同的名稱。", "編輯頁面失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 更新配置
                pageToEdit.PageName = newPageName;
                pageToEdit.BackgroundEnabled = bgEnabled;
                pageToEdit.BackgroundImagePath = bgPath;
                pageToEdit.BackgroundImageLayout = bgLayout;

                // 更新 loadedAppPages 的鍵
                if (oldPageName != newPageName)
                {
                    if (loadedAppPages.TryGetValue(oldPageName, out UC_AppPage oldAppPageControl))
                    {
                        loadedAppPages.Remove(oldPageName);
                        loadedAppPages.Add(newPageName, oldAppPageControl);
                    }
                }

                // 更新背景圖片
                if (loadedAppPages.TryGetValue(newPageName, out UC_AppPage appPage))
                {
                    appPage.SetBackgroundImage(
                        pageToEdit.BackgroundImagePath,
                        pageToEdit.BackgroundEnabled,
                        pageToEdit.BackgroundImageLayout);
                }

                UpdatePageListUI();
                SaveConfigsToJson();

                listBoxPages.SelectedItem = newPageName;
                MessageBox.Show($"頁面設定已更新。", "編輯頁面", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private (string pageName, bool bgEnabled, string bgPath, string bgLayout) PromptForPageSettings(
            string defaultName = "",
            bool defaultBgEnabled = false,
            string defaultBgPath = "",
            string defaultBgLayout = "Zoom")
        {
            using (FormPageNameInput inputForm = string.IsNullOrEmpty(defaultName)
                ? new FormPageNameInput()
                : new FormPageNameInput(defaultName, defaultBgEnabled, defaultBgPath, defaultBgLayout))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    return (inputForm.PageName, inputForm.BackgroundEnabled, inputForm.BackgroundImagePath, inputForm.PageBackgroundLayout);
                }
                return (null, false, "", "Zoom");
            }
        }

        private void DeletePageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listBoxPages.SelectedItem == null)
            {
                MessageBox.Show("請先選擇一個頁面來刪除。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string pageToDeleteName = listBoxPages.SelectedItem.ToString();

            // 確保至少有一個頁面，不允許刪除所有頁面
            if (allPageConfigs.Count <= 1)
            {
                MessageBox.Show("這是最後一個頁面，無法刪除。請至少保留一個頁面。", "刪除頁面失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"確定要刪除頁面 '{pageToDeleteName}' 嗎？\n\n此操作將會刪除該頁面下的所有應用程式，且無法復原。", "確認刪除頁面", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // 從 allPageConfigs 中移除
                AppPageConfig pageToRemove = allPageConfigs.FirstOrDefault(p => p.PageName == pageToDeleteName);
                if (pageToRemove != null)
                {
                    allPageConfigs.Remove(pageToRemove);
                }

                // 從 loadedAppPages 中移除對應的 UC_AppPage 控制項
                if (loadedAppPages.TryGetValue(pageToDeleteName, out UC_AppPage appPageControlToRemove))
                {
                    loadedAppPages.Remove(pageToDeleteName);
                    // 同時需要將這個控制項從 panelMain 的 Controls 列表中移除並釋放資源
                    mainContentPanel.Controls.Remove(appPageControlToRemove);
                    appPageControlToRemove.Dispose(); // 釋放資源
                }

                UpdatePageListUI(); // 更新 ListBox
                SaveConfigsToJson(); // 保存配置

                // 如果被刪除的是當前選中的頁面，則選擇第一個頁面
                if (listBoxPages.SelectedItem == null && listBoxPages.Items.Count > 0)
                {
                    listBoxPages.SelectedIndex = 0;
                }
                MessageBox.Show($"頁面 '{pageToDeleteName}' 已成功刪除。", "刪除頁面", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listboxAdjustable()
        {
            islistboxAdjust = !islistboxAdjust;
            listBoxPages.Width = islistboxAdjust ? 130 : 163;
            btnPageUp.Visible = islistboxAdjust;
            btnPageDown.Visible = islistboxAdjust;
        }

        private void DisposeAllAppPages()
        {
            if (mainContentPanel.Controls.Count > 0)
            {
                mainContentPanel.Controls.Clear();
            }

            // 釋放 loadedAppPages 字典中所有 UC_AppPage 實例
            foreach (var kvp in loadedAppPages)
            {
                if (kvp.Value != null && !kvp.Value.IsDisposed)
                {
                    kvp.Value.Dispose();
                }
            }
            loadedAppPages.Clear(); // 清空字典

            // 清空 ListBox，LoadAndSetupPages 會重新填充
            listBoxPages.Items.Clear();
        }

        private void UpdatePageListUI()
        {
            listBoxPages.Items.Clear();
            foreach (var pageConfig in allPageConfigs)
            {
                listBoxPages.Items.Add(pageConfig.PageName);
            }
        }

        #endregion

        #region json 相關

        private void SaveConfigsToJson(string filePath = null)
        {
            try
            {
                string jsonFilePath;

                if (filePath == null)
                {
                    // 如果沒有指定路徑，則使用 currentJsonFilePath
                    if (string.IsNullOrWhiteSpace(currentJsonFilePath))
                    {
                        // 如果 currentJsonFilePath 也沒有，則使用預設路徑
                        string configFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");
                        jsonFilePath = Path.Combine(configFolder, "default.json");
                    }
                    else
                    {
                        jsonFilePath = currentJsonFilePath;
                    }
                }
                else
                {
                    // 使用傳入的特定路徑
                    jsonFilePath = filePath;
                }

                // 確保目錄存在
                string directory = Path.GetDirectoryName(jsonFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // 序列化並儲存
                string jsonString = JsonConvert.SerializeObject(allPageConfigs, Formatting.Indented);
                File.WriteAllText(jsonFilePath, jsonString);

                Console.WriteLine($"配置已保存到：{jsonFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存設定檔失敗：{ex.Message}",
                    "保存錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void AdjustTheOrder_Click(object sender, EventArgs e)
        {
            listboxAdjustable();
        }

        private void AddApptoPage(string filepath = null)
        {
            string currentPageName = listBoxPages.SelectedItem?.ToString();
            if (currentPageName == null)
            {
                MessageBox.Show("請先選擇一個頁面來新增項目。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AppPageConfig currentPageConfig = allPageConfigs.FirstOrDefault(p => p.PageName == currentPageName);

            if (currentPageConfig != null)
            {
                // 呼叫 FormItemConfig，不傳入任何參數（或傳入 null），表示是新增模式
                using (FormItemConfig addForm = new FormItemConfig()) // <-- 這就是新增模式的呼叫方式
                {
                    if (filepath!= null) addForm.SetPath(filepath);

                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // 從 FormItemConfig.ResultToolConfig 獲取新的 ToolConfig 物件
                        ToolConfig newApp = addForm.ResultToolConfig;

                        // (可選) 檢查是否已存在相同路徑的應用程式，避免重複添加
                        if (currentPageConfig.Apps.Any(app => app.Path.Equals(newApp.Path, StringComparison.OrdinalIgnoreCase)))
                        {
                            MessageBox.Show("當前頁面已存在相同路徑的項目。請勿重複添加。", "新增失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 將新應用程式添加到當前頁面的 AppConfig 列表中
                        currentPageConfig.Apps.Add(newApp);

                        // 保存 JSON 檔案
                        SaveConfigsToJson();

                        // 重新載入當前頁面以刷新 UI，顯示新增的應用程式
                        if (loadedAppPages.TryGetValue(currentPageName, out UC_AppPage currentDisplayPage))
                        {
                            currentDisplayPage.LoadApps(currentPageConfig.Apps);
                        }
                        MessageBox.Show("項目新增成功！", "新增完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BtnAddApp_Click(object sender, EventArgs e)
        {
            AddApptoPage();
        }

        // UC_AppPage 處理從外部拖放新增應用程式的事件
        private void AppAddedFromDragDrop(object sender, UC_AppPage.AppAddedFromDragDropEventArgs e)
        {
            AddApptoPage(e.AppPath);
        }

        // UC_AppPage 傳來的編輯事件處理器
        private void AppEditHandler(object sender, UC_mytool.AppActionEventArgs e)
        {
            string appPathToEdit = e.AppPath;
            string iconPathToEdit = e.IconPath;
            bool iconindependent = ((appPathToEdit == iconPathToEdit) || (iconPathToEdit == null) || (appPathToEdit.Contains(iconPathToEdit))) ? false : true; // 如果 app 路徑與 icon 路徑相同 狀態設為 false


            string currentPageName = listBoxPages.SelectedItem?.ToString();
            if (currentPageName == null) return;

            AppPageConfig currentPageConfig = allPageConfigs.FirstOrDefault(p => p.PageName == currentPageName);

            if (currentPageConfig != null)
            {
                ToolConfig configToEdit = currentPageConfig.Apps.FirstOrDefault(app => app.Path == appPathToEdit);

                if (configToEdit != null)
                {
                    // 調用共用的 FormEditApp，傳入要編輯的 ToolConfig
                    using (FormItemConfig editForm = new FormItemConfig(configToEdit, iconindependent)) // 這裡傳入 configToEdit
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // editForm.ResultToolConfig 現在就是被修改過的 configToEdit (因為是引用)
                            // 所以不需要再額外做複製操作，直接保存即可
                            SaveConfigsToJson();

                            if (loadedAppPages.TryGetValue(currentPageName, out UC_AppPage currentDisplayPage))
                            {
                                currentDisplayPage.LoadApps(currentPageConfig.Apps);
                            }
                            MessageBox.Show("項目編輯成功！", "編輯完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        // UC_AppPage 傳來的刪除事件處理器
        private void AppDeleteHandler(object sender, UC_mytool.AppActionEventArgs e)
        {
            string appPathToDelete = e.AppPath;
            // 這裡會處理刪除邏輯
            DialogResult result = MessageBox.Show($"確定要刪除項目：\n{appPathToDelete} 嗎？", "確認刪除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // 1. 找到當前活躍頁面 (listBoxPages.SelectedItem 對應的頁面)
                string currentPageName = listBoxPages.SelectedItem.ToString();
                AppPageConfig currentPageConfig = allPageConfigs.FirstOrDefault(p => p.PageName == currentPageName);

                if (currentPageConfig != null)
                {
                    // 2. 從該頁面的 ToolConfig 列表中移除項目
                    ToolConfig itemToRemove = currentPageConfig.Apps.FirstOrDefault(app => app.Path == appPathToDelete);
                    if (itemToRemove != null)
                    {
                        currentPageConfig.Apps.Remove(itemToRemove);
                        // 3. 保存 JSON
                        SaveConfigsToJson();
                        // 4. 重新載入當前頁面以刷新 UI (重新載入 UC_AppPage 的內容)
                        // 找到當前顯示的 UC_AppPage 實例
                        if (loadedAppPages.TryGetValue(currentPageName, out UC_AppPage currentDisplayPage))
                        {
                            currentDisplayPage.LoadApps(currentPageConfig.Apps); // 重新載入數據
                        }
                    }
                }
                MessageBox.Show("項目已刪除。", "刪除成功");
            }
        }

        // UC_AppPage 處理內部拖動項目的事件
        private void AppOrderChangedHandler(object sender, EventArgs e)
        {
            // 檢查事件參數是否為正確的類型
            if (e is UC_AppPage.AppOrderChangedEventArgs args)
            {
                string currentPageName = listBoxPages.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(currentPageName))
                {
                    Console.WriteLine("AppOrderChanged: 無法獲取當前選中的頁面名稱。");
                    return;
                }

                AppPageConfig currentPageConfig = allPageConfigs.FirstOrDefault(p => p.PageName == currentPageName);

                if (currentPageConfig != null)
                {
                    // 找到被移動的 ToolConfig
                    // 注意：這裡使用 Path 作為唯一識別符，確保精確匹配
                    ToolConfig movedConfig = currentPageConfig.Apps.FirstOrDefault(app => app.Path == args.AppPath);

                    if (movedConfig != null)
                    {
                        // 1. 從原位置移除
                        currentPageConfig.Apps.Remove(movedConfig);

                        // 2. 確定新的插入索引
                        // args.NewIndex 是 UI 上 FlowLayoutPanel.Controls 的索引。
                        // 這可能需要調整以適應數據模型 Apps 列表的實際大小。
                        // 如果 UI 上的 newIndex 大於或等於當前 Apps 列表的數量，
                        // 則表示應該插入到列表的末尾。
                        int targetIndex = args.NewIndex;
                        if (targetIndex > currentPageConfig.Apps.Count)
                        {
                            targetIndex = currentPageConfig.Apps.Count;
                        }

                        // 3. 將 ToolConfig 插入到新位置
                        currentPageConfig.Apps.Insert(targetIndex, movedConfig);

                        // 4. 保存新的配置
                        SaveConfigsToJson(); // 這裡會保存到當前載入的 JSON 檔案

                        Console.WriteLine($"應用程式 '{movedConfig.Name}' 已在數據模型中從原位置移動到索引 {targetIndex}，並已保存。");
                    }
                    else
                    {
                        Console.WriteLine($"AppOrderChanged: 無法在 '{currentPageName}' 頁面中找到路徑為 '{args.AppPath}' 的應用程式。");
                    }
                }
                else
                {
                    Console.WriteLine($"AppOrderChanged: 無法在 allPageConfigs 中找到頁面 '{currentPageName}'。");
                }
            }
            else
            {
                Console.WriteLine("AppOrderChanged: 接收到非預期的事件參數類型。");
            }
        }

        /// <summary>
        /// 處理 ESC 鍵取消拖動
        /// </summary>
        private void FormM_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            if (_isDragging && e.EscapePressed)
            {
                e.Action = DragAction.Cancel;
                ResetDragState();
            }
        }

        /// <summary>
        /// ListBox 拖放進入事件
        /// </summary>
        private void ListBoxPages_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                _isDragging = true;
                _originalSelectedIndex = listBoxPages.SelectedIndex;
                _dragSourcePageIndex = listBoxPages.SelectedIndex;
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        /// <summary>
        /// ListBox 拖放懸停事件 - 高亮目標頁面
        /// </summary>
        private void ListBoxPages_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                Point clientPoint = listBoxPages.PointToClient(new Point(e.X, e.Y));
                int hoverIndex = listBoxPages.IndexFromPoint(clientPoint);

                if (hoverIndex >= 0 && hoverIndex < listBoxPages.Items.Count)
                {
                    listBoxPages.SelectedIndex = hoverIndex; // 高亮懸停的頁面
                    e.Effect = DragDropEffects.Move;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        /// <summary>
        /// ListBox 拖放放下事件 - 執行移動
        /// </summary>
        private void ListBoxPages_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(UC_mytool)))
            {
                UC_mytool draggedUC = e.Data.GetData(typeof(UC_mytool)) as UC_mytool;
                int targetPageIndex = listBoxPages.SelectedIndex;

                if (draggedUC != null && targetPageIndex >= 0 && targetPageIndex < allPageConfigs.Count)
                {
                    // 執行移動邏輯
                    MoveToolConfigToPage(draggedUC.ToolConfig, _dragSourcePageIndex, targetPageIndex);
                }

                ResetDragState();
            }
        }

        /// <summary>
        /// ListBox 拖放離開事件 - 取消操作
        /// </summary>
        private void ListBoxPages_DragLeave(object sender, EventArgs e)
        {
            ResetDragState();
        }

        /// <summary>
        /// 重置拖動狀態
        /// </summary>
        private void ResetDragState()
        {
            if (_originalSelectedIndex >= 0 && _originalSelectedIndex < listBoxPages.Items.Count)
            {
                listBoxPages.SelectedIndex = _originalSelectedIndex;
            }
            _isDragging = false;
            _originalSelectedIndex = -1;
            _dragSourcePageIndex = -1;
        }

        /// <summary>
        /// 將 ToolConfig 從來源頁面移動到目標頁面
        /// </summary>
        private void MoveToolConfigToPage(ToolConfig toolConfig, int fromPageIndex, int toPageIndex)
        {
            // 驗證索引有效性
            if (fromPageIndex < 0 || fromPageIndex >= allPageConfigs.Count ||
                toPageIndex < 0 || toPageIndex >= allPageConfigs.Count)
            {
                MessageBox.Show("頁面索引無效，無法移動。", "移動失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppPageConfig sourcePage = allPageConfigs[fromPageIndex];
            AppPageConfig targetPage = allPageConfigs[toPageIndex];

            // 1. 檢查來源頁面是否有重複的 Path（資料完整性檢查）
            var duplicatesInSource = sourcePage.Apps.Where(app => app.Path.Equals(toolConfig.Path, StringComparison.OrdinalIgnoreCase)).ToList();
            if (duplicatesInSource.Count > 1)
            {
                MessageBox.Show(
                    $"來源頁面 '{sourcePage.PageName}' 中存在多個相同路徑的項目：\n{toolConfig.Path}\n\n" +
                    "請先編輯 JSON 檔案修正重複項目後再進行移動。",
                    "移動失敗 - 資料重複",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 2. 從來源頁面找到要移動的項目
            ToolConfig itemToMove = sourcePage.Apps.FirstOrDefault(app => app.Path.Equals(toolConfig.Path, StringComparison.OrdinalIgnoreCase));

            if (itemToMove == null)
            {
                MessageBox.Show(
                    $"在來源頁面 '{sourcePage.PageName}' 找不到要移動的項目：\n{toolConfig.Path}",
                    "移動失敗",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 3. 如果是跨頁面移動，檢查目標頁面是否已存在相同 Path
            if (fromPageIndex != toPageIndex)
            {
                bool pathExistsInTarget = targetPage.Apps.Any(app => app.Path.Equals(toolConfig.Path, StringComparison.OrdinalIgnoreCase));
                if (pathExistsInTarget)
                {
                    MessageBox.Show(
                        $"目標頁面 '{targetPage.PageName}' 已存在相同路徑的項目：\n{toolConfig.Path}\n\n無法移動。",
                        "移動失敗 - 路徑重複",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            // 4. 執行移動：從來源移除，加到目標最後
            sourcePage.Apps.Remove(itemToMove);
            targetPage.Apps.Add(itemToMove);

            // 5. 儲存 JSON
            SaveConfigsToJson();

            // 6. 更新 UI
            if (fromPageIndex == toPageIndex)
            {
                // 同頁面移動，只需刷新一次
                RefreshPageUI(fromPageIndex);
            }
            else
            {
                // 跨頁面移動，刷新兩個頁面
                RefreshPageUI(fromPageIndex);
                RefreshPageUI(toPageIndex);
            }

            Console.WriteLine($"成功移動: '{itemToMove.Name}' 從 '{sourcePage.PageName}' 到 '{targetPage.PageName}'");
        }

        /// <summary>
        /// 重新整理指定頁面的 UI
        /// </summary>
        private void RefreshPageUI(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= allPageConfigs.Count) return;

            string pageName = allPageConfigs[pageIndex].PageName;

            if (loadedAppPages.TryGetValue(pageName, out UC_AppPage pageControl))
            {
                pageControl.LoadApps(allPageConfigs[pageIndex].Apps);
            }
        }

        // Debug 用

        private void FormM_DetectKey(object sender, KeyEventArgs e)
        {
            // 取得按下的鍵碼
            Keys pressedKey = e.KeyCode;

            // 取得修飾鍵 (Ctrl, Shift, Alt)
            Keys modifiers = e.Modifiers;

            // 判斷是否有修飾鍵
            if (modifiers != Keys.None)
            {
                Console.WriteLine($"按下組合鍵: {modifiers} + {pressedKey}");
            }
            else
            {
                Console.WriteLine($"按下單一鍵: {pressedKey}");
            }
        }

        private void FormM_DetectMouseButton(object sender, MouseEventArgs e)
        {
            // 取得按下的滑鼠鍵
            MouseButtons pressedButton = e.Button;

            Console.WriteLine($"滑鼠按下: {pressedButton}");

            // 你還可以獲取滑鼠的座標
            Console.WriteLine($"座標: X={e.X}, Y={e.Y}");

            // 你可以根據 e.Button 來判斷是哪個鍵
            if (e.Button == MouseButtons.XButton1)
            {
                Console.WriteLine("偵測到滑鼠側鍵 1 (XButton1)");
            }
            else if (e.Button == MouseButtons.XButton2)
            {
                Console.WriteLine("偵測到滑鼠側鍵 2 (XButton2)");
            }
            else if (e.Button == MouseButtons.Left)
            {
                Console.WriteLine("偵測到滑鼠左鍵");
            }
            else if (e.Button == MouseButtons.Right)
            {
                Console.WriteLine("偵測到滑鼠右鍵");
            }
            // ... 其他滑鼠按鈕如 Middle (中鍵)
        }

        private void TSMI_Setting_Click(object sender, EventArgs e)
        {
            // 顯示專案選擇器
            using (FormConfigSelector selector = new FormConfigSelector())
            {
                if (selector.ShowDialog() == DialogResult.OK)
                {
                    SwitchToConfig(selector.SelectedJsonPath);
                }
            }
        }

        private void ReloadConfig_Click(object sender, EventArgs e)
        {
            LoadAndSetupPages();
        }

        private void TopMostSwitch_Click(object sender, EventArgs e)
        {
            TopMost = !TopMost;
            TopMostStatus = TopMost; // 更新靜態變數以記錄當前狀態

            string temp = TopMostSwitch.Text;
            TopMostSwitch.Text = TopMostSwitch.Tag.ToString();
            TopMostSwitch.Tag = temp;
        }
    }

    public class ToolConfig
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        
    }

    public class AppPageConfig
    {
        public string PageName { get; set; }
        public List<ToolConfig> Apps { get; set; } = new List<ToolConfig>();

        public bool BackgroundEnabled { get; set; } = false;
        public string BackgroundImagePath { get; set; } = "";

        public string BackgroundImageLayout { get; set; } = "Zoom";
    }
}
