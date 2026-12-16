using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_DataAccsessLayer
{
    public class clsLicensesClassData
    {
        public static DataTable GetAllLicenseClass()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select * from LicenseClasses";

            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return dt;
        }

        public static string GetLicenseClassNameByID(int ClassID)
        {
            string className = string.Empty;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select ClassName from LicenseClasses where LicenseClassID=@ClassID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ClassID", ClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    className = result.ToString();
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return className;

        }

        public static decimal GetPriceByID(int ClassID)
        {
            decimal price = 0;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "select ClassFees from LicenseClasses where LicenseClassID=@ClassID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ClassID", ClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    price = Convert.ToDecimal(result);
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return price;
        }

        }
    }
