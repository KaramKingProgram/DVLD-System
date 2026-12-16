using System;
using System.Data;
using System.Data.SqlClient;

namespace DVDL_DataAccsessLayer
{
    public class clsInternationalLicensesData
    {
        // Get All InternationalLicenses
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [InternationalLicenses]", conn))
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
                throw new Exception("Error retrieving InternationalLicenses: " + ex.Message);
            }
        }

        // Find by Primary Key
        public static bool FindByID(int InternationalLicenseID, ref int ApplicationID, ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [InternationalLicenses] WHERE [InternationalLicenseID] = @InternationalLicenseID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = reader["ApplicationID"] != DBNull.Value ? (int)reader["ApplicationID"] : default(int);
                    DriverID = reader["DriverID"] != DBNull.Value ? (int)reader["DriverID"] : default(int);
                    IssuedUsingLocalLicenseID = reader["IssuedUsingLocalLicenseID"] != DBNull.Value ? (int)reader["IssuedUsingLocalLicenseID"] : default(int);
                    IssueDate = reader["IssueDate"] != DBNull.Value ? (DateTime)reader["IssueDate"] : default(DateTime);
                    ExpirationDate = reader["ExpirationDate"] != DBNull.Value ? (DateTime)reader["ExpirationDate"] : default(DateTime);
                    IsActive = reader["IsActive"] != DBNull.Value ? (bool)reader["IsActive"] : default(bool);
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
        public static int Insert(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [InternationalLicenses] ([ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [CreatedByUserID]) VALUES (@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        cmd.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                        cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
                        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        cmd.Parameters.AddWithValue("@IsActive", IsActive);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting InternationalLicenses: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [InternationalLicenses] SET [ApplicationID] = @ApplicationID, [DriverID] = @DriverID, [IssuedUsingLocalLicenseID] = @IssuedUsingLocalLicenseID, [IssueDate] = @IssueDate, [ExpirationDate] = @ExpirationDate, [IsActive] = @IsActive, [CreatedByUserID] = @CreatedByUserID WHERE [InternationalLicenseID] = @InternationalLicenseID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
                        cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        cmd.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
                        cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
                        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        cmd.Parameters.AddWithValue("@IsActive", IsActive);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating InternationalLicenses: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int InternationalLicenseID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [InternationalLicenses] WHERE [InternationalLicenseID] = @InternationalLicenseID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting InternationalLicenses: " + ex.Message);
            }
        }

        public static int GetInterIDIfHasAnActiveInternationalLicense(int DriverID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT InternationalLicenseID FROM [InternationalLicenses] WHERE" +
                        " [DriverID] = @DriverID AND IsActive = 1", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        conn.Open();
                        int IlicenseID = cmd.ExecuteScalar() == null?0:(int)cmd.ExecuteScalar();
                        return IlicenseID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking active International License: " + ex.Message);
            }
        }
        public static DataTable GetInternationalLicensesHistory(int PersonID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT [int.License ID],[ApplicationID],[L.License ID],IssueDate,ExpirationDate,IsActive FROM [InternationalLicenses_View] WHERE [PersonID] = @PersonID", conn))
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
    }
}
