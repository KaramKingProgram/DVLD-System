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
using static DVDL_BuissnesLayer.clsPeople;

namespace DVDLProject
{
    public partial class frmAdd_EditUsers : Form
    {
        public frmAdd_EditUsers(int UserID)
        {
            InitializeComponent();
            if (UserID != -1) {
                Mode = enMode.Update;
                this.UserID = UserID;
            
            }
            else
            {
                Mode = enMode.AddNew;
            }
        }
        enum enMode { AddNew =  0 ,Update = 1}
        enMode Mode = enMode.AddNew;

        private int UserID = -1;

        private clsUsers Users;

        private void _LoadUserData()
        {
            if (Mode == enMode.AddNew)
            {
                lblAddEditUsers.Text = "Add New User";

                Users = new clsUsers();
                return;

            }

            Users = clsUsers.FindByID(UserID);

            lblAddEditUsers.Text = "Update User";

            lblUserID.Text = Users.UserID.ToString();
            txtUserName.Text = Users.UserName.ToString();
            txtPassword.Text = Users.Password.ToString();   
            txtConfirm.Text = Users.Password.ToString();
            cbIsActive.Checked = Users.IsActive;

            //ucUserAndFilter1.PersonID = Users.PersonID;
            
            ucUserAndFilter1.SetPersonID(Users.PersonID);

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool CheckedUser = false;
        private bool checkUser()
        {
if (!clsUsers.IsUser(ucUserAndFilter1.PersonID)|| Mode == enMode.Update)
            {
                tcUsers.SelectedIndex = 1;
                return true;
            }
            MessageBox.Show("Selected Person With ID = " + ucUserAndFilter1.PersonID.ToString() + " is Already has a user,choose another one.",
                "Select another person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        private void btnNextStep_Click(object sender, EventArgs e)
        {
            if (ucUserAndFilter1.PersonID <= 0)
            {
 tcUsers.SelectedIndex = 0;
                MessageBox.Show("Please Choose A Person", "Enter a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (checkUser() )
            {
                tcUsers.SelectedIndex++;
                CheckedUser = true;
                return;
            }

                
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            tcUsers.SelectedIndex = 0;
        }

        private void frmAddNewUsers_Load(object sender, EventArgs e)
        {
            _LoadUserData();
        }
        private void EmptyFieldMessage(TextBox text)
        {
 if (string.IsNullOrEmpty(text.Text)) {
                errorProvider1.SetError(text,"User Name cannot be blank");
                return;
            }
            else
            {
                errorProvider1.SetError(text, string.Empty);
            }
        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            EmptyFieldMessage(txtUserName);
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            EmptyFieldMessage(txtPassword);
        }

        private void txtConfirm_Validating(object sender, CancelEventArgs e)
        {
            EmptyFieldMessage(txtConfirm);

            if (txtConfirm.Text != txtPassword.Text) {                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          

                errorProvider1.SetError(txtConfirm,"Password Confirmation dose not match the Password!");

            }
            else
            {
                errorProvider1.SetError(txtConfirm,string.Empty);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.CheckedUser&&Mode == enMode.AddNew)
            {
                MessageBox.Show("Saved was Faild because No Person Choice Yet!!","SAVE MESSAGE",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(txtUserName.Text == string.Empty || txtPassword.Text == string.Empty)
            {
                MessageBox.Show("Saved was Faild because Field/s Is blank or empty!!", "SAVE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Users.PersonID = ucUserAndFilter1.PersonID;
            Users.UserName = txtUserName.Text;
            Users.Password = txtPassword.Text;
            Users.IsActive = cbIsActive.Checked;


            if (this.Users.Save())
            {
                Mode = enMode.Update;
                MessageBox.Show("Saved Was Successfully", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.UserID = Users.UserID;
                lblUserID.Text = this.UserID.ToString();
                lblAddEditUsers.Text = "Update User";

            }
            else
            {
                MessageBox.Show("Saved User was Faild :(", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

    }
}
