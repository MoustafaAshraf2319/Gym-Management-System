using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int UserID { get; set; }
        public int PersonID { get; set; }

        public clsPerson PersonInfo;
        public string UserName { get; set; }
        public string Password { get; set; }

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            Mode = enMode.AddNew;
        }

        private clsUser(int UserID, string Username, string Password, int PersonID)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = Username;
            this.Password = Password;
            Mode = enMode.Update;
        }

        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";

            bool IsFound = clsUserData.GetUserInfoByUserID(UserID, ref UserName, ref Password, ref PersonID);

            if (IsFound)
                return new clsUser(UserID,  UserName, Password, PersonID);
            else
                return null;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";

            bool IsFound = clsUserData.GetUserInfoByPersonID
                                (PersonID, ref UserName, ref Password, ref UserID);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, UserName, Password, UserID);
            else
                return null;
        }
        public static clsUser FindByUsernameAndPassword(string UserName, string Password)
        {
            string HashedPassword = clsUtil.ComputeHash(Password);
            int UserID = -1;
            int PersonID = -1;

            bool IsFound = clsUserData.GetUserInfoByUsernameAndPassword(UserName, HashedPassword, ref UserID, ref PersonID);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, UserName, HashedPassword, PersonID);
            else
                return null;
        }

        private bool _AddNewUser()
        {
            this.Password = clsUtil.ComputeHash(this.Password);
            this.UserID = clsUserData.AddNewUser(this.UserName, this.Password, this.PersonID);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.UserName ,this.PersonID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool isUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool isUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            string hashedPassword = clsUtil.ComputeHash(NewPassword);
            return clsUserData.ChangePassword(UserID, hashedPassword);
        }

        public bool IsPasswordCorrect(string Password)
        {
            return clsUtil.ComputeHash(Password) == this.Password;
        }
    }
}
