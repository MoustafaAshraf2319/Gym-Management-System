using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsMembershipPlan
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int MembershipPlanID { get; set; }
        public string Name { get; set; }
        public int DurationInMonths { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool RequiresTrainer { get; set; }
        public clsMembershipPlan()
        {
            this.MembershipPlanID = -1;
            this.Name = string.Empty;
            this.DurationInMonths = 1;
            this.Price = 0;
            this.Description = string.Empty;
            this.IsActive = true;
            this.RequiresTrainer = false;

            Mode = enMode.AddNew;
        }

        private clsMembershipPlan(int MembershipPlanID, string Name, int DurationInMonths,
            decimal Price, string Description, bool IsActive,bool RequiresTrainer)
        {
            this.MembershipPlanID = MembershipPlanID;
            this.Name = Name;
            this.DurationInMonths = DurationInMonths;
            this.Price = Price;
            this.Description = Description;
            this.IsActive = IsActive;
            this.RequiresTrainer = RequiresTrainer;

            Mode = enMode.Update;
        }

        private bool _AddNewMembershipPlan()
        {
            this.MembershipPlanID = clsMembershipPlanData.AddNewMembershipPlan(this.Name,
                this.DurationInMonths, this.Price, this.Description, this.IsActive, this.RequiresTrainer);

            return (this.MembershipPlanID != -1);
        }

        private bool _UpdateMembershipPlan()
        {
            return clsMembershipPlanData.UpdateMembership(this.MembershipPlanID, this.Name,
                this.DurationInMonths, this.Price, this.Description, this.IsActive, this.RequiresTrainer);
        }

        public static clsMembershipPlan Find(int MembershipPlanID)
        {
            string Name = string.Empty, Description = string.Empty;
            int DurationInMonths = 0;
            decimal Price = 0;
            bool IsActive = false, RequiresTrainer = false;

            if (clsMembershipPlanData.GetMembershipPlanInfoByMembershipPlanID(MembershipPlanID, ref Name,
                ref DurationInMonths, ref Price, ref Description, ref IsActive, ref RequiresTrainer))
            {
                return new clsMembershipPlan(MembershipPlanID, Name, DurationInMonths,
                    Price, Description, IsActive, RequiresTrainer);
            }
            else
            {
                return null;
            }
        }

        public static clsMembershipPlan Find(string PlanName)
        {
            int MembershipPlanID = -1;
            string Description = string.Empty;
            int DurationInMonths = 0;
            decimal Price = 0;
            bool IsActive = false, RequiresTrainer = false;

            if (clsMembershipPlanData.GetMembershipPlanInfoByPlanName(ref MembershipPlanID, PlanName,
                ref DurationInMonths, ref Price, ref Description, ref IsActive, ref RequiresTrainer))
            {
                return new clsMembershipPlan(MembershipPlanID, PlanName, DurationInMonths,
                    Price, Description, IsActive, RequiresTrainer);
            }
            else
            {
                return null;
            }
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMembershipPlan())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateMembershipPlan();

                default:
                    return false;
            }
        }

        public static DataTable GetAllActiveMembershipPlans()
        {
            return clsMembershipPlanData.GetAllActiveMembershipPlans();
        }
       
    }
}
