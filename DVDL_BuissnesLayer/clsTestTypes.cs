using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsTestTypes
    {
        //enum enMode { AddNew = 0, Update = 1 }
        //private enMode _Mode;

        public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }

        public clsTestTypes()
        {
            TestTypeID = default(int);
            TestTypeTitle = default(string);
            TestTypeDescription = default(string);
            TestTypeFees = default(decimal);
            //_Mode = enMode.AddNew;
        }

        public clsTestTypes(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.TestTypeID = TestTypeID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;
            //_Mode = enMode.Update;
        }

       

        private bool _Update()
        {
            return clsTestTypesData.UpdateTestType(this.TestTypeID, this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
        }

        public bool Save()
        {
            return _Update();
            }

            public static DataTable GetAll()
        {
            return clsTestTypesData.GetAllTestTypesData();
        }

        public static clsTestTypes FindByID(int TestTypeID)
        {
            string TestTypeTitle = default(string), TestTypeDescription = default(string);
            decimal TestTypeFees = default(decimal);

            if (clsTestTypesData.FindTestType(TestTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            }
            return null;
        }

        public static decimal GetTestTypeFeesByID(int TestTypeID)
        { 
           return clsTestTypesData.GetTestTypeFeesByID(TestTypeID);
        }

    }
}
