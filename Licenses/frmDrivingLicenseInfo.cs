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
    public partial class frmLocalDrivingLicenseInfo : Form
    {
        private int LicenseID;
        public frmLocalDrivingLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            this.LicenseID = LicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLocalDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            if (LicenseID <= 0) { 
            MessageBox.Show("There Is no license to show", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            ucDriverLicenseInfo1.LicenseID = LicenseID;
        }
    }
}
