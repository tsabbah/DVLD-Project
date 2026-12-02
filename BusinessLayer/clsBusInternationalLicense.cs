using PersonsDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsBussinesLayer
{
    public class clsBusInternationalLicense
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        public clsBusInternationalLicense()
        {
            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsBusInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;

            Mode = enMode.Update;
        }

        public static clsBusInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1, DriverID = -1, IssuedUsingLocalLicenseID = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = false;

            if (clsDataInternationalLicense.GetInternationalLicenseInfoByID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
            {
                return new clsBusInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsDataInternationalLicense.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            return clsDataInternationalLicense.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateInternationalLicense();
            }

            return false;
        }


        public static bool DeleteInternationalLicense(int InternationalLicenseID)
        {
            return clsDataInternationalLicense.DeleteInternationalLicense(InternationalLicenseID);
        }


        public static DataTable GetAllInternationalLicenses()
        {
            return clsDataInternationalLicense.GetAllInternationalLicenses();
        }


        public static bool IsInternationalLicenseExistByLocalLicenseID(int LocalLicenseID)
        {
            return clsDataInternationalLicense.IsInternationalLicenseExistByLocalLicenseID(LocalLicenseID);
        }


        public static DataTable GetDriverInternationalLicensesByPersonID(int PersonID)
        {
            return clsDataInternationalLicense.GetDriverInternationalLicensesByPersonID(PersonID);
        }


        public static int GetInternationalLicenseIDByPersonID(int PersonID)
        {
            return clsDataInternationalLicense.GetActiveInternationalLicenseIDByPersonID(PersonID);
        }


        public static string GetNationalNoByDriverID(int DriverID)
        {
            return clsDataInternationalLicense.GetNationalNoByDriverID(DriverID);
        }


        public static int GetLocalLicenseIDByInternationalLicenseID(int InternationalLicenseID)
        {
            return clsDataInternationalLicense.GetLocalLicenseIDByInternationalLicenseID(InternationalLicenseID);
        }


    }
}
