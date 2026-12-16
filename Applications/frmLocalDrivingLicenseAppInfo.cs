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
    public partial class frmLocalDrivingLicenseAppInfo : Form
    {

        private int _LDLAppID = 0;
        public frmLocalDrivingLicenseAppInfo(int lDLAppID)
        {
            InitializeComponent();
            _LDLAppID = lDLAppID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void frmLocalDrivingLicenseAppInfo_Load(object sender, EventArgs e)
        {
            if (!clsLocalLicenseApp.IsLicenseClassExists(_LDLAppID) ) {
            
                MessageBox.Show("There Is No Local Driving License application This Form Will Be Closed","WARNNIG MESSAGE",MessageBoxButtons.OK,MessageBoxIcon.Error);

                this.Close();
            }
            ucApplicationInfo1.LDLAppID = _LDLAppID;

     
        }
    }
}
