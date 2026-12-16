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
    public partial class frmPersonDetails : Form
    {
        private int PersonID = -1;
        public frmPersonDetails(int PersonID)
        {
            this.PersonID = PersonID;
            InitializeComponent();
            
        }

        private void frmPersonDetails_Load(object sender, EventArgs e)
        {
            personDetails2.PersonID = this.PersonID;
        }
    }
}
