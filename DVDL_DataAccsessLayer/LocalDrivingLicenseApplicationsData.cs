using System;
using System.Data;
using System.Data.SqlClient;

namespace DVDL_DataAccsessLayer
{
    public class clsLocalDrivingLicenseApplicationsData
    {
        // Get All LocalDrivingLicenseApplications
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [LocalDrivingLicenseApplications]", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving LocalDrivingLicenseApplications: " + ex.Message);
            }
        }

        // Find by Primary Key
        public static bool FindByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [LocalDrivingLicenseApplications] WHERE [LocalDrivingLicenseApplicationID] = @LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = reader["ApplicationID"] != DBNull.Value ? (int)reader["ApplicationID"] : default(int);
                    LicenseClassID = reader["LicenseClassID"] != DBNull.Value ? (int)reader["LicenseClassID"] : default(int);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        // Insert New Record
        public static int Insert(int ApplicationID, int LicenseClassID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [LocalDrivingLicenseApplications] ([ApplicationID], [LicenseClassID]) VALUES (@ApplicationID, @LicenseClassID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting LocalDrivingLicenseApplications: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [LocalDrivingLicenseApplications] SET [ApplicationID] = @ApplicationID, [LicenseClassID] = @LicenseClassID WHERE [LocalDrivingLicenseApplicationID] = @LocalDrivingLicenseApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating LocalDrivingLicenseApplications: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int LocalDrivingLicenseApplicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [LocalDrivingLicenseApplications] WHERE [LocalDrivingLicenseApplicationID] = @LocalDrivingLicenseApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting LocalDrivingLicenseApplications: " + ex.Message);
            }
        }

        public static int AddNewLocalLicenseAppData(int applicationID, int licenseClassID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "INSERT INTO LocalDrivingLicenseApplications " +
                "(ApplicationID, LicenseClassID) " +
                "VALUES (@ApplicationID, @LicenseClassID); " +
                "SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            int newID = 0;
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                {
                    newID = Convert.ToInt32(result);

                }


            }
            catch (Exception ex)
            {
                throw new Exception("Error adding new local license application data: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return newID;
        }


        public static int LicenseClassForPersonByAppID(int applicationID)
        {

            int licenseClassID = 0;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select LicenseClassID from LocalDrivingLicenseApplications where ApplicationID = @applicationID";


            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@applicationID", applicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (result != null)
                {
                    licenseClassID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return licenseClassID;

        }

        public static bool IsExsit(int LDLAppID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select Found = 1 from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @LDLAppID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LDLAppID", LDLAppID);

            bool isExist = false;

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();
                if (Convert.ToInt32(result) == 1)
                {
                    isExist = true;

                }
            }
            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return isExist;
        }
    }
}
