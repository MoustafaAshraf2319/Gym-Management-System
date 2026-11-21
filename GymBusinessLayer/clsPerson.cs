using GymDataAccessLayer;
using System;
using System.Data;

namespace GymBusinessLayer
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int PersonID { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string LastName { set; get; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + LastName; }

        }
        public DateTime DateOfBirth { set; get; }
        public string Phone { set; get; }
        public char Gender { set; get; }
        public string Address { set; get; }
        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }

        public clsPerson()

        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Phone = "";
            this.Address = "";            
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsPerson(int PersonID, string FirstName, string SecondName, string LastName, DateTime DateOfBirth, string Phone,
            char Gender, string Address, string ImagePath)

        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Phone = Phone;
            this.Gender = Gender;
            this.Address = Address;            
            this.ImagePath = ImagePath;
            Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.LastName, this.DateOfBirth,
                this.Phone, this.Gender, this.Address, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.SecondName,
                this.LastName, this.DateOfBirth, this.Phone, this.Gender, this.Address, this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {

            string FirstName = "", SecondName = "",  LastName = "",  Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            char Gender = 'M';

            bool IsFound = clsPersonData.GetPersonInfoByID(PersonID, ref FirstName, ref SecondName, ref LastName, ref DateOfBirth,
                                    ref Phone, ref Gender, ref Address, ref ImagePath);

            if (IsFound)
                return new clsPerson(PersonID, FirstName, SecondName, LastName, DateOfBirth, Phone, Gender, Address, ImagePath);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePerson();

            }

            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public static bool DeletePerson(int ID)
        {
            return clsPersonData.DeletePerson(ID);
        }

        public static bool isPersonExist(int ID)
        {
            return clsPersonData.IsPersonExist(ID);
        }

       
    }
}
