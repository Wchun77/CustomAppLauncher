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
            this.設定ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Addjson = new System.Windows.Forms.ToolStripMenuItem();
            this.loadjson = new System.Windows.Forms.ToolStripMenuItem();
            this.SavejsonAs = new System.Windows.Forms.ToolStripMenuItem();
            this.頁面ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AdjustTheOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPageDown = new System.Windows.Forms.Button();
            this.btnPageUp = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAddApp = new System.Windows.Forms.Button();
            this.listBoxPages = new System.Windows.Forms.ListBox();
            this.mainContentPanel = new System.Windows.Forms.Panel();
            this.btnTopMostSwitch = new System.Windows.Forms.Button();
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
            this.設定ToolStripMenuItem,
            this.頁面ToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(613, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // 設定ToolStripMenuItem
            // 
            this.設定ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Addjson,
            this.loadjson,
            this.SavejsonAs});
            this.設定ToolStripMenuItem.Name = "設定ToolStripMenuItem";
            this.設定ToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.設定ToolStripMenuItem.Text = "設定";
            // 
            // Addjson
            // 
            this.Addjson.Name = "Addjson";
            this.Addjson.Size = new System.Drawing.Size(180, 22);
            this.Addjson.Text = "新增";
            // 
            // loadjson
            // 
            this.loadjson.ForeColor = System.Drawing.SystemColors.ControlText;
            this.loadjson.Name = "loadjson";
            this.loadjson.Size = new System.Drawing.Size(180, 22);
            this.loadjson.Text = "載入";
            // 
            // SavejsonAs
            // 
            this.SavejsonAs.Name = "SavejsonAs";
            this.SavejsonAs.Size = new System.Drawing.Size(180, 22);
            this.SavejsonAs.Text = "另存";
            // 
            // 頁面ToolStripMenuItem
            // 
            this.頁面ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AdjustTheOrder});
            this.頁面ToolStripMenuItem.Name = "頁面ToolStripMenuItem";
            this.頁面ToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.頁面ToolStripMenuItem.Text = "頁面";
            // 
            // AdjustTheOrder
            // 
            this.AdjustTheOrder.Name = "AdjustTheOrder";
            this.AdjustTheOrder.Size = new System.Drawing.Size(122, 22);
            this.AdjustTheOrder.Text = "調整順序";
            this.AdjustTheOrder.Click += new System.EventHandler(this.AdjustTheOrder_Click);
            // 
            // btnPageDown
            // 
            this.btnPageDown.Location = new System.Drawing.Point(578, 279);
            this.btnPageDown.Name = "btnPageDown";
            this.btnPageDown.Size = new System.Drawing.Size(32, 23);
            this.btnPageDown.TabIndex = 17;
            this.btnPageDown.Text = " ↓";
            this.btnPageDown.UseVisualStyleBackColor = true;
            this.btnPageDown.Click += new System.EventHandler(this.BtnPageDown_Click);
            // 
            // btnPageUp
            // 
            this.btnPageUp.Location = new System.Drawing.Point(578, 256);
            this.btnPageUp.Name = "btnPageUp";
            this.btnPageUp.Size = new System.Drawing.Size(32, 23);
            this.btnPageUp.TabIndex = 16;
            this.btnPageUp.Text = " ↑";
            this.btnPageUp.UseVisualStyleBackColor = true;
            this.btnPageUp.Click += new System.EventHandler(this.BtnPageUp_Click);
            // 
            // btnReload
            // 
            this.btnReload.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnReload.Location = new System.Drawing.Point(447, 307);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(163, 23);
            this.btnReload.TabIndex = 14;
            this.btnReload.Text = "重新載入";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.BtnReload_Click);
            // 
            // btnAddApp
            // 
            this.btnAddApp.AutoSize = true;
            this.btnAddApp.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnAddApp.Location = new System.Drawing.Point(447, 336);
            this.btnAddApp.Name = "btnAddApp";
            this.btnAddApp.Size = new System.Drawing.Size(163, 26);
            this.btnAddApp.TabIndex = 13;
            this.btnAddApp.Text = "新增項目";
            this.btnAddApp.UseVisualStyleBackColor = true;
            this.btnAddApp.Click += new System.EventHandler(this.BtnAddApp_Click);
            // 
            // listBoxPages
            // 
            this.listBoxPages.ContextMenuStrip = this.pageContextMenu;
            this.listBoxPages.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listBoxPages.FormattingEnabled = true;
            this.listBoxPages.ItemHeight = 16;
            this.listBoxPages.Location = new System.Drawing.Point(447, 26);
            this.listBoxPages.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.listBoxPages.Name = "listBoxPages";
            this.listBoxPages.Size = new System.Drawing.Size(130, 276);
            this.listBoxPages.TabIndex = 12;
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
            // btnTopMostSwitch
            // 
            this.btnTopMostSwitch.AutoSize = true;
            this.btnTopMostSwitch.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnTopMostSwitch.Location = new System.Drawing.Point(447, 368);
            this.btnTopMostSwitch.Name = "btnTopMostSwitch";
            this.btnTopMostSwitch.Size = new System.Drawing.Size(163, 26);
            this.btnTopMostSwitch.TabIndex = 18;
            this.btnTopMostSwitch.Tag = "取消最上層";
            this.btnTopMostSwitch.Text = "最上層顯示";
            this.btnTopMostSwitch.UseVisualStyleBackColor = true;
            this.btnTopMostSwitch.Click += new System.EventHandler(this.BtnTopMostSwitch_Click);
            // 
            // FormM
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(613, 395);
            this.Controls.Add(this.btnTopMostSwitch);
            this.Controls.Add(this.btnPageDown);
            this.Controls.Add(this.btnPageUp);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnAddApp);
            this.Controls.Add(this.listBoxPages);
            this.Controls.Add(this.mainContentPanel);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "APP啟動器";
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
        private System.Windows.Forms.ToolStripMenuItem 設定ToolStripMenuItem;
        private System.Windows.Forms.Button btnPageDown;
        private System.Windows.Forms.Button btnPageUp;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAddApp;
        private System.Windows.Forms.ListBox listBoxPages;
        private System.Windows.Forms.Panel mainContentPanel;
        private System.Windows.Forms.ToolStripMenuItem Addjson;
        private System.Windows.Forms.ToolStripMenuItem loadjson;
        private System.Windows.Forms.ToolStripMenuItem SavejsonAs;
        private System.Windows.Forms.Button btnTopMostSwitch;
        private System.Windows.Forms.ToolStripMenuItem 頁面ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AdjustTheOrder;
    }
}

