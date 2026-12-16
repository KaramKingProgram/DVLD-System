namespace DVDLProject
{
    partial class ucLicenseFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucLicenseFilter));
            this.ucDriverLicenseInfo1 = new DVDLProject.ucDriverLicenseInfo();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLicenseSearch = new System.Windows.Forms.Button();
            this.txtLicenseFilterbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ucDriverLicenseInfo1
            // 
            this.ucDriverLicenseInfo1.LicenseID = 0;
            this.ucDriverLicenseInfo1.Location = new System.Drawing.Point(13, 115);
            this.ucDriverLicenseInfo1.Name = "ucDriverLicenseInfo1";
            this.ucDriverLicenseInfo1.Size = new System.Drawing.Size(1001, 461);
            this.ucDriverLicenseInfo1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLicenseSearch);
            this.groupBox1.Controls.Add(this.txtLicenseFilterbox);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(13, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(680, 90);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // btnLicenseSearch
            // 
            this.btnLicenseSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLicenseSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLicenseSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLicenseSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLicenseSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnLicenseSearch.Image")));
            this.btnLicenseSearch.Location = new System.Drawing.Point(575, 19);
            this.btnLicenseSearch.Name = "btnLicenseSearch";
            this.btnLicenseSearch.Size = new System.Drawing.Size(99, 65);
            this.btnLicenseSearch.TabIndex = 3;
            this.btnLicenseSearch.UseVisualStyleBackColor = true;
            this.btnLicenseSearch.Click += new System.EventHandler(this.btnLicenseSearch_Click);
            // 
            // txtLicenseFilterbox
            // 
            this.txtLicenseFilterbox.Location = new System.Drawing.Point(169, 36);
            this.txtLicenseFilterbox.Name = "txtLicenseFilterbox";
            this.txtLicenseFilterbox.Size = new System.Drawing.Size(368, 29);
            this.txtLicenseFilterbox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "License ID : ";
            // 
            // ucLicenseFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ucDriverLicenseInfo1);
            this.Name = "ucLicenseFilter";
            this.Size = new System.Drawing.Size(1026, 579);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ucDriverLicenseInfo ucDriverLicenseInfo1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnLicenseSearch;
        private System.Windows.Forms.TextBox txtLicenseFilterbox;
        private System.Windows.Forms.Label label1;
    }
}
