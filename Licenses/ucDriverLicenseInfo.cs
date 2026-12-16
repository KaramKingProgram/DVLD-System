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
    public partial class ucDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        public int LicenseID
        {
            get { return _LicenseID; }
            set
            {
                _LicenseID = value;
                _LoadLicenseData();
            }
        }

        private clsLicenses licenses;
       
        enum IssueReasons { FirstTime = 1, Renewal = 2, ReplacementForDamaged = 3, ReplacementForLost =4}

        private IssueReasons reasons;
        private void _LoadLicenseData()
        {
            licenses = clsLicenses.FindByID(_LicenseID);
            if (licenses == null)
            {
                return;
            }

            int PersonID  = clsApplications.GetPersonIDByAppID(licenses.ApplicationID);

            clsPeople Person = clsPeople.FindByID(PersonID);
            lblName.Text = Person.GetPersonFullNameByID();
            lblNationalNo.Text = Person.NationalNo;
            lblDateOfBirth.Text = Person.DateOfBirth.ToString("D");
            lblIsActive.Text = (licenses.IsActive) ? "Yes" : "No";
            if (Person.ImagePath == null)
            {
                pbLicenseImage.Image = Properties.Resources.isUser;
            }
            else
            {
 pbLicenseImage.Image =Image.FromFile(Person.ImagePath);
            }

            lblGendor.Text = (Person.Gendor == 0) ? "Male" : "Female"; 
            lblIsDetained.Text = clsDetainedLicenses.IsDetained(this._LicenseID) ? "Yes" : "No";
            lblClassName.Text = clsLicenseClass.GetLicenseClassNameByID(licenses.LicenseClass);
            lblLicenseID.Text = licenses.LicenseID.ToString();
            lblIssueDate.Text = licenses.IssueDate.ToString("D");
            reasons = (IssueReasons)licenses.IssueReason;
            lblIssueReason.Text = reasons.ToString();
            lblExpirationDate.Text = licenses.ExpirationDate.ToString("D");
            lblDriverID.Text = licenses.DriverID.ToString();
            if(licenses.Notes != null)
            {
            lblNotes.Text = licenses.Notes.ToString();

            }


        }
        public ucDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void ucDriverLicenseInfo_Load(object sender, EventArgs e)
        {
            _LoadLicenseData();
        }
    }
}
