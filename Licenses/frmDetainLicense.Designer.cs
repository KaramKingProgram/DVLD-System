namespace DVDLProject
{
    partial class frmDetainLicense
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDetainLicense));
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblCreatedUser = new System.Windows.Forms.Label();
            this.btnDetain = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.llbLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.ucLicenseFilter1 = new DVDLProject.ucLicenseFilter();
            this.lblReplacedLicenseTitle = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.ll = new System.Windows.Forms.Label();
            this.gbAppRenewInfo = new System.Windows.Forms.GroupBox();
            this.txtFineFees = new System.Windows.Forms.TextBox();
            this.lblDetainDate = new System.Windows.Forms.Label();
            this.lblDetainID = new System.Windows.Forms.Label();
            this.llbShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbAppRenewInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoSize = true;
            this.lblLicenseID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblLicenseID.Location = new System.Drawing.Point(630, 24);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(49, 20);
            this.lblLicenseID.TabIndex = 21;
            this.lblLicenseID.Text = "[????]";
            // 
            // lblCreatedUser
            // 
            this.lblCreatedUser.AutoSize = true;
            this.lblCreatedUser.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblCreatedUser.Location = new System.Drawing.Point(630, 69);
            this.lblCreatedUser.Name = "lblCreatedUser";
            this.lblCreatedUser.Size = new System.Drawing.Size(37, 20);
            this.lblCreatedUser.TabIndex = 15;
            this.lblCreatedUser.Text = "////";
            // 
            // btnDetain
            // 
            this.btnDetain.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDetain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetain.Enabled = false;
            this.btnDetain.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Lime;
            this.btnDetain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetain.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetain.Image = ((System.Drawing.Image)(resources.GetObject("btnDetain.Image")));
            this.btnDetain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDetain.Location = new System.Drawing.Point(862, 782);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(167, 42);
            this.btnDetain.TabIndex = 60;
            this.btnDetain.Text = "Detain";
            this.btnDetain.UseVisualStyleBackColor = false;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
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
            this.btnClose.Location = new System.Drawing.Point(719, 782);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 42);
            this.btnClose.TabIndex = 59;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label5.Image = ((System.Drawing.Image)(resources.GetObject("label5.Image")));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(22, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(170, 32);
            this.label5.TabIndex = 22;
            this.label5.Text = "Fine Fees:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(395, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(229, 33);
            this.label4.TabIndex = 20;
            this.label4.Text = "License ID:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // llbLicensesHistory
            // 
            this.llbLicensesHistory.AutoSize = true;
            this.llbLicensesHistory.Enabled = false;
            this.llbLicensesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbLicensesHistory.Location = new System.Drawing.Point(22, 792);
            this.llbLicensesHistory.Name = "llbLicensesHistory";
            this.llbLicensesHistory.Size = new System.Drawing.Size(160, 18);
            this.llbLicensesHistory.TabIndex = 61;
            this.llbLicensesHistory.TabStop = true;
            this.llbLicensesHistory.Text = "Show Licenses History";
            this.llbLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbLicensesHistory_LinkClicked);
            // 
            // ucLicenseFilter1
            // 
            this.ucLicenseFilter1.LicenseID = 0;
            this.ucLicenseFilter1.Location = new System.Drawing.Point(14, 65);
            this.ucLicenseFilter1.Name = "ucLicenseFilter1";
            this.ucLicenseFilter1.Size = new System.Drawing.Size(1015, 575);
            this.ucLicenseFilter1.TabIndex = 58;
            this.ucLicenseFilter1.OnLicenseIDChanged += new System.Action<int>(this.ucLicenseFilter1_OnLicenseIDChanged);
            // 
            // lblReplacedLicenseTitle
            // 
            this.lblReplacedLicenseTitle.AutoSize = true;
            this.lblReplacedLicenseTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplacedLicenseTitle.ForeColor = System.Drawing.Color.Red;
            this.lblReplacedLicenseTitle.Location = new System.Drawing.Point(381, 19);
            this.lblReplacedLicenseTitle.Name = "lblReplacedLicenseTitle";
            this.lblReplacedLicenseTitle.Size = new System.Drawing.Size(280, 42);
            this.lblReplacedLicenseTitle.TabIndex = 57;
            this.lblReplacedLicenseTitle.Text = "Detain License";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label12.Image = ((System.Drawing.Image)(resources.GetObject("label12.Image")));
            this.label12.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label12.Location = new System.Drawing.Point(395, 64);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(225, 29);
            this.label12.TabIndex = 14;
            this.label12.Text = "Created By:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label10.Image = ((System.Drawing.Image)(resources.GetObject("label10.Image")));
            this.label10.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label10.Location = new System.Drawing.Point(24, 60);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(174, 29);
            this.label10.TabIndex = 10;
            this.label10.Text = "Detain Date:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ll
            // 
            this.ll.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.ll.Image = ((System.Drawing.Image)(resources.GetObject("ll.Image")));
            this.ll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ll.Location = new System.Drawing.Point(26, 24);
            this.ll.Name = "ll";
            this.ll.Size = new System.Drawing.Size(166, 18);
            this.ll.TabIndex = 0;
            this.ll.Text = "Detain ID:";
            // 
            // gbAppRenewInfo
            // 
            this.gbAppRenewInfo.Controls.Add(this.txtFineFees);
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
            this.gbAppRenewInfo.Location = new System.Drawing.Point(25, 638);
            this.gbAppRenewInfo.Name = "gbAppRenewInfo";
            this.gbAppRenewInfo.Size = new System.Drawing.Size(1001, 141);
            this.gbAppRenewInfo.TabIndex = 63;
            this.gbAppRenewInfo.TabStop = false;
            this.gbAppRenewInfo.Text = "Detain Info";
            // 
            // txtFineFees
            // 
            this.txtFineFees.Location = new System.Drawing.Point(208, 105);
            this.txtFineFees.Name = "txtFineFees";
            this.txtFineFees.ReadOnly = true;
            this.txtFineFees.Size = new System.Drawing.Size(95, 22);
            this.txtFineFees.TabIndex = 23;
            this.txtFineFees.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFineFees_KeyPress);
            this.txtFineFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtFineFees_Validating);
            // 
            // lblDetainDate
            // 
            this.lblDetainDate.AutoSize = true;
            this.lblDetainDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblDetainDate.Location = new System.Drawing.Point(204, 64);
            this.lblDetainDate.Name = "lblDetainDate";
            this.lblDetainDate.Size = new System.Drawing.Size(91, 20);
            this.lblDetainDate.TabIndex = 11;
            this.lblDetainDate.Text = "[??/??/????]";
            // 
            // lblDetainID
            // 
            this.lblDetainID.AutoSize = true;
            this.lblDetainID.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblDetainID.Location = new System.Drawing.Point(204, 22);
            this.lblDetainID.Name = "lblDetainID";
            this.lblDetainID.Size = new System.Drawing.Size(49, 20);
            this.lblDetainID.TabIndex = 1;
            this.lblDetainID.Text = "[????]";
            // 
            // llbShowLicensesInfo
            // 
            this.llbShowLicensesInfo.AutoSize = true;
            this.llbShowLicensesInfo.Enabled = false;
            this.llbShowLicensesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbShowLicensesInfo.Location = new System.Drawing.Point(191, 792);
            this.llbShowLicensesInfo.Name = "llbShowLicensesInfo";
            this.llbShowLicensesInfo.Size = new System.Drawing.Size(137, 18);
            this.llbShowLicensesInfo.TabIndex = 62;
            this.llbShowLicensesInfo.TabStop = true;
            this.llbShowLicensesInfo.Text = "Show Licenses Info";
            this.llbShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbShowLicensesInfo_LinkClicked_1);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmDetainLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 828);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.llbLicensesHistory);
            this.Controls.Add(this.ucLicenseFilter1);
            this.Controls.Add(this.lblReplacedLicenseTitle);
            this.Controls.Add(this.gbAppRenewInfo);
            this.Controls.Add(this.llbShowLicensesInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDetainLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Detain License";
            this.Load += new System.EventHandler(this.frmDetainLicense_Load);
            this.gbAppRenewInfo.ResumeLayout(false);
            this.gbAppRenewInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblCreatedUser;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.LinkLabel llbLicensesHistory;
        private ucLicenseFilter ucLicenseFilter1;
        private System.Windows.Forms.Label lblReplacedLicenseTitle;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label ll;
        private System.Windows.Forms.GroupBox gbAppRenewInfo;
        private System.Windows.Forms.Label lblDetainDate;
        private System.Windows.Forms.Label lblDetainID;
        private System.Windows.Forms.LinkLabel llbShowLicensesInfo;
        private System.Windows.Forms.TextBox txtFineFees;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}