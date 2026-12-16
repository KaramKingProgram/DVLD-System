using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmManageDetainedLicenses : Form
    {
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
        }
        DataTable DetainedData;

        private int GetSelectedDetainID()
        {
            return Convert.ToInt32(dgvDetainedLicenseAppData.CurrentRow.Cells["DetainID"].Value);
        }

        private int GetSelectedLicenseID()
        {
            return Convert.ToInt32(dgvDetainedLicenseAppData.CurrentRow.Cells["LicenseID"].Value);
        }
        private void FilterBy(string Filter)
        {
            string CleanFilter = Filter.Trim();

            if (!DetainedData.Columns.Contains(CleanFilter))
                return; // Column doesn't exist

            string safeText = txtFilter.Text.Replace("'", "''");
            DetainedData.DefaultView.RowFilter = $"Convert({CleanFilter}, 'System.String') like '%{safeText}%'";
        }

        private void IsReleaseFilter()
        {
            int DetainStatus = cbIsRelease.SelectedIndex;

            DetainedData.DefaultView.RowFilter =
                $"IsReleased = {DetainStatus}";


        }
        private void cbSelection()
        {
            if (cbFilterDetainLicense.SelectedItem.ToString() != "None" && cbFilterDetainLicense.SelectedItem.ToString() != "Is Released")
            {
                txtFilter.Visible = true;
            }


            if ( cbFilterDetainLicense.SelectedItem.ToString() == "Is Released")
            {
                txtFilter.Visible = false;
            }
            else
            {
                cbIsRelease.Visible = false;
            }


            switch (cbFilterDetainLicense.SelectedItem.ToString())
            {

                case "None":
                    txtFilter.Visible = false;
                    cbIsRelease.Visible = false;
                    break;
                case "Detain ID":

                    FilterBy("DetainID");
                    break;
                case "Full Name":
                    FilterBy("FullName");
                    break;
                case "National No.":
                    FilterBy("NationalNo");
                    break;
                case "Is Released":
                    cbIsRelease.Visible = true;
                    IsReleaseFilter();
                    break;
                case "Release Application ID":

                    FilterBy("ReleaseApplicationID");
                    break;


            }

        }
        private void _LoadDetainedLicensesData()
        {
            DetainedData = clsDetainedLicenses.GetFullDetainedLicensesData();
            dgvDetainedLicenseAppData.DataSource = DetainedData.DefaultView;
            lblDetainedLicensesRecord.Text = DetainedData.Rows.Count.ToString();
        }
        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense releaseDetainedLicense = new frmReleaseDetainedLicense();
            releaseDetainedLicense.ShowDialog();
            _LoadDetainedLicensesData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmDetainLicense detainLicense = new frmDetainLicense();
            detainLicense.ShowDialog();

            _LoadDetainedLicensesData();
        }

        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _LoadDetainedLicensesData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void cbFilterDetainLicense_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void EnabledByStatus()
        {
            if (Convert.ToBoolean(dgvDetainedLicenseAppData.CurrentRow.Cells["IsReleased"].Value)==true)
            {
                smiReleaseDetaineLicense.Enabled = false;
                return;
            }
            smiReleaseDetaineLicense.Enabled = true;
        }
        private void dgvDetainedLicenseAppData_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                

                EnabledByStatus();
                return;
            }
            
        }

        private int GetPersonID()
        {
            return clsPeople.GetPersonID(dgvDetainedLicenseAppData.CurrentRow.Cells["NationalNo"].Value.ToString());
        }
        private void smiAppDetails_Click(object sender, EventArgs e)
        {

            frmPersonDetails personDetails = new frmPersonDetails(GetPersonID());
            personDetails.ShowDialog();

        }

        private void smiShowLicense_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseInfo frmLocalDrivingLicense = new frmLocalDrivingLicenseInfo(GetSelectedLicenseID());
            frmLocalDrivingLicense.ShowDialog();

        }

        private void smiShowPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(GetPersonID());
            showLicensesHistory.ShowDialog();
        }

        private void smiReleaseDetaineLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense releaseDetainedLicense = new frmReleaseDetainedLicense(GetSelectedLicenseID());
            releaseDetainedLicense.ShowDialog();

            _LoadDetainedLicensesData();
        }

        private void cbIsRelease_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsReleaseFilter();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterDetainLicense.SelectedItem == null) return;
            
            string filter = cbFilterDetainLicense.SelectedItem.ToString();

            if (filter == "Detain ID"|| filter == "Detain ID"||filter == "Release Application ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            if (filter == "Full Name")
            {
                if (char.IsNumber(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
    }
}
