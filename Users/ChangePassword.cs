using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmChangePassword : Form
    {
       private int UserID = 0;
        private clsUsers Users = null;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            this.UserID = UserID;

        }

   

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text)) {

                errorProvider1.SetError(txtNewPassword, "This Filed Must Be Full!!");

            }
            else
            {
                errorProvider1.SetError(txtNewPassword,string.Empty);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {

                errorProvider1.SetError(txtConfirmPassword, "This Filed Must Be Full!!");

            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, string.Empty);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsCurrentPass)
            {
                MessageBox.Show("Current Password Is Wrong!!", "Wrong Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtNewPassword.Text != null && txtConfirmPassword.Text != null && txtNewPassword.Text.Trim() == txtConfirmPassword.Text.Trim()) {

                Users.Password = txtConfirmPassword.Text.Trim();

                if (Users.Save())
                {
                    MessageBox.Show("Changed Password was Successfully","",MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                else
                {
                    MessageBox.Show("Changed Password was Faild", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            
            }

            MessageBox.Show("Invalid Password Input/s Or field/s is empty", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        bool IsCurrentPass= false;
        private void txtCurrentPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtCurrentPassword.Text != Users.Password)
            {
                errorProvider1.SetError(txtCurrentPassword, "Current Password Is Wrong!!");
                IsCurrentPass = false;
                txtCurrentPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, string.Empty);
                IsCurrentPass = true;
            }
        }

        private void LoadData()
        {
            Users = clsUsers.FindByID(UserID);
            if(Users == null)
            {
                MessageBox.Show("No User Found", "USER MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            userDetails1.UserID = UserID;
        }
        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
