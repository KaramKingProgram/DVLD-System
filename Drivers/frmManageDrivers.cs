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
    public partial class frmManageDrivers : Form
    {
        public frmManageDrivers()
        {
            InitializeComponent();
        }

        private DataTable driversData;
        private void LoadDriversData()
        {
            driversData = clsDrivers.GetFullDriversData();

            dgvManageDrivers.DataSource = driversData;

            lblDriversRecord.Text = driversData.Rows.Count.ToString();
        }

        private int GetDriverIDSelected()
        {
            if(dgvManageDrivers.Rows.Count == 0)
            {
                return 0;
            }
            return  Convert.ToInt32(dgvManageDrivers.CurrentRow.Cells["PersonID"].Value);
        }

        private void FilterBy(string Filter)
        {
            string CleanFilter = Filter.Trim();

            if (!driversData.Columns.Contains(CleanFilter))
                return; // Column doesn't exist

            string safeText = txtFilter.Text.Replace("'", "''");
            driversData.DefaultView.RowFilter = $"Convert({CleanFilter}, 'System.String') like '%{safeText}%'";
        }

        private void cbSelection()
        {
            if (cbFilterDrivers.SelectedItem.ToString() != "None")
            {
                txtFilter.Visible = true;

            }

            switch (cbFilterDrivers.SelectedItem.ToString())
            {

                case "None":
                    txtFilter.Visible = false;

                    break;
                case "Driver ID":

                    FilterBy("DriverID");
                    break;
                case "Full Name":
                    FilterBy("FullName");
                    break;
                case "National No.":
                    FilterBy("NationalNo");
                    break;
                case "Person ID":
                    FilterBy("PersonID");
                    break;


            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void cbFilterDrivers_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbSelection();
        }

        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            LoadDriversData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterDrivers.SelectedItem == null) return;

            string filter = cbFilterDrivers.SelectedItem.ToString();

            if (filter == "Driver ID" || filter == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            if (filter == "Full Name")
            {
                if (char.IsNumber(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void smiAppDetails_Click(object sender, EventArgs e)
        {
            frmPersonDetails frmPerson = new frmPersonDetails(GetDriverIDSelected());
            frmPerson.ShowDialog();

        }

        private void smiShowPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            frmShowLicensesHistory showLicensesHistory = new frmShowLicensesHistory(GetDriverIDSelected());
            showLicensesHistory.ShowDialog();
        }
    }
}
