using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;

namespace DVDL_DataAccsessLayer
{
    public class clsTestAppointmentsData
    {
        // Get All TestAppointments
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [TestAppointments]", conn))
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
                throw new Exception("Error retrieving TestAppointments: " + ex.Message);
            }
        }

        public static DataTable GetAppointmentDataByLDLAppIDAndTestType(int LDLAppID, int TestTypeID)
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TestAppointmentID,AppointmentDate,PaidFees,IsLocked " +
                        "FROM [TestAppointments] WHERE [LocalDrivingLicenseApplicationID] = @LDLAppID and TestTypeID = @TestTypeID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LDLAppID", LDLAppID);
                        cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving TestAppointments by LDLAppID: " + ex.Message);
            }


        }

        // Find by Primary Key
        public static bool FindByID(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [TestAppointments] WHERE [TestAppointmentID] = @TestAppointmentID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    TestTypeID = reader["TestTypeID"] != DBNull.Value ? (int)reader["TestTypeID"] : default(int);
                    LocalDrivingLicenseApplicationID = reader["LocalDrivingLicenseApplicationID"] != DBNull.Value ? (int)reader["LocalDrivingLicenseApplicationID"] : default(int);
                    AppointmentDate = reader["AppointmentDate"] != DBNull.Value ? (DateTime)reader["AppointmentDate"] : default(DateTime);
                    PaidFees = reader["PaidFees"] != DBNull.Value ? (decimal)reader["PaidFees"] : default(decimal);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
                    IsLocked = reader["IsLocked"] != DBNull.Value ? (bool)reader["IsLocked"] : default(bool);
                    RetakeTestApplicationID = reader["RetakeTestApplicationID"] != DBNull.Value ? (int)reader["RetakeTestApplicationID"] : default(int);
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
        public static int Insert(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [TestAppointments] ([TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID])" +
                        " VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserID, @IsLocked, @RetakeTestApplicationID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                        cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                        cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                        cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@IsLocked", IsLocked);
                        if (RetakeTestApplicationID != 0)
                        {
                        cmd.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);

                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);

                        }
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting TestAppointments: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [TestAppointments] SET [TestTypeID] = @TestTypeID, [LocalDrivingLicenseApplicationID] = @LocalDrivingLicenseApplicationID, [AppointmentDate] = @AppointmentDate, [PaidFees] = @PaidFees, [CreatedByUserID] = @CreatedByUserID, [IsLocked] = @IsLocked, [RetakeTestApplicationID] = @RetakeTestApplicationID WHERE [TestAppointmentID] = @TestAppointmentID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                        cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                        cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
                        cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                        cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@IsLocked", IsLocked);
                        if (RetakeTestApplicationID == 0)
                        {
                            cmd.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
                        }
                            conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating TestAppointments: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int TestAppointmentID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [TestAppointments] WHERE [TestAppointmentID] = @TestAppointmentID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting TestAppointments: " + ex.Message);
            }
        }

        public static bool IsRetakeTest(int LDLAppID, int TestTypeID)
        {
            bool isRetake = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT COUNT(*) FROM [TestAppointments] WHERE [LocalDrivingLicenseApplicationID] = @LDLAppID AND [TestTypeID] = @TestTypeID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                int count = (int)command.ExecuteScalar();
                isRetake = count >= 1;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isRetake;
        }

        public static int GetLDLAppIDByAppointmentID(int AppointmentID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            int LDLAppID = 0;

            string Query = "SELECT LocalDrivingLicenseApplicationID FROM [TestAppointments] WHERE [TestAppointmentID] = @TestAppointmentID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", AppointmentID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    LDLAppID = (int)Result;
                }
            }
            catch (Exception ex) { throw; } finally { connection.Close(); }

            return LDLAppID;
        }

    }
}
