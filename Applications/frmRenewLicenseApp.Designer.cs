namespace DVDLProject
{
    partial class frmRenewLicenseApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRenewLicenseApp));
            this.llbShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.llbLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.ucLicenseFilter1 = new DVDLProject.ucLicenseFilter();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRenew = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbAppRenewInfo = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblAppFees = new System.Windows.Forms.Label();
            this.lblRenewLicenseID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblOldLicenseId = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblLicenseFees = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCreatedUser = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblAppDate = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblRAppID = new System.Windows.Forms.Label();
            this.ll = new System.Windows.Forms.Label();
            this.gbAppRenewInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // llbShowLicensesInfo
            // 
            this.llbShowLicensesInfo.AutoSize = true;
            this.llbShowLicensesInfo.Enabled = false;
            this.llbShowLicensesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbShowLicensesInfo.Location = new System.Drawing.Point(181, 967);
            this.llbShowLicensesInfo.Name = "llbShowLicensesInfo";
            this.llbShowLicensesInfo.Size = new System.Drawing.Size(137, 18);
            this.llbShowLicensesInfo.TabIndex = 47;
            this.llbShowLicensesInfo.TabStop = true;
            this.llbShowLicensesInfo.Text = "Show Licenses Info";
            this.llbShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbShowLicensesInfo_LinkClicked);
            // 
            // llbLicensesHistory
            // 
            this.llbLicensesHistory.AutoSize = true;
            this.llbLicensesHistory.Enabled = false;
            this.llbLicensesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbLicensesHistory.Location = new System.Drawing.Point(12, 967);
            this.llbLicensesHistory.Name = "llbLicensesHistory";
            this.llbLicensesHistory.Size = new System.Drawing.Size(160, 18);
            this.llbLicensesHistory.TabIndex = 46;
            this.llbLicensesHistory.TabStop = true;
            this.llbLicensesHistory.Text = "Show Licenses History";
            this.llbLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbLicensesHistory_LinkClicked);
            // 
            // ucLicenseFilter1
            // 
            this.ucLicenseFilter1.LicenseID = 0;
            this.ucLicenseFilter1.Location = new System.Drawing.Point(38, 66);
            this.ucLicenseFilter1.Name = "ucLicenseFilter1";
            this.ucLicenseFilter1.Size = new System.Drawing.Size(1026, 568);
            this.ucLicenseFilter1.TabIndex = 43;
            this.ucLicenseFilter1.OnLicenseIDChanged += new System.Action<int>(this.ucLicenseFilter1_OnLicenseIDChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(305, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(493, 42);
            this.label1.TabIndex = 41;
            this.label1.Text = "Renew License Application";
            // 
            // btnRenew
            // 
            this.btnRenew.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRenew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRenew.Enabled = false;
            this.btnRenew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnRenew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenew.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRenew.Image = ((System.Drawing.Image)(resources.GetObject("btnRenew.Image")));
            this.btnRenew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRenew.Location = new System.Drawing.Point(965, 967);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(125, 43);
            this.btnRenew.TabIndex = 45;
            this.btnRenew.Text = "Renew";
            this.btnRenew.UseVisualStyleBackColor = false;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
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
            this.btnClose.Location = new System.Drawing.Point(812, 967);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 43);
            this.btnClose.TabIndex = 44;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gbAppRenewInfo
            // 
            this.gbAppRenewInfo.Controls.Add(this.label8);
            this.gbAppRenewInfo.Controls.Add(this.lblTotalFees);
            this.gbAppRenewInfo.Controls.Add(this.txtNotes);
            this.gbAppRenewInfo.Controls.Add(this.label6);
            this.gbAppRenewInfo.Controls.Add(this.label5);
            this.gbAppRenewInfo.Controls.Add(this.lblAppFees);
            this.gbAppRenewInfo.Controls.Add(this.lblRenewLicenseID);
            this.gbAppRenewInfo.Controls.Add(this.label4);
            this.gbAppRenewInfo.Controls.Add(this.lblOldLicenseId);
            this.gbAppRenewInfo.Controls.Add(this.label7);
            this.gbAppRenewInfo.Controls.Add(this.label3);
            this.gbAppRenewInfo.Controls.Add(this.lblLicenseFees);
            this.gbAppRenewInfo.Controls.Add(this.lblExpirationDate);
            this.gbAppRenewInfo.Controls.Add(this.label2);
            this.gbAppRenewInfo.Controls.Add(this.lblCreatedUser);
            this.gbAppRenewInfo.Controls.Add(this.label12);
            this.gbAppRenewInfo.Controls.Add(this.lblIssueDate);
            this.gbAppRenewInfo.Controls.Add(this.label11);
            this.gbAppRenewInfo.Controls.Add(this.lblAppDate);
            this.gbAppRenewInfo.Controls.Add(this.label10);
            this.gbAppRenewInfo.Controls.Add(this.lblRAppID);
            this.gbAppRenewInfo.Controls.Add(this.ll);
            this.gbAppRenewInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.gbAppRenewInfo.Location = new System.Drawing.Point(98, 639);
            this.gbAppRenewInfo.Name = "gbAppRenewInfo";
            this.gbAppRenewInfo.Size = new System.Drawing.Size(906, 322);
            this.gbAppRenewInfo.TabIndex = 48;
            this.gbAppRenewInfo.TabStop = false;
            this.gbAppRenewInfo.Text = "Application New License Info";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label8.Image = ((System.Drawing.Image)(resources.GetObject("label8.Image")));
            this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label8.Location = new System.Drawing.Point(403, 216);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(225, 32);
            this.label8.TabIndex = 27;
            this.label8.Text = "Total Fees:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblTotalFees.Location = new System.Drawing.Point(634, 222);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(36, 20);
            this.lblTotalFees.TabIndex = 28;
            this.lblTotalFees.Text = "$$$";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(213, 266);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(513, 53);
            this.txtNotes.TabIndex = 26;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label6.Image = ((System.Drawing.Image)(resources.GetObject("label6.Image")));
            this.label6.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label6.Location = new System.Drawing.Point(29, 265);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 32);
            this.label6.TabIndex = 24;
            this.label6.Text = "Notes:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label5.Image = ((System.Drawing.Image)(resources.GetObject("label5.Image")));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(31, 216);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(170, 32);
            this.label5.TabIndex = 22;
            this.label5.Text = "Application Fees:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppFees
            // 
            this.lblAppFees.AutoSize = true;
            this.lblAppFees.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblAppFees.Location = new System.Drawing.Point(209, 222);
            this.lblAppFees.Name = "lblAppFees";
            this.lblAppFees.Size = new System.Drawing.Size(36, 20);
            this.lblAppFees.TabIndex = 23;
            this.lblAppFees.Text = "$$$";
            // 
            // lblRenewLicenseID
            // 
            this.lblRenewLicenseID.AutoSize = true;
            this.lblRenewLicenseID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblRenewLicenseID.Location = new System.Drawing.Point(635, 40);
            this.lblRenewLicenseID.Name = "lblRenewLicenseID";
            this.lblRenewLicenseID.Size = new System.Drawing.Size(49, 20);
            this.lblRenewLicenseID.TabIndex = 21;
            this.lblRenewLicenseID.Text = "[????]";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(400, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(229, 33);
            this.label4.TabIndex = 20;
            this.label4.Text = "Renewed License ID:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOldLicenseId
            // 
            this.lblOldLicenseId.AutoSize = true;
            this.lblOldLicenseId.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblOldLicenseId.Location = new System.Drawing.Point(635, 84);
            this.lblOldLicenseId.Name = "lblOldLicenseId";
            this.lblOldLicenseId.Size = new System.Drawing.Size(49, 20);
            this.lblOldLicenseId.TabIndex = 19;
            this.lblOldLicenseId.Text = "[????]";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label7.Image = ((System.Drawing.Image)(resources.GetObject("label7.Image")));
            this.label7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label7.Location = new System.Drawing.Point(31, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(170, 32);
            this.label7.TabIndex = 4;
            this.label7.Text = "License Fees:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Location = new System.Drawing.Point(398, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(231, 24);
            this.label3.TabIndex = 18;
            this.label3.Text = "Old License ID:";
            // 
            // lblLicenseFees
            // 
            this.lblLicenseFees.AutoSize = true;
            this.lblLicenseFees.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblLicenseFees.Location = new System.Drawing.Point(209, 179);
            this.lblLicenseFees.Name = "lblLicenseFees";
            this.lblLicenseFees.Size = new System.Drawing.Size(36, 20);
            this.lblLicenseFees.TabIndex = 5;
            this.lblLicenseFees.Text = "$$$";
            // 
            // lblExpirationDate
            // 
            this.lblExpirationDate.AutoSize = true;
            this.lblExpirationDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblExpirationDate.Location = new System.Drawing.Point(635, 121);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(91, 20);
            this.lblExpirationDate.TabIndex = 17;
            this.lblExpirationDate.Text = "[??/??/????]";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label2.Image = ((System.Drawing.Image)(resources.GetObject("label2.Image")));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label2.Location = new System.Drawing.Point(400, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(229, 29);
            this.label2.TabIndex = 16;
            this.label2.Text = "Expiration Date:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreatedUser
            // 
            this.lblCreatedUser.AutoSize = true;
            this.lblCreatedUser.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblCreatedUser.Location = new System.Drawing.Point(634, 173);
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
            this.label12.Location = new System.Drawing.Point(403, 171);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(225, 29);
            this.label12.TabIndex = 14;
            this.label12.Text = "Created By:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.AutoSize = true;
            this.lblIssueDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblIssueDate.Location = new System.Drawing.Point(209, 128);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(91, 20);
            this.lblIssueDate.TabIndex = 13;
            this.lblIssueDate.Text = "[??/??/????]";
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label11.Image = ((System.Drawing.Image)(resources.GetObject("label11.Image")));
            this.label11.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label11.Location = new System.Drawing.Point(31, 121);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(172, 29);
            this.label11.TabIndex = 12;
            this.label11.Text = "Issue Date:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppDate
            // 
            this.lblAppDate.AutoSize = true;
            this.lblAppDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblAppDate.Location = new System.Drawing.Point(209, 80);
            this.lblAppDate.Name = "lblAppDate";
            this.lblAppDate.Size = new System.Drawing.Size(91, 20);
            this.lblAppDate.TabIndex = 11;
            this.lblAppDate.Text = "[??/??/????]";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label10.Image = ((System.Drawing.Image)(resources.GetObject("label10.Image")));
            this.label10.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label10.Location = new System.Drawing.Point(29, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(174, 29);
            this.label10.TabIndex = 10;
            this.label10.Text = "Application Date:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRAppID
            // 
            this.lblRAppID.AutoSize = true;
            this.lblRAppID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblRAppID.Location = new System.Drawing.Point(209, 38);
            this.lblRAppID.Name = "lblRAppID";
            this.lblRAppID.Size = new System.Drawing.Size(49, 20);
            this.lblRAppID.TabIndex = 1;
            this.lblRAppID.Text = "[????]";
            // 
            // ll
            // 
            this.ll.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.ll.Image = ((System.Drawing.Image)(resources.GetObject("ll.Image")));
            this.ll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ll.Location = new System.Drawing.Point(27, 40);
            this.ll.Name = "ll";
            this.ll.Size = new System.Drawing.Size(176, 18);
            this.ll.TabIndex = 0;
            this.ll.Text = "R.L.Application ID:";
            // 
            // frmRenewLicenseApp
            // 
            this.AcceptButton = this.btnRenew;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 1020);
            this.Controls.Add(this.gbAppRenewInfo);
            this.Controls.Add(this.llbShowLicensesInfo);
            this.Controls.Add(this.llbLicensesHistory);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucLicenseFilter1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRenewLicenseApp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmRenewLicenseApp";
            this.Load += new System.EventHandler(this.frmRenewLicenseApp_Load);
            this.gbAppRenewInfo.ResumeLayout(false);
            this.gbAppRenewInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel llbShowLicensesInfo;
        private System.Windows.Forms.LinkLabel llbLicensesHistory;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.Button btnClose;
        private ucLicenseFilter ucLicenseFilter1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbAppRenewInfo;
        private System.Windows.Forms.Label lblRenewLicenseID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblOldLicenseId;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLicenseFees;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCreatedUser;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblAppDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblRAppID;
        private System.Windows.Forms.Label ll;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblAppFees;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTotalFees;
    }
}