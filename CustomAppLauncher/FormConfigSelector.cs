using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace CustomAppLauncher
{
    public partial class FormConfigSelector : Form
    {
        public string SelectedJsonPath { get; private set; }

        private string configFolderPath;
        private List<string> allJsonFiles;
        private List<string> filteredJsonFiles;

        public FormConfigSelector()
        {
            InitializeComponent();

            configFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");

            // 綁定事件
            this.Load += FormConfigSelector_Load;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            listBoxConfigs.DoubleClick += ListBoxConfigs_DoubleClick;

            // 按鈕事件
            btnOpen.Click += BtnOpen_Click;
            btnCancel.Click += BtnCancel_Click;

            // 右鍵選單事件
            menuNew.Click += MenuNew_Click;
            menuCopy.Click += MenuCopy_Click;
            menuRename.Click += MenuRename_Click;
            menuDelete.Click += MenuDelete_Click;
            menuShowInExplorer.Click += MenuShowInExplorer_Click;
        }

        private void FormConfigSelector_Load(object sender, EventArgs e)
        {
            LoadConfigs();
        }

        /// <summary>
        /// 載入 config 資料夾中的所有 JSON 檔案
        /// </summary>
        private void LoadConfigs()
        {
            allJsonFiles = new List<string>();
            listBoxConfigs.Items.Clear();

            if (!Directory.Exists(configFolderPath))
            {
                Directory.CreateDirectory(configFolderPath);
                MessageBox.Show($"config 資料夾不存在，已自動建立：\n{configFolderPath}",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string[] jsonFiles = Directory.GetFiles(configFolderPath, "*.json", SearchOption.TopDirectoryOnly);
                allJsonFiles.AddRange(jsonFiles);

                if (allJsonFiles.Count == 0)
                {
                    MessageBox.Show("config 資料夾中沒有找到任何配置檔。",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                filteredJsonFiles = new List<string>(allJsonFiles);
                UpdateListBox();

                if (listBoxConfigs.Items.Count > 0)
                {
                    listBoxConfigs.SelectedIndex = 0;
                }

                Console.WriteLine($"已載入 {allJsonFiles.Count} 個配置檔");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"載入配置列表失敗：\n{ex.Message}",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 更新 ListBox 顯示
        /// </summary>
        private void UpdateListBox()
        {
            listBoxConfigs.Items.Clear();

            foreach (string filePath in filteredJsonFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                listBoxConfigs.Items.Add(fileName);
            }
        }

        /// <summary>
        /// 即時搜尋
        /// </summary>
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                filteredJsonFiles = new List<string>(allJsonFiles);
            }
            else
            {
                filteredJsonFiles = allJsonFiles
                    .Where(path => Path.GetFileName(path).ToLower().Contains(searchText))
                    .ToList();
            }

            UpdateListBox();

            if (listBoxConfigs.Items.Count > 0)
            {
                listBoxConfigs.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// 雙擊開啟配置
        /// </summary>
        private void ListBoxConfigs_DoubleClick(object sender, EventArgs e)
        {
            OpenSelectedConfig();
        }

        /// <summary>
        /// 取得選中配置的完整路徑
        /// </summary>
        private string GetSelectedConfigPath()
        {
            if (listBoxConfigs.SelectedIndex < 0) return null;

            string selectedDisplayName = listBoxConfigs.SelectedItem.ToString();
            string selectedFileName = selectedDisplayName + ".json";
            return filteredJsonFiles.FirstOrDefault(path => Path.GetFileName(path) == selectedFileName);
        }

        #region 按鈕事件

        /// <summary>
        /// 開啟配置
        /// </summary>
        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenSelectedConfig();
        }

        /// <summary>
        /// 取消
        /// </summary>
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region 右鍵選單事件

        /// <summary>
        /// 右鍵選單：新增
        /// </summary>
        private void MenuNew_Click(object sender, EventArgs e)
        {
            using (FormConfigNameInput inputForm = new FormConfigNameInput("new_config", checkDuplicate: true))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string configName = inputForm.ConfigName;
                    string newFilePath = Path.Combine(configFolderPath, configName);

                    try
                    {
                        if (!Directory.Exists(configFolderPath))
                        {
                            Directory.CreateDirectory(configFolderPath);
                        }

                        // 創建預設配置
                        var defaultConfig = new List<AppPageConfig>
                        {
                            new AppPageConfig
                            {
                                PageName = "常用工具",
                                Apps = new List<ToolConfig>(),
                                BackgroundEnabled = false,
                                BackgroundImagePath = "",
                                BackgroundImageLayout = "Zoom"
                            }
                        };

                        string jsonString = JsonConvert.SerializeObject(defaultConfig, Formatting.Indented);
                        File.WriteAllText(newFilePath, jsonString);

                        MessageBox.Show($"已成功創建新配置：\n{configName}",
                            "新增成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 重新載入列表
                        LoadConfigs();

                        // 選中新建的配置
                        string displayName = Path.GetFileNameWithoutExtension(configName);
                        int index = listBoxConfigs.Items.IndexOf(displayName);
                        if (index >= 0)
                        {
                            listBoxConfigs.SelectedIndex = index;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"新建配置失敗：\n{ex.Message}",
                            "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// 右鍵選單：複製
        /// </summary>
        private void MenuCopy_Click(object sender, EventArgs e)
        {
            string sourcePath = GetSelectedConfigPath();
            if (string.IsNullOrEmpty(sourcePath))
            {
                MessageBox.Show("請先選擇一個配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sourceName = Path.GetFileNameWithoutExtension(sourcePath);
            string defaultNewName = sourceName + "_copy";

            using (FormConfigNameInput inputForm = new FormConfigNameInput(defaultNewName, checkDuplicate: true))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string newName = inputForm.ConfigName;
                    string newPath = Path.Combine(configFolderPath, newName);

                    try
                    {
                        File.Copy(sourcePath, newPath, overwrite: true);
                        MessageBox.Show($"配置已複製為：\n{newName}",
                            "複製成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadConfigs();

                        // 選中新複製的配置
                        string displayName = Path.GetFileNameWithoutExtension(newName);
                        int index = listBoxConfigs.Items.IndexOf(displayName);
                        if (index >= 0)
                        {
                            listBoxConfigs.SelectedIndex = index;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"複製配置失敗：\n{ex.Message}",
                            "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// 右鍵選單：重新命名
        /// </summary>
        private void MenuRename_Click(object sender, EventArgs e)
        {
            string oldPath = GetSelectedConfigPath();
            if (string.IsNullOrEmpty(oldPath))
            {
                MessageBox.Show("請先選擇一個配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string oldName = Path.GetFileNameWithoutExtension(oldPath);
            string oldFileName = Path.GetFileName(oldPath);  // 完整檔名（含 .json）

            // 傳入原始檔名
            using (FormConfigNameInput inputForm = new FormConfigNameInput(oldName, checkDuplicate: true, originalFileName: oldFileName))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string newName = inputForm.ConfigName;
                    string newPath = Path.Combine(configFolderPath, newName);

                    try
                    {
                        // 檢查是否只是大小寫改變
                        bool isOnlyCaseChange = oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase) &&
                                               !oldPath.Equals(newPath, StringComparison.Ordinal);

                        if (isOnlyCaseChange)
                        {
                            // 使用臨時檔案改變大小寫
                            string tempPath = oldPath + ".temp";
                            File.Move(oldPath, tempPath);
                            File.Move(tempPath, newPath);
                        }
                        else
                        {
                            // 一般重新命名
                            if (File.Exists(newPath) && inputForm.IsOverwrite)
                            {
                                File.Delete(newPath);
                            }
                            File.Move(oldPath, newPath);
                        }

                        MessageBox.Show($"配置已重新命名為：\n{newName}",
                            "重新命名成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadConfigs();

                        // 選中重新命名後的配置
                        string displayName = Path.GetFileNameWithoutExtension(newName);
                        int index = listBoxConfigs.Items.IndexOf(displayName);
                        if (index >= 0)
                        {
                            listBoxConfigs.SelectedIndex = index;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"重新命名失敗：\n{ex.Message}",
                            "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// 右鍵選單：刪除
        /// </summary>
        private void MenuDelete_Click(object sender, EventArgs e)
        {
            string filePath = GetSelectedConfigPath();
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("請先選擇一個配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = Path.GetFileNameWithoutExtension(filePath);

            DialogResult result = MessageBox.Show(
                $"確定要刪除配置「{fileName}」嗎？\n此操作無法復原。",
                "確認刪除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    File.Delete(filePath);
                    MessageBox.Show($"配置「{fileName}」已刪除。",
                        "刪除成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadConfigs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"刪除配置失敗：\n{ex.Message}",
                        "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 右鍵選單：在檔案總管中開啟
        /// </summary>
        private void MenuShowInExplorer_Click(object sender, EventArgs e)
        {
            string filePath = GetSelectedConfigPath();
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("請先選擇一個配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start("explorer.exe", $"/select,\"{filePath}\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"開啟檔案總管失敗：\n{ex.Message}",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 核心功能

        /// <summary>
        /// 開啟選中的配置
        /// </summary>
        private void OpenSelectedConfig()
        {
            if (listBoxConfigs.SelectedIndex < 0)
            {
                MessageBox.Show("請先選擇一個配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectedJsonPath = GetSelectedConfigPath();

            if (string.IsNullOrEmpty(SelectedJsonPath) || !File.Exists(SelectedJsonPath))
            {
                MessageBox.Show("選中的配置檔案不存在。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        #endregion
    }
}