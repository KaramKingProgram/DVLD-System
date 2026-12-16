using DVDL_BuissnesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDLProject
{
    public partial class PersonDetails : UserControl
    {
        private int _personID = -1;
        private clsPeople Person;

        public int PersonID
        {
            get => _personID;
            set
            {
                _personID = value;
                if (!this.DesignMode && _personID != -1)
                {
                    LoadPersonInfo();
                }
            }
        }

        public PersonDetails()
        {
            InitializeComponent();
        }

        private string FullName()
        {
            return $"{Person.FirstName} {Person.SecondName} {Person.ThirdName} {Person.LastName}";
        }

        private void LoadPersonInfo()
        {
            Person = clsPeople.FindByID(_personID);

            if (Person == null) return;

            lblPersonID.Text = _personID.ToString();
            lblName1.Text = FullName();
            lblNationalNo1.Text = Person.NationalNo;
            lblGender1.Text = (Person.Gendor == 0) ? "Male" : "Female";
            lblEmail1.Text = Person.Email;
            lblAddress1.Text = Person.Address;
            lblDate.Text = Person.DateOfBirth.ToString("d");
            lblPhone1.Text = Person.Phone;
            lblCountry1.Text = clsCountries.FindByID(Person.NationalityCountryID)
               
                .CountryName;

            if (!string.IsNullOrEmpty(Person.ImagePath) &&
                System.IO.File.Exists(Person.ImagePath))
            {
                pbPerson.LoadAsync(Person.ImagePath);
            }
            else
            {
                pbPerson.Image = Properties.Resources.isUser;
            }
        }

   
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAdd_EditPerson add_EditPerson = new frmAdd_EditPerson(_personID);
            add_EditPerson.ShowDialog();
            LoadPersonInfo();
        }

        private void gbPersonInfo_Click(object sender, EventArgs e)
        {

        }
    }

}
