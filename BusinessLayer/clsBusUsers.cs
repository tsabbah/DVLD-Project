using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersonsDataLayer;

namespace PersonsBussinesLayer
{
    public class clsBusUsers
    {


       public enum enMode { AddNew, Update }
    public enMode Mode= enMode.AddNew;


        public int UserID {  get; set; }
        public int PersonID { get; set; }

        public string UserName { get; set; }
        public string Password {  get; set; }
        public bool IsActive {  get; set; }


        public clsBusUsers()
        {
            UserID = -1;
            PersonID = -1;
            UserName = "";
            Password = "";
            IsActive = false;

            Mode=enMode.AddNew;

        }

        public clsBusUsers(int userID, int personID, string userName, string password, bool isActive)
        {

            UserID = userID;
            PersonID = personID;
            UserName = userName;
            Password = password;
            IsActive = isActive;

            Mode = enMode.Update;
        }


        public static clsBusUsers Find(int UserID)
        {

            int PersonID = -1;
            string UserName="", Password = "";
            bool IsActive=false;


            if (clsDataUsers.Find(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {

                return new clsBusUsers(UserID, PersonID, UserName, Password, IsActive);

            }

            return null;

        }


        private bool _AddNew()
        {

            this.UserID=clsDataUsers.AddNew(this.PersonID, this.UserName, this.Password,this.IsActive);

            return this.UserID > -1;

        }


        private bool _Update()
        {

            return clsDataUsers.Update(this.UserID,this.PersonID, this.UserName, this.Password, this.IsActive);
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
            return clsDataUsers.List();
        }


        public static bool UpdatePassword(int ID,string Password)
        {
            return clsDataUsers.UpdatePassword(ID, Password);
        }


        public static clsBusUsers FindUserByUserName(string UserName)
        {
            int UserID=-1,PersonID=-1;
            string Password = "";
            bool IsActive = false;

            if( clsDataUsers.FindUserByUserName(ref UserID, ref PersonID ,ref UserName,ref Password,ref IsActive))
            {
                return new clsBusUsers(UserID, PersonID, UserName, Password, IsActive);
            }

            return null;
        }


        public static bool Delete(int ID)
        {
            return clsDataUsers.Delete(ID);
        }


    }
}
