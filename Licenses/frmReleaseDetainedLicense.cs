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
    public partial class frmReleaseDetainedLicense : Form
    {
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }
        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();

            ucLicenseFilter1.LicenseID = LicenseID;

            LoadDetainLicenseInfo(LicenseID);

            ucLicenseFilter1.DisabledFilter();
        }

        private int PersonID;
        private int LicenseID;

        private clsDetainedLicenses detainedLicenses;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadData() {
            lblDetainDate.Text = DateTime.Now.ToString("D");
            lblAppFees.Text = clsAppTypes.GetAppFees(3).ToString();
            lblCreatedUser.Text = Global.CurrentUser.UserID.ToString();

        }
        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
           LoadData();
        }

        private void LoadDetainLicenseInfo(int LicenseID)
        {
 this.detainedLicenses = clsDetainedLicenses.FindDetainLicenseByLicenseID(LicenseID);

            this.LicenseID = LicenseID;

            lblLicenseID.Text = LicenseID.ToString();

            this.PersonID = clsDrivers.FindByID(clsLicenses.FindByID(LicenseID).DriverID).PersonID;

            llbLicensesHistory.Enabled = true;

            lblDetainID.Text = detainedLicenses.DetainID.ToString();
            lblFineFees.Text = detainedLicenses.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToDecimal(clsAppTypes.GetAppFees(3)) + Convert.ToDecimal(lblFineFees.Text)).ToString() + " $";

            btnRelease.Enabled  = true;
        }
        private void ucLicenseFilter1_OnLicenseIDChanged(int obj)
        {
            LicenseID = obj;
            lblLicenseID.Text = LicenseID.ToString();

            this.PersonID = clsDrivers.FindByID(clsLicenses.FindByID(LicenseID).DriverID).PersonID;

            llbLicensesHistory.Enabled = true;
            if (!clsDetainedLicenses.IsDetained(obj))
            {

                MessageBox.Show("Selected License Is Not Detained,Choose another one", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadDetainLicenseInfo(LicenseID);

        }

        private void llbLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(this.PersonID);
            showLicensesHistory.ShowDialog();

        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(this.LicenseID);
            localDrivingLicenseInfo.ShowDialog();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            clsApplications ReleaseApp = new clsApplications();

            ReleaseApp.ApplicantPersonID = this.PersonID;
            ReleaseApp.ApplicationTypeID = 3;
            ReleaseApp.ApplicationDate = DateTime.Now;
            ReleaseApp.PaidFees = Convert.ToDecimal(lblAppFees.Text);
            ReleaseApp.ApplicationStatus = 3;
            ReleaseApp.CreatedByUserID = Global.CurrentUser.UserID;
            ReleaseApp.LastStatusDate = DateTime.Now;
            if (ReleaseApp.Save())
            {
                lblReleaseID.Text = ReleaseApp.ApplicationID.ToString();

            }
           this.detainedLicenses.IsReleased = true;
            this.detainedLicenses.ReleaseDate = DateTime.Now;
            this.detainedLicenses.ReleasedByUserID = Global.CurrentUser.UserID;
            this.detainedLicenses.ReleaseApplicationID = Convert.ToInt32(lblReleaseID.Text);

            if (this.detainedLicenses.Save())
            {
                llbShowLicensesInfo.Enabled = true;
                MessageBox.Show("License Released Successfully", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRelease.Enabled = false;
            }
            ucLicenseFilter1.DisabledFilter();

        }
    }
}
