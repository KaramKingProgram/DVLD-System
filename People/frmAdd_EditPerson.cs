using DVDL_BuissnesLayer;
using Guna.UI2.WinForms;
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
using System.IO;
using System.Diagnostics;

namespace DVDLProject
{
    public partial class frmAdd_EditPerson : Form
    {

        private enum EnMode {AddNew = 0,Update =  1}
        private EnMode Mode;

        public delegate void  DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;
        private int PersonID {  get; set; }

        private clsPeople Person;
        public frmAdd_EditPerson(int PersonID)
        {
            InitializeComponent();
            if (PersonID != -1)
            {
                Mode = EnMode.Update;
                this.PersonID = PersonID;
            }
            else {
            Mode = EnMode.AddNew;
            }
        }

        private void _LoadData()
        {

            FillCountryBox();

            if (Mode == EnMode.AddNew)
            {
                lblAddEditPerson.Text = "Add New Person";
                this.Person = new clsPeople();
                return;
            }

            this.Person = clsPeople.FindByID(this.PersonID);

            if (this.Person == null)
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + PersonID.ToString(), "Warnning Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                this.Close();

                return;

            }

            lblAddEditPerson.Text = "Update Person";

            lblPersonId.Text = this.PersonID.ToString();    

            txtFirstName.Text = this.Person.FirstName;
            txtSecondName.Text = this.Person.SecondName;
            txtThirdName.Text = this.Person.ThirdName;
            txtLastName.Text = this.Person.LastName;

            txtPhoneNumber.Text = this.Person.Phone;
            txtEmail.Text = this.Person.Email;
            txtNationalNo.Text = this.Person.NationalNo;
            txtAddress.Text = this.Person.Address;

            dtpDateOfBirth.Value = this.Person.DateOfBirth;

            cbCountries.SelectedValue = this.Person.NationalityCountryID;


            rbMale.Checked = (Person.Gendor == 0);
            rbFemale.Checked = (Person.Gendor == 1);

            if(Person.ImagePath != null)
            {
                pbImage.LoadAsync(Person.ImagePath);
            }
            else
            {
                pbImage.Image = pbImage.InitialImage;
            }

            SuccsessPoins = 6;
        }

        private void FillCountryBox()
        {
            DataTable CountryTable = clsCountries.GetAll();

            cbCountries.DataSource = CountryTable;
            cbCountries.DisplayMember = "CountryName"; // what user sees
            cbCountries.ValueMember = "CountryID";     // underlying value

            // Select Palestine by name
            for (int i = 0; i < CountryTable.Rows.Count; i++)
            {
                if (CountryTable.Rows[i]["CountryName"].ToString() == "Palestine")
                {
                    cbCountries.SelectedIndex = i;
                    break;
                }
            }
        }


