namespace CustomAppLauncher
{
    partial class UC_mytool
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

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.appButton = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.appContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.EditToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.OpenFileLocationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.appContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // appButton
            // 
            this.appButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.appButton.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.appButton.Location = new System.Drawing.Point(0, 0);
            this.appButton.Name = "appButton";
            this.appButton.Size = new System.Drawing.Size(75, 54);
            this.appButton.TabIndex = 1;
            this.appButton.TabStop = false;
            this.appButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.appButton.UseVisualStyleBackColor = true;
            // 
            // labelName
            // 
            this.labelName.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelName.Font = new System.Drawing.Font("微軟正黑體", 8.6F);
            this.labelName.Location = new System.Drawing.Point(0, 58);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(75, 17);
            this.labelName.TabIndex = 2;
            this.labelName.Text = "label";
            this.labelName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // appContextMenu
            // 
            this.appContextMenu.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.appContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.EditToolStripMenuItem,
            this.DeleteToolStripMenuItem,
            this.toolStripSeparator,
            this.OpenFileLocationToolStripMenuItem});
            this.appContextMenu.Name = "appContextMenu";
            this.appContextMenu.Size = new System.Drawing.Size(147, 76);
            // 
            // EditToolStripMenuItem
            // 
            this.EditToolStripMenuItem.Name = "EditToolStripMenuItem";
            this.EditToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.EditToolStripMenuItem.Text = "編輯";
            // 
            // DeleteToolStripMenuItem
            // 
            this.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem";
            this.DeleteToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.DeleteToolStripMenuItem.Text = "刪除";
            // 
            // toolStripSeparator
            // 
            this.toolStripSeparator.Name = "toolStripSeparator";
            this.toolStripSeparator.Size = new System.Drawing.Size(143, 6);
            // 
            // OpenFileLocationToolStripMenuItem
            // 
            this.OpenFileLocationToolStripMenuItem.Name = "OpenFileLocationToolStripMenuItem";
            this.OpenFileLocationToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.OpenFileLocationToolStripMenuItem.Text = "開啟檔案位置";
            // 
            // UC_mytool
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ContextMenuStrip = this.appContextMenu;
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.appButton);
            this.Name = "UC_mytool";
            this.Size = new System.Drawing.Size(75, 75);
            this.appContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button appButton;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.ContextMenuStrip appContextMenu;
        private System.Windows.Forms.ToolStripMenuItem EditToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem OpenFileLocationToolStripMenuItem;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
