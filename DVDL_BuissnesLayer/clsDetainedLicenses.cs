using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsDetainedLicenses
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }

        public clsDetainedLicenses()
        {
            DetainID = default(int);
            LicenseID = default(int);
            DetainDate = default(DateTime);
            FineFees = default(decimal);
            CreatedByUserID = default(int);
            IsReleased = default(bool);
            ReleaseDate = default(DateTime);
            ReleasedByUserID = default(int);
            ReleaseApplicationID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsDetainedLicenses(int DetainID, int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsDetainedLicensesData.Insert(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
            this.DetainID = newID;
            return newID != 0;
        }

        private bool _Update()
        {
            return clsDetainedLicensesData.Update(this.DetainID, this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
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
            return clsDetainedLicensesData.GetAll();
        }

        public static clsDetainedLicenses FindByID(int DetainID)
        {
            int LicenseID = default(int), CreatedByUserID = default(int),ReleasedByUserID = default(int), ReleaseApplicationID = default(int);
            bool IsReleased = default(bool);
            DateTime DetainDate = default(DateTime), ReleaseDate = default(DateTime);
            decimal FineFees = default(decimal);
            if (clsDetainedLicensesData.FindByID(DetainID, ref LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            return null;
        }

        public static bool Delete(int DetainID)
        {
            return clsDetainedLicensesData.Delete(DetainID);
        }

        public static bool IsDetained(int LicenseID)
        {
            return clsDetainedLicensesData.IsDetain(LicenseID);
        }

        public static clsDetainedLicenses FindByLicenseID(int LicenseID)
        {

            int DetainID = default(int), CreatedByUserID = default(int), ReleasedByUserID = default(int), ReleaseApplicationID = default(int);
            bool IsReleased = default(bool);
            DateTime DetainDate = default(DateTime), ReleaseDate = default(DateTime);
            decimal FineFees = default(decimal);
            if (clsDetainedLicensesData.FindByIDLicenseID(ref DetainID, LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            return null;
        }

        public static clsDetainedLicenses FindDetainLicenseByLicenseID(int LicenseID)
        {

            int DetainID = default(int), CreatedByUserID = default(int), ReleasedByUserID = default(int), ReleaseApplicationID = default(int);
            bool IsReleased = default(bool);
            DateTime DetainDate = default(DateTime), ReleaseDate = default(DateTime);
            decimal FineFees = default(decimal);
            if (clsDetainedLicensesData.FindDetainLicenseByID(ref DetainID, LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            return null;
        }

        public static DataTable GetFullDetainedLicensesData() { 
        return clsDetainedLicensesData.GetFullDetaineLicensesData();
        }

    }
}
