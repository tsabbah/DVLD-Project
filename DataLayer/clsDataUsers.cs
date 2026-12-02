using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace PersonsDataLayer
{
    public class clsDataUsers
    {


        public static bool Find(int UserID, ref int personID, ref string userName, ref string password, ref bool isActive)
        {

            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from Users where UserID=@UserID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    personID = (int)reader["PersonID"];
                    userName = (string)reader["UserName"];
                    password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];

                    isFound = true;
                }
                reader.Close();
            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }


            return isFound;
        }


        public static int AddNew(int PersonID, string UserName, string Password, bool IsActive)
        {

            int Result = -1;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"insert into Users (PersonID,UserName,Password,IsActive)
                           Values (@PersonID ,@UserName,@Password,@IsActive);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, Connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {

                Connection.Open();

                object result = cmd.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(),out int ToResult))
                {
                    Result=ToResult;
                }


            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }


            return Result;
        }


        public static bool Update(int UserID,int PersonID, string UserName, string Password, bool IsActive)
        {

            int result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Update Users set PersonID=@PersonID,UserName=@UserName,Password=@Password,IsActive=@IsActive
                            where UserID=@UserID;";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {

                Connection.Open();

                 result = cmd.ExecuteNonQuery();

            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }


            return result > 0;
        }


        public static DataTable List()
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from Users;";

            SqlCommand cmd = new SqlCommand(query, Connection);


            try
            {

                Connection.Open();


                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }


            return dt;
        }


        public static bool UpdatePassword(int ID,string Password)
        {

            int reader = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"UPDATE Users
                         SET Password = @Password
                         WHERE UserID = @UserID;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@UserID", ID);

            try
            {

                Connection.Open();


                 reader = cmd.ExecuteNonQuery();

            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }

            return reader > 0 ;

        }


        public static bool FindUserByUserName(ref int UserID, ref int PersonID , ref string UserName, ref string Password, ref bool IsActive)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"select * from Users
                         WHERE UserName = @UserName;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@UserName", UserName);


            try
            {

                Connection.Open();


                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    UserID = (int)reader[0];
                    PersonID = (int)reader[1];
                    UserName = (string)reader[2];
                    Password = (string)reader[3];
                    IsActive = (bool)reader[4];

                    IsFound = true;

                }

                reader.Close();
            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }

            return IsFound;


        }


        public static bool Delete(int UserID)
        {

            int result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Delete from Users where UserID=@UserID;";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);


            try
            {

                Connection.Open();

                result = cmd.ExecuteNonQuery();

            }


            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            finally
            {
                Connection.Close();
            }


            return result > 0;
        }


    }
}
