using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmManageInternationalDrivingLicense : Form
    {
        public frmManageInternationalDrivingLicense()
        {
            InitializeComponent();
        }
        private DataTable LocalAppdata;
        private int LDLAppIDSelected()
        {
            if (dgvInternationalLicenseAppData.CurrentRow == null)
            {
                return 0;
            }
            return Convert.ToInt32(dgvInternationalLicenseAppData.CurrentRow.Cells["ApplicationID"].Value);
        }

        private int InterLicenseIDSelected()
        {
            if (dgvInternationalLicenseAppData.CurrentRow == null)
            {
                return 0;
            }
            return Convert.ToInt32(dgvInternationalLicenseAppData.CurrentRow.Cells["InternationalLicenseID"].Value);
        }

        private int DriverIDSelected()
        {
            if (dgvInternationalLicenseAppData.CurrentRow == null)
            {
                return 0;
            }
            return Convert.ToInt32(dgvInternationalLicenseAppData.CurrentRow.Cells["DriverID"].Value);
        }

        private void FilterBy(string Filter)
        {
            string CleanFilter = Filter.Trim();

            if (!LocalAppdata.Columns.Contains(CleanFilter))
                return; // Column doesn't exist

            string safeText = txtFilter.Text.Replace("'", "''");
            LocalAppdata.DefaultView.RowFilter = $"Convert({CleanFilter}, 'System.String') like '%{safeText}%'";
        }

        private void cbSelection()
        {
            if (cbFilterInterLicenseLicense.SelectedItem.ToString() != "None")
            {
                txtFilter.Visible = true;

            }

            switch (cbFilterInterLicenseLicense.SelectedItem.ToString())
            {

                case "None":
                    txtFilter.Visible = false;

                    break;
                case "int.License ID":

                    FilterBy("InternationalLicenseID");
                    break;
                case "Driver ID":
                    FilterBy("DriverID");
                    break;
                case "License ID":
                    FilterBy("IssuedUsingLocalLicenseID");
                    break;
                


            }

        }
        private void _LoadAppData()
        {
            LocalAppdata = clsInternationalLicenses.GetAll();

            dgvInternationalLicenseAppData.DataSource = LocalAppdata;


            lblInternationalLicensesRecord.Text = LocalAppdata.Rows.Count.ToString();
        }

        private void btnAddNewInterDrivingLicense_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApp internationalLicenseApp = new frmNewInternationalLicenseApp();
            internationalLicenseApp.ShowDialog();
            _LoadAppData();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterInterLicenseLicense.SelectedItem == null) return;
           
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
  e.Handled = true;
            }
                  
           
            
        }

        private void cbFilterInterLicenseLicense_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private int PersonIDSelected()
        {
            return clsDrivers.FindByID(DriverIDSelected()).PersonID;
        }
        private void smiAppDetails_Click(object sender, EventArgs e)
        {
            frmPersonDetails frmPerson = new frmPersonDetails(PersonIDSelected());
            frmPerson.ShowDialog();

        }

        private void smiShowLicense_Click(object sender, EventArgs e)
        {
            frmInternationalDriverInfo frmInternational = new frmInternationalDriverInfo(InterLicenseIDSelected());
            frmInternational.ShowDialog();
        }

        private void smiShowPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(PersonIDSelected());
            showLicensesHistory.ShowDialog();
        }

        private void frmManageInternationalDrivingLicense_Load(object sender, EventArgs e)
        {
            _LoadAppData();
        }
    }
}
