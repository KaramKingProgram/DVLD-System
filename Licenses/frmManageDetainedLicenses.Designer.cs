namespace DVDLProject
{
    partial class frmManageDetainedLicenses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageDetainedLicenses));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDetainedLicensesRecord = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDetainedLicenseAppData = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.smiAppDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.smiShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.smiShowPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.smiReleaseDetaineLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cbFilterDetainLicense = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRelease = new System.Windows.Forms.Button();
            this.btnDetained = new System.Windows.Forms.Button();
            this.cbIsRelease = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenseAppData)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(506, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 136);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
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
            this.btnClose.Location = new System.Drawing.Point(1014, 549);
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
            this.txtFilter.Location = new System.Drawing.Point(356, 206);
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
            // lblDetainedLicensesRecord
            // 
            this.lblDetainedLicensesRecord.AutoSize = true;
            this.lblDetainedLicensesRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetainedLicensesRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDetainedLicensesRecord.Location = new System.Drawing.Point(157, 549);
            this.lblDetainedLicensesRecord.Name = "lblDetainedLicensesRecord";
            this.lblDetainedLicensesRecord.Size = new System.Drawing.Size(22, 24);
            this.lblDetainedLicensesRecord.TabIndex = 39;
            this.lblDetainedLicensesRecord.Text = "//";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(30, 549);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 24);
            this.label3.TabIndex = 38;
            this.label3.Text = "# Records : ";
            // 
            // dgvDetainedLicenseAppData
            // 
            this.dgvDetainedLicenseAppData.AllowUserToAddRows = false;
            this.dgvDetainedLicenseAppData.AllowUserToDeleteRows = false;
            this.dgvDetainedLicenseAppData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvDetainedLicenseAppData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetainedLicenseAppData.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvDetainedLicenseAppData.Location = new System.Drawing.Point(21, 247);
            this.dgvDetainedLicenseAppData.Name = "dgvDetainedLicenseAppData";
            this.dgvDetainedLicenseAppData.ReadOnly = true;
            this.dgvDetainedLicenseAppData.Size = new System.Drawing.Size(1150, 286);
            this.dgvDetainedLicenseAppData.TabIndex = 37;
            this.dgvDetainedLicenseAppData.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvDetainedLicenseAppData_CellMouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiAppDetails,
            this.smiShowLicense,
            this.smiShowPersonLicensesHistory,
            this.toolStripSeparator6,
            this.smiReleaseDetaineLicense});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(310, 162);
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
            this.smiShowLicense.Text = "Show License ";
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
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(306, 6);
            // 
            // smiReleaseDetaineLicense
            // 
            this.smiReleaseDetaineLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.smiReleaseDetaineLicense.Image = ((System.Drawing.Image)(resources.GetObject("smiReleaseDetaineLicense.Image")));
            this.smiReleaseDetaineLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.smiReleaseDetaineLicense.Name = "smiReleaseDetaineLicense";
            this.smiReleaseDetaineLicense.Size = new System.Drawing.Size(309, 38);
            this.smiReleaseDetaineLicense.Text = "Release Detained License";
            this.smiReleaseDetaineLicense.Click += new System.EventHandler(this.smiReleaseDetaineLicense_Click);
            // 
            // cbFilterDetainLicense
            // 
            this.cbFilterDetainLicense.AutoRoundedCorners = true;
            this.cbFilterDetainLicense.BackColor = System.Drawing.Color.Transparent;
            this.cbFilterDetainLicense.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilterDetainLicense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterDetainLicense.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterDetainLicense.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterDetainLicense.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbFilterDetainLicense.ForeColor = System.Drawing.Color.Black;
            this.cbFilterDetainLicense.ItemHeight = 30;
            this.cbFilterDetainLicense.Items.AddRange(new object[] {
            "None",
            "Detain ID",
            "Is Released",
            "National No.",
            "Full Name",
            "Release Application ID"});
            this.cbFilterDetainLicense.Location = new System.Drawing.Point(161, 203);
            this.cbFilterDetainLicense.Name = "cbFilterDetainLicense";
            this.cbFilterDetainLicense.Size = new System.Drawing.Size(170, 36);
            this.cbFilterDetainLicense.TabIndex = 35;
            this.cbFilterDetainLicense.SelectedIndexChanged += new System.EventHandler(this.cbFilterDetainLicense_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(58, 208);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 24);
            this.label2.TabIndex = 34;
            this.label2.Text = "Filter By: ";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(396, 147);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 53);
            this.label1.TabIndex = 32;
            this.label1.Text = "List Detained License\r\n\r\n";
            // 
            // btnRelease
            // 
            this.btnRelease.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRelease.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelease.Image = ((System.Drawing.Image)(resources.GetObject("btnRelease.Image")));
            this.btnRelease.Location = new System.Drawing.Point(971, 179);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(90, 62);
            this.btnRelease.TabIndex = 42;
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // btnDetained
            // 
            this.btnDetained.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetained.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDetained.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetained.Image = ((System.Drawing.Image)(resources.GetObject("btnDetained.Image")));
            this.btnDetained.Location = new System.Drawing.Point(1081, 179);
            this.btnDetained.Name = "btnDetained";
            this.btnDetained.Size = new System.Drawing.Size(90, 62);
            this.btnDetained.TabIndex = 43;
            this.btnDetained.UseVisualStyleBackColor = true;
            this.btnDetained.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbIsRelease
            // 
            this.cbIsRelease.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIsRelease.FormattingEnabled = true;
            this.cbIsRelease.Items.AddRange(new object[] {
            "No",
            "Yes"});
            this.cbIsRelease.Location = new System.Drawing.Point(356, 211);
            this.cbIsRelease.Name = "cbIsRelease";
            this.cbIsRelease.Size = new System.Drawing.Size(83, 21);
            this.cbIsRelease.TabIndex = 44;
            this.cbIsRelease.Visible = false;
            this.cbIsRelease.SelectedIndexChanged += new System.EventHandler(this.cbIsRelease_SelectedIndexChanged);
            // 
            // frmManageDetainedLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1193, 612);
            this.Controls.Add(this.cbIsRelease);
            this.Controls.Add(this.btnDetained);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblDetainedLicensesRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvDetainedLicenseAppData);
            this.Controls.Add(this.cbFilterDetainLicense);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmManageDetainedLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "List Detained Licenses";
            this.Load += new System.EventHandler(this.frmManageDetainedLicenses_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenseAppData)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnClose;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private System.Windows.Forms.Label lblDetainedLicensesRecord;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvDetainedLicenseAppData;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem smiAppDetails;
        private System.Windows.Forms.ToolStripMenuItem smiShowLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem smiShowPersonLicensesHistory;
        private Guna.UI2.WinForms.Guna2ComboBox cbFilterDetainLicense;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Button btnDetained;
        private System.Windows.Forms.ComboBox cbIsRelease;
        private System.Windows.Forms.ToolStripMenuItem smiReleaseDetaineLicense;
    }
}