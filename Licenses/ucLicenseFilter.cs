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
    public partial class ucLicenseFilter : UserControl
    {
        private int _LicenseID;

        public int LicenseID
        {

            get
            { return _LicenseID; }

            set
            {
                _LicenseID = value;
                LoadLicense();
            }
        }

        public void DisabledFilter()
        {
            groupBox1.Enabled = false;
        }

        public event Action<int> OnLicenseIDChanged;

        protected virtual void LicenseIDChanged(int licenseID)
        {
            Action<int> handler = OnLicenseIDChanged;

            if (handler != null)
            {
                handler(licenseID);
            }
        }
        public ucLicenseFilter()
        {
            InitializeComponent();
        }

        private void LoadLicense() {
        
       

            ucDriverLicenseInfo1.LicenseID = _LicenseID; 

            txtLicenseFilterbox.Text = _LicenseID.ToString();
           

            if (clsInternationalLicenses.GetInterIDIfHasAnActiveInternationalLicense(_LicenseID)!= 0)
            {
                groupBox1.Enabled = false;
            }
        }

        
        private void btnLicenseSearch_Click(object sender, EventArgs e)
        {
           if (string.IsNullOrEmpty(txtLicenseFilterbox.Text))
            {
                MessageBox.Show("There Is no License id", "EMPTY TEXT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           if (!clsLicenses.IsExsit(Convert.ToInt32(txtLicenseFilterbox.Text))){
                MessageBox.Show("There Is no License with id = "+ txtLicenseFilterbox.Text, "NOT FOUND", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

 LicenseID = Convert.ToInt32(txtLicenseFilterbox.Text);
            
            LicenseIDChanged(_LicenseID);

            LoadLicense();


        }
    }
}
