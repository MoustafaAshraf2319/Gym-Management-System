using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsTrainer
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TrainerID { get; set; }
        public string Specialization { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public int PersonID { get; set; }

        public clsPerson PersonInfo { get; set; }

        public clsTrainer()
        {
            this.TrainerID = -1;
            this.Specialization = string.Empty;
            this.HireDate = DateTime.Now;
            this.Salary = 0;
            this.IsActive = true;
            this.PersonID = -1;
            this.PersonInfo = null;

            Mode = enMode.AddNew;
        }

        private clsTrainer(int TrainerID, string Specialization, DateTime HireDate,
            decimal Salary, bool IsActive, int PersonID, clsPerson personInfo)
        {
            this.TrainerID = TrainerID;
            this.Specialization = Specialization;
            this.HireDate = HireDate;
            this.Salary = Salary;
            this.IsActive = IsActive;
            this.PersonID = PersonID;
            this.PersonInfo = personInfo;

            Mode = enMode.Update;
        }

        private bool _AddNewTrainer()
        {
            if (!this.PersonInfo.Save())
                return false;
            this.PersonID = this.PersonInfo.PersonID;

            this.TrainerID = clsTrainerData.AddNewTrainer(
                this.Specialization, this.HireDate, this.Salary,
                this.IsActive, this.PersonID);

            return (this.TrainerID != -1);
        }

        private bool _UpdateTrainer()
        {
            return clsTrainerData.UpdateTrainer(
                this.TrainerID, this.Specialization, this.HireDate,
                this.Salary, this.IsActive, this.PersonID);
        }

        public static clsTrainer Find(int TrainerID)
        {
            string Specialization = string.Empty;
            DateTime HireDate = DateTime.Now;
            decimal Salary = 0;
            bool IsActive = true;
            int PersonID = -1;

            if (!clsTrainerData.GetTrainerInfoByID(TrainerID, ref Specialization,
                ref HireDate, ref Salary, ref IsActive, ref PersonID))
                return null;

            clsPerson personInfo = clsPerson.Find(PersonID);

            return new clsTrainer(TrainerID, Specialization, HireDate,
                Salary, IsActive, PersonID, personInfo);
        }

        public static clsTrainer FindByPersonID(int PersonID)
        {
            string Specialization = string.Empty;
            DateTime HireDate = DateTime.Now;
            decimal Salary = 0;
            bool IsActive = true;
            int TrainerID = -1;

            if (!clsTrainerData.GetTrainerInfoByPersonID(PersonID, ref TrainerID, ref Specialization,
                ref HireDate, ref Salary, ref IsActive))
                return null;

            clsPerson personInfo = clsPerson.Find(PersonID);

            return new clsTrainer(TrainerID, Specialization, HireDate,
                Salary, IsActive, PersonID, personInfo);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTrainer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateTrainer();

                default:
                    return false;
            }
        }

        public static DataTable GetAllTrainers()
        {
            return clsTrainerData.GetAllTrainers();
        }

        public static bool DeleteTrainer(int TrainerID)
        {
            return clsTrainerData.DeleteTrainer(TrainerID);
        }

        public static bool IsTrainerExist(int TrainerID)
        {
            return clsTrainerData.IsTrainerExist(TrainerID);
        }

        public static bool IsTrainerExistByPersonID(int PersonID)
        {
            return clsTrainerData.IsTrainerExistByPersonID(PersonID);
        }
    }
}
