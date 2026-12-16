using DVDL_DataAccsessLayer;
using System;
using System.Data;
using System.Runtime.InteropServices;

namespace DVDL_BuissnesLayer
{
    public class clsLicenses
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public clsLicenses()
        {
            LicenseID = default(int);
            ApplicationID = default(int);
            DriverID = default(int);
            LicenseClass = default(int);
            IssueDate = default(DateTime);
            ExpirationDate = default(DateTime);
            Notes = default(string);
            PaidFees = default(decimal);
            IsActive = default(bool);
            IssueReason = default(byte);
            CreatedByUserID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsLicenses(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsLicensesData.Insert(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
            this.LicenseID = newID;
            return newID != 0;
        }

        private bool _Update()
        {
            return clsLicensesData.Update(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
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
            return clsLicensesData.GetAll();
        }

        public static DataTable GetLLicensesHistory(int PersonID)
        {
            return clsLicensesData.GetLocalLicensesHistory(PersonID);
        }
        public static clsLicenses FindByID(int LicenseID)
        {
            int ApplicationID = default(int), DriverID = default(int), LicenseClass = default(int);
            DateTime IssueDate = default(DateTime), ExpirationDate = default(DateTime);
            string Notes = default(string);
            decimal PaidFees = default(decimal);
            bool IsActive = default(bool);
            byte IssueReason = default(byte);
            int CreatedByUserID = default(int);

            if (clsLicensesData.FindByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenses(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            return null;
        }

        public static bool Delete(int LicenseID)
        {
            return clsLicensesData.Delete(LicenseID);
        }

        public static int GetLicenseIDByAppID(int ApplicationID)
        {
            return clsLicensesData.GetLicenseIDByAppID(ApplicationID);
        }

        public static bool IsExsit(int LicenseID)
        {
            return clsLicensesData.IsExsit(LicenseID);
        }
    }
}
