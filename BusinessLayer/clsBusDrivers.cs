using PersonsDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsBussinesLayer
{
    public class clsBusDrivers
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }


        public clsBusDrivers()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;

            Mode = enMode.AddNew;
        }


        private clsBusDrivers(
            int driverID,
            int personID,
            int createdByUserID,
            DateTime createdDate)
        {
            this.DriverID = driverID;
            this.PersonID = personID;
            this.CreatedByUserID = createdByUserID;
            this.CreatedDate = createdDate;

            Mode = enMode.Update;
        }


        public static clsBusDrivers Find(int DriverID)
        {
            int personID = -1;
            int createdByUserID = -1;
            DateTime createdDate = DateTime.Now;

            if (clsDataDrivers.GetDriverInfoByID(DriverID, ref personID, ref createdByUserID, ref createdDate))
            {
                return new clsBusDrivers(
                    DriverID,
                    personID,
                    createdByUserID,
                    createdDate);
            }
            else
            {
                return null;
            }
        }


        private bool _AddNewDriver()
        {
            this.DriverID = clsDataDrivers.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);

            return (this.DriverID != -1);
        }


        private bool _UpdateDriver()
        {
            return clsDataDrivers.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDriver())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateDriver();
            }

            return false;
        }


        public static bool DeleteDriver(int DriverID)
        {
            return clsDataDrivers.DeleteDriver(DriverID);
        }


        public static DataTable GetAllDrivers()
        {
            return clsDataDrivers.GetAllDrivers();
        }


       public static int GetPersonIDByDriverID(int DriverID)
        {
            return clsDataDrivers.GetPersonIDByDriverID(DriverID);
        }


        public static int GetDriverIDByPersonID(int PersonID)
        {
            return clsDataDrivers.GetDriverIDByPersonID(PersonID);
        }


    }
}
