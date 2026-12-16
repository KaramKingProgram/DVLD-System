using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVDLProject
{
    public partial class frmTestsScreen : Form
    {
        enum TestTypes
        {
            VisionTest = 1,
            WrittenTest = 2,
            StreetTest = 3

        }

        private TestTypes type; 

        private bool HasLockedAppointments = true;

        private int TestAppointmentID;

        private int LDLAppID;
        public frmTestsScreen(int LDLAppID,byte TestType)
        {
            InitializeComponent();

            this.LDLAppID = LDLAppID;

            type = (TestTypes)TestType;
        }

        private int GetLDAppIDBySelectedAppointments()
        {
          
            return clsTestAppointments.GetLDLAppIdByAppointmentID(Convert.ToInt32(dgvAppointments.CurrentRow.Cells[0].Value));
        }

        private int GetSelectedAppointmentID()
        {
            return Convert.ToInt32(dgvAppointments.CurrentRow.Cells["TestAppointmentID"].Value);
        }

        private void ReadTestType()
        {
            switch (type)
            {
                case TestTypes.VisionTest:

                    pbTestImage.Image = Properties.Resources.eye_test;
                    this.Text = "Vision Test Appointments";
                    lblAppointmentTitle.Text = this.Text;
                    break;

                case TestTypes.WrittenTest:

                    pbTestImage.Image = Properties.Resources.WrittenTest;
                    this.Text = "Written Test Appointments";
                    lblAppointmentTitle.Text = this.Text;
                    break;

                case TestTypes.StreetTest:

                    pbTestImage.Image = Properties.Resources.StreetTest;
                    this.Text = "Street Test Appointments";
                    lblAppointmentTitle.Text = this.Text;
                    break;
            }

        }
        private void _LoadAppointmentsData()
        {
            DataTable AppointmentsData = clsTestAppointments.GetAppointmentDataByLDLAppID(LDLAppID, (int)type);

            if (AppointmentsData.Rows.Count == 0)
            {
              
                contextMenuStrip1.Enabled = false;
                return;
            }

            ucApplicationInfo1.LDLAppID = this.LDLAppID;

            ReadTestType();

            int AppointmentsCount = AppointmentsData.Rows.Count;
            if (AppointmentsCount > 0)
            {
                dgvAppointments.DataSource = (AppointmentsData);
                TestAppointmentID =Convert.ToInt32(AppointmentsData.Rows[AppointmentsCount - 1]["TestAppointmentID"]);

                HasLockedAppointments =Convert.ToBoolean(AppointmentsData.Rows[AppointmentsCount-1]["IsLocked"]);
            }

            lblAppiontmentsRecord.Text = AppointmentsCount.ToString();
            return;


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmVisionTest_Load(object sender, EventArgs e)
        {
            _LoadAppointmentsData();
        }

      

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {

 if(clsTests.IsTestPassed(TestAppointmentID))
            {
                MessageBox.Show("This Person already passed this test before,you can only retake faild test","Not Allowed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

           if (HasLockedAppointments == false)
            {
                MessageBox.Show("Person Already have an active appointment fot this test, You cannot add new appointment", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmScheduleTest scheduleTest = new frmScheduleTest(-1,this.LDLAppID, (byte)type);
            scheduleTest.ShowDialog();

            _LoadAppointmentsData();


        }

        private void smiEdit_Click(object sender, EventArgs e)
        {
      
            frmScheduleTest scheduleTest = new frmScheduleTest(GetSelectedAppointmentID(), GetLDAppIDBySelectedAppointments(), (byte)type);
            scheduleTest.ShowDialog();

            _LoadAppointmentsData();
        }

        private void smiTakeTest_Click(object sender, EventArgs e)
        {
            frmTakeTest takeTest = new frmTakeTest(GetSelectedAppointmentID());
            takeTest.ShowDialog();

            _LoadAppointmentsData();
        }
    }
}
