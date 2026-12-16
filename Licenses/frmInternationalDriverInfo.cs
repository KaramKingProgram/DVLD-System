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
    public partial class frmInternationalDriverInfo : Form
    {
        private int InterLicenseID;
        public frmInternationalDriverInfo(int InterLicenseID)
        {
            InitializeComponent();
            this.InterLicenseID = InterLicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInternationalDriverInfo_Load(object sender, EventArgs e)
        {
            if (this.InterLicenseID <= 0)
            {
                return;
            }
            ucInternationalLicenseInfo1.InterLicenseID = this.InterLicenseID;
        }
    }
}
