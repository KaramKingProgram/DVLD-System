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
    public partial class frmReplacementForDamageOrLostLicense : Form
    {
        public frmReplacementForDamageOrLostLicense()
        {
            InitializeComponent();
        }

        private clsLicenses OldLicenseData;

        private clsLicenses NewLicenseData;

        private int PersonID;
        private void frmReplacementForDamageOrLostLicense_Load(object sender, EventArgs e)
        {
            lblAppDate.Text = DateTime.Now.ToString("D");
            lblCreatedUser.Text = Global.CurrentUser.UserID.ToString();
        }

        private void CheckedChanged()
        {
            if (rbDamaged.Checked)
            {
                lblReplacedLicenseTitle.Text = "Replacement For Damaged License";
                this.Text = lblReplacedLicenseTitle.Text;
                lblAppFees.Text = clsAppTypes.GetAppFees(5).ToString();
                return;
            }
            lblReplacedLicenseTitle.Text = "Replacement For Lost License";
            lblAppFees.Text = clsAppTypes.GetAppFees(6).ToString();
            this.Text = lblReplacedLicenseTitle.Text;

        }
        private void rbDamaged_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChanged();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucLicenseFilter1_OnLicenseIDChanged(int obj)
        {
            OldLicenseData = clsLicenses.FindByID(obj);
            PersonID = clsDrivers.FindByID(OldLicenseData.DriverID).PersonID;

            llbLicensesHistory.Enabled = true;

            lblOldLicenseId.Text = OldLicenseData.LicenseID.ToString();
            if (OldLicenseData == null)
            {
                return;
            }
            if (!OldLicenseData.IsActive)
            {
                MessageBox.Show("Selected License Is not Active, Choose an active License", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            btnIssueReplacement.Enabled = true;


        }

        private void llbLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(this.PersonID);
            showLicensesHistory.ShowDialog();
        }

        private void llbShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(NewLicenseData.LicenseID);
            localDrivingLicenseInfo.ShowDialog();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            clsApplications applications = new clsApplications();
            clsApplications Oldapplications = clsApplications.FindByID(OldLicenseData.ApplicationID);


            applications.ApplicantPersonID = Oldapplications.ApplicantPersonID;
            applications.ApplicationTypeID = (rbDamaged.Checked) ? 5 : 6;
            applications.ApplicationDate = DateTime.Now;
            applications.PaidFees = Convert.ToDecimal(lblAppFees.Text);
            applications.ApplicationStatus = 3;
            applications.CreatedByUserID = Global.CurrentUser.UserID;
            applications.LastStatusDate = DateTime.Now;

            if (applications.Save())
            {
                lblRLAppID.Text = applications.ApplicationID.ToString();
                lblCreatedUser.Text = applications.CreatedByUserID.ToString();


            }
            this.NewLicenseData = new clsLicenses();
            NewLicenseData.Notes = OldLicenseData.Notes;
            NewLicenseData.ApplicationID = applications.ApplicationID;
            NewLicenseData.DriverID = OldLicenseData.DriverID;
            NewLicenseData.IssueDate = DateTime.Now;
            NewLicenseData.ExpirationDate = OldLicenseData.ExpirationDate;
            NewLicenseData.LicenseClass = OldLicenseData.LicenseClass;
            NewLicenseData.PaidFees = Convert.ToDecimal(clsLicenseClass.GetPriceByID(OldLicenseData.LicenseClass));
            NewLicenseData.IsActive = true;
            NewLicenseData.IssueReason = (rbDamaged.Checked) ? (byte)3 : (byte)4;
            NewLicenseData.CreatedByUserID = Global.CurrentUser.UserID;

            if (NewLicenseData.Save())
            {
                OldLicenseData.IsActive = false;
                OldLicenseData.Save();

                int NewLicenseID = NewLicenseData.LicenseID;
                lblReplacedLicenseID.Text = NewLicenseID.ToString();

                MessageBox.Show("License Renewed Successfully, New License ID is " + NewLicenseID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnIssueReplacement.Enabled = false;
                llbShowLicensesInfo.Enabled = true;

                int InterID = clsInternationalLicenses.GetInterIDIfHasAnActiveInternationalLicense(OldLicenseData.DriverID);
                if (InterID != 0)
                {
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
    }
}
