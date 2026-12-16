using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsApplications
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public byte ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        public clsApplications()
        {
            ApplicationID = default(int);
            ApplicantPersonID = default(int);
            ApplicationDate = default(DateTime);
            ApplicationTypeID = default(int);
            ApplicationStatus = default(byte);
            LastStatusDate = default(DateTime);
            PaidFees = default(decimal);
            CreatedByUserID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsApplications(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, byte ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsApplicationsData.InsertApplication(this.ApplicantPersonID, this.ApplicationTypeID,  this.PaidFees, this.CreatedByUserID);
            this.ApplicationID = newID;
            return newID != 0;
        }

        private bool _Update()
        {
            return clsApplicationsData.UpdateApplication(this.ApplicationID , this.ApplicationStatus);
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
            return clsApplicationsData.GetAllApplicationsWithDetails();
        }

        public static DataTable GetAllByID(int ApplicationID)
        {
            return clsApplicationsData.GetApplicationDetailsByID(ApplicationID);
        }

        public static DataTable GetApplicationsDetailsByLDLAppID(int LDLAppID)
        {
            return clsApplicationsData.GetApplicationDetailsByLDLID(LDLAppID);
        }

        public static string GetApplicationStatusTitleByLDLID(int LDLAppID)
        {
            return clsApplicationsData.GetApplicationStatusByLDLID(LDLAppID);
        }

        public static int GetAppPassedTestsCount(int LDAppID)
        {
            return clsApplicationsData.GetAppPassedTest(LDAppID);
        }

        public static DataTable GetFullApplicationByAppID(int ApplicationID)
        {
            return clsApplicationsData.GetFullApplicationDetailsByAppID(ApplicationID);
        }

        public static DataTable GetFullApplicationDetailsByLDLAppID(int LDLAppID)
        {
            return clsApplicationsData.GetFullApplicationDetailsByLDLAppID(LDLAppID);
        }

        public static int GetPersonIDByAppID(int appID)
        {
            return clsApplicationsData.GetPersonIDByAppID(appID);        
        }
            public static clsApplications FindByID(int ApplicationID)
        {
            int ApplicantPersonID = default(int),ApplicationTypeID = default(int),CreatedByUserID = default(int);

            DateTime ApplicationDate = default(DateTime), LastStatusDate = default(DateTime);
            byte ApplicationStatus = default(byte);
            decimal PaidFees = default(decimal);

            if (clsApplicationsData.FindByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplications(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            return null;
        }

  
        

        public static bool Delete(int ApplicationID)
        {
            return clsApplicationsData.DeleteApplication(ApplicationID);
        }

        public static int IsPersonHasActiveAppForClass(int personID, int licenseClassID)
        {
            DataTable dt = clsApplicationsData.GetFullAppByPersonID(personID);

            foreach (DataRow row in dt.Rows)
            {
                if ((int)row["LicenseClassID"] == licenseClassID &&
                    (byte)row["ApplicationStatus"] != 2) // 2 = Cancelled
                {
                    return (int)row["ApplicationID"];
                }
            }

            return 0;
        }

        public static bool ChangeAppStatus(int applicationID, byte newStatus)
        {
            return clsApplicationsData.UpdateApplication(applicationID, newStatus);
        }

    }
}
