using System;
using System.Data;
using System.Data.SqlClient;

namespace PersonsDataLayer
{
    public class clsDataLocalDrivLicenseApp
    {

        public static bool GetInfoByID(int localDrivingLicenseApplicationID,
            ref int applicationID, ref int applicantPersonID, ref string nationalNo, ref string fullName,
            ref int licenseClassID, ref string className, ref decimal classFees,
            ref DateTime applicationDate, ref DateTime lastStatusDate, ref byte applicationStatus, ref string statusText,
            ref string applicationTypeName, ref decimal paidFees,
            ref int createdByUserID, ref string createdByUsername, ref int passedTests)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT
                                L.LocalDrivingLicenseApplicationID,
                                L.ApplicationID,
                                A.ApplicantPersonID,
                                P.NationalNo,
                                P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') + ISNULL(P.ThirdName + ' ', '') + P.LastName AS FullName,
                                L.LicenseClassID,
                                C.ClassName,
                                C.ClassFees,
                                A.ApplicationDate,
                                A.LastStatusDate,
                                A.ApplicationStatus,
                                CASE
                                    WHEN A.ApplicationStatus = 1 THEN 'New'
                                    WHEN A.ApplicationStatus = 2 THEN 'Cancelled'
                                    WHEN A.ApplicationStatus = 3 THEN 'Completed'
                                    ELSE 'Unknown'
                                END AS StatusText,
                                AT.ApplicationTypeTitle AS ApplicationTypeName,
                                A.PaidFees,
                                A.CreatedByUserID,
                                U.UserName,
                                (
                                    SELECT COUNT(TA.TestTypeID)
                                    FROM TestAppointments TA
                                    INNER JOIN Tests T ON TA.TestAppointmentID = T.TestAppointmentID
                                    WHERE TA.LocalDrivingLicenseApplicationID = L.LocalDrivingLicenseApplicationID
                                      AND T.TestResult = 1
                                ) AS PassedTests
                             FROM LocalDrivingLicenseApplications L
                             INNER JOIN Applications A ON L.ApplicationID = A.ApplicationID
                             INNER JOIN ApplicationTypes AT ON A.ApplicationTypeID = AT.ApplicationTypeID
                             INNER JOIN LicenseClasses C ON L.LicenseClassID = C.LicenseClassID
                             INNER JOIN People P ON A.ApplicantPersonID = P.PersonID
                             INNER JOIN Users U ON A.CreatedByUserID = U.UserID
                             WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    applicationID = Convert.ToInt32(reader["ApplicationID"]);
                    applicantPersonID = Convert.ToInt32(reader["ApplicantPersonID"]);
                    nationalNo = Convert.ToString(reader["NationalNo"]);
                    fullName = Convert.ToString(reader["FullName"]);

                    licenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
                    className = Convert.ToString(reader["ClassName"]);
                    classFees = Convert.ToDecimal(reader["ClassFees"]);

                    applicationDate = Convert.ToDateTime(reader["ApplicationDate"]);
                    lastStatusDate = Convert.ToDateTime(reader["LastStatusDate"]);
                    applicationStatus = Convert.ToByte(reader["ApplicationStatus"]);
                    statusText = Convert.ToString(reader["StatusText"]);
                    applicationTypeName = Convert.ToString(reader["ApplicationTypeName"]);

                    paidFees = Convert.ToDecimal(reader["PaidFees"]);
                    createdByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    createdByUsername = Convert.ToString(reader["UserName"]);

                    passedTests = Convert.ToInt32(reader["PassedTests"]);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static int AddNew(int applicationID, int licenseClassID)
        {
            int localDrivingLicenseApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
                             VALUES (@ApplicationID, @LicenseClassID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    localDrivingLicenseApplicationID = insertedID;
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

            return localDrivingLicenseApplicationID;
        }


        public static bool Update(int localDrivingLicenseApplicationID, int applicationID, int licenseClassID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"UPDATE LocalDrivingLicenseApplications
                             SET ApplicationID = @ApplicationID,
                                 LicenseClassID = @LicenseClassID
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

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

            return rowsAffected > 0;
        }


        public static bool Delete(int localDrivingLicenseApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"DELETE FROM LocalDrivingLicenseApplications
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }


        public static bool UpdateStatus(int localDrivingLicenseApplicationID, byte newStatus)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"UPDATE Applications
                             SET ApplicationStatus = @NewStatus, LastStatusDate = GETDATE()
                             FROM Applications A
                             INNER JOIN LocalDrivingLicenseApplications L ON A.ApplicationID = L.ApplicationID
                             WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@NewStatus", newStatus);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }


        public static DataTable List()
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT
                                LDL.LocalDrivingLicenseApplicationID AS [L.D.L.AppID],
                                LC.ClassName AS [Driving Class],
                                P.NationalNo AS [National No],
                                P.FirstName + ' ' + ISNULL(P.SecondName + ' ', '') + ISNULL(P.ThirdName + ' ', '') + P.LastName AS [Full Name],
                                A.ApplicationDate AS [Application Date],
                                (
                                    SELECT COUNT(TestAppointments.TestTypeID)
                                    FROM LocalDrivingLicenseApplications LDL2
                                    INNER JOIN TestAppointments ON LDL2.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID
                                    INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                    WHERE LDL2.LocalDrivingLicenseApplicationID = LDL.LocalDrivingLicenseApplicationID
                                      AND Tests.TestResult = 1
                                ) AS [Passed Tests],
                                CASE
                                    WHEN A.ApplicationStatus = 1 THEN 'New'
                                    WHEN A.ApplicationStatus = 2 THEN 'Cancelled'
                                    WHEN A.ApplicationStatus = 3 THEN 'Completed'
                                    ELSE 'Unknown'
                                END AS [Status]
                            FROM LocalDrivingLicenseApplications LDL
                            INNER JOIN LicenseClasses LC ON LDL.LicenseClassID = LC.LicenseClassID
                            INNER JOIN Applications A ON LDL.ApplicationID = A.ApplicationID
                            INNER JOIN People P ON A.ApplicantPersonID = P.PersonID
                            ORDER BY LDL.LocalDrivingLicenseApplicationID DESC;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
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

            return dataTable;
        }


        public static bool DoesHaveActiveApplication(int applicantPersonID, int licenseClassID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);

            string query = @"SELECT Found = 1
                             FROM LocalDrivingLicenseApplications LDL
                             INNER JOIN Applications A ON LDL.ApplicationID = A.ApplicationID
                             WHERE A.ApplicantPersonID = @ApplicantPersonID
                               AND LDL.LicenseClassID = @LicenseClassID
                               AND A.ApplicationStatus = 1;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicantPersonID", applicantPersonID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    isFound = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static int GetLocalDrivingLicenseApplicationIDByLicenseID(int LicenseID)
        {
            int localDLAppID = -1;

            using (SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection))
            {
                string query = @"SELECT LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                         FROM LocalDrivingLicenseApplications
                         INNER JOIN Licenses ON LocalDrivingLicenseApplications.ApplicationID = Licenses.ApplicationID
                         WHERE Licenses.LicenseID = @LicenseID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            localDLAppID = id;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
            }

            return localDLAppID;
        }


    }
}
