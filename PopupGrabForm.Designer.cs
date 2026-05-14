namespace NeptuneCSample_CSharp
{
    partial class PopupGrabForm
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
            this.m_btnBrowser = new System.Windows.Forms.Button();
            this.m_edSavePath = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.m_btnGrab = new System.Windows.Forms.Button();
            this.m_wndFolderBrowser = new System.Windows.Forms.FolderBrowserDialog();
            this.SuspendLayout();
            // 
            // m_btnBrowser
            // 
            this.m_btnBrowser.Location = new System.Drawing.Point(495, 14);
            this.m_btnBrowser.Name = "m_btnBrowser";
            this.m_btnBrowser.Size = new System.Drawing.Size(33, 23);
            this.m_btnBrowser.TabIndex = 7;
            this.m_btnBrowser.Text = "...";
            this.m_btnBrowser.UseVisualStyleBackColor = true;
            this.m_btnBrowser.Click += new System.EventHandler(this.m_btnBrowser_Click);
            // 
            // m_edSavePath
            // 
            this.m_edSavePath.Location = new System.Drawing.Point(117, 15);
            this.m_edSavePath.Name = "m_edSavePath";
            this.m_edSavePath.ReadOnly = true;
            this.m_edSavePath.Size = new System.Drawing.Size(372, 21);
            this.m_edSavePath.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 12);
            this.label1.TabIndex = 5;
            this.label1.Text = "Save Path";
            // 
            // m_btnGrab
            // 
            this.m_btnGrab.Location = new System.Drawing.Point(221, 55);
            this.m_btnGrab.Name = "m_btnGrab";
            this.m_btnGrab.Size = new System.Drawing.Size(102, 23);
            this.m_btnGrab.TabIndex = 8;
            this.m_btnGrab.Text = "Grab Image";
            this.m_btnGrab.UseVisualStyleBackColor = true;
            this.m_btnGrab.Click += new System.EventHandler(this.m_btnGrab_Click);
            // 
            // PopupGrabForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(545, 89);
            this.Controls.Add(this.m_btnGrab);
            this.Controls.Add(this.m_btnBrowser);
            this.Controls.Add(this.m_edSavePath);
            this.Controls.Add(this.label1);
            this.Name = "PopupGrabForm";
            this.Text = "Grab";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PopupGrabForm_FormClosed);
            this.Load += new System.EventHandler(this.PopupGrabForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button m_btnBrowser;
        private System.Windows.Forms.TextBox m_edSavePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button m_btnGrab;
        private System.Windows.Forms.FolderBrowserDialog m_wndFolderBrowser;
    }
}