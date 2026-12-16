namespace DVDLProject
{
    partial class frmManageDrivers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageDrivers));
            this.label1 = new System.Windows.Forms.Label();
            this.dgvManageDrivers = new System.Windows.Forms.DataGridView();
            this.pbDrivers = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblDriversRecord = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.cbFilterDrivers = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.smiAppDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.smiShowPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageDrivers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDrivers)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(337, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 42);
            this.label1.TabIndex = 1;
            this.label1.Text = "Manage Drivers";
            // 
            // dgvManageDrivers
            // 
            this.dgvManageDrivers.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvManageDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManageDrivers.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvManageDrivers.Location = new System.Drawing.Point(29, 283);
            this.dgvManageDrivers.Name = "dgvManageDrivers";
            this.dgvManageDrivers.Size = new System.Drawing.Size(920, 283);
            this.dgvManageDrivers.TabIndex = 2;
            // 
            // pbDrivers
            // 
            this.pbDrivers.Image = ((System.Drawing.Image)(resources.GetObject("pbDrivers.Image")));
            this.pbDrivers.Location = new System.Drawing.Point(304, -1);
            this.pbDrivers.Name = "pbDrivers";
            this.pbDrivers.Size = new System.Drawing.Size(362, 158);
            this.pbDrivers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbDrivers.TabIndex = 0;
            this.pbDrivers.TabStop = false;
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
            this.btnClose.Location = new System.Drawing.Point(789, 572);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(156, 43);
            this.btnClose.TabIndex = 34;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblDriversRecord
            // 
            this.lblDriversRecord.AutoSize = true;
            this.lblDriversRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDriversRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblDriversRecord.Location = new System.Drawing.Point(154, 582);
            this.lblDriversRecord.Name = "lblDriversRecord";
            this.lblDriversRecord.Size = new System.Drawing.Size(22, 24);
            this.lblDriversRecord.TabIndex = 33;
            this.lblDriversRecord.Text = "//";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(25, 582);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 24);
            this.label3.TabIndex = 32;
            this.label3.Text = "# Records : ";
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
            this.txtFilter.Location = new System.Drawing.Point(280, 245);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.PlaceholderText = "";
            this.txtFilter.SelectedText = "";
            this.txtFilter.Size = new System.Drawing.Size(184, 31);
            this.txtFilter.TabIndex = 37;
            this.txtFilter.Visible = false;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // cbFilterDrivers
            // 
            this.cbFilterDrivers.AutoRoundedCorners = true;
            this.cbFilterDrivers.BackColor = System.Drawing.Color.Transparent;
            this.cbFilterDrivers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilterDrivers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterDrivers.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterDrivers.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterDrivers.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbFilterDrivers.ForeColor = System.Drawing.Color.Black;
            this.cbFilterDrivers.ItemHeight = 30;
            this.cbFilterDrivers.Items.AddRange(new object[] {
            "None",
            "Driver ID",
            "National No.",
            "Full Name",
            "Person ID"});
            this.cbFilterDrivers.Location = new System.Drawing.Point(119, 240);
            this.cbFilterDrivers.Name = "cbFilterDrivers";
            this.cbFilterDrivers.Size = new System.Drawing.Size(144, 36);
            this.cbFilterDrivers.TabIndex = 36;
            this.cbFilterDrivers.SelectedIndexChanged += new System.EventHandler(this.cbFilterDrivers_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(28, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 20);
            this.label2.TabIndex = 35;
            this.label2.Text = "Filter By: ";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiAppDetails,
            this.smiShowPersonLicensesHistory});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(310, 80);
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
            // frmManageDrivers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(971, 639);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.cbFilterDrivers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblDriversRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvManageDrivers);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbDrivers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmManageDrivers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Drivers";
            this.Load += new System.EventHandler(this.frmManageDrivers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageDrivers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDrivers)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbDrivers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvManageDrivers;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblDriversRecord;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private Guna.UI2.WinForms.Guna2ComboBox cbFilterDrivers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem smiAppDetails;
        private System.Windows.Forms.ToolStripMenuItem smiShowPersonLicensesHistory;
    }
}