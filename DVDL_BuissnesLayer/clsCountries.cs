using DVDL_DataAccsessLayer;
using System;
using System.Data;

namespace DVDL_BuissnesLayer
{
    public class clsCountries
    {
       

        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountries()
        {
            CountryID = default(int);
            CountryName = default(string);
          
        }

        public clsCountries(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
       
        }

      
       
        public static DataTable GetAll()
        {
            return clsCountriesData.GetAllCountry();
        }

        public static clsCountries FindByID(int CountryID)
        {
            string CountryName = default(string);

            if (clsCountriesData.FindCountry(CountryID, ref CountryName))
            {
                return new clsCountries(CountryID, CountryName);
            }
            return null;
        }

    
    }
}
