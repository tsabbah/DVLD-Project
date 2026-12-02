using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonsDataLayer
{
    public class clsDataPerson
    {

        public static bool Find( int iD, ref string nationalNo, ref string firstName, ref string secoundName, ref string thirdName, ref string lastName, ref DateTime dateOfBirth, ref int gendor, ref string address, ref string phone, ref string email, ref int nationalyCountryID, ref string imagePath)
        {

            bool isFound = false;

            SqlConnection Connection=new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from People where PersonID=@ID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", iD);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    nationalNo = (string)reader[1];
                    firstName = (string)reader["FirstName"];
                    secoundName = (string)reader[3];
                    thirdName = (string)reader[4];
                    lastName = (string)reader[5];
                    dateOfBirth = (DateTime)reader[6];
                    gendor = Convert.ToInt32(reader[7]);
                    address = (string)reader[8];
                    phone = (string)reader[9];
                    email = (string)reader[10];
                    nationalyCountryID = (int)reader[11];
                    imagePath = reader["ImagePath"] != System.DBNull.Value ? (string)reader[12] : "";

                    isFound = true;

                }

                reader.Close();

            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return isFound;
        }


            public static bool FindByNationalNo(ref int iD, string nationalNo, ref string firstName, ref string secoundName, ref string thirdName, ref string lastName, ref DateTime dateOfBirth, ref int gendor, ref string address, ref string phone, ref string email, ref int nationalyCountryID, ref string imagePath)
            {

            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from People where NationalNo=@nationalNo";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@NationalNo", nationalNo);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    iD = (int)reader[0];
                    firstName = (string)reader["FirstName"];
                    secoundName = (string)reader[3];
                    thirdName = (string)reader[4];
                    lastName = (string)reader[5];
                    dateOfBirth = (DateTime)reader[6];
                    gendor = Convert.ToInt32(reader[7]);
                    address = (string)reader[8];
                    phone = (string)reader[9];
                    email = (string)reader[10];
                    nationalyCountryID = (int)reader[11];
                    imagePath = reader["ImagePath"] != System.DBNull.Value ? (string)reader[12] : "";

                    isFound = true;

                }

                reader.Close();

            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return isFound;
        }


        public static DataTable List()
        {

            DataTable dt= new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from People";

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
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return dt;
        }


        public static int AddNew(string nationalNo, string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, int gendor, string address, string phone, string email, int nationalyCountryID, string imagePath)
        {

            int ID=-1;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"INSERT INTO People
                (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
                VALUES
                (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath);

                 SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@NationalNo", nationalNo);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@SecondName", secondName);
            cmd.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(thirdName) ? (object)DBNull.Value : thirdName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            cmd.Parameters.AddWithValue("@Gendor", gendor);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", nationalyCountryID);
            cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);


            try
            {
                Connection.Open();

                 object result = cmd.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(), out int ResultID))
                {
                    ID=ResultID;
                }

            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return ID;

        }


        public static bool Update(int ID,string nationalNo, string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, int gendor, string address, string phone, string email, int nationalyCountryID, string imagePath)
        {

            int Result = -1;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"UPDATE People
                SET NationalNo = @NationalNo,
                    FirstName = @FirstName,
                    SecondName = @SecondName,
                    ThirdName = @ThirdName,
                    LastName = @LastName,
                    DateOfBirth = @DateOfBirth,
                    Gendor = @Gendor,
                    Address = @Address,
                    Phone = @Phone,
                    Email = @Email,
                    NationalityCountryID = @NationalityCountryID,
                    ImagePath = @ImagePath
                WHERE PersonID = @ID";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@NationalNo", nationalNo);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@SecondName", secondName);
            cmd.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(thirdName) ? (object)DBNull.Value : thirdName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            cmd.Parameters.AddWithValue("@Gendor", gendor);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", nationalyCountryID);
            cmd.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);


            try
            {
                Connection.Open();

                Result = cmd.ExecuteNonQuery();

            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return Result>-1;

        }


        public static bool IsNationalNoExit(string NationalNo) {

            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select Found=1 from People WHERE NationalNo LIKE '%' + @NationalNo + '%'";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);


            try
            {
                Connection.Open();

                 object Result = cmd.ExecuteScalar();

                if (Result != null)
                {
                    isFound = true;
                }


            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return isFound;

        }


        public static bool Delete(int ID)
        {


            int Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "Delete from People WHERE PersonID=@ID";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);


            try
            {
                Connection.Open();

                 Result = cmd.ExecuteNonQuery();

            }

            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }


            finally
            {
                Connection.Close();
            }

            return Result>0;

        }


        public static int GetPersonIDByNationalNo(string nationalNo)
        {
            int ID = -1;

            if (string.IsNullOrWhiteSpace(nationalNo))
                return -1;

            string query = @"SELECT PersonID FROM People WHERE NationalNo = @nationalNo;";

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);
            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@nationalNo", nationalNo);

            try
            {
                Connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ResultID))
                {
                    ID = ResultID;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                Connection.Close();
                Connection.Dispose();
            }

            return ID;
        }


        public static string GetNationalNoByPersonID(int PersonID)
        {
            string Na = "";

            string query = @"SELECT NationalNo FROM People WHERE PersonID = @PersonID;";

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);
            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {

                    Na = Convert.ToString(result);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                Connection.Close();
                Connection.Dispose();
            }

            return Na;
        }


    }


}
