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
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();

        }
  private DataTable data = new DataTable();

        private int SelectedUser()
        {
            return Convert.ToInt32(dgvUsersData.CurrentRow.Cells["UserID"].Value);
            
                
        } 
        private void RefreshUserData()
        {
            data = clsUsers.GetAll();
            dgvUsersData.DataSource = data;

            lblUserRecord.Text = data.Rows.Count.ToString();
        }

        private void FilterBy(string Filter)
        {
            string CleanFilter = Filter.Trim();

            if (!data.Columns.Contains(CleanFilter))
                return; // Column doesn't exist

            string safeText = txtFilter.Text.Replace("'", "''");
            data.DefaultView.RowFilter = $"Convert({CleanFilter}, 'System.String') like '%{safeText}%'";
        }

        private void IsActiveFilter(string Filter)
        {
            

            

            if(Filter == "No")
            {
                data.DefaultView.RowFilter = $"IsActive = 0";
            }else if(Filter == "Yes")
            {
                data.DefaultView.RowFilter = $"IsActive = 1";
            }
            else
            {
                data.DefaultView.RowFilter = $"IsActive = 1 or IsActive = 0";
            }
        }
        private void cbSelection()
        {
            if (cbFilterUsers.SelectedItem.ToString() != "None" && cbFilterUsers.SelectedItem.ToString() != "Is Active")
            {
                txtFilter.Visible = true;
                cbIsActive.Visible = false;
            }
            if (cbFilterUsers.SelectedItem.ToString() == "Is Active")
            {
                cbIsActive.Visible = true;
                txtFilter.Visible = false;
            }
            switch (cbFilterUsers.SelectedItem.ToString())
            {

                case "None":
                    txtFilter.Visible = false;
                    cbIsActive.Visible = false;
                    break;
                case "User ID":

                    FilterBy("UserID");
                    break;
                case "UserName":
                    FilterBy("UserName");
                    break;
                case "Person ID":
                    FilterBy("PersonID");
                    break;
                case "Full Name":
                    FilterBy("FullName");
                    break;
                case "Is Active":
                    FilterBy("IsActive");
                   
                    break;



            }

        }
        private void LoadData()
        {
            RefreshUserData();
           


        }
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            RefreshUserData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsActiveFilter(cbIsActive.SelectedItem.ToString());
              


        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (cbFilterUsers.SelectedItem == null) return;

            string filter = cbFilterUsers.SelectedItem.ToString();

            if (filter == "Person ID" || filter == "User ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            if (filter == "Full Name")
            {
                if (char.IsNumber(e.KeyChar))
                {
                    e.Handled= true;
                }
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void AddNew()
        {
   frmAdd_EditUsers frmAdd = new frmAdd_EditUsers(-1);
            frmAdd.ShowDialog();

            RefreshUserData();
        }
        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            AddNew();
        }

        private void ShowUserDetails()
        {
            if (dgvUsersData.Rows.Count == 0)
            {
                MessageBox.Show("There is No Users Here", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvUsersData.CurrentRow == null)
            {
                MessageBox.Show("There is No User Selected", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

           

  frmUserDetails frmUserDetails = new frmUserDetails(SelectedUser());
            frmUserDetails.ShowDialog();
        }
        private void smiShowDetails_Click(object sender, EventArgs e)
        {

            ShowUserDetails();
        }

        private void smiAddNewUser_Click(object sender, EventArgs e)
        {
            AddNew();
            RefreshUserData();
        }

        private void EditUser()
        {
            
            frmAdd_EditUsers frmAdd_Edit = new frmAdd_EditUsers(SelectedUser());
            frmAdd_Edit.ShowDialog();
        }
        private void smiEdit_Click(object sender, EventArgs e)
        {
            EditUser();
            RefreshUserData();
        }

        private void DeleteUser()
        {
           

            if (clsUsers.Delete(SelectedUser())) {
            MessageBox.Show("Deleted User With ID ["+ SelectedUser().ToString()+"] Was Successfuly :)","DELETE MESSAGE",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show("Deleted User With ID [" + SelectedUser().ToString() + "] Was Faild :(", "DELETE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void smiDelete_Click(object sender, EventArgs e)
        {
            DeleteUser();
            RefreshUserData();
        }

        private void smiSendEmail_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Fetures Not Implemanted Yet!!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void smiPhoneCall_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Fetures Not Implemanted Yet!!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmChangePassword changePassword = new frmChangePassword(SelectedUser());
            changePassword.ShowDialog();

        }
    }
}
