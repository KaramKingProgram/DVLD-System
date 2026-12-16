using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmNewLocalDrivingLicenseApp : Form
    {
        private int ApplicationID = 0;

        private clsApplications LocalApplication;
        public frmNewLocalDrivingLicenseApp()
        {
            InitializeComponent();
        }
        private bool _isFirstLoad = true;

        private void FillCbLicenseClass()
        {
            DataTable data = clsLicenseClass.GetLicenseClassData();

            cbLicenseClass.DataSource = data;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";

            if (_isFirstLoad)
            {
                cbLicenseClass.SelectedIndex = 2;
                _isFirstLoad = false;
            }
        }
        private void _LoadAppData()
        {
            FillCbLicenseClass();
            lblAppDate.Text = DateTime.Now.ToString("dd/mm/yyyy");

            if (Global.CurrentUser != null) {
                lblCreatedByUser.Text = Global.CurrentUser.UserName;
                return;
            }
            else
            {
                lblCreatedByUser.Text = "User X";
            }


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNewLocalDrivingLicenseApp_Load(object sender, EventArgs e)
        {
            _LoadAppData();
        }

        private bool CheckPerson()
        {
            if (ucUserAndFilter1.PersonID <= 0)
            {
                tcUsers.SelectedIndex = 0;
                MessageBox.Show("Please Choose A Person", "Enter a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnNextStep_Click(object sender, EventArgs e)
        {
            if (!CheckPerson()) { return; }

            tcUsers.SelectedIndex++;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            tcUsers.SelectedIndex--;
        }

     
        
        private int IsPersonAppActive()
        {



            if (ucUserAndFilter1.PersonID <= 0)
                return 0;

            int selectedClassID = Convert.ToInt32(cbLicenseClass.SelectedValue);

            return clsApplications.IsPersonHasActiveAppForClass(
                ucUserAndFilter1.PersonID,
                selectedClassID
            );
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CheckPerson()) {return;}
            
            if ((this.ApplicationID = IsPersonAppActive()) > 0)
            {
                MessageBox.Show("Choose another License Class, Person already has an active application for this class with id = " + this.ApplicationID.ToString(),
                    "Active Application Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.LocalApplication =
                new clsApplications();

            this.LocalApplication.ApplicantPersonID = ucUserAndFilter1.PersonID;
        
            this.LocalApplication.ApplicationTypeID = 2;

            this.LocalApplication.PaidFees = 15.00M;
            if (Global.CurrentUser != null)
            {
            this.LocalApplication.CreatedByUserID = Global.CurrentUser.UserID;

            }

            else
            {
                this.LocalApplication.CreatedByUserID = 1;
            }

          



            if (this.LocalApplication.Save())
            {

               int LDLAppID=clsLocalLicenseApp.AddNewLocalDrivingLicenseApp(this.LocalApplication.ApplicationID, (int)cbLicenseClass.SelectedValue);
                MessageBox.Show("Application Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblLDLAppID.Text = LDLAppID.ToString();


            }
            else
            {
                MessageBox.Show("Error Saving Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

    }
}
