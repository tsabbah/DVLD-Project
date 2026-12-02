using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonsDataLayer
{
    public class clsDataApplicationTypes
    {


            public static bool Find(int ApplicationTypeID, ref string ApplicationTypeTitle, ref decimal ApplicationFees)
            {
                bool isFound = false;
                SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
                string query = "SELECT * FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                        ApplicationFees = Convert.ToDecimal(reader["ApplicationFees"]);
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
                    connection.Close();
                }

                return isFound;
            }


            public static bool Update(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
            {
                int rowsAffected = 0;
                SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

                string query = @"UPDATE ApplicationTypes
                             SET ApplicationTypeTitle = @ApplicationTypeTitle,
                                 ApplicationFees = @ApplicationFees
                             WHERE ApplicationTypeID = @ApplicationTypeID;";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
                command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
                command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    connection.Close();
                }

                return (rowsAffected > 0);
            }


            public static DataTable List()
            {
                DataTable dt = new DataTable();
                SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
                string query = "SELECT * FROM ApplicationTypes;";
                SqlCommand command = new SqlCommand(query, connection);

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
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    connection.Close();
                }

                return dt;
            }


        public static Decimal FindAppFeesByName(string ApplicationTypeTitle)
        {

            decimal Value = 0;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"select ApplicationFees from ApplicationTypes

                             WHERE ApplicationTypeTitle = @ApplicationTypeTitle;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);


            try
            {
                connection.Open();

               object result = command.ExecuteScalar();

                if(result!=null && result != DBNull.Value)
                {
                    Value = Convert.ToDecimal(result);
                }

            }


            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            finally
            {
                connection.Close();
            }


            return Value;

        }


    }
}
