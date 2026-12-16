namespace DVDLProject
{
    partial class frmManageLocalDrivingLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageLocalDrivingLicense));
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLocalLicensesRecord = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvLocalDrivingLicenseAppData = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.smiAppDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.smiEditApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.smiDeleteApp = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.smiCancelApp = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.smiSchduleTest = new System.Windows.Forms.ToolStripMenuItem();
            this.smiVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.smiWrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.smiStreetTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.smiIssueLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.smiShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.smiShowPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.cbFilterLocalLicense = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewLocalDrivingLicense = new Guna.UI2.WinForms.Guna2ImageButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseAppData)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFilter
            // 
            this.txtFilter.BackColor = System.Drawing.SystemColors.ControlDark;
            this.txtFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFilter.DefaultText = "";
            this.txtFilter.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFilter.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFilter.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtFilter.ForeColor = System.Drawing.Color.Black;
            this.txtFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFilter.Location = new System.Drawing.Point(319, 277);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.PlaceholderText = "";
            this.txtFilter.SelectedText = "";
            this.txtFilter.Size = new System.Drawing.Size(184, 31);
            this.txtFilter.TabIndex = 30;
            this.txtFilter.Visible = false;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // lblLocalLicensesRecord
            // 
            this.lblLocalLicensesRecord.AutoSize = true;
            this.lblLocalLicensesRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalLicensesRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblLocalLicensesRecord.Location = new System.Drawing.Point(149, 617);
            this.lblLocalLicensesRecord.Name = "lblLocalLicensesRecord";
            this.lblLocalLicensesRecord.Size = new System.Drawing.Size(22, 24);
            this.lblLocalLicensesRecord.TabIndex = 29;
            this.lblLocalLicensesRecord.Text = "//";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(22, 617);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 24);
            this.label3.TabIndex = 28;
            this.label3.Text = "# Records : ";
            // 
            // dgvLocalDrivingLicenseAppData
            // 
            this.dgvLocalDrivingLicenseAppData.AllowUserToAddRows = false;
            this.dgvLocalDrivingLicenseAppData.AllowUserToDeleteRows = false;
            this.dgvLocalDrivingLicenseAppData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocalDrivingLicenseAppData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalDrivingLicenseAppData.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvLocalDrivingLicenseAppData.Location = new System.Drawing.Point(12, 315);
            this.dgvLocalDrivingLicenseAppData.Name = "dgvLocalDrivingLicenseAppData";
            this.dgvLocalDrivingLicenseAppData.ReadOnly = true;
            this.dgvLocalDrivingLicenseAppData.Size = new System.Drawing.Size(1150, 286);
            this.dgvLocalDrivingLicenseAppData.TabIndex = 27;
            this.dgvLocalDrivingLicenseAppData.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLocalDrivingLicenseAppData_CellDoubleClick);
            this.dgvLocalDrivingLicenseAppData.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvLocalDrivingLicenseAppData_CellMouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiAppDetails,
            this.toolStripSeparator1,
            this.smiEditApplication,
            this.smiDeleteApp,
            this.toolStripSeparator2,
            this.smiCancelApp,
            this.toolStripSeparator3,
            this.smiSchduleTest,
            this.toolStripSeparator4,
            this.smiIssueLicense,
            this.toolStripSeparator5,
            this.smiShowLicense,
            this.toolStripSeparator6,
            this.smiShowPersonLicensesHistory});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(330, 366);
            // 
            // smiAppDetails
            // 
            this.smiAppDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smiAppDetails.Image = ((System.Drawing.Image)(resources.GetObject("smiAppDetails.Image")));
            this.smiAppDetails.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiAppDetails.Name = "smiAppDetails";
            this.smiAppDetails.Size = new System.Drawing.Size(329, 38);
            this.smiAppDetails.Text = "Show Application Details";
            this.smiAppDetails.Click += new System.EventHandler(this.smiAppDetails_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(326, 6);
            // 
            // smiEditApplication
            // 
            this.smiEditApplication.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smiEditApplication.Image = ((System.Drawing.Image)(resources.GetObject("smiEditApplication.Image")));
            this.smiEditApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiEditApplication.Name = "smiEditApplication";
            this.smiEditApplication.Size = new System.Drawing.Size(329, 38);
            this.smiEditApplication.Text = "Edit Application";
            // 
            // smiDeleteApp
            // 
            this.smiDeleteApp.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiDeleteApp.Image = ((System.Drawing.Image)(resources.GetObject("smiDeleteApp.Image")));
            this.smiDeleteApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiDeleteApp.Name = "smiDeleteApp";
            this.smiDeleteApp.Size = new System.Drawing.Size(329, 38);
            this.smiDeleteApp.Text = "Delete Application";
            this.smiDeleteApp.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(326, 6);
            // 
            // smiCancelApp
            // 
            this.smiCancelApp.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiCancelApp.Image = ((System.Drawing.Image)(resources.GetObject("smiCancelApp.Image")));
            this.smiCancelApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiCancelApp.Name = "smiCancelApp";
            this.smiCancelApp.Size = new System.Drawing.Size(329, 38);
            this.smiCancelApp.Text = "Cancel Application";
            this.smiCancelApp.Click += new System.EventHandler(this.smiCancelApp_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(326, 6);
            // 
            // smiSchduleTest
            // 
            this.smiSchduleTest.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiVisionTest,
            this.smiWrittenTest,
            this.smiStreetTest});
            this.smiSchduleTest.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiSchduleTest.Image = ((System.Drawing.Image)(resources.GetObject("smiSchduleTest.Image")));
            this.smiSchduleTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiSchduleTest.Name = "smiSchduleTest";
            this.smiSchduleTest.Size = new System.Drawing.Size(329, 38);
            this.smiSchduleTest.Text = "Schdule Tests";
            // 
            // smiVisionTest
            // 
            this.smiVisionTest.Image = ((System.Drawing.Image)(resources.GetObject("smiVisionTest.Image")));
            this.smiVisionTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiVisionTest.Name = "smiVisionTest";
            this.smiVisionTest.Size = new System.Drawing.Size(255, 38);
            this.smiVisionTest.Text = "Schdule Vision Test";
            this.smiVisionTest.Click += new System.EventHandler(this.smiVisionTest_Click);
            // 
            // smiWrittenTest
            // 
            this.smiWrittenTest.Image = ((System.Drawing.Image)(resources.GetObject("smiWrittenTest.Image")));
            this.smiWrittenTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiWrittenTest.Name = "smiWrittenTest";
            this.smiWrittenTest.Size = new System.Drawing.Size(255, 38);
            this.smiWrittenTest.Text = "Schedule Written Test";
            this.smiWrittenTest.Click += new System.EventHandler(this.smiWrittenTest_Click);
            // 
            // smiStreetTest
            // 
            this.smiStreetTest.Image = ((System.Drawing.Image)(resources.GetObject("smiStreetTest.Image")));
            this.smiStreetTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiStreetTest.Name = "smiStreetTest";
            this.smiStreetTest.Size = new System.Drawing.Size(255, 38);
            this.smiStreetTest.Text = "Schedule Street Test";
            this.smiStreetTest.Click += new System.EventHandler(this.smiStreetTest_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(326, 6);
            // 
            // smiIssueLicense
            // 
            this.smiIssueLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiIssueLicense.Image = ((System.Drawing.Image)(resources.GetObject("smiIssueLicense.Image")));
            this.smiIssueLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiIssueLicense.Name = "smiIssueLicense";
            this.smiIssueLicense.Size = new System.Drawing.Size(329, 38);
            this.smiIssueLicense.Text = "Issue Driving License (First Time)";
            this.smiIssueLicense.Click += new System.EventHandler(this.smiIssueLicense_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(326, 6);
            // 
            // smiShowLicense
            // 
            this.smiShowLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiShowLicense.Image = ((System.Drawing.Image)(resources.GetObject("smiShowLicense.Image")));
            this.smiShowLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiShowLicense.Name = "smiShowLicense";
            this.smiShowLicense.Size = new System.Drawing.Size(329, 38);
            this.smiShowLicense.Text = "Show License ";
            this.smiShowLicense.Click += new System.EventHandler(this.smiShowLicense_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(326, 6);
            // 
            // smiShowPersonLicensesHistory
            // 
            this.smiShowPersonLicensesHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiShowPersonLicensesHistory.Image = ((System.Drawing.Image)(resources.GetObject("smiShowPersonLicensesHistory.Image")));
            this.smiShowPersonLicensesHistory.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiShowPersonLicensesHistory.Name = "smiShowPersonLicensesHistory";
            this.smiShowPersonLicensesHistory.Size = new System.Drawing.Size(329, 38);
            this.smiShowPersonLicensesHistory.Text = "Show Person Licenses History";
            this.smiShowPersonLicensesHistory.Click += new System.EventHandler(this.smiShowPersonLicensesHistory_Click);
            // 
            // cbFilterLocalLicense
            // 
            this.cbFilterLocalLicense.AutoRoundedCorners = true;
            this.cbFilterLocalLicense.BackColor = System.Drawing.Color.Transparent;
            this.cbFilterLocalLicense.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilterLocalLicense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterLocalLicense.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterLocalLicense.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterLocalLicense.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbFilterLocalLicense.ForeColor = System.Drawing.Color.Black;
            this.cbFilterLocalLicense.ItemHeight = 30;
            this.cbFilterLocalLicense.Items.AddRange(new object[] {
            "None",
            "L.D.LAppID",
            "National No.",
            "Full Name",
            "Status"});
            this.cbFilterLocalLicense.Location = new System.Drawing.Point(124, 274);
            this.cbFilterLocalLicense.Name = "cbFilterLocalLicense";
            this.cbFilterLocalLicense.Size = new System.Drawing.Size(170, 36);
            this.cbFilterLocalLicense.TabIndex = 25;
            this.cbFilterLocalLicense.SelectedIndexChanged += new System.EventHandler(this.cbFilterLocalLicense_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(21, 279);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 24);
            this.label2.TabIndex = 24;
            this.label2.Text = "Filter By: ";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(276, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(623, 53);
            this.label1.TabIndex = 22;
            this.label1.Text = "Local Driving License Applications\r\n\r\n";
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1006, 617);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(156, 43);
            this.btnClose.TabIndex = 31;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddNewLocalDrivingLicense
            // 
            this.btnAddNewLocalDrivingLicense.BackColor = System.Drawing.Color.Transparent;
            this.btnAddNewLocalDrivingLicense.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddNewLocalDrivingLicense.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewLocalDrivingLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewLocalDrivingLicense.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewLocalDrivingLicense.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewLocalDrivingLicense.Image")));
            this.btnAddNewLocalDrivingLicense.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnAddNewLocalDrivingLicense.ImageRotate = 0F;
            this.btnAddNewLocalDrivingLicense.Location = new System.Drawing.Point(1071, 238);
            this.btnAddNewLocalDrivingLicense.Name = "btnAddNewLocalDrivingLicense";
            this.btnAddNewLocalDrivingLicense.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewLocalDrivingLicense.Size = new System.Drawing.Size(91, 65);
            this.btnAddNewLocalDrivingLicense.TabIndex = 26;
            this.btnAddNewLocalDrivingLicense.Click += new System.EventHandler(this.btnAddNewLocalDrivingLicense_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(470, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(235, 189);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 23;
            this.pictureBox1.TabStop = false;
            // 
            // frmManageLocalDrivingLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 673);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblLocalLicensesRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvLocalDrivingLicenseAppData);
            this.Controls.Add(this.btnAddNewLocalDrivingLicense);
            this.Controls.Add(this.cbFilterLocalLicense);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmManageLocalDrivingLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "List Local Driving License Applications";
            this.Load += new System.EventHandler(this.frmManageLocalDrivingLicense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseAppData)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private System.Windows.Forms.Label lblLocalLicensesRecord;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvLocalDrivingLicenseAppData;
        private Guna.UI2.WinForms.Guna2ImageButton btnAddNewLocalDrivingLicense;
        private Guna.UI2.WinForms.Guna2ComboBox cbFilterLocalLicense;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem smiAppDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem smiEditApplication;
        private System.Windows.Forms.ToolStripMenuItem smiDeleteApp;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem smiCancelApp;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem smiSchduleTest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem smiIssueLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem smiShowLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem smiShowPersonLicensesHistory;
        private System.Windows.Forms.ToolStripMenuItem smiVisionTest;
        private System.Windows.Forms.ToolStripMenuItem smiWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem smiStreetTest;
    }
}