using DVDL_BuissnesLayer;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class ucUserAndFilter : UserControl
    {
        public ucUserAndFilter()
        {

            InitializeComponent();

            
        }
        public int PersonID { get; set; } = -1;

  
        public void SetPersonID(int PersonID)
        {
           
            this.PersonID = PersonID;

            if (this.PersonID != -1)
            {
                if (!clsPeople.IsPersonExist(this.PersonID))
                {
 MessageBox.Show("No Person With " + this.PersonID.ToString() + " = " + txtFilterbox.Text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                    
                   
                }
               personDetails1.PersonID = this.PersonID;
               txtFilterbox.Text = personDetails1.PersonID.ToString();
              
               gbFilter.Enabled = false;
            }
        }
        private bool FilterPerson()
        {
            if(txtFilterbox.Text == string.Empty)
            {
                MessageBox.Show("There Is No Person To Search it, Please choice a person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
           else if (cbPersonFilter.SelectedItem.ToString() == "National No.")
            {
                PersonID = clsPeople.GetPersonID(txtFilterbox.Text);

                  return true;
            }else if (cbPersonFilter.SelectedItem.ToString() == "Person ID")
            {
                PersonID = Convert.ToInt32(txtFilterbox.Text);

                return true;
            }

            return false;
        }

        private void cbPersonFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void txtFilterbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbPersonFilter.SelectedItem == null) return;

            string filter = cbPersonFilter.SelectedItem.ToString();

            if (filter == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
         
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (!FilterPerson()) { return; };
          
            if (clsPeople.IsPersonExist(PersonID)) {
            
                personDetails1.PersonID = PersonID;
                return;
            }
            MessageBox.Show("No Person With " + cbPersonFilter.SelectedItem.ToString() + " = " + txtFilterbox.Text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAdd_EditPerson frmAdd = new frmAdd_EditPerson(-1);
            frmAdd.DataBack += FrmAdd_DataBack;
            frmAdd.ShowDialog();


        }

        private void FrmAdd_DataBack(object sender, int PersonID)
        {
            txtFilterbox.Text = PersonID.ToString();
            this.PersonID = PersonID;
           personDetails1.PersonID = (PersonID);

        }

     
        private void ucUserAndFilter_Load(object sender, EventArgs e)
        {
            cbPersonFilter.SelectedIndex = 0;
           
          
        }
    }
}
