namespace DVDLProject
{
    partial class frmManageInternationalDrivingLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageInternationalDrivingLicense));
            this.btnClose = new System.Windows.Forms.Button();
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblInternationalLicensesRecord = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvInternationalLicenseAppData = new System.Windows.Forms.DataGridView();
            this.btnAddNewInterDrivingLicense = new Guna.UI2.WinForms.Guna2ImageButton();
            this.cbFilterInterLicenseLicense = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.smiAppDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.smiShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smiShowPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseAppData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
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
            this.btnClose.Location = new System.Drawing.Point(1027, 626);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(156, 43);
            this.btnClose.TabIndex = 41;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            this.txtFilter.Location = new System.Drawing.Point(340, 286);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.PlaceholderText = "";
            this.txtFilter.SelectedText = "";
            this.txtFilter.Size = new System.Drawing.Size(184, 31);
            this.txtFilter.TabIndex = 40;
            this.txtFilter.Visible = false;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // lblInternationalLicensesRecord
            // 
            this.lblInternationalLicensesRecord.AutoSize = true;
            this.lblInternationalLicensesRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInternationalLicensesRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblInternationalLicensesRecord.Location = new System.Drawing.Point(170, 626);
            this.lblInternationalLicensesRecord.Name = "lblInternationalLicensesRecord";
            this.lblInternationalLicensesRecord.Size = new System.Drawing.Size(22, 24);
            this.lblInternationalLicensesRecord.TabIndex = 39;
            this.lblInternationalLicensesRecord.Text = "//";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(43, 626);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 24);
            this.label3.TabIndex = 38;
            this.label3.Text = "# Records : ";
            // 
            // dgvInternationalLicenseAppData
            // 
            this.dgvInternationalLicenseAppData.AllowUserToAddRows = false;
            this.dgvInternationalLicenseAppData.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenseAppData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvInternationalLicenseAppData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenseAppData.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvInternationalLicenseAppData.Location = new System.Drawing.Point(33, 324);
            this.dgvInternationalLicenseAppData.Name = "dgvInternationalLicenseAppData";
            this.dgvInternationalLicenseAppData.ReadOnly = true;
            this.dgvInternationalLicenseAppData.Size = new System.Drawing.Size(1150, 286);
            this.dgvInternationalLicenseAppData.TabIndex = 37;
            // 
            // btnAddNewInterDrivingLicense
            // 
            this.btnAddNewInterDrivingLicense.BackColor = System.Drawing.Color.Transparent;
            this.btnAddNewInterDrivingLicense.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddNewInterDrivingLicense.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewInterDrivingLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewInterDrivingLicense.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewInterDrivingLicense.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewInterDrivingLicense.Image")));
            this.btnAddNewInterDrivingLicense.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnAddNewInterDrivingLicense.ImageRotate = 0F;
            this.btnAddNewInterDrivingLicense.Location = new System.Drawing.Point(1092, 247);
            this.btnAddNewInterDrivingLicense.Name = "btnAddNewInterDrivingLicense";
            this.btnAddNewInterDrivingLicense.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewInterDrivingLicense.Size = new System.Drawing.Size(91, 65);
            this.btnAddNewInterDrivingLicense.TabIndex = 36;
            this.btnAddNewInterDrivingLicense.Click += new System.EventHandler(this.btnAddNewInterDrivingLicense_Click);
            // 
            // cbFilterInterLicenseLicense
            // 
            this.cbFilterInterLicenseLicense.AutoRoundedCorners = true;
            this.cbFilterInterLicenseLicense.BackColor = System.Drawing.Color.Transparent;
            this.cbFilterInterLicenseLicense.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilterInterLicenseLicense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterInterLicenseLicense.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterInterLicenseLicense.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterInterLicenseLicense.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbFilterInterLicenseLicense.ForeColor = System.Drawing.Color.Black;
            this.cbFilterInterLicenseLicense.ItemHeight = 30;
            this.cbFilterInterLicenseLicense.Items.AddRange(new object[] {
            "None",
            "int.License ID",
            "Driver ID",
            "License ID"});
            this.cbFilterInterLicenseLicense.Location = new System.Drawing.Point(145, 283);
            this.cbFilterInterLicenseLicense.Name = "cbFilterInterLicenseLicense";
            this.cbFilterInterLicenseLicense.Size = new System.Drawing.Size(170, 36);
            this.cbFilterInterLicenseLicense.TabIndex = 35;
            this.cbFilterInterLicenseLicense.SelectedIndexChanged += new System.EventHandler(this.cbFilterInterLicenseLicense_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(42, 288);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 24);
            this.label2.TabIndex = 34;
            this.label2.Text = "Filter By: ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(545, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(235, 189);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(291, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(634, 53);
            this.label1.TabIndex = 32;
            this.label1.Text = "International Licenses Applications\r\n\r\n";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(437, 122);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(118, 88);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 42;
            this.pictureBox2.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiAppDetails,
            this.smiShowLicense,
            this.smiShowPersonLicensesHistory});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(310, 118);
            // 
            // smiAppDetails
            // 
            this.smiAppDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smiAppDetails.Image = ((System.Drawing.Image)(resources.GetObject("smiAppDetails.Image")));
            this.smiAppDetails.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiAppDetails.Name = "smiAppDetails";
            this.smiAppDetails.Size = new System.Drawing.Size(309, 38);
            this.smiAppDetails.Text = "Show Person Details";
            this.smiAppDetails.Click += new System.EventHandler(this.smiAppDetails_Click);
            // 
            // smiShowLicense
            // 
            this.smiShowLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiShowLicense.Image = ((System.Drawing.Image)(resources.GetObject("smiShowLicense.Image")));
            this.smiShowLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiShowLicense.Name = "smiShowLicense";
            this.smiShowLicense.Size = new System.Drawing.Size(309, 38);
            this.smiShowLicense.Text = "Show License Details";
            this.smiShowLicense.Click += new System.EventHandler(this.smiShowLicense_Click);
            // 
            // smiShowPersonLicensesHistory
            // 
            this.smiShowPersonLicensesHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiShowPersonLicensesHistory.Image = ((System.Drawing.Image)(resources.GetObject("smiShowPersonLicensesHistory.Image")));
            this.smiShowPersonLicensesHistory.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiShowPersonLicensesHistory.Name = "smiShowPersonLicensesHistory";
            this.smiShowPersonLicensesHistory.Size = new System.Drawing.Size(309, 38);
            this.smiShowPersonLicensesHistory.Text = "Show Person Licenses History";
            this.smiShowPersonLicensesHistory.Click += new System.EventHandler(this.smiShowPersonLicensesHistory_Click);
            // 
            // frmManageInternationalDrivingLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1216, 691);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblInternationalLicensesRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvInternationalLicenseAppData);
            this.Controls.Add(this.btnAddNewInterDrivingLicense);
            this.Controls.Add(this.cbFilterInterLicenseLicense);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmManageInternationalDrivingLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "List International Driving License";
            this.Load += new System.EventHandler(this.frmManageInternationalDrivingLicense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenseAppData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private System.Windows.Forms.Label lblInternationalLicensesRecord;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvInternationalLicenseAppData;
        private Guna.UI2.WinForms.Guna2ImageButton btnAddNewInterDrivingLicense;
        private Guna.UI2.WinForms.Guna2ComboBox cbFilterInterLicenseLicense;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem smiAppDetails;
        private System.Windows.Forms.ToolStripMenuItem smiShowLicense;
        private System.Windows.Forms.ToolStripMenuItem smiShowPersonLicensesHistory;
    }
}