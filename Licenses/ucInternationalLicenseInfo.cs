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
    public partial class ucInternationalLicenseInfo : UserControl
    {
        public ucInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        private int _InterLicenseID;

        private clsInternationalLicenses Intlicenses;
        public int InterLicenseID
        {
            get { return _InterLicenseID; }
            set
            {
               _InterLicenseID = value;
                _LoadInterLicenseData();
            }
        }

        private void _LoadInterLicenseData()
        {
            this.Intlicenses = clsInternationalLicenses.FindByID(_InterLicenseID);
            if (Intlicenses == null)
            {
                return;
            }
            
            clsDrivers InterDriver = clsDrivers.FindByID(Intlicenses.DriverID);

            int PersonID = InterDriver.PersonID;

            clsPeople Person = clsPeople.FindByID(PersonID);

            lblName.Text = Person.GetPersonFullNameByID();
            lblNationalNo.Text = Person.NationalNo;
            lblDateOfBirth.Text = Person.DateOfBirth.ToString("D");

            lblIsActive.Text = (this.Intlicenses.IsActive) ? "Yes" : "No";
            if (Person.ImagePath == null)
            {
                pbPersonImage.Image = Properties.Resources.isUser;
            }
            else
            {
                pbPersonImage.Image = Image.FromFile(Person.ImagePath);
            }

            lblGendor.Text = (Person.Gendor == 0) ? "Male" : "Female";

            
            lblLicenseID.Text = this.Intlicenses.IssuedUsingLocalLicenseID.ToString();
            lblIssueDate.Text = this.Intlicenses.IssueDate.ToString("D");
            lblExpirationDate.Text = this.Intlicenses.ExpirationDate.ToString("D");
            lblDriverID.Text = this.Intlicenses.DriverID.ToString();
            lblInterLicenseID.Text = this.Intlicenses.InternationalLicenseID.ToString();
            lblApplicationID.Text = this.Intlicenses.ApplicationID.ToString();
        }

        private void ucInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            _LoadInterLicenseData();
        }
    }
}
