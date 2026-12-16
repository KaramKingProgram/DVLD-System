using DVDL_DataAccsessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_BuissnesLayer
{
    public class clsLicenseClass
    {

        public static decimal GetPriceByID(int ClassID)
        {
            return clsLicensesClassData.GetPriceByID(ClassID);
        }
        public static DataTable GetLicenseClassData()
        {
            return clsLicensesClassData.GetAllLicenseClass();
        }

        public static string GetLicenseClassNameByID(int ClassID)
        {

            return clsLicensesClassData.GetLicenseClassNameByID(ClassID);

        }
    }
}
