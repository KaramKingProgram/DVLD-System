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
    public partial class frmIssueDLFirstTime : Form
    {
        private int LDLAppID;

        private clsLicenses Licenses;
      
        enum enIssueMode
        {
            FirstTime = 1,
            Renewal = 2,
            ReplacementForDamaged = 3,
            ReplacementForLost = 4
        }
        private enIssueMode IssueMode;

      
        public frmIssueDLFirstTime(int lDLAppID)
        {
            InitializeComponent();
            LDLAppID = lDLAppID;    
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmIssueDLFirstTime_Load(object sender, EventArgs e)
        {
            if (LDLAppID > 0)
            {
                ucApplicationInfo1.LDLAppID = LDLAppID;
                return;
            }
            MessageBox.Show("Invalid Application ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            DataTable applications = clsApplications.GetFullApplicationDetailsByLDLAppID(LDLAppID);
            if (applications.Rows.Count > 0)
            {
               clsDrivers clsDrivers = new clsDrivers();
                clsDrivers.PersonID = Convert.ToInt32(applications.Rows[0]["ApplicantPersonID"]);
                clsDrivers.CreatedByUserID = Global.CurrentUser.UserID;
                clsDrivers.CreatedDate = DateTime.Now;
                
                if (clsDrivers.Save())
                {
                    Licenses = new clsLicenses();

                    this.Licenses.IssueDate = DateTime.Now;
                    this.Licenses.ExpirationDate = DateTime.Now.AddYears(2);
                    this.Licenses.ApplicationID = Convert.ToInt32(applications.Rows[0]["ApplicationID"]);
                    this.Licenses.LicenseClass = Convert.ToInt32(applications.Rows[0]["LicenseClassID"]);
                    this.Licenses.CreatedByUserID = Global.CurrentUser.UserID;
                    this.Licenses.DriverID = clsDrivers.DriverID;
                    this.Licenses.Notes = txtNotes.Text;
                    this.Licenses.IsActive = true;
                    this.Licenses.IssueReason = (byte)enIssueMode.FirstTime;
                    this.Licenses.PaidFees = Convert.ToDecimal(clsLicenseClass.GetPriceByID(this.Licenses.LicenseClass));



                }


                if (Licenses.Save())
                {
                    clsApplications.ChangeAppStatus(Licenses.ApplicationID, 3);

                    MessageBox.Show("License Issued successfully with License ID = "+Licenses.LicenseID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to issue Learner's Driving License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Application not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
