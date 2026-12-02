using PersonsDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PersonsBussinesLayer
{
    public class clsBusApplicationTypes
    {

        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        public clsBusApplicationTypes(int applicationTypeID, string applicationTypeTitle, decimal applicationFees)
        {
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationTypeTitle = applicationTypeTitle;
            this.ApplicationFees = applicationFees;
        }

        public clsBusApplicationTypes()
        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = -1;
        }


        public static clsBusApplicationTypes Find(int ApplicationTypeID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationFees = 0;

            if (clsDataApplicationTypes.Find(ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees))
            {
                return new clsBusApplicationTypes(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }

            return null;
        }

        public bool Save()
        {
            return clsDataApplicationTypes.Update(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }


        public static DataTable List()
        {
            return clsDataApplicationTypes.List();
        }


        public static decimal FindAppFeesByName(string Name)
        {

            return clsDataApplicationTypes.FindAppFeesByName(Name.Trim());

        }


    }
}
