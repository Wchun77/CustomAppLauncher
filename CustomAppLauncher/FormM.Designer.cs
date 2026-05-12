namespace CustomAppLauncher
{
    partial class FormM
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pageContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleltePageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTop = new System.Windows.Forms.Panel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.TSMI_Setting = new System.Windows.Forms.ToolStripMenuItem();
            this.頁面ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AdjustTheOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.ReloadConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPageDown = new System.Windows.Forms.Button();
            this.btnPageUp = new System.Windows.Forms.Button();
            this.btnAddApp = new System.Windows.Forms.Button();
            this.listBoxPages = new System.Windows.Forms.ListBox();
            this.mainContentPanel = new System.Windows.Forms.Panel();
            this.TopMostSwitch = new System.Windows.Forms.ToolStripMenuItem();
            this.pageContextMenu.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageContextMenu
            // 
            this.pageContextMenu.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.pageContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addPageToolStripMenuItem,
            this.editPageToolStripMenuItem,
            this.deleltePageToolStripMenuItem});
            this.pageContextMenu.Name = "pageContextMenu";
            this.pageContextMenu.Size = new System.Drawing.Size(123, 70);
            // 
            // addPageToolStripMenuItem
            // 
            this.addPageToolStripMenuItem.Name = "addPageToolStripMenuItem";
            this.addPageToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.addPageToolStripMenuItem.Text = "新增頁面";
            // 
            // editPageToolStripMenuItem
            // 
            this.editPageToolStripMenuItem.Name = "editPageToolStripMenuItem";
            this.editPageToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.editPageToolStripMenuItem.Text = "編輯頁面";
            // 
            // deleltePageToolStripMenuItem
            // 
            this.deleltePageToolStripMenuItem.Name = "deleltePageToolStripMenuItem";
            this.deleltePageToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.deleltePageToolStripMenuItem.Text = "刪除頁面";
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.menuStrip);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(613, 27);
            this.panelTop.TabIndex = 10;
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMI_Setting,
            this.頁面ToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(613, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // TSMI_Setting
            // 
            this.TSMI_Setting.Name = "TSMI_Setting";
            this.TSMI_Setting.Size = new System.Drawing.Size(43, 20);
            this.TSMI_Setting.Text = "設定";
            this.TSMI_Setting.Click += new System.EventHandler(this.TSMI_Setting_Click);
            // 
            // 頁面ToolStripMenuItem
            // 
            this.頁面ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AdjustTheOrder,
            this.ReloadConfig,
            this.TopMostSwitch});
            this.頁面ToolStripMenuItem.Name = "頁面ToolStripMenuItem";
            this.頁面ToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.頁面ToolStripMenuItem.Text = "頁面";
            // 
            // AdjustTheOrder
            // 
            this.AdjustTheOrder.Name = "AdjustTheOrder";
            this.AdjustTheOrder.Size = new System.Drawing.Size(180, 22);
            this.AdjustTheOrder.Text = "調整順序";
            this.AdjustTheOrder.Click += new System.EventHandler(this.AdjustTheOrder_Click);
            // 
            // ReloadConfig
            // 
            this.ReloadConfig.Name = "ReloadConfig";
            this.ReloadConfig.Size = new System.Drawing.Size(180, 22);
            this.ReloadConfig.Text = "重新載入";
            this.ReloadConfig.Click += new System.EventHandler(this.ReloadConfig_Click);
            // 
            // btnPageDown
            // 
            this.btnPageDown.Location = new System.Drawing.Point(578, 343);
            this.btnPageDown.Name = "btnPageDown";
            this.btnPageDown.Size = new System.Drawing.Size(32, 23);
            this.btnPageDown.TabIndex = 17;
            this.btnPageDown.Text = " ↓";
            this.btnPageDown.UseVisualStyleBackColor = true;
            this.btnPageDown.Click += new System.EventHandler(this.BtnPageDown_Click);
            // 
            // btnPageUp
            // 
            this.btnPageUp.Location = new System.Drawing.Point(578, 320);
            this.btnPageUp.Name = "btnPageUp";
            this.btnPageUp.Size = new System.Drawing.Size(32, 23);
            this.btnPageUp.TabIndex = 16;
            this.btnPageUp.Text = " ↑";
            this.btnPageUp.UseVisualStyleBackColor = true;
            this.btnPageUp.Click += new System.EventHandler(this.BtnPageUp_Click);
            // 
            // btnAddApp
            // 
            this.btnAddApp.AutoSize = true;
            this.btnAddApp.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnAddApp.Location = new System.Drawing.Point(447, 367);
            this.btnAddApp.Name = "btnAddApp";
            this.btnAddApp.Size = new System.Drawing.Size(163, 26);
            this.btnAddApp.TabIndex = 13;
            this.btnAddApp.Text = "新增項目";
            this.btnAddApp.UseVisualStyleBackColor = true;
            this.btnAddApp.Click += new System.EventHandler(this.BtnAddApp_Click);
            // 
            // listBoxPages
            // 
            this.listBoxPages.AllowDrop = true;
            this.listBoxPages.ContextMenuStrip = this.pageContextMenu;
            this.listBoxPages.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listBoxPages.FormattingEnabled = true;
            this.listBoxPages.ItemHeight = 16;
            this.listBoxPages.Location = new System.Drawing.Point(447, 26);
            this.listBoxPages.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.listBoxPages.Name = "listBoxPages";
            this.listBoxPages.Size = new System.Drawing.Size(130, 340);
            this.listBoxPages.TabIndex = 12;
            this.listBoxPages.DragDrop += new System.Windows.Forms.DragEventHandler(this.ListBoxPages_DragDrop);
            this.listBoxPages.DragEnter += new System.Windows.Forms.DragEventHandler(this.ListBoxPages_DragEnter);
            this.listBoxPages.DragOver += new System.Windows.Forms.DragEventHandler(this.ListBoxPages_DragOver);
            this.listBoxPages.DragLeave += new System.EventHandler(this.ListBoxPages_DragLeave);
            this.listBoxPages.QueryContinueDrag += new System.Windows.Forms.QueryContinueDragEventHandler(this.FormM_QueryContinueDrag);
            // 
            // mainContentPanel
            // 
            this.mainContentPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainContentPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.mainContentPanel.Location = new System.Drawing.Point(0, 27);
            this.mainContentPanel.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.mainContentPanel.Name = "mainContentPanel";
            this.mainContentPanel.Size = new System.Drawing.Size(445, 368);
            this.mainContentPanel.TabIndex = 11;
            // 
            // TopMostSwitch
            // 
            this.TopMostSwitch.Name = "TopMostSwitch";
            this.TopMostSwitch.Size = new System.Drawing.Size(180, 22);
            this.TopMostSwitch.Tag = "取消最上層";
            this.TopMostSwitch.Text = "最上層顯示";
            this.TopMostSwitch.Click += new System.EventHandler(this.TopMostSwitch_Click);
            // 
            // FormM
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(613, 395);
            this.Controls.Add(this.btnPageDown);
            this.Controls.Add(this.btnPageUp);
            this.Controls.Add(this.btnAddApp);
            this.Controls.Add(this.listBoxPages);
            this.Controls.Add(this.mainContentPanel);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Custom App Launcher";
            this.Load += new System.EventHandler(this.FormM_Load);
            this.pageContextMenu.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip pageContextMenu;
        private System.Windows.Forms.ToolStripMenuItem addPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleltePageToolStripMenuItem;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem TSMI_Setting;
        private System.Windows.Forms.Button btnPageDown;
        private System.Windows.Forms.Button btnPageUp;
        private System.Windows.Forms.Button btnAddApp;
        private System.Windows.Forms.ListBox listBoxPages;
        private System.Windows.Forms.Panel mainContentPanel;
        private System.Windows.Forms.ToolStripMenuItem 頁面ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AdjustTheOrder;
        private System.Windows.Forms.ToolStripMenuItem ReloadConfig;
        private System.Windows.Forms.ToolStripMenuItem TopMostSwitch;
    }
}

