using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class frmScheduleTest : Form
    {
        enum TestMode { AddNew = 1, Edit = 2 }
        TestMode mode;

        enum TestTypes
        {
            VisionTest = 1,
            WrittenTest = 2,
            StreetTest = 3

        }
        private clsTestAppointments appointments;

        private int AppointmentID;

        private int RetakeApplicationID;

        private TestTypes type;

        private bool IsLocked = false;

        private int LDLAppID;
        public frmScheduleTest(int AppointmentID, int LDLAppID, byte TestType)
        {
            InitializeComponent();

            this.LDLAppID = LDLAppID;
            this.AppointmentID = AppointmentID;

            if (AppointmentID == -1)
            {
                mode = TestMode.AddNew;
            }
            else
            {
                mode = TestMode.Edit;
            }

            type = (TestTypes)TestType;
        }

        private void ReadTestType()
        {

            switch (type)
            {
                case TestTypes.VisionTest:

                    pbTestImage.Image = Properties.Resources.eye_test;
                    gbTestInfo.Text = "Vision Test";
                    lblTotalFees.Text = clsTestTypes.GetTestTypeFeesByID((int)TestTypes.VisionTest).ToString();
                    lblTestFees.Text = lblTotalFees.Text;
                    break;

                case TestTypes.WrittenTest:

                    pbTestImage.Image = Properties.Resources.WrittenTest;
                    gbTestInfo.Text = "Written Test";
                    lblTotalFees.Text = clsTestTypes.GetTestTypeFeesByID((int)TestTypes.WrittenTest).ToString();
                    lblTestFees.Text = lblTotalFees.Text;
                    break;

                case TestTypes.StreetTest:

                    pbTestImage.Image = Properties.Resources.StreetTest;
                    gbTestInfo.Text = "Street Test";
                    lblTotalFees.Text = clsTestTypes.GetTestTypeFeesByID((int)TestTypes.StreetTest).ToString();
                    lblTestFees.Text = lblTotalFees.Text;
                    break;
            }

        }

        private bool IsRetake()
        {
            return clsTestAppointments.IsRetakeTestScheduled(LDLAppID, (int)type);
        }
        private DataTable CurrentRetakeAppointment;
        private void LoadAppData()
        {
            DataTable data = clsApplications.GetApplicationsDetailsByLDLAppID(LDLAppID);

            ReadTestType();

            lblDLAppID.Text = data.Rows[0]["L.D.LAppID"].ToString();
            lblClassType.Text = data.Rows[0]["ClassName"].ToString();
            lblApplicantName.Text = data.Rows[0]["FullName"].ToString();
            lblTrial.Text = data.Rows[0]["PassedTestCount"].ToString();

            appointments = clsTestAppointments.FindByID(this.AppointmentID);

            IsLocked = (appointments != null) ? appointments.IsLocked : true;

            dtpTestDate.MinDate = DateTime.Now;

            if (IsRetake())
            {

                lblTestTitle.Text = "Schedule Retake Test";

                lblRetakeAppFee.Text = clsAppTypes.GetAppFees(7).ToString();
                gbRetakeTest.Enabled = true;

                clsLocalLicenseApp ReTakeApp = clsLocalLicenseApp.FindByID(LDLAppID);

                this.RetakeApplicationID = ReTakeApp.ApplicationID;

                CurrentRetakeAppointment = clsTestAppointments.GetAppointmentDataByLDLAppID(LDLAppID, (int)type);

                dtpTestDate.MinDate = (DateTime)CurrentRetakeAppointment.Rows[CurrentRetakeAppointment.Rows.Count - 1]["AppointmentDate"];



            }


            if (mode == TestMode.AddNew && !IsRetake())
            {
                dtpTestDate.MinDate = DateTime.Now;
                return;
            }

            if (mode == TestMode.Edit && IsLocked)
            {
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;

                if (appointments.RetakeTestApplicationID == 0)
                {
                    lblRetakeTestMessage.Visible = false;
                    gbRetakeTest.Enabled = false;
                    lblTestTitle.Text = "Edit Schedule Test";
                    return;
                }


                lblRetakeTestMessage.Visible = true;

                dtpTestDate.Value = (DateTime)CurrentRetakeAppointment.Rows[CurrentRetakeAppointment.Rows.Count - 1]["AppointmentDate"];
                lblRTestAppID.Text = this.RetakeApplicationID.ToString();

                return;

            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (mode == TestMode.AddNew)
            {
                appointments = new clsTestAppointments();
            }

            appointments.TestAppointmentID = this.AppointmentID;


            appointments.PaidFees = Convert.ToDecimal(lblTestFees.Text);
            appointments.LocalDrivingLicenseApplicationID = Convert.ToInt32(lblDLAppID.Text);
            appointments.AppointmentDate = (DateTime)dtpTestDate.Value;
            appointments.CreatedByUserID = Global.CurrentUser.UserID;
            if (IsRetake())
            {
                appointments.RetakeTestApplicationID = this.RetakeApplicationID;
            }
            else
            {
                appointments.RetakeTestApplicationID = 0;

            }
            appointments.IsLocked = false;
            appointments.TestTypeID = (int)type;

            if (appointments.Save())
            {
                mode = TestMode.Edit;
                this.AppointmentID = appointments.TestAppointmentID;
                MessageBox.Show("Data saved successfully.", "SAVE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (IsRetake())
                {
                    lblRTestAppID.Text = appointments.RetakeTestApplicationID.ToString();

                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Data saved was faild.", "SAVE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }

        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            LoadAppData();
        }
    }
}
