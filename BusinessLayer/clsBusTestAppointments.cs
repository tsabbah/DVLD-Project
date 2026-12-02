using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using PersonsDataLayer;

namespace PersonsBussinesLayer
{
    public class clsBusTestAppointments
    {


        enum enMode { AddNew,Update};
        enMode Mode=enMode.AddNew;


        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }


        public clsBusTestAppointments()
        {
            TestAppointmentID = -1;
            TestTypeID = -1;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = -1;
            CreatedByUserID = -1;
            IsLocked = false;

            Mode=enMode.AddNew;
        }


        public clsBusTestAppointments(int TestAppointmentID, int TestTypeID, int LocalDrivinLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivinLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;

            Mode = enMode.Update;
        }


        public static clsBusTestAppointments Find(int TestAppointmentID)
        {

            int TestTypeID = -1, LocalDrivinLicenseApplicationID = -1, CreatedByUserID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = -1;
            bool IsLocked = false;


            if (clsDataTestAppointments.Find(TestAppointmentID, ref TestTypeID, ref LocalDrivinLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked) ){
                return new clsBusTestAppointments(TestAppointmentID, TestTypeID, LocalDrivinLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked);
            }

            return null;
        }


        public bool _AddNew()
        {
         this.TestAppointmentID= clsDataTestAppointments.AddNew(this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked);

            return TestAppointmentID > 0;
        }


        public bool _Update()
        {
            return clsDataTestAppointments.Update(this.TestAppointmentID,this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked);
        }


        public bool Save()
        {

            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNew()){
                        Mode=enMode.Update;
                        return true;
                    }
                    break;


                case enMode.Update:
                    return _Update();


            }

            return false;
        }


        public static DataTable List()
        {
            return clsDataTestAppointments.List();
        }


        public static DataTable FindAppoimentsByTestTypeID(int _LDLApp,int TestTypeID)
        {
            return clsDataTestAppointments.FindAppoimentsByTestTypeID(_LDLApp, TestTypeID);
        }


        public static bool IsPassVisionTest(int _LDLApp,int TypeTest)
        {
            return clsDataTestAppointments.IsPassVisionTest(_LDLApp, TypeTest);
        }


        public static bool IsActiveVisionTestAndFail(int _LDLApp, int TypeTest)
        {
            return clsDataTestAppointments.IsActiveVisionTestAndFail(_LDLApp, TypeTest);
        }


        public static bool IsActiveVisionTest(int _LDLApp)
        {
            return clsDataTestAppointments.IsActiveVisionTest(_LDLApp);
        }


        public static int AppimentsTestIDByLDLApp(int _LDLApp)
        {
            return clsDataTestAppointments.AppimentsTestIDByLDLApp(_LDLApp);
        }


        public static int GetTotalTrialsPerTestType(int _LDLApp,int type)
        {
            return clsDataTestAppointments.GetTotalTrialsPerTestType(_LDLApp, type);
        }


    }
}
