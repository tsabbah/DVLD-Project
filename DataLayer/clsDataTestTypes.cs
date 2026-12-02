using System;
using System.Data;
using System.Data.SqlClient;

namespace PersonsDataLayer
{
    public class clsDataTestTypes
    {


        public static bool Find(int TestID, ref string TestTitle, ref string TestDescription, ref decimal Fees)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @TestID;";
            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    TestTitle = (string)reader["TestTypeTitle"];
                    TestDescription = (string)reader["TestTypeDescription"];
                    Fees = Convert.ToDecimal(reader["TestTypeFees"]);
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }


        public static bool Update(int TestID, string TestTitle, string TestDescription, decimal Fees)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"UPDATE TestTypes
                             SET TestTypeTitle = @TestTitle,
                                 TestTypeDescription = @TestDescription,
                                 TestTypeFees = @Fees
                             WHERE TestTypeID = @TestID;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@TestID", TestID);
            cmd.Parameters.AddWithValue("@TestTitle", TestTitle);
            cmd.Parameters.AddWithValue("@TestDescription", TestDescription);
            cmd.Parameters.AddWithValue("@Fees", Fees);

            try
            {
                Connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }


        public static DataTable List()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = "SELECT * FROM TestTypes;";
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
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }


        public static Decimal TestTypeFees(int TestTypeID)
        {

            Decimal Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "SELECT TestTypeFees FROM TestTypes WHERE TestTypeID = @TestTypeID ;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if(result!=null && decimal.TryParse(result.ToString(),out decimal r))
                {
                    Result = r;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }

            return Result;
        }


    }
}
