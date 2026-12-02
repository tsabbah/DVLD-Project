using PersonsDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonsBussinesLayer
{
    public class clsBusTestTypes
    {

        public int TestID { get; set; }
        public string TestTitle { get; set; }
        public string TestDescription { get; set; }
        public decimal Fees { get; set; }


        public clsBusTestTypes(int TestID,string TestTitle,string TestDescription, decimal Fees)
        {

            this.TestID = TestID;
            this.TestTitle = TestTitle;
            this.TestDescription = TestDescription;
            this.Fees = Fees;


        }


        public static clsBusTestTypes Find(int TestID)
        {

            string TestTitle = "", TestDescription = "";
            decimal Fees = -1;

            if(clsDataTestTypes.Find(TestID,ref TestTitle,ref TestDescription, ref Fees))
            {
                return new clsBusTestTypes(TestID,TestTitle,TestDescription, Fees);
            }

            return null;

        }


        private bool Update()
        {
            return clsDataTestTypes.Update(this.TestID,this.TestTitle,this.TestDescription,this.Fees);
        }


        public bool Save()
        {
           return Update();
        }


        public static DataTable List()
        {
            return clsDataTestTypes.List();
        }


        public static Decimal TestTypeFees(int TypeID)
        {
            return clsDataTestTypes.TestTypeFees(TypeID);
        }


    }
}
