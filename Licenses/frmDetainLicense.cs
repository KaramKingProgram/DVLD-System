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
    public partial class frmDetainLicense : Form
    {
        public frmDetainLicense()
        {
            InitializeComponent();
        }
        private int PersonID;
        private clsDetainedLicenses DetainedLicenseData;

        private int LicenseID;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llbShowLicensesInfo_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(DetainedLicenseData.LicenseID);
            localDrivingLicenseInfo.ShowDialog();
        }

        private void llbLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(this.PersonID);
            showLicensesHistory.ShowDialog();
        
        }

        private void ucLicenseFilter1_OnLicenseIDChanged(int obj)
        {
            lblLicenseID.Text = obj.ToString(); 
            llbLicensesHistory.Enabled = true;

            PersonID = clsDrivers.FindByID(clsLicenses.FindByID(obj).DriverID).PersonID;

            LicenseID = (int)obj;
            if (clsDetainedLicenses.IsDetained(LicenseID))
            {
                MessageBox.Show("Selected License Was Detained,Choose another one", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!clsLicenses.FindByID(LicenseID).IsActive)
            {
                MessageBox.Show("Selected License Is Not Active,Choose another one", "Not Activation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            txtFineFees.ReadOnly = false;
            btnDetain.Enabled = true;
            

        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Now.ToString("D");
            lblCreatedUser.Text = Global.CurrentUser.UserID.ToString();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (!this.AddFees)
            {
                MessageBox.Show("Please Add Amount Of Fess","Not Allowed",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.DetainedLicenseData = new clsDetainedLicenses();

            DetainedLicenseData.LicenseID = Convert.ToInt32(lblLicenseID.Text);
            DetainedLicenseData.DetainDate = DateTime.Now;
            DetainedLicenseData.FineFees = Convert.ToDecimal(txtFineFees.Text);
            DetainedLicenseData.CreatedByUserID = Global.CurrentUser.UserID;
            DetainedLicenseData.IsReleased = false;
           
            if (DetainedLicenseData.Save())
            {
                lblDetainID.Text = DetainedLicenseData.DetainID.ToString();
                MessageBox.Show("License Detained Successfully With ID = "+DetainedLicenseData.DetainID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDetain.Enabled = false;

                llbShowLicensesInfo.Enabled = true;

                ucLicenseFilter1.DisabledFilter();
            }

        }
        bool AddFees = false;

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(txtFineFees.Text))
            {
                errorProvider1.SetError(txtFineFees, "Must fees be Added!!");
                txtFineFees.Focus();
            }
            else
            {
                errorProvider1.SetError(txtFineFees, string.Empty);

            }

            AddFees = true;
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}
