using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsInternationalLicenses
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        public clsInternationalLicenses()
        {
            InternationalLicenseID = default(int);
            ApplicationID = default(int);
            DriverID = default(int);
            IssuedUsingLocalLicenseID = default(int);
            IssueDate = default(DateTime);
            ExpirationDate = default(DateTime);
            IsActive = default(bool);
            CreatedByUserID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsInternationalLicenses(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsInternationalLicensesData.Insert(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            this.InternationalLicenseID = newID;
            return newID != 0;
        }

        private bool _Update()
        {
            return clsInternationalLicensesData.Update(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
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
            return clsInternationalLicensesData.GetAll();
        }

        public static clsInternationalLicenses FindByID(int InternationalLicenseID)
        {
            int ApplicationID = default(int), DriverID = default(int), IssuedUsingLocalLicenseID = default(int), CreatedByUserID = default(int);
            DateTime IssueDate = default(DateTime), ExpirationDate = default(DateTime);
            bool IsActive = default(bool);

            if (clsInternationalLicensesData.FindByID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
            {
                return new clsInternationalLicenses(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
            }
            return null;
        }

        public static bool Delete(int InternationalLicenseID)
        {
            return clsInternationalLicensesData.Delete(InternationalLicenseID);
        }

        public static DataTable GetInternationalLicensesHistory(int PersonID)
        {
            return clsInternationalLicensesData.GetInternationalLicensesHistory(PersonID);
        }

        public static int GetInterIDIfHasAnActiveInternationalLicense(int DriverID)
        {
            return clsInternationalLicensesData.GetInterIDIfHasAnActiveInternationalLicense(DriverID);
        }
    }
}
