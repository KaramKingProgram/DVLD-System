namespace DVDLProject
{
    partial class frmReleaseDetainedLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReleaseDetainedLicense));
            this.lblReplacedLicenseTitle = new System.Windows.Forms.Label();
            this.lblDetainDate = new System.Windows.Forms.Label();
            this.llbLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.ucLicenseFilter1 = new DVDLProject.ucLicenseFilter();
            this.gbAppRenewInfo = new System.Windows.Forms.GroupBox();
            this.lblReleaseID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblFineFees = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblAppFees = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCreatedUser = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblDetainID = new System.Windows.Forms.Label();
            this.ll = new System.Windows.Forms.Label();
            this.llbShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.btnRelease = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbAppRenewInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblReplacedLicenseTitle
            // 
            this.lblReplacedLicenseTitle.AutoSize = true;
            this.lblReplacedLicenseTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplacedLicenseTitle.ForeColor = System.Drawing.Color.Red;
            this.lblReplacedLicenseTitle.Location = new System.Drawing.Point(281, 9);
            this.lblReplacedLicenseTitle.Name = "lblReplacedLicenseTitle";
            this.lblReplacedLicenseTitle.Size = new System.Drawing.Size(480, 42);
            this.lblReplacedLicenseTitle.TabIndex = 64;
            this.lblReplacedLicenseTitle.Text = "Release Detained License";
            // 
            // lblDetainDate
            // 
            this.lblDetainDate.AutoSize = true;
            this.lblDetainDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblDetainDate.Location = new System.Drawing.Point(229, 55);
            this.lblDetainDate.Name = "lblDetainDate";
            this.lblDetainDate.Size = new System.Drawing.Size(91, 20);
            this.lblDetainDate.TabIndex = 11;
            this.lblDetainDate.Text = "[??/??/????]";
            // 
            // llbLicensesHistory
            // 
            this.llbLicensesHistory.AutoSize = true;
            this.llbLicensesHistory.Enabled = false;
            this.llbLicensesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbLicensesHistory.Location = new System.Drawing.Point(30, 812);
            this.llbLicensesHistory.Name = "llbLicensesHistory";
            this.llbLicensesHistory.Size = new System.Drawing.Size(160, 18);
            this.llbLicensesHistory.TabIndex = 68;
            this.llbLicensesHistory.TabStop = true;
            this.llbLicensesHistory.Text = "Show Licenses History";
            this.llbLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbLicensesHistory_LinkClicked);
            // 
            // ucLicenseFilter1
            // 
            this.ucLicenseFilter1.LicenseID = 0;
            this.ucLicenseFilter1.Location = new System.Drawing.Point(14, 55);
            this.ucLicenseFilter1.Name = "ucLicenseFilter1";
            this.ucLicenseFilter1.Size = new System.Drawing.Size(1015, 567);
            this.ucLicenseFilter1.TabIndex = 65;
            this.ucLicenseFilter1.OnLicenseIDChanged += new System.Action<int>(this.ucLicenseFilter1_OnLicenseIDChanged);
            // 
            // gbAppRenewInfo
            // 
            this.gbAppRenewInfo.Controls.Add(this.lblReleaseID);
            this.gbAppRenewInfo.Controls.Add(this.label6);
            this.gbAppRenewInfo.Controls.Add(this.lblFineFees);
            this.gbAppRenewInfo.Controls.Add(this.lblTotalFees);
            this.gbAppRenewInfo.Controls.Add(this.label3);
            this.gbAppRenewInfo.Controls.Add(this.lblAppFees);
            this.gbAppRenewInfo.Controls.Add(this.label1);
            this.gbAppRenewInfo.Controls.Add(this.label5);
            this.gbAppRenewInfo.Controls.Add(this.lblLicenseID);
            this.gbAppRenewInfo.Controls.Add(this.label4);
            this.gbAppRenewInfo.Controls.Add(this.lblCreatedUser);
            this.gbAppRenewInfo.Controls.Add(this.label12);
            this.gbAppRenewInfo.Controls.Add(this.lblDetainDate);
            this.gbAppRenewInfo.Controls.Add(this.label10);
            this.gbAppRenewInfo.Controls.Add(this.lblDetainID);
            this.gbAppRenewInfo.Controls.Add(this.ll);
            this.gbAppRenewInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.gbAppRenewInfo.Location = new System.Drawing.Point(25, 625);
            this.gbAppRenewInfo.Name = "gbAppRenewInfo";
            this.gbAppRenewInfo.Size = new System.Drawing.Size(1001, 157);
            this.gbAppRenewInfo.TabIndex = 70;
            this.gbAppRenewInfo.TabStop = false;
            this.gbAppRenewInfo.Text = "Detain Info";
            // 
            // lblReleaseID
            // 
            this.lblReleaseID.AutoSize = true;
            this.lblReleaseID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblReleaseID.Location = new System.Drawing.Point(884, 20);
            this.lblReleaseID.Name = "lblReleaseID";
            this.lblReleaseID.Size = new System.Drawing.Size(49, 20);
            this.lblReleaseID.TabIndex = 31;
            this.lblReleaseID.Text = "[????]";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label6.Image = ((System.Drawing.Image)(resources.GetObject("label6.Image")));
            this.label6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label6.Location = new System.Drawing.Point(719, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(159, 20);
            this.label6.TabIndex = 30;
            this.label6.Text = "Release App ID:";
            // 
            // lblFineFees
            // 
            this.lblFineFees.AutoSize = true;
            this.lblFineFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFineFees.Location = new System.Drawing.Point(609, 108);
            this.lblFineFees.Name = "lblFineFees";
            this.lblFineFees.Size = new System.Drawing.Size(39, 15);
            this.lblFineFees.TabIndex = 29;
            this.lblFineFees.Text = "$$$$";
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFees.Location = new System.Drawing.Point(230, 126);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(39, 15);
            this.lblTotalFees.TabIndex = 28;
            this.lblTotalFees.Text = "$$$$";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Location = new System.Drawing.Point(49, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 32);
            this.label3.TabIndex = 27;
            this.label3.Text = "Total Fees:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppFees
            // 
            this.lblAppFees.AutoSize = true;
            this.lblAppFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppFees.Location = new System.Drawing.Point(230, 91);
            this.lblAppFees.Name = "lblAppFees";
            this.lblAppFees.Size = new System.Drawing.Size(39, 15);
            this.lblAppFees.TabIndex = 26;
            this.lblAppFees.Text = "$$$$";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(422, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 32);
            this.label1.TabIndex = 24;
            this.label1.Text = "Fine Fees:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label5.Image = ((System.Drawing.Image)(resources.GetObject("label5.Image")));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(49, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(175, 32);
            this.label5.TabIndex = 22;
            this.label5.Text = "Application Fees:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoSize = true;
            this.lblLicenseID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblLicenseID.Location = new System.Drawing.Point(608, 18);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(49, 20);
            this.lblLicenseID.TabIndex = 21;
            this.lblLicenseID.Text = "[????]";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(420, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(182, 33);
            this.label4.TabIndex = 20;
            this.label4.Text = "License ID:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreatedUser
            // 
            this.lblCreatedUser.AutoSize = true;
            this.lblCreatedUser.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblCreatedUser.Location = new System.Drawing.Point(608, 63);
            this.lblCreatedUser.Name = "lblCreatedUser";
            this.lblCreatedUser.Size = new System.Drawing.Size(37, 20);
            this.lblCreatedUser.TabIndex = 15;
            this.lblCreatedUser.Text = "////";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label12.Image = ((System.Drawing.Image)(resources.GetObject("label12.Image")));
            this.label12.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label12.Location = new System.Drawing.Point(420, 60);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(178, 29);
            this.label12.TabIndex = 14;
            this.label12.Text = "Created By:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label10.Image = ((System.Drawing.Image)(resources.GetObject("label10.Image")));
            this.label10.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label10.Location = new System.Drawing.Point(49, 51);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(181, 29);
            this.label10.TabIndex = 10;
            this.label10.Text = "Detain Date:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDetainID
            // 
            this.lblDetainID.AutoSize = true;
            this.lblDetainID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblDetainID.Location = new System.Drawing.Point(229, 18);
            this.lblDetainID.Name = "lblDetainID";
            this.lblDetainID.Size = new System.Drawing.Size(49, 20);
            this.lblDetainID.TabIndex = 1;
            this.lblDetainID.Text = "[????]";
            // 
            // ll
            // 
            this.ll.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.ll.Image = ((System.Drawing.Image)(resources.GetObject("ll.Image")));
            this.ll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ll.Location = new System.Drawing.Point(51, 20);
            this.ll.Name = "ll";
            this.ll.Size = new System.Drawing.Size(173, 18);
            this.ll.TabIndex = 0;
            this.ll.Text = "Detain ID:";
            // 
            // llbShowLicensesInfo
            // 
            this.llbShowLicensesInfo.AutoSize = true;
            this.llbShowLicensesInfo.Enabled = false;
            this.llbShowLicensesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbShowLicensesInfo.Location = new System.Drawing.Point(199, 812);
            this.llbShowLicensesInfo.Name = "llbShowLicensesInfo";
            this.llbShowLicensesInfo.Size = new System.Drawing.Size(137, 18);
            this.llbShowLicensesInfo.TabIndex = 69;
            this.llbShowLicensesInfo.TabStop = true;
            this.llbShowLicensesInfo.Text = "Show Licenses Info";
            this.llbShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbShowLicensesInfo_LinkClicked);
            // 
            // btnRelease
            // 
            this.btnRelease.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRelease.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRelease.Enabled = false;
            this.btnRelease.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelease.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnRelease.Image = ((System.Drawing.Image)(resources.GetObject("btnRelease.Image")));
            this.btnRelease.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRelease.Location = new System.Drawing.Point(865, 788);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(167, 42);
            this.btnRelease.TabIndex = 67;
            this.btnRelease.Text = "Release";
            this.btnRelease.UseVisualStyleBackColor = false;
            this.btnRelease.Click += new System.EventHandler(this.btnDetain_Click);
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
            this.btnClose.Location = new System.Drawing.Point(717, 788);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 42);
            this.btnClose.TabIndex = 66;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmReleaseDetainedLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 842);
            this.Controls.Add(this.lblReplacedLicenseTitle);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.llbLicensesHistory);
            this.Controls.Add(this.ucLicenseFilter1);
            this.Controls.Add(this.gbAppRenewInfo);
            this.Controls.Add(this.llbShowLicensesInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReleaseDetainedLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Release Detained License";
            this.Load += new System.EventHandler(this.frmReleaseDetainedLicense_Load);
            this.gbAppRenewInfo.ResumeLayout(false);
            this.gbAppRenewInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReplacedLicenseTitle;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.LinkLabel llbLicensesHistory;
        private ucLicenseFilter ucLicenseFilter1;
        private System.Windows.Forms.GroupBox gbAppRenewInfo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCreatedUser;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.Label ll;
        private System.Windows.Forms.LinkLabel llbShowLicensesInfo;
        private System.Windows.Forms.Label lblReleaseID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFineFees;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAppFees;
        private System.Windows.Forms.Label label1;
    }
}