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
using System.IO;
using Microsoft.Win32;
namespace DVDLProject
{
    public partial class frmLoginScreen : Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();
        }

        private void SavePassAndUserNameAtRegistry(string userName, string password) {

            string Filepath = "HKEY_CURRENT_USER\\SOFTWARE\\DVDLApp\\UserNames/Passwords";

            string Name = userName;

            string Data = password;

            try
            {
                Registry.SetValue(Filepath, Name,Data, RegistryValueKind.String);

                return;
            }
            catch (Exception ex) { }
            finally {  }
        }




        private void btnLogainClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    
        public enum LoginResult
        {
            Success = 1,
            Inactive = 2,
            Invalid = 3
        }

        public static LoginResult IsLogin(string userName, string password)
        {
            short result = clsUsers.IsLogain(userName, password);

            return (LoginResult)result;
        }

     private  string LogainFilePath = @"D:\MyVs22Project\source\repos\DVDLProject\RememberMe.txt";
        private void btnLogain_Click(object sender, EventArgs e)
        {


            LoginResult result = IsLogin(txtUsername.Text, txtPassword.Text);

            switch (result)
            {
                case LoginResult.Success:

                    SavePassAndUserNameAtRegistry(txtUsername.Text, txtPassword.Text);

                    File.WriteAllText(LogainFilePath, string.Empty);

                    if (chbRememperME.Checked)
                    {



                        StreamWriter writer = new StreamWriter(LogainFilePath, true);



                        writer.WriteLine(txtUsername.Text);

                        writer.WriteLine(txtPassword.Text);

                        writer.Close();


                    }
                    Global.CurrentUser = clsUsers.FindByID(clsUsers.GetUserID(txtUsername.Text));
    
                    MainForm form1 = new MainForm();
                  
                    this.Hide();

                    form1.ShowDialog();
                    if (Global.CurrentUser != null)
                    {
                        Application.Exit();
                    }
                    this.Show();
                    break;

                case LoginResult.Inactive:
                    MessageBox.Show(
                        "Your Account DisActivated Please Contact Your Admin",
                        "Permission Message",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    break;

                case LoginResult.Invalid:
                    MessageBox.Show(
                        "Invalid Username/Password !!",
                        "Wrong Message",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    break;

            }


        }

        private void btnShowHidePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
                btnShowHidePassword.Image = Properties.Resources.hide;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                btnShowHidePassword.Image = Properties.Resources.visible;
            }

        }

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            if (File.Exists(LogainFilePath))
            {
                string[] lines = File.ReadAllLines(LogainFilePath);

                if (lines.Length >= 2)
                {
                    chbRememperME.Checked = true;
                    txtUsername.Text = lines[0];
                    txtPassword.Text = lines[1];
                }
            }
        }
    }
}
