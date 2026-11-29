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

        public bool IsActive { get; set; }

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            Mode = enMode.AddNew;
        }

        private clsUser(int UserID, string Username, string Password, int PersonID, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = Username;
            this.Password = Password;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }

        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool IsFound = clsUserData.GetUserInfoByUserID(UserID, ref UserName, ref Password, ref PersonID, ref IsActive);

            if (IsFound)
                return new clsUser(UserID,  UserName, Password, PersonID, IsActive);
            else
                return null;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool IsFound = clsUserData.GetUserInfoByPersonID
                                (PersonID, ref UserName, ref Password, ref UserID, ref IsActive);

            if (IsFound)
                return new clsUser(UserID, UserName, Password, UserID, IsActive);
            else
                return null;
        }
        public static clsUser FindByUsername(string UserName)
        {
            int UserID = -1, PersonID = -1;
            bool IsActive = false;
            string Password = "";

            bool IsFound = clsUserData.GetUserInfoByUsername(UserName, ref UserID, ref Password, ref PersonID, ref IsActive);

            if (IsFound)
                return new clsUser(UserID, UserName, Password, PersonID, IsActive);
            else
                return null;
        }

        private bool _AddNewUser()
        {
            this.Password = clsUtil.ComputeHash(this.Password);
            this.UserID = clsUserData.AddNewUser(this.UserName, this.Password, this.PersonID, this.IsActive);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.UserName ,this.PersonID, this.IsActive);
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

        public bool ChangePassword( string NewPassword)
        {
            string hashedPassword = clsUtil.ComputeHash(NewPassword);
            return clsUserData.ChangePassword(this.UserID, hashedPassword);
        }

        public bool IsPasswordCorrect(string Password)
        {
            return clsUtil.ComputeHash(Password) == this.Password;
        }

        public bool Activate()
        {

            if (clsUserData.UpdateStatus(this.UserID, true))
            {
                this.IsActive = true;
                return true;
            }
            return false;
        }

        public bool DeActivate(int currentUserID)
        {
            if (this.UserID == currentUserID)
                return false;
            if (clsUserData.UpdateStatus(this.UserID, false))
            {
                this.IsActive = false;
                return true;
            }
            return false;
        }
    }
}
