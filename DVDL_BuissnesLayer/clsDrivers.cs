using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsDrivers
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public object CreatedDate { get; set; }

        public clsDrivers()
        {
            DriverID = default(int);
            PersonID = default(int);
            CreatedByUserID = default(int);
            CreatedDate = default(object);
            _Mode = enMode.AddNew;
        }

        public clsDrivers(int DriverID, int PersonID, int CreatedByUserID, object CreatedDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsDriversData.Insert(this.PersonID, this.CreatedByUserID, this.CreatedDate);
            this.DriverID = newID;
            return newID != 0;
        }

        private bool _Update()
        {
            return clsDriversData.Update(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);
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
            return clsDriversData.GetAll();
        }

        public static DataTable GetFullDriversData()
        {
            return clsDriversData.GetFullDriversData();
        }

        public static clsDrivers FindByID(int DriverID)
        {
            int PersonID = default(int), CreatedByUserID = default(int);
            DateTime CreatedDate = default(DateTime);

            if (clsDriversData.FindByID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDrivers(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            return null;
        }

        public static bool Delete(int DriverID)
        {
            return clsDriversData.Delete(DriverID);
        }

        public static bool IsPersonExsit(int PersonID)
        {
            return clsDriversData.IsPersonExsit(PersonID);
        }
    }
}
