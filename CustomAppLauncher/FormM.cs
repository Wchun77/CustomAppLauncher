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

        public FormM()
        {
            InitializeComponent();
            Icon = Resources.file;
        }

        private void FormM_Load(object sender, EventArgs e)
        {
            listBoxPages.SelectionMode = SelectionMode.One;
            listBoxPages.SelectedIndexChanged += new EventHandler(this.listBoxPages_SelectedIndexChanged);
            listBoxPages.MouseDown += ListBoxPages_MouseDown;

            addPageToolStripMenuItem.Click += AddPageToolStripMenuItem_Click;
            editPageToolStripMenuItem.Click += EditPageToolStripMenuItem_Click;
            deleltePageToolStripMenuItem.Click += DeletePageToolStripMenuItem_Click;

            Addjson.Click += AddJson_click;
            loadjson.Click += LoadJson_Click;
            SavejsonAs.Click += SaveJsonAs_click;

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

        private void LoadAndSetupPages()
        {
            string pathFromSettings = Settings.Default.LastLoadedJsonPath;
            string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tools.json");

            // 確定這次 LoadAndSetupPages 應該嘗試載入哪個檔案
            if (string.IsNullOrWhiteSpace(pathFromSettings) || !Path.IsPathRooted(pathFromSettings))
            {
                // 如果設定中沒有有效路徑，則使用預設路徑
                currentJsonFilePath = defaultPath;
            }
            else
            {
                // 如果設定中有有效路徑，則使用該路徑
                currentJsonFilePath = pathFromSettings;
            }


            Console.WriteLine($"嘗試載入配置檔：{currentJsonFilePath}");

            // 載入配置檔案的邏輯
            try
            {
                if (File.Exists(currentJsonFilePath))
                {
                    string jsonString = File.ReadAllText(currentJsonFilePath);
                    allPageConfigs = JsonConvert.DeserializeObject<List<AppPageConfig>>(jsonString);
                    Console.WriteLine($"成功載入配置檔：{currentJsonFilePath}");
                }
                else // 檔案不存在
                {
                    // 詢問使用者是否選擇其他設定檔
                    DialogResult selectJsonResult = MessageBox.Show($"指定的設定檔不存在：\n{currentJsonFilePath}\n是否選擇其他設定檔？", "檔案不存在", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (selectJsonResult == DialogResult.Yes)
                    {
                        // 呼叫 SelectJsonFile 函數，讓使用者選擇檔案並保存到設定
                        var (dialogResult, selectedPath) = SelectJsonFile(); // 使用你現有的 SelectJsonFile 名稱
                        if (dialogResult == DialogResult.OK && !string.IsNullOrWhiteSpace(selectedPath))
                        {
                            LoadAndSetupPages(); // 遞迴呼叫以載入新選擇的檔案
                            return; // 結束當前這次呼叫，等待新的 LoadAndSetupPages 完成
                        }
                        else
                        {
                            InitializeDefaultConfigAndPath("提示", "未選擇其他設定檔，將載入或建立新的預設設定檔。");
                        }
                    }
                    else // 用戶選擇 No (不選擇其他設定檔)
                    {
                        InitializeDefaultConfigAndPath("建立新檔", "將建立新的預設設定檔。");
                    }
                }
            }
            catch (Exception ex)
            {
                InitializeDefaultConfigAndPath("載入錯誤", $"載入設定檔失敗：{ex.Message}\n將載入或建立新的預設設定檔。");
            }

            // 如果 allPageConfigs 仍然為空或為 null
            if (allPageConfigs == null || !allPageConfigs.Any())
            {
                InitializeDefaultConfigAndPath("錯誤", "無法創建配置，已載入預設配置。"); // 這裡的訊息可能要再斟酌
            }

            // 清空舊的頁面控制項，準備載入新的
            DisposeAllAppPages(); // 使用統一的清理方法

            // 為每個頁面配置創建並載入 UC_AppPage 控制項
            foreach (var pageConfig in allPageConfigs)
            {
                UC_AppPage appPageControl = new UC_AppPage();
                appPageControl.Dock = DockStyle.Fill;
                appPageControl.LoadApps(pageConfig.Apps); // 載入頁面內的應用程式

                appPageControl.AppAddedFromDragDrop += AppAddedFromDragDrop;
                appPageControl.AppEditRequested     += AppEditHandler;
                appPageControl.AppDeleteRequested   += AppDeleteHandler;
                appPageControl.AppOrderChanged      += AppOrderChangedHandler; // 綁定應用程式排序事件

                if (!loadedAppPages.ContainsKey(pageConfig.PageName))
                {
                    loadedAppPages.Add(pageConfig.PageName, appPageControl);
                }
                else
                {
                    Console.WriteLine($"警告: 存在重複的頁面名稱 '{pageConfig.PageName}'。將只載入第一個。");
                }
            }

            UpdatePageListUI(); // 刷新 ListBox 顯示的頁面列表

            // 預設選中第一頁
            if (listBoxPages.Items.Count > 0)
            {
                if (listBoxPages.SelectedIndex == -1 || !listBoxPages.Items.Contains(listBoxPages.SelectedItem?.ToString()))
                {
                    listBoxPages.SelectedIndex = 0;
                }
            }
        }

        private List<AppPageConfig> CreateDefaultConfig()
        {
            return new List<AppPageConfig>
            {
                new AppPageConfig { PageName = "常用工具", Apps = new List<ToolConfig>() }
            };
        }

        #region listboxPages 相關

        private void listBoxPages_SelectedIndexChanged(object sender, EventArgs e)
        {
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
            // 彈出一個對話框讓使用者輸入新頁面名稱
            string newPageName = PromptForPageName("新增頁面", "請輸入新頁面的名稱：", "");

            if (!string.IsNullOrWhiteSpace(newPageName))
            {
                // 檢查頁面名稱是否重複
                if (allPageConfigs.Any(p => p.PageName.Equals(newPageName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show($"頁面名稱 '{newPageName}' 已存在，請使用不同的名稱。", "新增頁面失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. 創建新的 AppPageConfig
                AppPageConfig newPageConfig = new AppPageConfig { PageName = newPageName, Apps = new List<ToolConfig>() };

                // 2. 將新的配置添加到 allPageConfigs 列表中
                allPageConfigs.Add(newPageConfig);

                // 3. 保存配置到 JSON 檔案
                SaveConfigsToJson(); // 確保已保存

                // 4. 更新 UI (ListBox)
                UpdatePageListUI();

                // --- 關鍵修正點：確保新創建的 UC_AppPage 被正確添加和管理 ---
                // 5. 創建並載入對應的 UC_AppPage 控制項
                UC_AppPage newAppPageControl = new UC_AppPage();
                newAppPageControl.Dock = DockStyle.Fill;
                newAppPageControl.LoadApps(newPageConfig.Apps); // 新頁面目前沒有應用程式

                // 綁定事件：這很重要，確保新頁面的應用程式能被編輯、刪除和排序
                newAppPageControl.AppAddedFromDragDrop += AppAddedFromDragDrop;
                newAppPageControl.AppEditRequested += AppEditHandler;
                newAppPageControl.AppDeleteRequested += AppDeleteHandler;
                newAppPageControl.AppOrderChanged += AppOrderChangedHandler;


                // 6. 將新的 UC_AppPage 控制項添加到 loadedAppPages 字典
                // 這是為了讓 FormM 能夠在之後通過頁面名稱快速找到並管理這個 UC_AppPage
                if (!loadedAppPages.ContainsKey(newPageConfig.PageName))
                {
                    loadedAppPages.Add(newPageConfig.PageName, newAppPageControl);
                }
                else
                {
                    // 理論上不會走到這裡，因為前面檢查了頁面名稱重複
                    Console.WriteLine($"警告: 在新增頁面時，loadedAppPages 字典已包含 '{newPageConfig.PageName}'。");
                }


                // 7. 將新的 UC_AppPage 控制項添加到 panelMain.Controls
                // 這是為了讓 WinForms 渲染引擎知道這個控制項的存在。
                // 注意：它應該是隱藏的，直到被選中才顯示。
                // panelMain.Controls.Add(newAppPageControl);
                // newAppPageControl.Hide(); // 預設隱藏

                // 通常，當你通過 listBoxPages.SelectedItem = newPageName;
                // 它會觸發 listBoxPages_SelectedIndexChanged 事件，
                // 而該事件會負責將正確的 UC_AppPage 添加到 panelMain 並顯示。
                // 所以，直接添加到 panelMain.Controls 並設置 Hide() 在這裡不是最優解，
                // 最佳解是確保 listBoxPages_SelectedIndexChanged 能正確處理新頁面。

                // 8. 選中新添加的頁面，這將觸發 listBoxPages_SelectedIndexChanged
                // 這個事件應該會將 newAppPageControl 從 loadedAppPages 字典中取出並顯示在 panelMain 上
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
            // 彈出對話框讓使用者輸入新名稱，預設為舊名稱
            string newPageName = PromptForPageName("編輯頁面", "請輸入頁面的新名稱：", oldPageName);

            if (!string.IsNullOrWhiteSpace(newPageName) && newPageName != oldPageName)
            {
                // 檢查新頁面名稱是否重複 (如果改變了名稱)
                if (allPageConfigs.Any(p => p.PageName.Equals(newPageName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show($"頁面名稱 '{newPageName}' 已存在，請使用不同的名稱。", "編輯頁面失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 找到要編輯的頁面配置
                AppPageConfig pageToEdit = allPageConfigs.FirstOrDefault(p => p.PageName == oldPageName);
                if (pageToEdit != null)
                {
                    pageToEdit.PageName = newPageName; // 更新頁面名稱

                    // 更新 loadedAppPages 的鍵 (因為頁面名稱是鍵)
                    if (loadedAppPages.TryGetValue(oldPageName, out UC_AppPage oldAppPageControl))
                    {
                        loadedAppPages.Remove(oldPageName);
                        loadedAppPages.Add(newPageName, oldAppPageControl); // 用新名稱重新添加
                    }

                    UpdatePageListUI(); // 更新 ListBox
                    SaveConfigsToJson(); // 保存配置

                    // 重新選中編輯後的頁面
                    listBoxPages.SelectedItem = newPageName;
                    MessageBox.Show($"頁面 '{oldPageName}' 已成功重新命名為 '{newPageName}'。", "編輯頁面", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private string PromptForPageName(string title, string prompt, string defaultValue)
        {
            using (FormPageNameInput inputForm = string.IsNullOrEmpty(defaultValue) ? new FormPageNameInput() : new FormPageNameInput(defaultValue))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    return inputForm.PageName; // 獲取使用者輸入的頁面名稱
                }
                return null; // 用戶點擊取消或關閉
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
        
        private void BtnReload_Click(object sender, EventArgs e)
        {
            LoadAndSetupPages();
        }

        private void BtnTopMostSwitch_Click(object sender, EventArgs e)
        {
            TopMost = !TopMost;
            TopMostStatus = TopMost; // 更新靜態變數以記錄當前狀態

            string temp = btnTopMostSwitch.Text;
            btnTopMostSwitch.Text = btnTopMostSwitch.Tag.ToString();
            btnTopMostSwitch.Tag = temp;
        }

        #region json 相關
        private void AddJson_click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                saveFileDialog.Title = "新增設定檔為...";
                saveFileDialog.DefaultExt = "json"; // 預設副檔名
                saveFileDialog.AddExtension = true; // 如果用戶沒輸入副檔名，自動添加
                saveFileDialog.FileName = "new_tools.json"; // 提供一個預設的檔案名稱

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string newFilePath = saveFileDialog.FileName;
                    try
                    {
                        // 創建一個新的預設配置
                        allPageConfigs = CreateDefaultConfig(); // 這裡不需要額外呼叫 InitializeDefaultConfigAndPath

                        // 將這個新的預設配置保存到使用者指定的新路徑
                        SaveConfigsToJson(newFilePath);

                        // 更新 Settings.Default.LastLoadedJsonPath 為新路徑
                        Settings.Default.LastLoadedJsonPath = newFilePath;
                        Settings.Default.Save();

                        MessageBox.Show($"已成功創建並載入新的設定檔：\n{newFilePath}", "新增成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 重新載入介面以顯示這個新的空配置
                        LoadAndSetupPages();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"新增設定檔失敗：{ex.Message}", "新增錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadJson_Click(object sender, EventArgs e)
        {
            var (dialogResult, selectedPath) = SelectJsonFile(); // 呼叫你現有的 SelectJsonFile 函數
            if (dialogResult == DialogResult.OK)
            {
                // 成功選擇了新檔案，觸發重新載入
                LoadAndSetupPages();
            }
        }

        private void SaveJsonAs_click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                saveFileDialog.Title = "另存設定檔為...";
                saveFileDialog.DefaultExt = "json"; // 預設副檔名
                saveFileDialog.AddExtension = true; // 如果用戶沒輸入副檔名，自動添加

                // 建議初始檔案名為當前使用的檔案名，或者一個預設名稱
                if (!string.IsNullOrWhiteSpace(currentJsonFilePath))
                {
                    saveFileDialog.FileName = Path.GetFileName(currentJsonFilePath);
                }
                else
                {
                    saveFileDialog.FileName = "tools.json"; // 如果當前沒有載入任何文件，提供預設名稱
                }

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string newFilePath = saveFileDialog.FileName;
                    try
                    {
                        // 使用 SaveConfigsToJson 方法，並傳入新的路徑
                        SaveConfigsToJson(newFilePath);

                        // 另存成功後，詢問用戶是否要立即載入這個新的檔案
                        DialogResult loadNewFile = MessageBox.Show(
                            $"設定檔已成功另存為：\n{newFilePath}\n是否立即載入此設定檔？",
                            "另存成功",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (loadNewFile == DialogResult.Yes)
                        {
                            // 更新 Settings.Default.LastLoadedJsonPath 為新路徑
                            Settings.Default.LastLoadedJsonPath = newFilePath;
                            Settings.Default.Save();
                            // 重新載入介面以顯示新檔案的內容
                            LoadAndSetupPages();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"另存設定檔失敗：{ex.Message}", "另存錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void InitializeDefaultConfigAndPath(string messageTitle, string messageText)
        {
            allPageConfigs = CreateDefaultConfig(); // 創建預設配置
            string currentJsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tools.json"); // 回歸預設路徑
            Settings.Default.LastLoadedJsonPath = currentJsonFilePath; // 保存預設路徑
            Settings.Default.Save();
            SaveConfigsToJson(currentJsonFilePath); // 確保預設配置被保存

            MessageBox.Show(messageText, messageTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 返回是否選擇設定檔 設定檔路徑
        private (DialogResult, string) SelectJsonFile()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                openFileDialog.Title = "選擇設定檔 (.json)";
                openFileDialog.CheckFileExists = true;
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;

                    // 將選中的路徑保存到應用程式設定中
                    Settings.Default.LastLoadedJsonPath = selectedFilePath;
                    Settings.Default.Save(); // 儲存設定到 user.config

                    // 不再在此處載入，而是讓呼叫者負責
                    MessageBox.Show($"已將 '{selectedFilePath}' 設為新的預設設定檔。\n請等待介面重新載入。", "設定檔已選定", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return (DialogResult.OK, selectedFilePath);
                }
            }
            return (DialogResult.Cancel, null); // 用戶取消選擇
        }

        private void SaveConfigsToJson(string filePath = null)
        {
            try
            {
                string jsonFilePath;
                if (filePath == null)
                {
                    // 如果沒有指定路徑，則使用 Settings.Default.LastLoadedJsonPath
                    jsonFilePath = Settings.Default.LastLoadedJsonPath;
                    if (string.IsNullOrWhiteSpace(jsonFilePath))
                    {
                        // 如果 Settings 中也沒有，則回退到預設的 tools.json
                        jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tools.json");
                    }
                    else if (!Path.IsPathRooted(jsonFilePath)) // 處理相對路徑
                    {
                        jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, jsonFilePath);
                    }
                }
                else
                {
                    jsonFilePath = filePath; // 使用傳入的特定路徑
                }

                // 確保目錄存在
                string directory = Path.GetDirectoryName(jsonFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string jsonString = JsonConvert.SerializeObject(allPageConfigs, Formatting.Indented);
                File.WriteAllText(jsonFilePath, jsonString);
                Console.WriteLine($"配置已保存到：{jsonFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存設定檔失敗：{ex.Message}", "保存錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
