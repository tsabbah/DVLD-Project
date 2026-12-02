using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersonsDataLayer;

namespace PersonsBussinesLayer
{
    public class clsBusCountries
    {


        public int ID { get; set; }
        public string CountryName { get; set; }


        private clsBusCountries(int id,string name)
        {
            ID = id;
            CountryName = name;
        }

        public clsBusCountries()
        {
            ID = -1;
            CountryName = "";
        }


        public static clsBusCountries FindNameByID(int ID)
        {

            string Name = "";

            if(clsDataCountries.FindNameByID(ID,ref Name))
            {
                return new clsBusCountries(ID, Name);
            }

            return null;
        }


        public static DataTable List()
        {

            return clsDataCountries.List();

        }


    }
}
