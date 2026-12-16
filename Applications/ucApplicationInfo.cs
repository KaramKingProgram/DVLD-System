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
    public partial class ucApplicationInfo : UserControl
    {

       

        clsPeople Person;

        private int _LDLAppID;
        public int LDLAppID
        {
            get { return _LDLAppID; }
            set
            {
                _LDLAppID = value;
                LoadLocalAppData();
            }
        }
        enum enStatus { New = 1, Cancelled = 2, Completed = 3 }
        enStatus status;
        public ucApplicationInfo()
        {
            InitializeComponent();
        }

        private int LicenseID;
        private void LoadLocalAppData() {

            if (!clsLocalLicenseApp.IsLicenseClassExists(_LDLAppID)) {
            
                return;

            }

            clsLocalLicenseApp localLicenseApp = clsLocalLicenseApp.FindByID(_LDLAppID);

            DataTable AppData = clsApplications.GetFullApplicationByAppID(localLicenseApp.ApplicationID) ;

            clsAppTypes types = clsAppTypes.Find(Convert.ToInt32(AppData.Rows[0]["ApplicationTypeID"]));

            this.Person = clsPeople.FindByID(Convert.ToInt32(AppData.Rows[0]["ApplicantPersonID"]));


            lblDLAppID.Text = localLicenseApp.LocalDrivingLicenseApplicationID.ToString();
           
            lblAppClassName.Text = clsLicenseClass.GetLicenseClassNameByID(localLicenseApp.LicenseClassID);

            lblAppDate.Text = Convert.ToDateTime(AppData.Rows[0]["ApplicationDate"]).ToString("dd/MM/yyyy");

            lblAppPassed.Text = clsApplications.GetAppPassedTestsCount(_LDLAppID).ToString()+"/3";

            lblAppID.Text = localLicenseApp.ApplicationID.ToString();

            lblStatus.Text = clsApplications.GetApplicationStatusTitleByLDLID(LDLAppID);

            lblFees.Text = types.ApplicationFees.ToString();

            lblAppType.Text = types.ApplicationTypeTitle;

            lblApplicantName.Text = this.Person.GetPersonFullNameByID();

            lblStatusDate.Text = Convert.ToDateTime(AppData.Rows[0]["LastStatusDate"]).ToString("dd/MM/yyyy");

            lblCreatedUser.Text =(clsUsers.GetUserNameByID( (int)AppData.Rows[0]["CreatedByUserID"])).ToString();

            llbShowLicenseInfo.Enabled = false;




            if ((LicenseID = clsLicenses.GetLicenseIDByAppID(localLicenseApp.ApplicationID)) != 0)
            {

                llbShowLicenseInfo.Enabled=true;



            }



        }

        private void ucApplicationInfo_Load(object sender, EventArgs e)
        {
            LoadLocalAppData();
        }

        private void llbPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (this.Person == null)
            {
                MessageBox.Show("There Is no person exsit","Error Message",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            frmPersonDetails personDetails = new frmPersonDetails(this.Person.PersonID);

            personDetails.ShowDialog();

        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(LicenseID);
                localDrivingLicenseInfo.ShowDialog();

        }
    }
}
