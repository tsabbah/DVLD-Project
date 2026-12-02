using PersonsDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PersonsBussinesLayer
{
    public class clsBusPerson
    {


        public enum enMode { AddNew, Update };

        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }

        public string SecoundName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }
        public int Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalyCountryID { get; set; }
        public string ImagePath { get; set; }


        private clsBusPerson(int iD, string nationalNo, string firstName, string secoundName, string thirdName, string lastName, DateTime dateOfBirth, int gendor, string address, string phone, string email, int nationalyCountryID, string imagePath)
        {
            ID = iD;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecoundName = secoundName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            NationalyCountryID = nationalyCountryID;
            ImagePath = imagePath;

            Mode = enMode.Update;

        }


        public clsBusPerson()
        {

            ID = -1;
            NationalNo = "";
            FirstName = "";
            SecoundName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gendor = -1;
            Address = "";
            Phone = "";
            Email = "";
            NationalyCountryID = -1;
            ImagePath = "";

            Mode = enMode.AddNew;

        }


        public static clsBusPerson Find(int ID)
        {

            int gendor=-1, nationalyCountryID=-1;
            string nationalNo="", firstName ="", secoundName="", thirdName = "",lastName="", address = "", phone = "", email = "", imagePath = "";
            DateTime dateOfBirth=DateTime.Now;


            if (clsDataPerson.Find( ID, ref nationalNo, ref firstName, ref secoundName, ref thirdName, ref lastName, ref dateOfBirth, ref gendor, ref address, ref phone, ref email, ref nationalyCountryID, ref imagePath))
            {
                return new clsBusPerson( ID, nationalNo, firstName, secoundName, thirdName, lastName, dateOfBirth, gendor, address, phone, email, nationalyCountryID, imagePath);

            }

            return null;

        }


        public static clsBusPerson FindByNationalNo(string NationalNo)
        {

            int gendor = -1, iD = -1 , nationalyCountryID=-1;
            string firstName = "", secoundName = "", thirdName = "", lastName = "", address = "", phone = "", email = "", imagePath = "";
            DateTime dateOfBirth = DateTime.Now;


            if (clsDataPerson.FindByNationalNo(ref iD, NationalNo, ref firstName, ref secoundName, ref thirdName, ref lastName, ref dateOfBirth, ref gendor, ref address, ref phone, ref email, ref nationalyCountryID, ref imagePath))
            {
                return new clsBusPerson( iD, NationalNo, firstName, secoundName, thirdName, lastName, dateOfBirth, gendor, address, phone, email, nationalyCountryID, imagePath);

            }

            return null;

        }


        public static DataTable List()
        {
            return clsDataPerson.List();
        }


        private bool _AddNew()
        {

            this.ID = clsDataPerson.AddNew(this.NationalNo, this.FirstName, this.SecoundName,
                this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                this.Phone, this.Email, this.NationalyCountryID, this.ImagePath);

        return (ID > -1);
        }


        private bool _Update()
        {

            return clsDataPerson.Update(this.ID, this.NationalNo, this.FirstName, this.SecoundName,
                 this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                 this.Phone, this.Email, this.NationalyCountryID, this.ImagePath);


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
                    break;


                    case enMode.Update:
                   return _Update();

            }

            return false;
        }


        public static bool IsNationalNoExit(string NationalNo)
        {
            return clsDataPerson.IsNationalNoExit(NationalNo);
        }


        public static bool Delete(int ID)
        {
            return clsDataPerson.Delete(ID);
        }


        public static int GetPersonIDByNationalNo(string NationalNo)
        {
            return clsDataPerson.GetPersonIDByNationalNo(NationalNo);
        }


        public static string GetNationalNoByPersonID(int PersonID)
        {
            return clsDataPerson.GetNationalNoByPersonID(PersonID);
        }


    }
}
