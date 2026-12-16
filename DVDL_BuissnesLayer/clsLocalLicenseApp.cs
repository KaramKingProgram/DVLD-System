using DVDL_DataAccsessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_BuissnesLayer
{
    public class clsLocalLicenseApp
    {

        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        public clsLocalLicenseApp()
        {
            LocalDrivingLicenseApplicationID = default(int);
            ApplicationID = default(int);
            LicenseClassID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsLocalLicenseApp(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.ApplicationID = ApplicationID;
            this.LicenseClassID = LicenseClassID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsLocalDrivingLicenseApplicationsData.Insert(this.ApplicationID, this.LicenseClassID);
            return newID != 0;
        }

        public static int AddNewLocalDrivingLicenseApp(int ApplicationID,int LicenseClassID)
        {
            return clsLocalDrivingLicenseApplicationsData.AddNewLocalLicenseAppData(ApplicationID, LicenseClassID);
        }
        private bool _Update()
        {
            return clsLocalDrivingLicenseApplicationsData.Update(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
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

        public static bool IsLicenseClassExists(int LDLAppID)
        {
            return clsLocalDrivingLicenseApplicationsData.IsExsit(LDLAppID);
        }
        public static DataTable GetAll()
        {
            return clsLocalDrivingLicenseApplicationsData.GetAll();
        }

        public static clsLocalLicenseApp FindByID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = default(int), LicenseClassID = default(int);

            if (clsLocalDrivingLicenseApplicationsData.FindByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
            {
                return new clsLocalLicenseApp(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
            }
            return null;
        }

        public static bool Delete(int LocalDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.Delete(LocalDrivingLicenseApplicationID);
        }

    }
}
