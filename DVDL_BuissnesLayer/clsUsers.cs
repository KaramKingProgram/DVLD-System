using DVDL_DataAccsessLayer;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace DVDL_BuissnesLayer
{
    public class clsUsers
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUsers()
        {
            UserID = default(int);
            PersonID = default(int);
            UserName = default(string);
            Password = default(string);
            IsActive = default(bool);
            _Mode = enMode.AddNew;
        }

        public clsUsers(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            _Mode = enMode.Update;
        }

        private static string ComputeHash(string Password)
        {

            using (SHA256 sha256 = SHA256.Create())
            {

                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));



                return BitConverter.ToString(hashBytes).Replace("-","");
            }
        }
        private bool _AddNew()
        {
           this.Password =  ComputeHash(Password);
            int newID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return newID != 0;
        }

        private bool _Update()
        {
           this.Password = ComputeHash(Password);
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }
        public static short IsLogain(string UserName,string Password)
        {
            Password = ComputeHash(Password);

            return clsUserData.Login(UserName, Password);
        }

        public static string GetUserNameByID(int UserID)
        {
           return clsUserData.GetUsernameByID(UserID);
        }

        public static int GetUserID (string UserName)
        {
            return clsUserData.FindUserByName(UserName);
        }

        public static bool IsUser(int PersonID)
        {
            return clsUserData.IsUser(PersonID);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        public static DataTable GetAll()
        {
            return clsUserData.GetAllUsersData();
        }

        public static clsUsers FindByID(int UserID)
        {
            int PersonID = default(int);
            string UserName = default(string), Password = default(string);
            bool IsActive = default(bool);

            if (clsUserData.FindUser(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            }
            return null;
        }

        public static bool Delete(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
    }
}
