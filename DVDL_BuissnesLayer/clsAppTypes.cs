using DVDL_DataAccsessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_BuissnesLayer
{
    public class clsAppTypes
    {
       public int ApplicationTypeID {  get; set; }

       public string ApplicationTypeTitle { get; set; }

       public decimal ApplicationFees { get; set; }

        public clsAppTypes() {
        
            ApplicationTypeID = 0;
            ApplicationTypeTitle = string.Empty;
            ApplicationFees = 0;

        
        }

        public clsAppTypes(int ApplicationID,string ApplicationTitle,decimal ApplicationFees)
        {

           this.ApplicationTypeID = ApplicationID;
           this.ApplicationTypeTitle = ApplicationTitle;
           this.ApplicationFees = ApplicationFees;


        }
        public static DataTable GetAllAppTypes()
        {
            return clsAppTypesData.GetAllAppTypesData();
        }

        public static clsAppTypes Find(int AppID)
        {
            string ApplicationTitle = string.Empty;
            decimal ApplicationFees = 0;
            if (clsAppTypesData.FindAppType(AppID,ref ApplicationTitle, ref ApplicationFees))
            {
                return new clsAppTypes(AppID,ApplicationTitle,ApplicationFees);
            }
            return null;
        }

        private bool UpdateAppType()
        {
            return clsAppTypesData.UpdateAppType(this.ApplicationTypeID,this.ApplicationTypeTitle,this.ApplicationFees);
        }

        public bool Save()
        {
           return (this.UpdateAppType());
        }

        public static decimal GetAppFees(int AppID) {

            return clsAppTypesData.GetApplicationFees(AppID);

        }

    }
}
