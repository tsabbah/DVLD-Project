using System;
using System.Data;
using PersonsDataLayer;

namespace PersonsBussinesLayer
{
    public class clsBusLocalDrivLicenseApp
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;


        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }


        public int ApplicantPersonID { get; set; }
        public string NationalNo { get; set; }
        public string ApplicantFullName { get; set; }


        public string LicenseClassName { get; set; }
        public decimal LicenseClassFees { get; set; }


        public DateTime ApplicationDate { get; set; }
        public DateTime LastStatusDate { get; set; }
        public byte ApplicationStatus { get; set; }
        public string StatusText { get; set; }
        public string ApplicationTypeName { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public string CreatedByUserName { get; set; }


        public int PassedTests { get; set; }

        public clsBusLocalDrivLicenseApp()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;

            this.ApplicantPersonID = -1;
            this.NationalNo = "";
            this.ApplicantFullName = "";

            this.LicenseClassName = "";
            this.LicenseClassFees = 0;

            this.ApplicationDate = DateTime.Now;
            this.LastStatusDate = DateTime.Now;
            this.ApplicationStatus = 1;
            this.StatusText = "New";
            this.ApplicationTypeName = "";

            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.CreatedByUserName = "";

            this.PassedTests = 0;

            Mode = enMode.AddNew;
        }

        private clsBusLocalDrivLicenseApp(int localDrivingLicenseApplicationID, int applicationID, int applicantPersonID,
            string nationalNo, string applicantFullName, int licenseClassID, string licenseClassName, decimal licenseClassFees,
            DateTime applicationDate, DateTime lastStatusDate, byte applicationStatus, string statusText, string applicationTypeName,
            decimal paidFees, int createdByUserID, string createdByUserName, int passedTests)
        {
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.ApplicationID = applicationID;
            this.ApplicantPersonID = applicantPersonID;
            this.NationalNo = nationalNo;
            this.ApplicantFullName = applicantFullName;

            this.LicenseClassID = licenseClassID;
            this.LicenseClassName = licenseClassName;
            this.LicenseClassFees = licenseClassFees;

            this.ApplicationDate = applicationDate;
            this.LastStatusDate = lastStatusDate;
            this.ApplicationStatus = applicationStatus;
            this.StatusText = statusText;
            this.ApplicationTypeName = applicationTypeName;

            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.CreatedByUserName = createdByUserName;

            this.PassedTests = passedTests;

            Mode = enMode.Update;
        }

        public static clsBusLocalDrivLicenseApp Find(int localDrivingLicenseApplicationID)
        {
            int applicationID = -1, applicantPersonID = -1, licenseClassID = -1, createdByUserID = -1, passedTests = 0;
            string nationalNo = "", applicantFullName = "", licenseClassName = "", createdByUserName = "";
            string statusText = "", applicationTypeName = "";
            decimal licenseClassFees = 0, paidFees = 0;
            DateTime applicationDate = DateTime.Now, lastStatusDate = DateTime.Now;
            byte applicationStatus = 1;

            if (clsDataLocalDrivLicenseApp.GetInfoByID(localDrivingLicenseApplicationID, ref applicationID, ref applicantPersonID,
                ref nationalNo, ref applicantFullName, ref licenseClassID, ref licenseClassName, ref licenseClassFees,
                ref applicationDate, ref lastStatusDate, ref applicationStatus, ref statusText, ref applicationTypeName,
                ref paidFees, ref createdByUserID, ref createdByUserName, ref passedTests))
            {
                return new clsBusLocalDrivLicenseApp(localDrivingLicenseApplicationID, applicationID, applicantPersonID,
                    nationalNo, applicantFullName, licenseClassID, licenseClassName, licenseClassFees,
                    applicationDate, lastStatusDate, applicationStatus, statusText, applicationTypeName,
                    paidFees, createdByUserID, createdByUserName, passedTests);
            }

            return null;
        }

        private bool _AddNew()
        {
            this.LocalDrivingLicenseApplicationID = clsDataLocalDrivLicenseApp.AddNew(this.ApplicationID, this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID != -1);
        }

        private bool _Update()
        {
            return clsDataLocalDrivLicenseApp.Update(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }

        public static DataTable List()
        {
            return clsDataLocalDrivLicenseApp.List();
        }

        public static bool Delete(int localDrivingLicenseApplicationID)
        {
            return clsDataLocalDrivLicenseApp.Delete(localDrivingLicenseApplicationID);
        }

        public static bool UpdateStatus(int localDrivingLicenseApplicationID, byte newStatus)
        {
            return clsDataLocalDrivLicenseApp.UpdateStatus(localDrivingLicenseApplicationID, newStatus);
        }

        public bool Cancel()
        {
            return clsDataLocalDrivLicenseApp.UpdateStatus(this.LocalDrivingLicenseApplicationID, 2);
        }

        public bool SetComplete()
        {
            return clsDataLocalDrivLicenseApp.UpdateStatus(this.LocalDrivingLicenseApplicationID, 3);
        }

        public static bool DoesHaveActiveApplication(int applicantPersonID, int licenseClassID)
        {
            return clsDataLocalDrivLicenseApp.DoesHaveActiveApplication(applicantPersonID, licenseClassID);
        }


        public static int GetLocalDrivingLicenseApplicationIDByLicenseID(int LicenseID)
        {
            return clsDataLocalDrivLicenseApp.GetLocalDrivingLicenseApplicationIDByLicenseID(LicenseID);
        }


    }
}
