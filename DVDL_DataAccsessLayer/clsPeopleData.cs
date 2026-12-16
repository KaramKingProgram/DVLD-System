using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_DataAccsessLayer
{
    public class clsPeopleData
    {

        public static DataTable GetRealPeopleData()
        {
            DataTable table = new DataTable("People");

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * From PeopleInfo";

            SqlCommand command = new SqlCommand(Query, connection);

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
                throw;
            }
            finally { connection.Close(); }

            return table;

        }

        public static DataTable GetPeopleData()
        {
            DataTable table = new DataTable("People");

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * From People";

            SqlCommand command = new SqlCommand(Query, connection);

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
                throw;
            }
            finally { connection.Close(); }

            return table;

        }

        public static int GetPeopleCount() {

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select Count(*) From People";

            SqlCommand command = new SqlCommand(Query, connection);

            int PeopleCount = 0;

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result == DBNull.Value)
                {
                    PeopleCount = Convert.ToInt32(Result);
                }

            }catch (Exception ex) { throw; } finally { connection.Close(); }

            return PeopleCount;


        }

        public static bool UpdatePerson(int PersonID, string NationalNo,  string FirstName,  string SecondName, string ThirdName,
            string LastName,  DateTime DateOfBirth,  byte Gendor, string Address,  string Phone,  string Email,
             int NationalityCountryID, string ImagePath)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Update People set NationalNo = @NationalNo,FirstName = @FirstName,SecondName = @SecondName,ThirdName = @ThirdName,LastName=@LastName," +
                "DateOfBirth = @DateOfBirth,Gendor = @Gendor,Address = @Address,Phone=@Phone,Email=@Email,NationalityCountryID=@NationalityCountryID,ImagePath=@ImagePath" +
                " where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo",NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName",LastName);
            command.Parameters.AddWithValue("@SecondName",SecondName);

            if (ThirdName != "")
            command.Parameters.AddWithValue("@ThirdName",ThirdName);
            else
            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@DateOfBirth",DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone",Phone);
            if(Email!="")
            command.Parameters.AddWithValue("@Email",Email);
            else
            command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath!=null)
            command.Parameters.AddWithValue("@ImagePath",ImagePath);
            else
            command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
            {
                connection.Open();


                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { throw; } finally { connection.Close(); }

            return (RowAffected > 0);


        }


        public static int AddNewPerson( string NationalNo,  string FirstName,  string SecondName,  string ThirdName,
             string LastName,  DateTime DateOfBirth,  byte Gendor,  string Address,  string Phone,  string Email,
             int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "insert Into People (NationalNo,FirstName,SecondName,ThirdName,LastName," +
                "DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)" +
                "Values (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, connection);


            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@SecondName", SecondName);

            if (ThirdName != "")
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            if (Email != "")
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
            {
                connection.Open();


                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }


            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return PersonID;


        }

        public static bool DeletePerson(int PersonID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Delete from People where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            
            command.Parameters.AddWithValue("@PersonID",PersonID);

            int RowAffected;
            try
            {

                connection.Open();

                RowAffected = command.ExecuteNonQuery();

            }catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return (RowAffected > 0);


        }

        public static bool FindByID(int PersonID,ref string  NationalNo,ref string FirstName,ref string SecondName,ref string ThirdName,
            ref string LastName,ref DateTime DateOfBirth,ref byte Gendor,ref string Address,ref string Phone,ref string Email,
            ref int NationalityCountryID,ref string ImagePath)
        {
            bool IsFound= false;
            
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select * from People where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                 IsFound = true;

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];

                    ThirdName = reader["ThirdName"] as string;

                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] as string;
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] as string;




                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally { connection.Close(); }

            return IsFound;


        }

        public static bool IsPersonExsit(int PersonID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select Found = 1 from People where PersonId =@PersonID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {

                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null) {
                    IsFound = true;
                }
                    

            }catch (Exception ex) { throw; } finally { connection.Close(); }    

            return IsFound;

        }

        public static bool IsPersonExsit(string NationalNo)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select Found = 1 from People where NationalNo =@NationalNo";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {

                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    IsFound = true;
                }


            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return IsFound;

        }

        public static int GetPersonIDByNationalNo(string NationalNo)
        {
            SqlConnection connection = new SqlConnection(clsDataAccsesSettings.DataAccsessSettings);

            string Query = "Select PersonID from People where NationalNo =@NationalNo";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            int PersonID = -1;

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null) {
                    PersonID = (int)Result;
                }
            }catch (Exception ex) { throw; } finally { connection.Close(); }

            return PersonID;

            }


    }
}
