using DVDL_BuissnesLayer;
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
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }

       private DataTable dt; 

        private void RefreshData()
        {
 dt = clsPeople.GetAllPeropleData();

            dgvPeopleData.DataSource = dt;

            lblPersonRecord.Text = dt.Rows.Count.ToString();
        }
        private void LoadPeopleData()
        {
            RefreshData();
        }

        private void FilterBy(string Filter)
        {
            string CleanFilter = Filter.Trim();

            if (!dt.Columns.Contains(CleanFilter))
                return; // Column doesn't exist

            string safeText = txtFilter.Text.Replace("'", "''");
            dt.DefaultView.RowFilter = $"Convert({CleanFilter}, 'System.String') like '%{safeText}%'";
        }

        private void cbSelection()
        {
            if (cbFilterPeople.SelectedItem.ToString() != "None")
            {
                txtFilter.Visible = true;

            }
            switch (cbFilterPeople.SelectedItem.ToString()) {
            
                case "None":
                    txtFilter.Visible = false;  
                    break;
                    case "Person ID":

                    FilterBy("PersonID");
                    break;
                case "National No":
                    FilterBy("NationalNo");
                    break;
                case "First Name":
                    FilterBy("FirstName");
                    break;
                case "Second Name":
                    FilterBy("SecondName");
                    break;
                case "Third Name":
                    FilterBy("ThirdName");
                    break;
                case "Last Name":
                    FilterBy("LastName");
                    break;
                case "Nationality":
                    FilterBy("Nationality");
                    break;
                case "Gender":
                    FilterBy("Gender");
                    break;
                case "Phone":
                    FilterBy("Phone");
                    break;
                case "Email":
                    FilterBy("Email");
                    break;





            }

        }
        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            LoadPeopleData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void cbFilterPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSelection();


        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterPeople.SelectedItem == null) return;

            string filter = cbFilterPeople.SelectedItem.ToString();

            if (filter == "Person ID" || filter == "Phone")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void ShowPersonDetails()
        {
            if (dgvPeopleData.Rows.Count == 0)
            {
                MessageBox.Show("There is No Person Here", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvPeopleData.CurrentRow == null)
            {
                MessageBox.Show("There is No Person Selected", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int personSelected = Convert.ToInt32(
                dgvPeopleData.CurrentRow.Cells["PersonID"].Value
            );

            frmPersonDetails frm = new frmPersonDetails(personSelected);
            frm.ShowDialog();
        }

        private void smiShowDetails_Click(object sender, EventArgs e)
        {
            ShowPersonDetails();
        }

        private void AddNew()
        {
   frmAdd_EditPerson add_EditPerson = new frmAdd_EditPerson(-1);
            add_EditPerson.ShowDialog();
            RefreshData();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddNew();
        }

        private void smiAddNewPerson_Click(object sender, EventArgs e)
        {
            AddNew();
        }

        private int PersonSelectedByUser()
        {
         if (dgvPeopleData.Rows.Count == 0)
            {
                MessageBox.Show("There is No Person Here", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            if (dgvPeopleData.CurrentRow == null)
            {
                MessageBox.Show("There is No Person Selected", "",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            int personSelected = Convert.ToInt32(
                dgvPeopleData.CurrentRow.Cells["PersonID"].Value
            );

            return personSelected;
        }

        private void smiEdit_Click(object sender, EventArgs e)
        {
            

            frmAdd_EditPerson frm = new frmAdd_EditPerson(PersonSelectedByUser());
            frm.ShowDialog();
            RefreshData();
        }

        private void smiDelete_Click(object sender, EventArgs e)
        {

            int PersonSelected = PersonSelectedByUser();

            clsPeople.Delete(PersonSelected);

            MessageBox.Show("Deleted Person With ID [" + PersonSelected + "] was Successfully","",MessageBoxButtons.OK, MessageBoxIcon.Information);

            RefreshData();
        }

        private void smiSendEmail_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Fetures Not Implemanted Yet!!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void smiPhoneCall_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Fetures Not Implemanted Yet!!", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
