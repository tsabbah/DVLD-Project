using PersonsDataLayer;
using System;
using System.Data;

namespace LicensesBusinessLayer
{
    public class clsBusLicenses
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public string ClassName { get; private set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        public int PersonID { get; private set; }
        public string FullName { get; private set; }
        public string NationalNo { get; private set; }
        public byte Gendor { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public string ImagePath { get; private set; }

        public clsBusLicenses()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.ClassName = "";
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = 1;
            this.CreatedByUserID = -1;

            this.PersonID = -1;
            this.FullName = "";
            this.NationalNo = "";
            this.Gendor = 0;
            this.DateOfBirth = DateTime.Now;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsBusLicenses(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason, int createdByUserID)
        {
            this.LicenseID = licenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LicenseClass = licenseClass;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFees = paidFees;
            this.IsActive = isActive;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;

            Mode = enMode.Update;
        }

        private clsBusLicenses(int licenseID, int applicationID, int driverID, int licenseClass, string className, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason, int createdByUserID, int personID, string fullName, string nationalNo, byte gendor, DateTime dateOfBirth, string imagePath)
        {
            this.LicenseID = licenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LicenseClass = licenseClass;
            this.ClassName = className;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFees = paidFees;
            this.IsActive = isActive;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;

            this.PersonID = personID;
            this.FullName = fullName;
            this.NationalNo = nationalNo;
            this.Gendor = gendor;
            this.DateOfBirth = dateOfBirth;
            this.ImagePath = imagePath;

            Mode = enMode.Update;
        }

        public static clsBusLicenses Find(int LicenseID)
        {
            int applicationID = -1, driverID = -1, licenseClass = -1, createdByUserID = -1, personID = -1;
            string className = "", notes = "", fullName = "", nationalNo = "", imagePath = "";
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now, dateOfBirth = DateTime.Now;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 1, gendor = 0;

            if (clsDataLicenses.GetLicenseInfoByID(LicenseID, ref applicationID, ref driverID, ref licenseClass, ref className, ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive, ref issueReason, ref createdByUserID, ref personID, ref fullName, ref nationalNo, ref gendor, ref dateOfBirth, ref imagePath))
            {
                return new clsBusLicenses(LicenseID, applicationID, driverID, licenseClass, className, issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID, personID, fullName, nationalNo, gendor, dateOfBirth, imagePath);
            }
            else
            {
                return null;
            }
        }

        public static clsBusLicenses Find2(int LicenseID)
        {
            return Find(LicenseID);
        }

        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref string ClassName, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID, ref int PersonID, ref string FullName, ref string NationalNo, ref byte Gendor, ref DateTime DateOfBirth, ref string ImagePath)
        {
            return clsDataLicenses.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass, ref ClassName, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID, ref PersonID, ref FullName, ref NationalNo, ref Gendor, ref DateOfBirth, ref ImagePath);
        }

        public static clsBusLicenses FindByNationalNo(string NationalNo)
        {
            int licenseID = -1, applicationID = -1, driverID = -1, licenseClass = -1, createdByUserID = -1, personID = -1;
            string className = "", notes = "", fullName = "", imagePath = "";
            DateTime issueDate = DateTime.Now, expirationDate = DateTime.Now, dateOfBirth = DateTime.Now;
            decimal paidFees = 0;
            bool isActive = false;
            byte issueReason = 1, gendor = 0;

            if (clsDataLicenses.GetLicenseInfoByNationalNo(NationalNo, ref licenseID, ref applicationID, ref driverID, ref licenseClass, ref className, ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive, ref issueReason, ref createdByUserID, ref personID, ref fullName, ref gendor, ref dateOfBirth, ref imagePath))
            {
                return new clsBusLicenses(licenseID, applicationID, driverID, licenseClass, className, issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID, personID, fullName, NationalNo, gendor, dateOfBirth, imagePath);
            }
            else
            {
                return null;
            }
        }

        public static bool GetLicenseInfoByNationalNo(string NationalNo, ref int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref string ClassName, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID, ref int PersonID, ref string FullName, ref byte Gendor, ref DateTime DateOfBirth, ref string ImagePath)
        {
            return clsDataLicenses.GetLicenseInfoByNationalNo(NationalNo, ref LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass, ref ClassName, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID, ref PersonID, ref FullName, ref Gendor, ref DateOfBirth, ref ImagePath);
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsDataLicenses.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
            return (this.LicenseID != -1);
        }

        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            return clsDataLicenses.AddNewLicense(ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
        }

        private bool _UpdateLicense()
        {
            return clsDataLicenses.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateLicense();
            }

            return false;
        }

        public static string GetNationalNoByLicenseID(int LicenseID)
        {
            return clsDataLicenses.GetNationalNoByLicenseID(LicenseID);
        }

        public static int GetPersonIDByLicenseID(int LicenseID)
        {
            return clsDataLicenses.GetPersonIDByLicenseID(LicenseID);
        }

        public static int GetLicenseIDByApplicationID(int ApplicationID)
        {
            return clsDataLicenses.GetLicenseIDByApplicationID(ApplicationID);
        }

        public static int GetLicenseIDForApplicationID(int ApplicationID)
        {
            return clsDataLicenses.GetLicenseIDByApplicationID(ApplicationID);
        }

        public static int GetLicenseIDByLocalAppID(int LocalDrivingLicenseApplicationID)
        {
            return clsDataLicenses.GetLicenseIDByLocalAppID(LocalDrivingLicenseApplicationID);
        }

        public static DataTable GetDriverLicensesByPersonID(int PersonID)
        {
            return clsDataLicenses.GetDriverLicensesByPersonID(PersonID);
        }

        public static DataTable GetAllLicenses()
        {
            return clsDataLicenses.GetAllLicenses();
        }


    }
}
