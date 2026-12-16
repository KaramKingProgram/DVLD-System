using System;
using System.Data;
using System.Data.SqlClient;

namespace DVDL_DataAccsessLayer
{
    public class clsTestsData
    {
        // Get All Tests
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [Tests]", conn))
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
                throw new Exception("Error retrieving Tests: " + ex.Message);
            }
        }

        // Find by Primary Key
        public static bool FindByID(int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [Tests] WHERE [TestID] = @TestID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    TestAppointmentID = reader["TestAppointmentID"] != DBNull.Value ? (int)reader["TestAppointmentID"] : default(int);
                    TestResult = reader["TestResult"] != DBNull.Value ? (bool)reader["TestResult"] : default(bool);
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : default(string);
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
        public static int Insert(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [Tests] ([TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                        cmd.Parameters.AddWithValue("@TestResult", TestResult);
                        cmd.Parameters.AddWithValue("@Notes", Notes);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting Tests: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [Tests] SET [TestAppointmentID] = @TestAppointmentID, [TestResult] = @TestResult, [Notes] = @Notes, [CreatedByUserID] = @CreatedByUserID WHERE [TestID] = @TestID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestID", TestID);
                        cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                        cmd.Parameters.AddWithValue("@TestResult", TestResult);
                        cmd.Parameters.AddWithValue("@Notes", Notes);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating Tests: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int TestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [Tests] WHERE [TestID] = @TestID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@TestID", TestID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Tests: " + ex.Message);
            }
        }

        public static bool IsTestPass(int TestAppointmentID)
        {
            bool IsPass = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT TestResult FROM [Tests] WHERE [TestAppointmentID] = @TestAppointmentID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    IsPass = Convert.ToBoolean(Result);
                }
            }
            catch (Exception ex) { throw; } finally { connection.Close(); }

            return IsPass;

        }

        public static bool FindByAppointmentID( ref int TestID, int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [Tests] WHERE [TestAppointmentID] = @TestAppointmentID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    TestID = reader["TestID"] != DBNull.Value ? (int)reader["TestID"] : default(int);
                    TestResult = reader["TestResult"] != DBNull.Value ? (bool)reader["TestResult"] : default(bool);
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : default(string);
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
    }
}
