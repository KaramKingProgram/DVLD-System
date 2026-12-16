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
    public partial class frmRenewLicenseApp : Form
    {
        public frmRenewLicenseApp()
        {
            InitializeComponent();
        }

        private clsLicenses OldLicenseData;
        private int OldLicenseID;
        private int NewLicenseID;
        private int PersonID;
        private void _LoadAppNewLicenseData()
        {
            lblOldLicenseId.Text = OldLicenseData.LicenseID.ToString();
            lblExpirationDate.Text = OldLicenseData.ExpirationDate.ToString("D");
            lblLicenseFees.Text = clsLicenseClass.GetPriceByID(OldLicenseData.LicenseClass).ToString();
            lblTotalFees.Text =(Convert.ToDecimal(lblAppFees.Text) + Convert.ToDecimal(lblLicenseFees.Text)).ToString() +" $";


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucLicenseFilter1_OnLicenseIDChanged(int obj)
        {
          OldLicenseData = clsLicenses.FindByID(obj);

            _LoadAppNewLicenseData();

            llbLicensesHistory.Enabled = true;

            PersonID =clsDrivers.FindByID(OldLicenseData.DriverID).PersonID;

            if (OldLicenseData == null) {
            return ;
            }
            if (OldLicenseData.ExpirationDate > DateTime.Now)
            {

                MessageBox.Show("Selected License Is not yet expiared, it will expire on " + OldLicenseData.ExpirationDate.ToString("D"), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return ;

            }
          btnRenew.Enabled = true;
        }

        private void frmRenewLicenseApp_Load(object sender, EventArgs e)
        {
            lblAppDate.Text = DateTime.Now.ToString("D");
            lblIssueDate.Text = DateTime.Now.ToString("D");
            lblAppFees.Text = clsAppTypes.GetAppFees(4).ToString();
            lblCreatedUser.Text = Global.CurrentUser.UserID.ToString();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            clsApplications applications = new clsApplications();
            clsApplications Oldapplications = clsApplications.FindByID(OldLicenseData.ApplicationID);
           

            applications.ApplicantPersonID = Oldapplications.ApplicantPersonID;
            applications.ApplicationTypeID = 4;
            applications.ApplicationDate = DateTime.Now;
            applications.PaidFees = Convert.ToDecimal(lblAppFees.Text);
            applications.ApplicationStatus = 3;
            applications.CreatedByUserID = Global.CurrentUser.UserID;
            applications.LastStatusDate = DateTime.Now;

            if (applications.Save())
            {
                lblRAppID.Text = applications.ApplicationID.ToString(); 
                lblCreatedUser.Text = applications.CreatedByUserID.ToString();

                
            }
            clsLicenses Renewlicenses = new clsLicenses();
            Renewlicenses.Notes = txtNotes.Text;
            Renewlicenses.ApplicationID = applications.ApplicationID;
            Renewlicenses.DriverID = OldLicenseData.DriverID;
            Renewlicenses.IssueDate = DateTime.Now;
            Renewlicenses.ExpirationDate = DateTime.Now.AddYears(5);
            Renewlicenses.LicenseClass = OldLicenseData.LicenseClass;
            Renewlicenses.PaidFees = Convert.ToDecimal(lblLicenseFees.Text);
            Renewlicenses.IsActive = true;
            Renewlicenses.IssueReason = 2;
            Renewlicenses.CreatedByUserID = Global.CurrentUser.UserID;

            if (Renewlicenses.Save())
            {
                OldLicenseData.IsActive = false;
                OldLicenseData.Save();

                NewLicenseID = Renewlicenses.LicenseID;
                lblRenewLicenseID.Text = NewLicenseID.ToString();

                MessageBox.Show("License Renewed Successfully, New License ID is " + NewLicenseID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRenew.Enabled = false;
                llbShowLicensesInfo.Enabled = true;

                int InterID = clsInternationalLicenses.GetInterIDIfHasAnActiveInternationalLicense(OldLicenseData.DriverID);
                if (InterID != 0) {
                clsInternationalLicenses InterLicense = clsInternationalLicenses.FindByID(InterID);
                    InterLicense.IssuedUsingLocalLicenseID = NewLicenseID;
                    InterLicense.Save();
                }
                else
                {
                    return;
                }
            }
        }

        private void llbLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(PersonID);
            showLicensesHistory.ShowDialog();

        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDrivingLicenseInfo showLocalDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(NewLicenseID);
            showLocalDrivingLicenseInfo.ShowDialog();
        }
    }
}
