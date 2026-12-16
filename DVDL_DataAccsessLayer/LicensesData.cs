using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace DVDL_DataAccsessLayer
{
    public class clsLicensesData
    {
        // Get All Licenses
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [Licenses]", conn))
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
                throw new Exception("Error retrieving Licenses: " + ex.Message);
            }
        }

        // Find by Primary Key
        public static bool FindByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [Licenses] WHERE [LicenseID] = @LicenseID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = reader["ApplicationID"] != DBNull.Value ? (int)reader["ApplicationID"] : default(int);
                    DriverID = reader["DriverID"] != DBNull.Value ? (int)reader["DriverID"] : default(int);
                    LicenseClass = reader["LicenseClass"] != DBNull.Value ? (int)reader["LicenseClass"] : default(int);
                    IssueDate = reader["IssueDate"] != DBNull.Value ? (DateTime)reader["IssueDate"] : default(DateTime);
                    ExpirationDate = reader["ExpirationDate"] != DBNull.Value ? (DateTime)reader["ExpirationDate"] : default(DateTime);
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : default(string);
                    PaidFees = reader["PaidFees"] != DBNull.Value ? (decimal)reader["PaidFees"] : default(decimal);
                    IsActive = reader["IsActive"] != DBNull.Value ? (bool)reader["IsActive"] : default(bool);
                    IssueReason = reader["IssueReason"] != DBNull.Value ? (byte)reader["IssueReason"] : default(byte);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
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
        public static int Insert(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [Licenses] ([ApplicationID], [DriverID], [LicenseClass], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        cmd.Parameters.AddWithValue("@LicenseClass", LicenseClass);
                        cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
                        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        cmd.Parameters.AddWithValue("@Notes", Notes);
                        cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
                        cmd.Parameters.AddWithValue("@IsActive", IsActive);
                        cmd.Parameters.AddWithValue("@IssueReason", IssueReason);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting Licenses: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [Licenses] SET [ApplicationID] = @ApplicationID, [DriverID] = @DriverID, [LicenseClass] = @LicenseClass, [IssueDate] = @IssueDate, [ExpirationDate] = @ExpirationDate, [Notes] = @Notes, [PaidFees] = @PaidFees, [IsActive] = @IsActive, [IssueReason] = @IssueReason, [CreatedByUserID] = @CreatedByUserID WHERE [LicenseID] = @LicenseID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        cmd.Parameters.AddWithValue("@LicenseClass", LicenseClass);
                        cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
                        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        if (Notes == null)
                        {
                            cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
                        }
                        else
                        {
cmd.Parameters.AddWithValue("@Notes", Notes);
                        }
                        
                        cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
                        cmd.Parameters.AddWithValue("@IsActive", IsActive);
                        cmd.Parameters.AddWithValue("@IssueReason", IssueReason);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating Licenses: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int LicenseID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [Licenses] WHERE [LicenseID] = @LicenseID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Licenses: " + ex.Message);
            }

              
        }

        public static int GetLicenseIDByAppID(int AppID)
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT [LicenseID] FROM [Licenses] WHERE [ApplicationID] = @ApplicationID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", AppID);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToInt32(result);
                        }
                        else
                        {
                            return 0; // or throw an exception if preferred
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving LicenseID by ApplicationID: " + ex.Message);
            }


        }

        public static DataTable GetLocalLicensesHistory(int PersonID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT [Lic.ID],[App.ID],ClassName,IssueDate,ExpirationDate,IsActive FROM [LocalLicenses_View] WHERE [PersonID] = @PersonID", conn))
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
                throw new Exception("Error retrieving Local Licenses History: " + ex.Message);
            }
        }
        public static bool IsExsit(int LicenseID)
        {

            bool IsExsit = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select found = 1 from Licenses where [LicenseID] = @LicenseID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {

                    IsExsit = ((int)Result == 1) ? true : false;

                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return IsExsit;
        }
    }
}
