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
    public class clsBusLicenseClass
    {

        public int LicenseClassID { get; set; }
        public string ClassName {  get; set; }
        public string ClassDescription {  get; set; }
        public int MinimumAllowedAge {  get; set; }
        public int DefaultValidateLength {  get; set; }
        public decimal ClassFees {  get; set; }

        public clsBusLicenseClass(int licenseClassID, string className, string classDescription, int minimumAllowedAge, int defaultValidateLength, decimal classFees)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidateLength = defaultValidateLength;
            ClassFees = classFees;

        }


        public static clsBusLicenseClass Find(int licenseClassID)
        {

            int minimumAllowedAge=-1, defaultValidateLength=-1;
            string className="", classDescription = "";
            decimal classFees = -1;

            if(clsDataLicensClass.Find(ref licenseClassID, ref className, ref classDescription, ref minimumAllowedAge, ref defaultValidateLength, ref classFees)){
                return new clsBusLicenseClass(licenseClassID, className, classDescription, minimumAllowedAge, defaultValidateLength, classFees);
            }

            return null;


        }


        public static DataTable List()
        {
            return clsDataLicensClass.List();
        }


        private bool Update()
        {
            return clsDataLicensClass.Update(this.LicenseClassID,this.ClassName,this.ClassDescription,this.MinimumAllowedAge,this.DefaultValidateLength,this.ClassFees);
        }


        public bool Save()
        {
            return Update();
        }


        public static int ValditLengthWithLicenseClass(string ClassName)
        {
            return clsDataLicensClass.ValditLengthWithLicenseClass(ClassName);
        }


        public static int GetClassIDByClassName(string ClassName)
        {
            return clsDataLicensClass.GetClassIDByClassName(ClassName);
        }


        public static decimal GetClassFeesByName(string ClassName)
        {
            return clsDataLicensClass.GetClassFeesByName(ClassName);
        }


    }
}
