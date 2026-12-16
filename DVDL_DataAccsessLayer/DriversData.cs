using System;
using System.Data;
using System.Data.SqlClient;

namespace DVDL_DataAccsessLayer
{
    public class clsDriversData
    {
        // Get All Drivers
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [Drivers]", conn))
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
                throw new Exception("Error retrieving Drivers: " + ex.Message);
            }
        }

        public static DataTable GetFullDriversData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [Drivers_View]", conn))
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
                throw new Exception("Error retrieving Drivers: " + ex.Message);
            }
        }
        // Find by Primary Key
        public static bool FindByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [Drivers] WHERE [DriverID] = @DriverID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = reader["PersonID"] != DBNull.Value ? (int)reader["PersonID"] : default(int);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
                    CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : default(DateTime);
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
        public static int Insert(int PersonID, int CreatedByUserID, object CreatedDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [Drivers] ([PersonID], [CreatedByUserID], [CreatedDate]) VALUES (@PersonID, @CreatedByUserID, @CreatedDate); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@PersonID", PersonID);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate);
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting Drivers: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int DriverID, int PersonID, int CreatedByUserID, object CreatedDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [Drivers] SET [PersonID] = @PersonID, [CreatedByUserID] = @CreatedByUserID, [CreatedDate] = @CreatedDate WHERE [DriverID] = @DriverID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        cmd.Parameters.AddWithValue("@PersonID", PersonID);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating Drivers: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int DriverID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [Drivers] WHERE [DriverID] = @DriverID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@DriverID", DriverID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting Drivers: " + ex.Message);
            }
        }

        public static bool IsPersonExsit(int PerosnID)
        {

            bool IsExsit = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select found = 1 from Licenses where [PerosnID] = @PerosnID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PerosnID", PerosnID);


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
