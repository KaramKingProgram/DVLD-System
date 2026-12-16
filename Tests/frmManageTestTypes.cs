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
    public partial class frmManageTestTypes : Form
    {
        public frmManageTestTypes()
        {
            InitializeComponent();
        }
        private void RefreshAppData()
        {
            DataTable dataTable = clsTestTypes.GetAll();
            dgvTestTypesData.DataSource = dataTable;

            lblTestTypesRecord.Text = dataTable.Rows.Count.ToString();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            RefreshAppData();
        }

        private void MiEditApp_Click(object sender, EventArgs e)
        {
            int TestTypeID = Convert.ToInt32(dgvTestTypesData.CurrentRow.Cells["TestTypeID"].Value);

            frmEditTestType editTestType = new frmEditTestType(TestTypeID);
            editTestType.ShowDialog();
            RefreshAppData();

        }
    }
}
