using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsTestAppointments
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }

        public clsTestAppointments()
        {
            TestAppointmentID = default(int);
            TestTypeID = default(int);
            LocalDrivingLicenseApplicationID = default(int);
            AppointmentDate = default(DateTime);
            PaidFees = default(decimal);
            CreatedByUserID = default(int);
            IsLocked = default(bool);
            RetakeTestApplicationID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsTestAppointments(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsTestAppointmentsData.Insert(this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
            return newID != 0;
        }

        private bool _Update()
        {
            return clsTestAppointmentsData.Update(this.TestAppointmentID, this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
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
            return clsTestAppointmentsData.GetAll();
        }

        public static clsTestAppointments FindByID(int TestAppointmentID)
        {
            int TestTypeID = default(int), LocalDrivingLicenseApplicationID = default(int),CreatedByUserID = default(int), RetakeTestApplicationID = default(int);
            DateTime AppointmentDate = default(DateTime);
            decimal PaidFees = default(decimal);
            bool IsLocked = default(bool);

            if (clsTestAppointmentsData.FindByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointments(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }
            return null;
        }

        public static DataTable GetAppointmentDataByLDLAppID(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            return clsTestAppointmentsData.GetAppointmentDataByLDLAppIDAndTestType(LocalDrivingLicenseApplicationID,TestTypeID);
        }

        public static bool Delete(int TestAppointmentID)
        {
            return clsTestAppointmentsData.Delete(TestAppointmentID);
        }

        public static bool IsRetakeTestScheduled(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestAppointmentsData.IsRetakeTest(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public static int GetLDLAppIdByAppointmentID(int AppointmentID)
        {
            return clsTestAppointmentsData.GetLDLAppIDByAppointmentID(AppointmentID);
        }
    }
}
