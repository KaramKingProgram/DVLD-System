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
    public partial class frmShowLicensesHistory : Form
    {
        private int _PersonID = 0;
        public frmShowLicensesHistory(int personID)
        {
            InitializeComponent();
            _PersonID = personID;
        }

        private void _LoadHistoryLicensesData()
        {
            if (_PersonID == 0) {
                MessageBox.Show("There is no person selected this form will be closed", "EMPTY INFO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            ucUserAndFilter1.SetPersonID(this._PersonID);

            DataTable LocalDAta = clsLicenses.GetLLicensesHistory(_PersonID);
            dgvLocalLicenses.DataSource = LocalDAta;
            lblLocalLicenseRecords.Text = LocalDAta.Rows.Count.ToString();

            DataTable InternationalData = clsInternationalLicenses.GetInternationalLicensesHistory(_PersonID);
            dgvInternationalLicneses.DataSource = InternationalData;
            lblInternationalLicenseRecords.Text = InternationalData.Rows.Count.ToString();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowLicensesHistory_Load(object sender, EventArgs e)
        {
            _LoadHistoryLicensesData();
        }
        bool IsLocalLicense = false;
        private int GetLicenseID()
        {
            if (tabControl1.SelectedIndex==0)
            {
                IsLocalLicense = true;

                return Convert.ToInt32(dgvLocalLicenses.CurrentRow.Cells["Lic.ID"].Value);
            }
            else
            {
                IsLocalLicense = false;
                return Convert.ToInt32(dgvInternationalLicneses.CurrentRow.Cells["int.License ID"].Value);
            }
        }
        private void smiAppDetails_Click(object sender, EventArgs e)
        {
            if (IsLocalLicense)
            {
                frmLocalDrivingLicenseInfo localDrivingLicenseInfo = new frmLocalDrivingLicenseInfo(GetLicenseID());
                localDrivingLicenseInfo.ShowDialog();
            }
            else
            {
               frmInternationalDriverInfo internationalDriverInfo = new frmInternationalDriverInfo(GetLicenseID());
                internationalDriverInfo.ShowDialog();
            }
        }
        }
    }
