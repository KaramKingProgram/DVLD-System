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
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RefreshAppData()
        {
            DataTable dataTable = clsAppTypes.GetAllAppTypes();
            dgvAppTypesData.DataSource = dataTable;

            lblAppTypesRecord.Text = dataTable.Rows.Count.ToString();
        }
        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            RefreshAppData();
        }

        private void MiEditApp_Click(object sender, EventArgs e)
        {
            int AppTypeID = Convert.ToInt32(dgvAppTypesData.CurrentRow.Cells["ApplicationTypeID"].Value);
            frmEditAppTypes editAppTypes = new frmEditAppTypes(AppTypeID);
            editAppTypes.ShowDialog();

            RefreshAppData();
        }
    }
}
