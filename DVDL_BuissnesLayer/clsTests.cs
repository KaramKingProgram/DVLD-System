using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsTests
    {
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        public clsTests()
        {
            TestID = default(int);
            TestAppointmentID = default(int);
            TestResult = default(bool);
            Notes = default(string);
            CreatedByUserID = default(int);
            _Mode = enMode.AddNew;
        }

        public clsTests(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            _Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            int newID = clsTestsData.Insert(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return newID != 0;
        }

        private bool _Update()
        {
            return clsTestsData.Update(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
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
            return clsTestsData.GetAll();
        }

        public static clsTests FindByID(int TestID)
        {
            int TestAppointmentID = default(int), CreatedByUserID = default(int);
            bool TestResult = default(bool);
            string Notes = default(string);

            if (clsTestsData.FindByID(TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            return null;
        }

        public static bool Delete(int TestID)
        {
            return clsTestsData.Delete(TestID);
        }
        public static clsTests FindByAppointmentID(int TestAppointmentID)
        {
            int TestID = default(int), CreatedByUserID = default(int);
            bool TestResult = default(bool);
            string Notes = default(string);

            if (clsTestsData.FindByAppointmentID(ref TestID, TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            return null;
        }

        public static bool IsTestPassed(int TestAppointmentID)
        {
            return clsTestsData.IsTestPass(TestAppointmentID);
        }

    }
}
