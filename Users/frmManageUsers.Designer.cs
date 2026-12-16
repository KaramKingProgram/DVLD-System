namespace DVDLProject
{
    partial class frmManageUsers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageUsers));
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUserRecord = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvUsersData = new System.Windows.Forms.DataGridView();
            this.cbFilterUsers = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbIsActive = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewUser = new Guna.UI2.WinForms.Guna2ImageButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cms = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.smiShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.smiAddNewUser = new System.Windows.Forms.ToolStripMenuItem();
            this.smiEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.smiDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.smiSendEmail = new System.Windows.Forms.ToolStripMenuItem();
            this.smiPhoneCall = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.cms.SuspendLayout();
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
            this.txtFilter.Location = new System.Drawing.Point(327, 317);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.PlaceholderText = "";
            this.txtFilter.SelectedText = "";
            this.txtFilter.Size = new System.Drawing.Size(184, 31);
            this.txtFilter.TabIndex = 19;
            this.txtFilter.Visible = false;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            this.txtFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilter_KeyPress);
            // 
            // lblUserRecord
            // 
            this.lblUserRecord.AutoSize = true;
            this.lblUserRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblUserRecord.Location = new System.Drawing.Point(131, 659);
            this.lblUserRecord.Name = "lblUserRecord";
            this.lblUserRecord.Size = new System.Drawing.Size(22, 24);
            this.lblUserRecord.TabIndex = 18;
            this.lblUserRecord.Text = "//";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(4, 659);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 24);
            this.label3.TabIndex = 17;
            this.label3.Text = "# Records : ";
            // 
            // dgvUsersData
            // 
            this.dgvUsersData.AllowUserToAddRows = false;
            this.dgvUsersData.AllowUserToDeleteRows = false;
            this.dgvUsersData.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvUsersData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsersData.ContextMenuStrip = this.cms;
            this.dgvUsersData.Location = new System.Drawing.Point(12, 357);
            this.dgvUsersData.Name = "dgvUsersData";
            this.dgvUsersData.ReadOnly = true;
            this.dgvUsersData.Size = new System.Drawing.Size(760, 286);
            this.dgvUsersData.TabIndex = 16;
            // 
            // cbFilterUsers
            // 
            this.cbFilterUsers.AutoRoundedCorners = true;
            this.cbFilterUsers.BackColor = System.Drawing.Color.Transparent;
            this.cbFilterUsers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFilterUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterUsers.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterUsers.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFilterUsers.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cbFilterUsers.ForeColor = System.Drawing.Color.Black;
            this.cbFilterUsers.ItemHeight = 30;
            this.cbFilterUsers.Items.AddRange(new object[] {
            "None",
            "User ID",
            "UserName",
            "Person ID",
            "Full Name",
            "Is Active"});
            this.cbFilterUsers.Location = new System.Drawing.Point(132, 314);
            this.cbFilterUsers.Name = "cbFilterUsers";
            this.cbFilterUsers.Size = new System.Drawing.Size(170, 36);
            this.cbFilterUsers.TabIndex = 14;
            this.cbFilterUsers.SelectedIndexChanged += new System.EventHandler(this.cbFilterUsers_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(29, 319);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 24);
            this.label2.TabIndex = 13;
            this.label2.Text = "Filter By: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(218, 222);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 55);
            this.label1.TabIndex = 11;
            this.label1.Text = "Manage Users";
            // 
            // cbIsActive
            // 
            this.cbIsActive.FormattingEnabled = true;
            this.cbIsActive.Items.AddRange(new object[] {
            "All",
            "No",
            "Yes"});
            this.cbIsActive.Location = new System.Drawing.Point(330, 322);
            this.cbIsActive.Name = "cbIsActive";
            this.cbIsActive.Size = new System.Drawing.Size(91, 21);
            this.cbIsActive.TabIndex = 21;
            this.cbIsActive.Visible = false;
            this.cbIsActive.SelectedIndexChanged += new System.EventHandler(this.cbIsActive_SelectedIndexChanged);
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
            this.btnClose.Location = new System.Drawing.Point(616, 656);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(156, 43);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddNewUser
            // 
            this.btnAddNewUser.BackColor = System.Drawing.Color.Transparent;
            this.btnAddNewUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddNewUser.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewUser.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewUser.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewUser.Image")));
            this.btnAddNewUser.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnAddNewUser.ImageRotate = 0F;
            this.btnAddNewUser.Location = new System.Drawing.Point(684, 287);
            this.btnAddNewUser.Name = "btnAddNewUser";
            this.btnAddNewUser.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAddNewUser.Size = new System.Drawing.Size(91, 63);
            this.btnAddNewUser.TabIndex = 15;
            this.btnAddNewUser.Click += new System.EventHandler(this.btnAddNewUser_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(276, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(235, 189);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // cms
            // 
            this.cms.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cms.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cms.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.cms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.smiShowDetails,
            this.toolStripSeparator1,
            this.smiAddNewUser,
            this.smiEdit,
            this.smiDelete,
            this.toolStripMenuItem1,
            this.toolStripSeparator2,
            this.smiPhoneCall,
            this.smiSendEmail});
            this.cms.Name = "cms";
            this.cms.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.cms.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.cms.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.cms.RenderStyle.ColorTable = null;
            this.cms.RenderStyle.RoundedEdges = true;
            this.cms.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.cms.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cms.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.cms.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.cms.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.cms.Size = new System.Drawing.Size(244, 276);
            this.cms.Text = "Show Details";
            // 
            // smiShowDetails
            // 
            this.smiShowDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smiShowDetails.Image = ((System.Drawing.Image)(resources.GetObject("smiShowDetails.Image")));
            this.smiShowDetails.Name = "smiShowDetails";
            this.smiShowDetails.Size = new System.Drawing.Size(243, 34);
            this.smiShowDetails.Text = "Show Details";
            this.smiShowDetails.Click += new System.EventHandler(this.smiShowDetails_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(213, 6);
            // 
            // smiAddNewUser
            // 
            this.smiAddNewUser.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.smiAddNewUser.Image = ((System.Drawing.Image)(resources.GetObject("smiAddNewUser.Image")));
            this.smiAddNewUser.Name = "smiAddNewUser";
            this.smiAddNewUser.Size = new System.Drawing.Size(216, 34);
            this.smiAddNewUser.Text = "Add New User";
            this.smiAddNewUser.Click += new System.EventHandler(this.smiAddNewUser_Click);
            // 
            // smiEdit
            // 
            this.smiEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.smiEdit.Image = ((System.Drawing.Image)(resources.GetObject("smiEdit.Image")));
            this.smiEdit.Name = "smiEdit";
            this.smiEdit.Size = new System.Drawing.Size(216, 34);
            this.smiEdit.Text = "Edit";
            this.smiEdit.Click += new System.EventHandler(this.smiEdit_Click);
            // 
            // smiDelete
            // 
            this.smiDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.smiDelete.Image = ((System.Drawing.Image)(resources.GetObject("smiDelete.Image")));
            this.smiDelete.Name = "smiDelete";
            this.smiDelete.Size = new System.Drawing.Size(216, 34);
            this.smiDelete.Text = "Delete";
            this.smiDelete.Click += new System.EventHandler(this.smiDelete_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(213, 6);
            // 
            // smiSendEmail
            // 
            this.smiSendEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.smiSendEmail.Image = ((System.Drawing.Image)(resources.GetObject("smiSendEmail.Image")));
            this.smiSendEmail.Name = "smiSendEmail";
            this.smiSendEmail.Size = new System.Drawing.Size(216, 34);
            this.smiSendEmail.Text = "Send Email";
            this.smiSendEmail.Click += new System.EventHandler(this.smiSendEmail_Click);
            // 
            // smiPhoneCall
            // 
            this.smiPhoneCall.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.smiPhoneCall.Image = ((System.Drawing.Image)(resources.GetObject("smiPhoneCall.Image")));
            this.smiPhoneCall.Name = "smiPhoneCall";
            this.smiPhoneCall.Size = new System.Drawing.Size(216, 34);
            this.smiPhoneCall.Text = "Phone Call";
            this.smiPhoneCall.Click += new System.EventHandler(this.smiPhoneCall_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(243, 34);
            this.toolStripMenuItem1.Text = "Change Password";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // frmManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 711);
            this.Controls.Add(this.cbIsActive);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lblUserRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvUsersData);
            this.Controls.Add(this.btnAddNewUser);
            this.Controls.Add(this.cbFilterUsers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmManageUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManageUsers";
            this.Load += new System.EventHandler(this.frmManageUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.cms.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private System.Windows.Forms.Label lblUserRecord;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvUsersData;
        private Guna.UI2.WinForms.Guna2ImageButton btnAddNewUser;
        private Guna.UI2.WinForms.Guna2ComboBox cbFilterUsers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbIsActive;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip cms;
        private System.Windows.Forms.ToolStripMenuItem smiShowDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem smiAddNewUser;
        private System.Windows.Forms.ToolStripMenuItem smiEdit;
        private System.Windows.Forms.ToolStripMenuItem smiDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem smiSendEmail;
        private System.Windows.Forms.ToolStripMenuItem smiPhoneCall;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
    }
}