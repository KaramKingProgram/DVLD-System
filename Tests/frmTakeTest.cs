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
    public partial class frmTakeTest : Form
    {
        public frmTakeTest(int TestAppointmentID)
        {
            InitializeComponent();
            this.TestAppointmentID = TestAppointmentID;

        }
     private int TestAppointmentID;

        private clsTests Test;

        private clsTestAppointments appointments;
        enum TestTypes
        {
            VisionTest = 1,
            WrittenTest = 2,
            StreetTest = 3

        }
        private TestTypes type;

        private void ReadTestType()
        {
            

            switch (type)
            {
                case TestTypes.VisionTest:

                    pbTestImage.Image = Properties.Resources.eye_test;
                    gbTestInfo.Text = "Vision Test";
                  lblTestFees.Text =  clsTestTypes.GetTestTypeFeesByID((int)TestTypes.VisionTest).ToString();
                  
                    break;

                case TestTypes.WrittenTest:

                    pbTestImage.Image = Properties.Resources.WrittenTest;
                    gbTestInfo.Text = "Written Test";
                    lblTestFees.Text = clsTestTypes.GetTestTypeFeesByID((int)TestTypes.WrittenTest).ToString();
                
                    break;

                case TestTypes.StreetTest:

                    pbTestImage.Image = Properties.Resources.StreetTest;
                    gbTestInfo.Text = "Street Test";
                    lblTestFees.Text = clsTestTypes.GetTestTypeFeesByID((int)TestTypes.StreetTest).ToString();
                   
                    break;
            }

        }

        private void LoadTakeTestData()
        {
            appointments = clsTestAppointments.FindByID(TestAppointmentID);

            type =(TestTypes)appointments.TestTypeID;

            ReadTestType();

            DataTable data = clsApplications.GetApplicationsDetailsByLDLAppID(appointments.LocalDrivingLicenseApplicationID);

            

            lblDLAppID.Text = data.Rows[0]["L.D.LAppID"].ToString();
            lblClassType.Text = data.Rows[0]["ClassName"].ToString();
            lblApplicantName.Text = data.Rows[0]["FullName"].ToString();
            lblTrial.Text = data.Rows[0]["PassedTestCount"].ToString();
            lblTestDate.Text = appointments.AppointmentDate.ToString("dd/MM/yyyy");
            lblTestFees.Text = appointments.PaidFees.ToString();


            if ((Test = clsTests.FindByAppointmentID(appointments.TestAppointmentID)) !=  null)
            {
               lblTestID.Text = Test.TestID.ToString();

                if (Test.TestResult)
                {
                    rbPass.Checked = true;
                }
                else
                {
                    rbFail.Checked = true;
                }
                rbFail.Enabled = false;
               
                rbPass.Enabled = false;

                txtTestNotes.Text = Test.Notes;
                txtTestNotes.ReadOnly = true;
                btnSave.Enabled = false;

                return;
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Test = new clsTests();

            Test.TestAppointmentID = appointments.TestAppointmentID;
            Test.TestResult = rbPass.Checked;
            Test.Notes = txtTestNotes.Text;
            Test.CreatedByUserID = Global.CurrentUser.UserID;
            
           
               if (MessageBox.Show("Are you sure you want to save? After That you cannot change the Pass/Fail result after you save?.","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.Yes)
               {
                if (Test.Save())
                {
                    appointments.IsLocked = true;
                    appointments.Save();
                    MessageBox.Show("Test result saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to save test result.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
         

        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            LoadTakeTestData();
        }
    }
}
