using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_DataAccsessLayer
{
    public class clsUserData
    {
        public static DataTable GetAllUsersData()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * from Users";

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

        public static DataTable GetAllUsersInfo()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * from UsersInfo";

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

        public static bool FindUser(int UserID,ref int PersonID,ref string UserName,ref string HashedPassword, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select * from Users where UserID = @UserID";

            SqlCommand command = new SqlCommand(@Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    HashedPassword = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                reader.Close();
            }catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return IsFound;

        }

        public static bool IsUser(int PersonID)
        {

            bool IsUser = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select IsUser = 1 from Users where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(@Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {

                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    IsUser = true;
                }

            }catch (Exception ex) { throw; } finally { connection.Close(); }

            return IsUser;

        }

        public static int FindUserByName(string UserName)
        {
          
            int UserID = 0;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select UserID from Users where UserName = @UserName";

            SqlCommand command = new SqlCommand(@Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();
                if (Result != null)
                {
                    UserID = Convert.ToInt32(Result);
                }
              
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return UserID;

        }

        public static int GetUsersCount()
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            int count = 0;

            string Query = "Select Count(*) from Users";

            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if(Result != null)
                {
                    count = Convert.ToInt32(Result);
                }

            }catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return count;
        }

        public static int AddNewUser( int PersonID, string UserName, string HashedPassword, bool IsActive)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            int UserID = -1;

            string Query = "Insert Into Users (PersonID,UserName,Password,IsActive)" +
                " values (@PersonID,@UserName,@HashedPassword,@IsActive);Select SCOPE_IDENTITY();";



            SqlCommand command = new SqlCommand(Query,connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@HashedPassword", HashedPassword);
            command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                connection.Open();


                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }

                

            }catch(Exception ex) { throw; } finally { connection.Close(); }

            return UserID;



        }

        public static bool UpdateUser(int UserID,int PersonID, string UserName, string HashedPassword, bool IsActive)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Update Users Set PersonID = @PersonID,UserName = @UserName,Password = @Password,IsActive = @IsActive" +
                " where UserID = @UserID";

            SqlCommand command = new SqlCommand(@Query,connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", HashedPassword);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();

            }catch(Exception ex) { throw; } finally {connection.Close(); }

            return (RowAffected > 0);
        }

        public static bool DeleteUser(int UserID) {
        
          int RowAffected = 0;

        SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings) ;

            string Query = "Delete From Users where UserID = @UserID";

            SqlCommand cmd = new SqlCommand(@Query,connection);

            cmd.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                RowAffected = cmd.ExecuteNonQuery();
            }catch (Exception ex) { throw; } finally { connection.Close(); }

            return (RowAffected > 0);
        
        }

        public static bool IsExsit(int UserID) {

            bool IsExsit = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "select Found = 1 from Users where UserID = @UserID";

            SqlCommand command = new SqlCommand(@Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();


                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    IsExsit = true;
                }

            }catch (Exception ex) { throw; } finally {connection.Close(); }

            return IsExsit;

        }

        public static string GetUsernameByID(int UserID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Username =string.Empty;

            string Query = "Select UserName From Users where UserID = @UserID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {

                    Username = (string)Result;
                }

            } catch (Exception ex) { throw; }finally {connection.Close(); }

            return Username;
        }


        public static short Login(string userName, string password)
        {
            using (SqlConnection conn = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT IsActive FROM Users WHERE UserName=@UserName AND Password=@Password", conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    
                    object result = cmd.ExecuteScalar();

                    if (result == null)
                        return 3; // username or password wrong

                    bool isActive = Convert.ToBoolean(result);

                    if (isActive)
                        return 1; // login success
                    else
                        return 2; // account disabled
                }
            }
        }
    }

}
