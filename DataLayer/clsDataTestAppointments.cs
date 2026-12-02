using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using PersonsDataLayer;


namespace PersonsDataLayer
{
    public class clsDataTestAppointments
    {


        public static bool Find(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "Select * from TestAppointments where TestAppointmentID=@TestAppointmentID;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);


            try
            {

                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    TestTypeID = (int)reader[1];
                    LocalDrivingLicenseApplicationID = (int)reader[2];
                    AppointmentDate = (DateTime)reader[3];
                    PaidFees = (decimal)reader[4];
                    CreatedByUserID = (int)reader[5];
                    IsLocked = (bool)reader[6];

                    IsFound = true;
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

            return IsFound;

        }


        public static int AddNew(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked)
        {

            int Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Insert Into TestAppointments
                             (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID, IsLocked)
                             values(@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID, @IsLocked);
                              Select Scope_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, Connection);

            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@IsLocked", IsLocked);

            try
            {

                Connection.Open();

                object result = cmd.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(), out int r))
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


        public static bool Update(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked)
        {

            int rowefected = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Update TestAppointments Set

                             TestTypeID=@TestTypeID,
                             LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID,
                             AppointmentDate=@AppointmentDate,
                             PaidFees=@PaidFees,
                             CreatedByUserID=@CreatedByUserID,
                             IsLocked=@IsLocked

                             where TestAppointmentID=@TestAppointmentID;";


            SqlCommand cmd = new SqlCommand(query, Connection);

            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@IsLocked", IsLocked);

            try
            {

                Connection.Open();

                rowefected = cmd.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }

            return rowefected > 0;

        }


        public static DataTable List()
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Select * From TestAppointments;";


            SqlCommand cmd = new SqlCommand(query, Connection);

            try
            {

                Connection.Open();

               SqlDataReader reader = cmd.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);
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

            return dt;

        }


        public static bool Delete(int TestAppointmentID)
        {

            int rowefected = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"Delete from TestAppointments
                             where TestAppointmentID=@TestAppointmentID;";


            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {

                Connection.Open();

                rowefected = cmd.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Connection.Close();
            }

            return rowefected > 0;

        }


        public static DataTable FindAppoimentsByTestTypeID(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT TestAppointmentID, AppointmentDate, PaidFees, IsLocked
                     FROM TestAppointments
                     WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                           And TestTypeID=@TestTypeID;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);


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


        public static bool IsPassVisionTest(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {

            int row = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT Found=1 FROM TestAppointments TA
                             join Tests T on TA.TestAppointmentID=T.TestAppointmentID

                     WHERE TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                           And TA.TestTypeID=@TestTypeID

                           And (TA.IsLocked=1 And  T.TestResult=1)     ;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int r))
                {
                    row= r;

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

            return row>0;

        }


        public static bool IsActiveVisionTest(int LocalDrivingLicenseApplicationID)
        {

            int row = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT Found=1 FROM TestAppointments TA

                     WHERE TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                           And  TA.IsLocked=0 ;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int r))
                {
                    row = r;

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

            return row > 0;


        }


        public static int AppimentsTestIDByLDLApp(int LocalDrivingLicenseApplicationID)
        {

            int Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = "SELECT TestAppointmentID FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int r))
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


        public static int GetTotalTrialsPerTestType(int LDLAppID,int type)
        {

            int Result = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT Count (TestAppointmentID) FROM TestAppointments
                            WHERE LocalDrivingLicenseApplicationID = @LDLAppID AND TestTypeID=@type;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LDLAppID", LDLAppID);
            cmd.Parameters.AddWithValue("@type", type);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int r))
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


        public static bool IsActiveVisionTestAndFail(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {

            int row = 0;

            SqlConnection Connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT Found=1 FROM TestAppointments TA
                             join Tests T on TA.TestAppointmentID=T.TestAppointmentID

                     WHERE TA.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                           And TA.TestTypeID=@TestTypeID

                           And (TA.IsLocked=1 And  T.TestResult=0)     ;";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int r))
                {
                    row = r;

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

            return row > 0;

        }


    }
}
