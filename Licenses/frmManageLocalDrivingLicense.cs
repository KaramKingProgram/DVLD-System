using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmManageLocalDrivingLicense : Form
    {
        public frmManageLocalDrivingLicense()
        {
            InitializeComponent();
        }
        private DataTable LocalAppdata;

        private string GetSelectedStatus()
        {
            return dgvLocalDrivingLicenseAppData.CurrentRow.Cells["Status"].Value.ToString();
        }

        private bool IsAllTestCompleted()
        {
            DataTable data = clsApplications.GetApplicationsDetailsByLDLAppID(LDLAppIDSelected());

            int TestPassed = Convert.ToInt32(data.Rows[0]["PassedTestCount"]);

            smiVisionTest.Enabled = false;
            smiStreetTest.Enabled = false;
            smiWrittenTest.Enabled = false;
            switch (TestPassed)
            {
                case 0:
                    smiVisionTest.Enabled = true;
                    break;
                case 1:
                    smiWrittenTest.Enabled = true;
                    break;
                case 2:
                    smiStreetTest.Enabled = true;
                    break;
                case 3:

                    return true;

            }
            return TestPassed == 3;
        }
            private void EnabledByStatus()
        {
            string StatusType = GetSelectedStatus();

            // فعّل الكل أولاً
            smiEditApplication.Enabled = true;
            smiDeleteApp.Enabled = true;
            smiCancelApp.Enabled = true;
            smiSchduleTest.Enabled = true;
            smiIssueLicense.Enabled = true;
            smiShowLicense.Enabled = true;
            
            switch (StatusType)
            {
                case "Completed":
                    smiEditApplication.Enabled = false;
                    smiDeleteApp.Enabled = false;
                    smiCancelApp.Enabled = false;
                    smiSchduleTest.Enabled = false;
                    smiIssueLicense.Enabled = false;
                    break;

                case "New":
                    smiShowLicense.Enabled = false;
                    if (IsAllTestCompleted() == true)
                    {
                        smiSchduleTest.Enabled = false;
                        smiIssueLicense.Enabled = true;
                        return;
                    }
                    smiIssueLicense.Enabled = false;
                  
                    break;

                case "Cancelled":
                    smiEditApplication.Enabled = false;
                    smiCancelApp.Enabled = false;
                    smiSchduleTest.Enabled = false;
                    smiIssueLicense.Enabled = false;
                    smiShowLicense.Enabled = false;
                    break;
            }
        }

        private int LDLAppIDSelected()
        {
            if (dgvLocalDrivingLicenseAppData.CurrentRow == null)
            {
                return 0;
            }
            return Convert.ToInt32(dgvLocalDrivingLicenseAppData.CurrentRow.Cells["L.D.LAppID"].Value) ;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
            if (cbFilterLocalLicense.SelectedItem.ToString() != "None")
            {
                txtFilter.Visible = true;
             
            }
          
            switch (cbFilterLocalLicense.SelectedItem.ToString())
            {

                case "None":
                    txtFilter.Visible = false;
                   
                    break;
                case "L.D.LAppID":

                    FilterBy("L.D.LAppID");
                    break;
                case "Full Name":
                    FilterBy("FullName");
                    break;
                case "National No.":
                    FilterBy("NationalNo");
                    break;
                case "Status":
                    FilterBy("Status");
                    break;


            }

        }
        private void _LoadAppData()
        {
            LocalAppdata = clsApplications.GetAll();

dgvLocalDrivingLicenseAppData.DataSource = LocalAppdata;


            lblLocalLicensesRecord.Text = LocalAppdata.Rows.Count.ToString();
        }
        private void frmManageLocalDrivingLicense_Load(object sender, EventArgs e)
        {

            _LoadAppData();


        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (cbFilterLocalLicense.SelectedItem == null) return;

            string filter = cbFilterLocalLicense.SelectedItem.ToString();

            if (filter == "L.D.LAppID")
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

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void cbFilterLocalLicense_SelectedIndexChanged(object sender, EventArgs e)
        {
 cbSelection();
        }

        private void btnAddNewLocalDrivingLicense_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApp newLocalDrivingLicenseApp = new frmNewLocalDrivingLicenseApp();
            newLocalDrivingLicenseApp.ShowDialog();

            _LoadAppData();
        }

        private void ShowAppDetails()
        {
            if (!CheckLDLAppID()) return;

 frmLocalDrivingLicenseAppInfo drivingLicenseAppInfo = new frmLocalDrivingLicenseAppInfo(LDLAppIDSelected());
            drivingLicenseAppInfo.ShowDialog();
        }
        private void smiAppDetails_Click(object sender, EventArgs e)
        {
            ShowAppDetails();

        }

      private bool CheckLDLAppID()
        {
 if (LDLAppIDSelected() <= 0) {

                MessageBox.Show("Application not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }
            return true;
        }

        private bool IsStatusCompleted()
        {
           if (LocalAppdata.Rows.Count == 0) return false;

            string status = dgvLocalDrivingLicenseAppData.CurrentRow.Cells["Status"].Value.ToString();

            return status == "Completed";
        }
        private void DeleteApp()
        {
           



            if (MessageBox.Show("Are you sure you want to delete this application?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
           if(clsLocalLicenseApp.Delete(LDLAppIDSelected()))
            {
                MessageBox.Show("Application deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        { 
            if (!CheckLDLAppID()) return;
            DeleteApp();
            _LoadAppData();
        }


        private void CancelledAppStatus()
        {
        

          
            int AppID = clsLocalLicenseApp.FindByID(LDLAppIDSelected()).ApplicationID;



            clsApplications.ChangeAppStatus(AppID, 2);

        }
        private void smiCancelApp_Click(object sender, EventArgs e)
        { 
            if (!CheckLDLAppID()) return;
            CancelledAppStatus();
            _LoadAppData();
        }

        private void dgvLocalDrivingLicenseAppData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            ShowAppDetails();

        }

        private void dgvLocalDrivingLicenseAppData_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLocalDrivingLicenseAppData.ClearSelection();
                dgvLocalDrivingLicenseAppData.Rows[e.RowIndex].Selected = true;
                dgvLocalDrivingLicenseAppData.CurrentCell = dgvLocalDrivingLicenseAppData.Rows[e.RowIndex].Cells[0];

                EnabledByStatus(); 
            }
        }

        private void smiVisionTest_Click(object sender, EventArgs e)
        {
            frmTestsScreen testsScreen = new frmTestsScreen(LDLAppIDSelected(), 1);
            testsScreen.ShowDialog();
            _LoadAppData();
        }

        private void smiWrittenTest_Click(object sender, EventArgs e)
        {
            frmTestsScreen testsScreen = new frmTestsScreen(LDLAppIDSelected(), 2);
            testsScreen.ShowDialog();
            _LoadAppData();
        }

        private void smiStreetTest_Click(object sender, EventArgs e)
        {
            frmTestsScreen testsScreen = new frmTestsScreen(LDLAppIDSelected(), 3);
            testsScreen.ShowDialog();
            _LoadAppData();
        }

        private void smiIssueLicense_Click(object sender, EventArgs e)
        {
            frmIssueDLFirstTime issueDLFirstTime = new frmIssueDLFirstTime(this.LDLAppIDSelected());
            issueDLFirstTime.ShowDialog();


            _LoadAppData();



        }

        private void smiShowLicense_Click(object sender, EventArgs e)
        {
            int AppID = clsLocalLicenseApp.FindByID(LDLAppIDSelected()).ApplicationID;

            frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(clsLicenses.GetLicenseIDByAppID(AppID));
            localDrivingLicenseInfo.ShowDialog();


        }

        private void smiShowPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            int AppID = clsLocalLicenseApp.FindByID(LDLAppIDSelected()).ApplicationID;
            int PersonID  = clsApplications.GetPersonIDByAppID(AppID);

            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(PersonID);
            showLicensesHistory.ShowDialog();


        }
    }
}
