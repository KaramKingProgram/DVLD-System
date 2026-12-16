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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            
        }

 

        private void btnPeople_Click(object sender, EventArgs e)
        { 
          frmManagePeople frmManagePeople = new frmManagePeople();
            frmManagePeople.ShowDialog();
        }

     

        private void MiCurrentUser_Click(object sender, EventArgs e)
        {
            frmUserDetails userDetails = new frmUserDetails(Global.CurrentUser.UserID);
            userDetails.ShowDialog();

        }

        private void MIChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword(Global.CurrentUser.UserID);
            frmChangePassword.ShowDialog();

        }

        private void MiSignOut_Click(object sender, EventArgs e)
        {
            Global.CurrentUser = null;

            this.Close();

        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmManageUsers manageUsers = new frmManageUsers();
            manageUsers.ShowDialog();
        }

        private void smiManageApplicationTypes_Click(object sender, EventArgs e)
        {
            frmManageApplicationTypes applicationTypes = new frmManageApplicationTypes();
            applicationTypes.ShowDialog();
        }

        private void smiManageTestTypes_Click(object sender, EventArgs e)
        {
            frmManageTestTypes manageTestTypes = new frmManageTestTypes();
            manageTestTypes.ShowDialog();

        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageLocalDrivingLicense manageLocalDrivingLicense = new frmManageLocalDrivingLicense();
            manageLocalDrivingLicense.ShowDialog();

        }

        private void btnDriver_Click(object sender, EventArgs e)
        {
            frmManageDrivers manageDrivers = new frmManageDrivers();
            manageDrivers.ShowDialog();


        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageInternationalDrivingLicense manageInternationalDrivingLicense = new frmManageInternationalDrivingLicense();
            manageInternationalDrivingLicense.ShowDialog();



        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
 frmNewInternationalLicenseApp internationalLicense = new frmNewInternationalLicenseApp();
            internationalLicense.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApp newLocalDrivingLicenseApp = new frmNewLocalDrivingLicenseApp();
            newLocalDrivingLicenseApp.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLicenseApp renewLicenseApp = new frmRenewLicenseApp();
            renewLicenseApp.ShowDialog();

        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacementForDamageOrLostLicense replacementLicense = new frmReplacementForDamageOrLostLicense();
            replacementLicense.ShowDialog();

        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense detainLicense = new frmDetainLicense();
            detainLicense.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense releaseDetainedLicense = new frmReleaseDetainedLicense();
            releaseDetainedLicense.ShowDialog();

        }

        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDetainedLicenses manageDetainedLicenses = new frmManageDetainedLicenses();
            manageDetainedLicenses.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageLocalDrivingLicense localDrivingLicense = new frmManageLocalDrivingLicense();
            localDrivingLicense.ShowDialog();

        }
    }
}
