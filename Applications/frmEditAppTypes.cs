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
using static DVDL_BuissnesLayer.clsPeople;

namespace DVDLProject
{
    public partial class frmEditAppTypes : Form
    {
        private int AppTypeID = 0;

        private clsAppTypes AppTypes = new clsAppTypes();
        public frmEditAppTypes(int appTypeID)
        {
            InitializeComponent();
            AppTypeID = appTypeID;  
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
           
        }

        private void txtAppFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }

        }
        private void LoadData()
        {
            AppTypes = clsAppTypes.Find(AppTypeID);

            lblAppTypeID.Text = AppTypeID.ToString();
            txtAppTitle.Text = AppTypes.ApplicationTypeTitle;
            txtAppFees.Text = AppTypes.ApplicationFees.ToString();


        }
        private void frmEditAppTypes_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtAppFees.Text.Length <= 0 || txtAppTitle.Text.Length <= 0) {
                MessageBox.Show("App Title/App Fees Is blank or Empty!!", "SAVE MESSAGE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.AppTypes.ApplicationFees = Convert.ToDecimal(txtAppFees.Text.Trim());
            this.AppTypes.ApplicationTypeTitle = txtAppTitle.Text.Trim();

            if (AppTypes.Save())
            {
                MessageBox.Show("Saved Was Successfully", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            
            else
            {
                MessageBox.Show("Saved AppType was Faild :(", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }
    }
}
