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
using static System.Net.Mime.MediaTypeNames;

namespace DVDLProject
{
    public partial class frmEditTestType : Form
    {
        private int TestTypeID;
        private clsTestTypes testTypes;
        public frmEditTestType(int TestTypeID)
        {
            InitializeComponent();
            this.TestTypeID = TestTypeID;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTestFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTestFees.Text.Length <= 0 || txtTestTitle.Text.Length <= 0 || txtTestDescription.Text.Length <= 0)
            {
                MessageBox.Show("Test Title/Description/Fees Is blank or Empty!!", "SAVE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.testTypes.TestTypeFees = Convert.ToDecimal(txtTestFees.Text);
            this.testTypes.TestTypeTitle = txtTestTitle.Text;
            
            this.testTypes.TestTypeDescription = txtTestDescription.Text;
          

            if (testTypes.Save())
            {
                MessageBox.Show("Saved Was Successfully", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                MessageBox.Show("Saved Test was Faild :(", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void LoadTestData()
        {
          testTypes = clsTestTypes.FindByID(TestTypeID);

            if (testTypes == null) {
            MessageBox.Show("There Is no data in Selection TestType!!","WARNING MESSAGE",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblAppTypeID.Text = testTypes.TestTypeID.ToString();
            txtTestTitle.Text = testTypes.TestTypeTitle.ToString();
            txtTestDescription.Text = testTypes.TestTypeDescription.ToString();
            txtTestFees.Text = testTypes.TestTypeFees.ToString();
        }
        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            LoadTestData();
        }
    }
}
