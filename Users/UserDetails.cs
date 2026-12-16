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
    public partial class UserDetails : UserControl
    {
        clsUsers users;
       int _userID = -1;    

        public int UserID
        {
            get => _userID;
            set
            {
                _userID = value;
                if (!this.DesignMode && _userID != -1)
                {
                    loadInfo();
                }
            }
        }
        public UserDetails()
        {
            InitializeComponent();
        }

        private void loadInfo()
        {
users = clsUsers.FindByID(UserID);

            if (users != null)
            {
                personDetails1.PersonID = users.PersonID;
                lblUserID.Text = users.UserID.ToString();
                lblIsActive.Text = (users.IsActive == true) ? "Yes" : "NO";
                lblUserName.Text = users.UserName.ToString();
            }
        }
        private void UserDetails_Load(object sender, EventArgs e)
        {

            loadInfo();
        }

        private void personDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
