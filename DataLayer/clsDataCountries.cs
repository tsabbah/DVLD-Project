using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PersonsDataLayer
{
    public class clsDataCountries
    {


        public static bool FindNameByID(int ID,ref string Name)
        {


            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from Countries where CountryID=@ID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                  Name = (string)reader[1];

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

            DataTable dt=new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from Countries";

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


}
}
