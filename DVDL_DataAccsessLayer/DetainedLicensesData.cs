using System;
using System.Data;
using System.Data.SqlClient;

namespace DVDL_DataAccsessLayer
{
    public class clsDetainedLicensesData
    {
        // Get All DetainedLicenses
        public static DataTable GetAll()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [DetainedLicenses]", conn))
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
                throw new Exception("Error retrieving DetainedLicenses: " + ex.Message);
            }
        }

        public static DataTable GetFullDetaineLicensesData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM [DetainedLicenses_View]", conn))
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
                throw new Exception("Error retrieving DetainedLicenses: " + ex.Message);
            }
        }
        // Find by Primary Key
        public static bool FindByID(int DetainID, ref int LicenseID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [DetainedLicenses] WHERE [DetainID] = @DetainID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    LicenseID = reader["LicenseID"] != DBNull.Value ? (int)reader["LicenseID"] : default(int);
                    DetainDate = reader["DetainDate"] != DBNull.Value ? (DateTime)reader["DetainDate"] : default(DateTime);
                    FineFees = reader["FineFees"] != DBNull.Value ? (decimal)reader["FineFees"] : default(decimal);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
                    IsReleased = reader["IsReleased"] != DBNull.Value ? (bool)reader["IsReleased"] : default(bool);
                    ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime)reader["ReleaseDate"] : default(DateTime);
                    ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : default(int);
                    ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : default(int);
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
        public static int Insert(int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO [DetainedLicenses] ([LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (@LicenseID, @DetainDate, @FineFees, @CreatedByUserID, @IsReleased, @ReleaseDate, @ReleasedByUserID, @ReleaseApplicationID); SELECT SCOPE_IDENTITY();", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
                        cmd.Parameters.AddWithValue("@DetainDate", DetainDate);
                        cmd.Parameters.AddWithValue("@FineFees", FineFees);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@IsReleased", IsReleased);
                        if (ReleaseDate == default(DateTime))
                        {
                            cmd.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                        }
                        if (ReleasedByUserID == default(int))
                        {
                            cmd.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);
                        }
                        else
                        {
                        cmd.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);


                        }
                        if (ReleaseApplicationID == default(int))
                        {
                            cmd.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

                        }
                        conn.Open();
                        return (int)(decimal)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting DetainedLicenses: " + ex.Message);
            }
        }

        // Update Record
        public static bool Update(int DetainID, int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE [DetainedLicenses] SET [LicenseID] = @LicenseID, [DetainDate] = @DetainDate, [FineFees] = @FineFees, [CreatedByUserID] = @CreatedByUserID, [IsReleased] = @IsReleased, [ReleaseDate] = @ReleaseDate, [ReleasedByUserID] = @ReleasedByUserID, [ReleaseApplicationID] = @ReleaseApplicationID WHERE [DetainID] = @DetainID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@DetainID", DetainID);
                        cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
                        cmd.Parameters.AddWithValue("@DetainDate", DetainDate);
                        cmd.Parameters.AddWithValue("@FineFees", FineFees);
                        cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        cmd.Parameters.AddWithValue("@IsReleased", IsReleased);
                        cmd.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                        cmd.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                        cmd.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating DetainedLicenses: " + ex.Message);
            }
        }

        // Delete Record
        public static bool Delete(int DetainID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM [DetainedLicenses] WHERE [DetainID] = @DetainID", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@DetainID", DetainID);
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting DetainedLicenses: " + ex.Message);
            }
        }

        public static bool IsDetain(int LicenseID)
        {
            bool IsDetained = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "SELECT COUNT(*) FROM [DetainedLicenses] WHERE [LicenseID] = @LicenseID AND [IsReleased] = 0";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                int count = (int)command.ExecuteScalar();
                IsDetained = count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if license is detained: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsDetained;
        }

        public static bool FindByIDLicenseID(ref int DetainID, int LicenseID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [DetainedLicenses] WHERE [LicenseID] = @LicenseID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    DetainID = reader["DetainID"] != DBNull.Value ? (int)reader["DetainID"] : default(int);
                    DetainDate = reader["DetainDate"] != DBNull.Value ? (DateTime)reader["DetainDate"] : default(DateTime);
                    FineFees = reader["FineFees"] != DBNull.Value ? (decimal)reader["FineFees"] : default(decimal);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
                    IsReleased = reader["IsReleased"] != DBNull.Value ? (bool)reader["IsReleased"] : default(bool);
                    ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime)reader["ReleaseDate"] : default(DateTime);
                    ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : default(int);
                    ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : default(int);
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

        public static bool FindDetainLicenseByID(ref int DetainID, int LicenseID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);
            string Query = "SELECT * FROM [DetainedLicenses] WHERE [LicenseID] = @LicenseID and IsReleased = 0";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    DetainID = reader["DetainID"] != DBNull.Value ? (int)reader["DetainID"] : default(int);
                    DetainDate = reader["DetainDate"] != DBNull.Value ? (DateTime)reader["DetainDate"] : default(DateTime);
                    FineFees = reader["FineFees"] != DBNull.Value ? (decimal)reader["FineFees"] : default(decimal);
                    CreatedByUserID = reader["CreatedByUserID"] != DBNull.Value ? (int)reader["CreatedByUserID"] : default(int);
                    IsReleased = reader["IsReleased"] != DBNull.Value ? (bool)reader["IsReleased"] : default(bool);
                    ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (DateTime)reader["ReleaseDate"] : default(DateTime);
                    ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : default(int);
                    ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : default(int);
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
