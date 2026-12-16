namespace DVDLProject
{
    partial class frmNewInternationalLicenseApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewInternationalLicenseApp));
            this.label1 = new System.Windows.Forms.Label();
            this.llbLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.llbShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ucLicenseFilter1 = new DVDLProject.ucLicenseFilter();
            this.ucInternationalAppInfo1 = new DVDLProject.ucInternationalAppInfo();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(234, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(588, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "International License Application";
            // 
            // llbLicensesHistory
            // 
            this.llbLicensesHistory.AutoSize = true;
            this.llbLicensesHistory.Enabled = false;
            this.llbLicensesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbLicensesHistory.Location = new System.Drawing.Point(878, 693);
            this.llbLicensesHistory.Name = "llbLicensesHistory";
            this.llbLicensesHistory.Size = new System.Drawing.Size(160, 18);
            this.llbLicensesHistory.TabIndex = 39;
            this.llbLicensesHistory.TabStop = true;
            this.llbLicensesHistory.Text = "Show Licenses History";
            this.llbLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbLicensesHistory_LinkClicked);
            // 
            // llbShowLicensesInfo
            // 
            this.llbShowLicensesInfo.AutoSize = true;
            this.llbShowLicensesInfo.Enabled = false;
            this.llbShowLicensesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbShowLicensesInfo.Location = new System.Drawing.Point(890, 749);
            this.llbShowLicensesInfo.Name = "llbShowLicensesInfo";
            this.llbShowLicensesInfo.Size = new System.Drawing.Size(137, 18);
            this.llbShowLicensesInfo.TabIndex = 40;
            this.llbShowLicensesInfo.TabStop = true;
            this.llbShowLicensesInfo.Text = "Show Licenses Info";
            this.llbShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbShowLicensesInfo_LinkClicked);
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssue.Image = ((System.Drawing.Image)(resources.GetObject("btnIssue.Image")));
            this.btnIssue.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssue.Location = new System.Drawing.Point(913, 900);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(125, 43);
            this.btnIssue.TabIndex = 38;
            this.btnIssue.Text = "Issue";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(24, 899);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 43);
            this.btnClose.TabIndex = 37;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ucLicenseFilter1
            // 
            this.ucLicenseFilter1.LicenseID = 0;
            this.ucLicenseFilter1.Location = new System.Drawing.Point(12, 88);
            this.ucLicenseFilter1.Name = "ucLicenseFilter1";
            this.ucLicenseFilter1.Size = new System.Drawing.Size(1026, 579);
            this.ucLicenseFilter1.TabIndex = 2;
            this.ucLicenseFilter1.OnLicenseIDChanged += new System.Action<int>(this.ucLicenseFilter1_OnLicenseIDChanged);
            // 
            // ucInternationalAppInfo1
            // 
            this.ucInternationalAppInfo1.ILApplicationID = 0;
            this.ucInternationalAppInfo1.Location = new System.Drawing.Point(24, 661);
            this.ucInternationalAppInfo1.Name = "ucInternationalAppInfo1";
            this.ucInternationalAppInfo1.Size = new System.Drawing.Size(848, 228);
            this.ucInternationalAppInfo1.TabIndex = 1;
            // 
            // frmNewInternationalLicenseApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 961);
            this.Controls.Add(this.llbShowLicensesInfo);
            this.Controls.Add(this.llbLicensesHistory);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucLicenseFilter1);
            this.Controls.Add(this.ucInternationalAppInfo1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmNewInternationalLicenseApp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmNewInternationalLicenseApp";
            this.Load += new System.EventHandler(this.frmNewInternationalLicenseApp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private ucInternationalAppInfo ucInternationalAppInfo1;
        private ucLicenseFilter ucLicenseFilter1;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.LinkLabel llbLicensesHistory;
        private System.Windows.Forms.LinkLabel llbShowLicensesInfo;
    }
}