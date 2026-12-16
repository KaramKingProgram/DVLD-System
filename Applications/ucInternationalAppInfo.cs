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
    public partial class ucInternationalAppInfo : UserControl
    {
        private int _ILApplicationID = 0;

        public int ILApplicationID
        {
            get { return _ILApplicationID; }
            set
            { 
                _ILApplicationID = value;
                LoadInternationalAppInfo();
               
            }
        }
        public ucInternationalAppInfo()
        {
            InitializeComponent();
        }

        private void LoadInternationalAppInfo()
        {

            lblAppDate.Text = DateTime.Now.ToString("dd/MM/yyyy");  
            lblIssueDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString("dd/MM/yyyy");
            lblFees.Text = clsAppTypes.GetAppFees(1).ToString()+"$";

            if (_ILApplicationID == 0)
            {
                return;
            }
           
          
             
            clsInternationalLicenses ILicense = clsInternationalLicenses.FindByID(_ILApplicationID);

           clsApplications AppInfo = clsApplications.FindByID(ILicense.ApplicationID);
            if (ILicense != null)
            {
                lblIAppID.Text = ILicense.ApplicationID.ToString();
                lblIssueDate.Text = ILicense.IssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = ILicense.ExpirationDate.ToString("dd/MM/yyyy");
                lblILicenseID.Text = ILicense.InternationalLicenseID.ToString();
                lblLocalLicenseId.Text = ILicense.IssuedUsingLocalLicenseID.ToString();
                lblCreatedUser.Text = ILicense.CreatedByUserID.ToString();
            }
        }

        private void ucInternationalAppInfo_Load(object sender, EventArgs e)
        {
            LoadInternationalAppInfo();
        }
    }
}
