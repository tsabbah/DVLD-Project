using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PersonsDataLayer
{
    public class clsDataLicenses
    {
        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID,
            ref int LicenseClass, ref string ClassName, ref DateTime IssueDate, ref DateTime ExpirationDate,
            ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason,
            ref int CreatedByUserID, ref int PersonID, ref string FullName, ref string NationalNo,
            ref byte Gendor, ref DateTime DateOfBirth, ref string ImagePath)
        {
            bool isFound = false;

            string query = @"SELECT Licenses.LicenseID,
                                    Licenses.ApplicationID,
                                    Licenses.DriverID,
                                    Licenses.LicenseClass,
                                    LicenseClasses.ClassName,
                                    Licenses.IssueDate,
                                    Licenses.ExpirationDate,
                                    Licenses.Notes,
                                    Licenses.PaidFees,
                                    Licenses.IsActive,
                                    Licenses.IssueReason,
                                    Licenses.CreatedByUserID,
                                    People.PersonID,
                                    (ISNULL(People.FirstName, '') + ' ' +
                                     ISNULL(People.SecondName, '') + ' ' +
                                     ISNULL(People.ThirdName, '') + ' ' +
                                     ISNULL(People.LastName, '')) AS FullName,
                                    People.NationalNo,
                                    People.Gendor,
                                    People.DateOfBirth,
                                    People.ImagePath
                             FROM Licenses
                             INNER JOIN LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                             INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                             INNER JOIN People ON Drivers.PersonID = People.PersonID
                             WHERE Licenses.LicenseID = @LicenseID;";

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(reader["DriverID"]);
                    LicenseClass = Convert.ToInt32(reader["LicenseClass"]);

                    ClassName = reader["ClassName"] != DBNull.Value ? reader["ClassName"].ToString() : "";
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);

                    Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "";
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToByte(reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);

                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    FullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "";
                    NationalNo = reader["NationalNo"] != DBNull.Value ? reader["NationalNo"].ToString() : "";

                    Gendor = reader["Gendor"] != DBNull.Value ? Convert.ToByte(reader["Gendor"]) : (byte)0;
                    DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(reader["DateOfBirth"]) : DateTime.Now;
                    ImagePath = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "";
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetLicenseInfoByNationalNo(string NationalNo, ref int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref string ClassName, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID, ref int PersonID, ref string FullName, ref byte Gendor, ref DateTime DateOfBirth, ref string ImagePath)
        {
            bool isFound = false;

            string query = @"SELECT TOP 1
                                L.LicenseID, L.ApplicationID, L.DriverID, L.LicenseClass, LC.ClassName,
                                L.IssueDate, L.ExpirationDate, L.Notes, L.PaidFees, L.IsActive, L.IssueReason, L.CreatedByUserID,
                                P.PersonID, P.NationalNo, P.Gendor, P.DateOfBirth, P.ImagePath,
                                (P.FirstName + ' ' + P.SecondName + ' ' + ISNULL(P.ThirdName, '') + ' ' + P.LastName) AS FullName
                             FROM People P
                             INNER JOIN Drivers D ON P.PersonID = D.PersonID
                             INNER JOIN Licenses L ON D.DriverID = L.DriverID
                             INNER JOIN LicenseClasses LC ON L.LicenseClass = LC.LicenseClassID
                             WHERE P.NationalNo = @NationalNo
                             ORDER BY L.LicenseID DESC;";

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LicenseID = (int)reader["LicenseID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    ClassName = (string)reader["ClassName"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToByte(reader["IssueReason"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    PersonID = (int)reader["PersonID"];
                    FullName = (string)reader["FullName"];
                    Gendor = Convert.ToByte(reader["Gendor"]);
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int licenseID = -1;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                             VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    licenseID = insertedID;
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

            return licenseID;
        }

        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"UPDATE Licenses
                             SET ApplicationID = @ApplicationID,
                                 DriverID = @DriverID,
                                 LicenseClass = @LicenseClass,
                                 IssueDate = @IssueDate,
                                 ExpirationDate = @ExpirationDate,
                                 Notes = @Notes,
                                 PaidFees = @PaidFees,
                                 IsActive = @IsActive,
                                 IssueReason = @IssueReason,
                                 CreatedByUserID = @CreatedByUserID
                             WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

        public static bool DeleteLicense(int LicenseID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"DELETE FROM Licenses WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = "SELECT * FROM Licenses";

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
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int GetLicenseIDByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"SELECT LicenseID FROM Licenses WHERE ApplicationID = @ApplicationID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int foundLicenseID))
                {
                    LicenseID = foundLicenseID;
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

            return LicenseID;
        }

        public static DataTable GetDriverLicensesByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"SELECT Licenses.LicenseID, ApplicationID, LicenseClasses.ClassName, IssueDate, ExpirationDate, IsActive
                             FROM Licenses
                             INNER JOIN LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                             INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                             WHERE Drivers.PersonID = @PersonID
                             ORDER BY IsActive DESC, ExpirationDate DESC;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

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
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static string GetNationalNoByLicenseID(int LicenseID)
        {
            string NationalNo = "";
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"SELECT People.NationalNo
                             FROM Licenses
                             INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                             INNER JOIN People ON Drivers.PersonID = People.PersonID
                             WHERE Licenses.LicenseID = @LicenseID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    NationalNo = result.ToString();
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

            return NationalNo;
        }

        public static int GetPersonIDByLicenseID(int LicenseID)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"SELECT Drivers.PersonID
                             FROM Licenses
                             INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                             WHERE Licenses.LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int foundPersonID))
                {
                    PersonID = foundPersonID;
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

            return PersonID;
        }

        public static int GetLicenseIDByLocalAppID(int LocalDrivingLicenseApplicationID)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(clsStringConnection.StringConnection);
            string query = @"SELECT Licenses.LicenseID
                             FROM Licenses
                             INNER JOIN LocalDrivingLicenseApplications
                                ON Licenses.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
                }
            }
            catch (Exception ex)
            {
                LicenseID = -1;
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;
        }
    }
}
