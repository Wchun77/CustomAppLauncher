namespace CustomAppLauncher
{
    partial class FormPageNameInput
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPrompt = new System.Windows.Forms.Label();
            this.txtPageName = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkBackgroundEnabled = new System.Windows.Forms.CheckBox();
            this.txtBackgroundPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblImageLayout = new System.Windows.Forms.Label();
            this.cboImageLayout = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblPrompt
            // 
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblPrompt.Location = new System.Drawing.Point(12, 18);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Size = new System.Drawing.Size(43, 16);
            this.lblPrompt.TabIndex = 0;
            this.lblPrompt.Text = "名稱：";
            // 
            // txtPageName
            // 
            this.txtPageName.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtPageName.Location = new System.Drawing.Point(61, 15);
            this.txtPageName.Name = "txtPageName";
            this.txtPageName.Size = new System.Drawing.Size(300, 23);
            this.txtPageName.TabIndex = 1;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnOK.Location = new System.Drawing.Point(206, 102);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 5;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnCancel.Location = new System.Drawing.Point(286, 102);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // chkBackgroundEnabled
            // 
            this.chkBackgroundEnabled.AutoSize = true;
            this.chkBackgroundEnabled.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.chkBackgroundEnabled.Location = new System.Drawing.Point(14, 46);
            this.chkBackgroundEnabled.Margin = new System.Windows.Forms.Padding(2);
            this.chkBackgroundEnabled.Name = "chkBackgroundEnabled";
            this.chkBackgroundEnabled.Size = new System.Drawing.Size(42, 20);
            this.chkBackgroundEnabled.TabIndex = 2;
            this.chkBackgroundEnabled.Text = "BG";
            this.chkBackgroundEnabled.UseVisualStyleBackColor = true;
            this.chkBackgroundEnabled.CheckedChanged += new System.EventHandler(this.chkBackgroundEnabled_CheckedChanged);
            // 
            // txtBackgroundPath
            // 
            this.txtBackgroundPath.Enabled = false;
            this.txtBackgroundPath.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtBackgroundPath.Location = new System.Drawing.Point(61, 43);
            this.txtBackgroundPath.Name = "txtBackgroundPath";
            this.txtBackgroundPath.Size = new System.Drawing.Size(220, 23);
            this.txtBackgroundPath.TabIndex = 3;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Enabled = false;
            this.btnBrowse.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnBrowse.Location = new System.Drawing.Point(286, 43);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(2);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 4;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // lblImageLayout
            // 
            this.lblImageLayout.AutoSize = true;
            this.lblImageLayout.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.lblImageLayout.Location = new System.Drawing.Point(13, 75);
            this.lblImageLayout.Name = "lblImageLayout";
            this.lblImageLayout.Size = new System.Drawing.Size(43, 16);
            this.lblImageLayout.TabIndex = 7;
            this.lblImageLayout.Text = "模式：";
            // 
            // cboImageLayout
            // 
            this.cboImageLayout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImageLayout.Enabled = false;
            this.cboImageLayout.Font = new System.Drawing.Font("微軟正黑體", 9F);
            this.cboImageLayout.FormattingEnabled = true;
            this.cboImageLayout.Items.AddRange(new object[] {
            "Zoom - 等比例縮放（推薦）",
            "Cover - 填滿裁切（無白邊）",
            "Stretch - 拉伸填滿",
            "Center - 置中不縮放",
            "Tile - 平鋪",
            "None - 左上角對齊"});
            this.cboImageLayout.Location = new System.Drawing.Point(61, 72);
            this.cboImageLayout.Name = "cboImageLayout";
            this.cboImageLayout.Size = new System.Drawing.Size(300, 24);
            this.cboImageLayout.TabIndex = 8;
            // 
            // FormPageNameInput
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(372, 137);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtBackgroundPath);
            this.Controls.Add(this.chkBackgroundEnabled);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.txtPageName);
            this.Controls.Add(this.lblPrompt);
            this.Controls.Add(this.cboImageLayout);
            this.Controls.Add(this.lblImageLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPageNameInput";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "頁面設定";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.TextBox txtPageName;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkBackgroundEnabled;
        private System.Windows.Forms.TextBox txtBackgroundPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblImageLayout;
        private System.Windows.Forms.ComboBox cboImageLayout;
    }
}