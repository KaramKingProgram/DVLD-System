using DVDL_DataAccsessLayer;
using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace DVDL_BuissnesLayer
{
    public class clsPeople
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public clsPeople()
        {
            PersonID = default(int);
            NationalNo = default(string);
            FirstName = default(string);
            SecondName = default(string);
            ThirdName = default(string);
            LastName = default(string);
            DateOfBirth = default(DateTime);
            Gendor = default(byte);
            Address = default(string);
            Phone = default(string);
            Email = default(string);
            NationalityCountryID = default(int);
            ImagePath = default(string);
            _Mode = enMode.AddNew;
        }

        public clsPeople(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsPeopleData.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return newID != 0;
        }

        private bool _Update()
        {
            return clsPeopleData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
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
            return clsPeopleData.GetPeopleData();
        }

        public static bool IsPersonExsit(string NationalNo)
        {
            return clsPeopleData.IsPersonExsit(NationalNo);
        }

     
        public static DataTable GetAllPeropleData()
        {
            return clsPeopleData.GetRealPeopleData();
        }

        public static int GetPersonID(string NationalNo)
        {
            return clsPeopleData.GetPersonIDByNationalNo(NationalNo);
        }

        public string GetPersonFullNameByID()
        {
            return (this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName);
        }

        public static clsPeople FindByID(int PersonID)
        {
            string NationalNo = default(string), FirstName = default(string), SecondName = default(string), ThirdName = default(string), LastName = default(string),Address = default(string), Phone = default(string), Email = default(string), ImagePath = default(string);
            DateTime DateOfBirth = default(DateTime);
            byte Gendor = default(byte);
            int NationalityCountryID = default(int);

            if (clsPeopleData.FindByID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            return null;
        }

        public static bool Delete(int PersonID)
        {
            return clsPeopleData.DeletePerson(PersonID);
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPeopleData.IsPersonExsit(PersonID);
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return clsPeopleData.IsPersonExsit(NationalNo);
        }
    }
}
