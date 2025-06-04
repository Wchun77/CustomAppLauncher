namespace CustomAppLauncher
{
    partial class UC_AppPage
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
            this.flowLayoutPanelApps = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanelApps
            // 
            this.flowLayoutPanelApps.AutoScroll = true;
            this.flowLayoutPanelApps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelApps.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelApps.Margin = new System.Windows.Forms.Padding(6);
            this.flowLayoutPanelApps.Name = "flowLayoutPanelApps";
            this.flowLayoutPanelApps.Size = new System.Drawing.Size(960, 720);
            this.flowLayoutPanelApps.TabIndex = 1;
            // 
            // UC_AppPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowLayoutPanelApps);
            this.Name = "UC_AppPage";
            this.Size = new System.Drawing.Size(960, 720);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelApps;
    }
}
