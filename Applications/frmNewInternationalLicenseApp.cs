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
    public partial class frmNewInternationalLicenseApp : Form
    {
        enum AppState
        {
            New,
        View
            
        }

      private AppState state;
        public frmNewInternationalLicenseApp()
        {
            InitializeComponent();
        }

      private int LocalLicenseID;
        private int ILicenseID;

        private clsInternationalLicenses internationalLicenses;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llbLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
            int DriverID =  clsLicenses.FindByID(ucLicenseFilter1.LicenseID).DriverID;
            int PersonID = clsDrivers.FindByID(DriverID).PersonID;

            frmShowLicensesHistory frmShowLicensesHistory = new frmShowLicensesHistory(PersonID);
            frmShowLicensesHistory.ShowDialog();
           
        }

        private void ViewState()
        {
            btnIssue.Enabled = false;
            llbShowLicensesInfo.Enabled = true;
        }
        private void ucLicenseFilter1_OnLicenseIDChanged(int obj)
        {
            if (obj != 0)
            {
                LocalLicenseID = obj;
                ucInternationalAppInfo1.ILApplicationID = 0;
                llbLicensesHistory.Enabled = true;
            }
           int DriverID =  clsLicenses.FindByID(LocalLicenseID).DriverID;

            if ((this.ILicenseID = clsInternationalLicenses.GetInterIDIfHasAnActiveInternationalLicense(DriverID) )!=0){

                ucInternationalAppInfo1.ILApplicationID = this.ILicenseID;
                MessageBox.Show("The selected local license already has an active international license With ID = "+this.ILicenseID.ToString()+"\nPlease select a different local license.", "Active International License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ViewState();
                return;
            }
        }

        private void frmNewInternationalLicenseApp_Load(object sender, EventArgs e)
        {

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicenses LocalLicense = clsLicenses.FindByID(LocalLicenseID);
            if (state == AppState.View)
            {
                ViewState();

                return;
            }

            if (LocalLicense == null)
            {
                MessageBox.Show("Please select a local license before issuing an international license.");
                return;
            }

            if (LocalLicense.LicenseClass != 3) {
                MessageBox.Show("The selected local license is not valid for issuing an international license. Please select a local license with class 3.","Wrong License Class", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (LocalLicense.IsActive == false)
            {
                MessageBox.Show("The selected local license is not active. Please select an active local license.", "Inactive License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (LocalLicense.ExpirationDate < DateTime.Now)
            {
                MessageBox.Show("The selected local license is expired. Please select a valid local license.","Expired Date",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            this.internationalLicenses = new clsInternationalLicenses();

            clsApplications applications = new clsApplications();
            applications.ApplicationTypeID = 1;
            applications.ApplicationDate = DateTime.Now;
            applications.ApplicantPersonID = clsDrivers.FindByID(LocalLicense.DriverID).PersonID;
            applications.CreatedByUserID = Global.CurrentUser.UserID;
            applications.ApplicationStatus = 3;
            applications.PaidFees = clsAppTypes.GetAppFees(1);
            applications.LastStatusDate = DateTime.Now;
            
            if (applications.Save())
            {
                this.internationalLicenses.ApplicationID = applications.ApplicationID;
                this.internationalLicenses.DriverID = LocalLicense.DriverID;
                this.internationalLicenses.IssuedUsingLocalLicenseID = LocalLicenseID;
                this.internationalLicenses.IssueDate = DateTime.Now;
                this.internationalLicenses.ExpirationDate = DateTime.Now.AddYears(1);
                this.internationalLicenses.IsActive = true;
                this.internationalLicenses.CreatedByUserID = Global.CurrentUser.UserID;
                
            }
            if (MessageBox.Show("Are you sure you want to issue this international license?", "Confirm Issue", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            if (this.internationalLicenses.Save())
            {
                this.ILicenseID = this.internationalLicenses.InternationalLicenseID;
                ucInternationalAppInfo1.ILApplicationID = this.internationalLicenses.InternationalLicenseID;
                MessageBox.Show("International license issued successfully with ID = " + this.internationalLicenses.InternationalLicenseID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                state = AppState.View;
                ViewState();
            }
        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalDriverInfo frmInternationalDriverInfo = new frmInternationalDriverInfo(this.ILicenseID);
            frmInternationalDriverInfo.ShowDialog();
        }
    }
}
