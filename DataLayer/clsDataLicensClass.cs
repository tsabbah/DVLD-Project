using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsDataLayer
{
    public class clsDataLicensClass
    {

        public static bool Find(ref int licenseClassID, ref string className, ref string classDescription, ref int minimumAllowedAge, ref int defaultValidityLength, ref decimal classFees)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection))
            {
                string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID;";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                                licenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                                className = reader["ClassName"].ToString();
                                classDescription = reader["ClassDescription"].ToString();
                                minimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                                defaultValidityLength = Convert.ToInt32(reader["DefaultValidityLength"]);
                                classFees = Convert.ToDecimal(reader["ClassFees"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                        Console.WriteLine(ex.Message);
                    }
                }
            }

            return isFound;
        }


        public static bool Update( int licenseClassID, string className, string classDescription, int minimumAllowedAge, int defaultValidateLength, decimal classFees)
        {

            int Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Update LicenseClasses
                           Set LicenseClassID=@licenseClassID,
                               ClassName=@className,
                               ClassDescription=@classDescription,
                               MinimumAllowedAge=@minimumAllowedAge,
                               DefaultValidateLength=@defaultValidateLength,
                               ClassFees=@classFees

                           where LicenseClassID=@licenseClassID;";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LicenseClassID", licenseClassID);
            cmd.Parameters.AddWithValue("@ClassName", className);
            cmd.Parameters.AddWithValue("@ClassDescription", classDescription);
            cmd.Parameters.AddWithValue("@MinimumAllowedAge", minimumAllowedAge);
            cmd.Parameters.AddWithValue("@DefaultValidateLength", defaultValidateLength);
            cmd.Parameters.AddWithValue("@ClassFees", classFees);


            try
            {

                Connection.Open();

                 Result = cmd.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }

            return Result>0;
        }


    public static DataTable List()
        {

            DataTable dataTable = new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "select * from LicenseClasses;";


            SqlCommand cmd = new SqlCommand(query, Connection);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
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

            return dataTable;
        }


        public static int ValditLengthWithLicenseClass(string ClassName)
        {

            int Result = -1;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "SELECT DefaultValidityLength FROM LicenseClasses WHERE ClassName = @ClassName;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result!=null && int.TryParse(result.ToString(),out int e))
                {
                    Result = e;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            return Result;

        }


        public static int GetClassIDByClassName(string ClassName)
        {

            int Result = -1;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "SELECT LicenseClassID FROM LicenseClasses WHERE ClassName = @ClassName;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int e))
                {
                    Result = e;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            return Result;

        }


        public static decimal GetClassFeesByName(string ClassName)
        {
            decimal classFees = 0;

            using (SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection))
            {
                string query = "SELECT ClassFees FROM LicenseClasses WHERE ClassName = @ClassName;";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@ClassName", ClassName);

                    try
                    {
                        connection.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && decimal.TryParse(result.ToString(), out decimal fees))
                        {
                            classFees = fees;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return classFees;
        }


    }
}
