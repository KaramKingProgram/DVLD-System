using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Diagnostics;

namespace DVDL_DataAccsessLayer
{
    public class clsApplicationsData
    {

        // Get All Applications with Details from View
        public static DataTable GetAllApplicationsWithDetails()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View]", conn))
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
                throw new Exception("Error retrieving applications: " + ex.Message);
            }
        }

        // Get Application Details by ID from View
        public static DataTable GetApplicationDetailsByID(int applicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE ApplicationID = @ApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving application details: " + ex.Message);
            }
        }

        public static DataTable GetFullApplicationDetailsByAppID(int applicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseFullApplications_View] WHERE ApplicationID = @ApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving application details: " + ex.Message);
            }
        }

        public static DataTable GetFullApplicationDetailsByLDLAppID(int LDLAppID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseFullApplications_View] WHERE LocalDrivingLicenseApplicationID = @LDLAppID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LDLAppID", LDLAppID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving application details: " + ex.Message);
            }
        }

        public static DataTable GetApplicationDetailsByNationalNo(string NationalNo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE NationalNo = @NationalNo", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving application details: " + ex.Message);
            }
        }

        public static DataTable GetFullAppByPersonID(int PersonID) {

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseFullApplications_View] WHERE ApplicantPersonID = @PersonID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@PersonID", PersonID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving application details: " + ex.Message);
            }


        }

        public static int GetAppPassedTest(int LDAppID)
        {
            int passedTestCount = 0;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT PassedTestCount FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE [L.D.LAppID] = @AppID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AppID", LDAppID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    passedTestCount = (int)result;
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return passedTestCount;
        }
        public static bool GetApplicationDetailsByID(int applicationID, ref string className, ref string nationalNo,
           ref string fullName, ref DateTime applicationDate, ref int passedTestCount, ref byte status)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE L_D_AppID = @ApplicationID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    className = reader["ClassName"].ToString();
                    nationalNo = reader["NationalNo"].ToString();
                    fullName = reader["FullName"].ToString();
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    passedTestCount = (int)reader["PassedTestCount"];
                    status = (byte)reader["Status"];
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

        public static int GetPersonIDByAppID(int appID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            int PersonID = 0;

            string Query = "select ApplicantPersonID from Applications where ApplicationID = @appID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("appID", appID);

            try
            {
                connection.Open();

                object Result = cmd.ExecuteScalar();

                if (Result != null)
                {
                    PersonID = (int)Result;
                }
            }
            catch (Exception ex) { GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message); throw; }
            finally { connection.Close(); }

            return PersonID;

        }


        public static bool FindByID(int applicationID, ref int applicantPersonID, ref DateTime applicationDate,
    ref int applicationTypeID, ref byte applicationStatus, ref DateTime lastStatusDate,
    ref decimal paidFees, ref int createdByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [dbo].[Applications] WHERE [ApplicationID] = @ApplicationID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    applicantPersonID = (int)reader["ApplicantPersonID"];
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = (byte)reader["ApplicationStatus"];
                    lastStatusDate = reader["LastStatusDate"] != DBNull.Value ? (DateTime)reader["LastStatusDate"] : DateTime.MinValue;
                    paidFees = (decimal)reader["PaidFees"];
                    createdByUserID = (int)reader["CreatedByUserID"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }




        public static bool FindByPersonID( int applicantPersonID,ref int applicationID, ref DateTime applicationDate,
ref int applicationTypeID, ref byte applicationStatus, ref DateTime lastStatusDate,
ref decimal paidFees, ref int createdByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [dbo].[Applications] WHERE [applicantPersonID] = @applicantPersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@applicantPersonID", applicantPersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    applicationID = (int)reader["ApplicationID"];
                    applicationDate = (DateTime)reader["ApplicationDate"];
                    applicationTypeID = (int)reader["ApplicationTypeID"];
                    applicationStatus = (byte)reader["ApplicationStatus"];
                    lastStatusDate = reader["LastStatusDate"] != DBNull.Value ? (DateTime)reader["LastStatusDate"] : DateTime.MinValue;
                    paidFees = (decimal)reader["PaidFees"];
                    createdByUserID = (int)reader["CreatedByUserID"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static byte GetApplicationStatusByID(int applicationID)
        {
           byte StatusType = 1;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select ApplicationStatus from Applications where ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != DBNull.Value) {

                   StatusType = (byte)result;

                }
                 
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return StatusType;

        }

        public static string GetApplicationStatusByLDLID(int LDLAppID)
        {
            string StatusType = string.Empty;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select Status from  [dbo].[LocalDrivingLicenseApplications_View] where [L.D.LAppID] = @LDLID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LDLID", LDLAppID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {

                    StatusType = result as string;

                }

            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return StatusType;

        }

        public static DataTable GetApplicationDetailsByLDLID(int LDLAppID)
        {
            DataTable table = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * from  [dbo].[LocalDrivingLicenseApplications_View] where [L.D.LAppID] = @LDLID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LDLID", LDLAppID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader(); 

                if (reader.HasRows)
                {

                    table.Load(reader);

                }
                reader.Close();
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }

            return table;

        }



        // Get Applications by Person ID from View
        public static DataTable GetApplicationsByPersonIDWithDetails(int personID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE ApplicantPersonID = @ApplicantPersonID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicantPersonID", personID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving applications by person: " + ex.Message);
            }
        }

        // Get Applications by Status from View
        public static DataTable GetApplicationsByStatusWithDetails(byte status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE Status = @ApplicationStatus", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationStatus", status);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving applications by status: " + ex.Message);
            }
        }

        // Get Applications by Class ID from View
        public static DataTable GetApplicationsByClassWithDetails(int classID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE ApplicationTypeID = @ApplicationTypeID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationTypeID", classID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving applications by class: " + ex.Message);
            }
        }

        // Get Applications by Status and Class from View
        public static DataTable GetApplicationsByStatusAndClassWithDetails(byte status, int classID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE Status = @ApplicationStatus AND ApplicationTypeID = @ApplicationTypeID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationStatus", status);
                        cmd.Parameters.AddWithValue("@ApplicationTypeID", classID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving applications: " + ex.Message);
            }
        }

        // Search Applications by Name from View
        public static DataTable SearchApplicationsByName(string fullName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE FullName LIKE @FullName", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@FullName", "%" + fullName + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error searching applications: " + ex.Message);
            }
        }

        // Get Applications sorted by Test Pass Count
        public static DataTable GetApplicationsWithTestPassCount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [dbo].[LocalDrivingLicenseApplications_View] ORDER BY PassedTestCount DESC", conn))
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
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error retrieving test counts: " + ex.Message);
            }
        }

        // Get Total Application Count
        public static int GetApplicationsCount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [dbo].[LocalDrivingLicenseApplications_View]", conn))
                    {
                        conn.Open();
                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error getting applications count: " + ex.Message);
            }
        }

        public static int InsertApplication(int applicantPersonID, int applicationTypeID,
            decimal applicationFee, int createdByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[Applications] ([ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID]) VALUES (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID, @ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
                        cmd.Parameters.AddWithValue("@ApplicationDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@ApplicationTypeID", applicationTypeID);
                        cmd.Parameters.AddWithValue("@ApplicationStatus", 1); // New status
                        cmd.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@PaidFees", applicationFee);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                        conn.Open();
                        int applicationID = (int)(decimal)cmd.ExecuteScalar();
                        return applicationID;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error inserting application: " + ex.Message);
            }
        }

        // Get Completed Applications Count
        public static int GetCompletedApplicationsCount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [dbo].[LocalDrivingLicenseApplications_View] WHERE Status = 3", conn))
                    {
                        conn.Open();
                        return (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error getting completed count: " + ex.Message);
            }
        }

        // Update Application Status in Main Table
        public static bool UpdateApplication(int applicationID, byte status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [dbo].[Applications] SET [ApplicationStatus] = @ApplicationStatus, [LastStatusDate] = GETDATE() WHERE [ApplicationID] = @ApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
                        cmd.Parameters.AddWithValue("@ApplicationStatus", status);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error updating application: " + ex.Message);
            }
        }

        // Delete Application from Main Table
        public static bool DeleteApplication(int applicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [dbo].[Applications] WHERE [ApplicationID] = @ApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalEventLog.SetErrorEventLog("Error retrieving application details: " + ex.Message);
                throw new Exception("Error deleting application: " + ex.Message);
            }
        }
    }
}