        private void frmAdd_EditPerson_Load(object sender, EventArgs e)
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            _LoadData();
        }
     
        private byte SuccsessPoins  = 0;

        private void ValidationNationalNoExsit()
        {
            if (clsPeople.IsPersonExist(txtNationalNo.Text))
            {
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "National No ["+txtNationalNo.Text+ "] Is Exsit");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, string.Empty);
            }
        }



        private void rbFemale_Click(object sender, EventArgs e)
        {
            if (!ChangeImage)
            pbImage.Image = Properties.Resources.user_female;
        }

        private void rbMale_Click(object sender, EventArgs e)
        {
            if (!ChangeImage)
                pbImage.Image = Properties.Resources.isUser;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke(this, this.PersonID);
            this.Close();
        }


        public static System.Drawing.Image FixImageOrientation(System.Drawing.Image img)
        {
            if (img.PropertyIdList.Contains(0x0112))
            {
                var prop = img.GetPropertyItem(0x0112);
                int orientation = prop.Value[0];

                RotateFlipType rotateFlip = RotateFlipType.RotateNoneFlipNone;

                switch (orientation)
                {
                    case 3:
                        rotateFlip = RotateFlipType.Rotate180FlipNone;
                        break;
                    case 6:
                        rotateFlip = RotateFlipType.Rotate90FlipNone;
                        break;
                    case 8:
                        rotateFlip = RotateFlipType.Rotate270FlipNone;
                        break;
                }

                if (rotateFlip != RotateFlipType.RotateNoneFlipNone)
                {
                    img.RotateFlip(rotateFlip);
                    img.RemovePropertyItem(0x0112); // مهم جدًا
                }
            }

            return img;
        }

        private bool ChangeImage = false;

        private string ImagePath = string.Empty;
        private void llbSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Title = "Set Image";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath);
                ImagePath = selectedFilePath;
                pbImage.Load(selectedFilePath);

                ChangeImage = true; 

                pbImage.Image= FixImageOrientation(pbImage.Image);

                

                llbRemove.Visible = true;
                // ...
            }
        }

        private void llbRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
        
            if (!string.IsNullOrEmpty(this.Person.ImagePath) && File.Exists(this.Person.ImagePath))
            {
                try
                {
                    File.Delete(this.Person.ImagePath);
                }
                catch { }
            }

            pbImage.Image = (rbFemale.Checked) ? Properties.Resources.user_female : Properties.Resources.isUser;
            this.Person.ImagePath = ""; // clear path in object
            ChangeImage = false;
            llbRemove.Visible = false;

        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {

                errorProvider1.SetError(txtFirstName, txtFirstName.Text + " is Mustn't be Empty!!");


            }
            else
            {
                errorProvider1.SetError(txtFirstName, string.Empty);
                SuccsessPoins++;
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSecondName.Text))
            {

                errorProvider1.SetError(txtSecondName, txtSecondName.Text + " is Mustn't be Empty!!");


            }
            else
            {
                errorProvider1.SetError(txtSecondName, string.Empty);
                SuccsessPoins++;
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text))
            {

                errorProvider1.SetError(txtLastName, txtLastName.Text + " is Mustn't be Empty!!");


            }
            else
            {
                errorProvider1.SetError(txtLastName, string.Empty);
                SuccsessPoins++;
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {

      

            if (string.IsNullOrEmpty(txtNationalNo.Text))
            {

                errorProvider1.SetError(txtNationalNo, txtNationalNo.Text + " is Mustn't be Empty!!");
            
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, string.Empty);
                ValidationNationalNoExsit();
                SuccsessPoins++;
            }
            
           
        }

        private void txtPhoneNumber_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhoneNumber.Text))
            {

                errorProvider1.SetError(txtPhoneNumber, txtPhoneNumber.Text + " is Mustn't be Empty!!");


            }
            else
            {
                errorProvider1.SetError(txtPhoneNumber, string.Empty);
                SuccsessPoins++;
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text))
            {

                errorProvider1.SetError(txtAddress, txtAddress.Text + " is Mustn't be Empty!!");


            }
            else
            {
                errorProvider1.SetError(txtAddress, string.Empty);
                SuccsessPoins++;
            }
        }

        private void SaveNewPicture()
        {
       if (ChangeImage)
            {
                string sourcePath = this.ImagePath; // path of the newly selected image
                string destFolder = @"D:\MyVs22Project\source\repos\DVDLProject\DVLD Pictures";

                // Ensure destination folder exists
                if (!Directory.Exists(destFolder))
                    Directory.CreateDirectory(destFolder);

                // Delete old picture if it exists and is different from the new one
                if (!string.IsNullOrEmpty(this.Person.ImagePath) &&
                    File.Exists(this.Person.ImagePath) &&
                    this.Person.ImagePath != sourcePath)
                {
                    try
                    {
                        File.Delete(this.Person.ImagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not delete old image: " + ex.Message);
                    }
                }

                // Generate a unique name like NEWID()
                string ext = Path.GetExtension(sourcePath); // get file extension
                string uniqueName = Guid.NewGuid().ToString() + ext; // NEWID equivalent
                string destFile = Path.Combine(destFolder, uniqueName);

                // Copy the new file
                try
                {
                    File.Copy(sourcePath, destFile);
                    this.Person.ImagePath = destFile; // update the path in your object
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving new image: " + ex.Message);
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           if (this.SuccsessPoins < 6)
            {
                MessageBox.Show("Saved Was Falid because Filed/s Is Empty","Save Message",MessageBoxButtons.OK, MessageBoxIcon.Error); 
                return;
            }


           

           this.Person.PersonID = this.PersonID;
           this.Person.FirstName = txtFirstName.Text.Trim();
           this.Person.LastName = txtLastName.Text.Trim();
           this.Person.SecondName = txtSecondName.Text.Trim();
           this.Person.ThirdName = txtThirdName.Text.Trim();
           this.Person.Address = txtAddress.Text;
           this.Person.Phone = txtPhoneNumber.Text;
            this.Person.NationalNo = txtNationalNo.Text;
            this.Person.DateOfBirth = dtpDateOfBirth.Value;

            if (txtEmail.Text != "")
                this.Person.Email = txtEmail.Text;
            else
                this.Person.Email = "";

            this.Person.Gendor = (rbFemale.Checked == true) ? Convert.ToByte(1) : Convert.ToByte(0);


            SaveNewPicture();


            this.Person.NationalityCountryID = (int) cbCountries.SelectedValue;

            if (this.Person.Save())
            {
                Mode = EnMode.Update;
                MessageBox.Show("Saved Was Successfully", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.PersonID = Person.PersonID;
                lblPersonId.Text = this.PersonID.ToString();
                lblAddEditPerson.Text = "Update Person";

            }
            else
            {
                MessageBox.Show("Saved Person was Faild :(", "Save Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }




        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmail.Text) && !txtEmail.Text.EndsWith("@gmail.com")){

                errorProvider1.SetError(txtEmail, "Invalid Email Address");
                txtEmail.Focus();

            }
            else
            {

                errorProvider1.SetError(txtEmail,string.Empty);

            }
        }

        private void frmAdd_EditPerson_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataBack?.Invoke(this, this.PersonID);
        }
    }
}
