using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsMembership
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int MembershipID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public decimal BasePrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime CancellationDate { get; set; }
        public int MembershipPlanID { get; set; }
        public int MemberID { get; set; }

        public clsMembership()
        {
            this.MembershipID = -1;
            this.StartDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.BasePrice = 0;
            this.Discount = 0;
            this.TotalPrice = 0;
            this.IsCancelled = false;
            this.CancellationDate = DateTime.MinValue;
            this.MembershipPlanID = -1;
            this.MemberID = -1;

            Mode = enMode.AddNew;
        }

        private clsMembership(int MembershipID, DateTime StartDate, DateTime ExpirationDate,
            decimal BasePrice, decimal Discount, decimal TotalPrice, bool IsCancelled,
            DateTime CancellationDate, int MembershipPlanID, int MemberID)
        {
            this.MembershipID = MembershipID;
            this.StartDate = StartDate;
            this.ExpirationDate = ExpirationDate;
            this.BasePrice = BasePrice;
            this.Discount = Discount;
            this.TotalPrice = TotalPrice;
            this.IsCancelled = IsCancelled;
            this.CancellationDate = CancellationDate;
            this.MembershipPlanID = MembershipPlanID;
            this.MemberID = MemberID;

            Mode = enMode.Update;
        }

        private bool _AddNewMembership()
        {
            this.MembershipID = clsMembershipsData.AddNewMembership(
                this.StartDate, this.ExpirationDate, this.BasePrice,
                this.Discount, this.TotalPrice, this.IsCancelled,
                this.CancellationDate, this.MembershipPlanID, this.MemberID);

            return (this.MembershipID != -1);
        }

        private bool _UpdateMembership()
        {
            return clsMembershipsData.UpdateMembership(
                this.MembershipID, this.StartDate, this.ExpirationDate,
                this.BasePrice, this.Discount, this.TotalPrice,
                this.IsCancelled, this.CancellationDate,
                this.MembershipPlanID, this.MemberID);
        }

        public static clsMembership Find(int MembershipID)
        {
            DateTime StartDate = DateTime.Now, ExpirationDate = DateTime.Now, CancellationDate = DateTime.MinValue;
            decimal BasePrice = 0, Discount = 0, TotalPrice = 0;
            bool IsCancelled = false;
            int MembershipPlanID = -1, MemberID = -1;

            if (clsMembershipsData.GetMembershipInfoByMembershipID(MembershipID, ref StartDate,
                ref ExpirationDate, ref BasePrice, ref Discount, ref TotalPrice,
                ref IsCancelled, ref CancellationDate, ref MembershipPlanID, ref MemberID))
            {
                return new clsMembership(MembershipID, StartDate, ExpirationDate, BasePrice,
                    Discount, TotalPrice, IsCancelled, CancellationDate, MembershipPlanID, MemberID);
            }
            else
            {
                return null;
            }
        }

        public static clsMembership FindByMemberID(int MemberID)
        {
            int MembershipID = -1, MembershipPlanID = -1;
            DateTime StartDate = DateTime.Now, ExpirationDate = DateTime.Now, CancellationDate = DateTime.MinValue;
            decimal BasePrice = 0, Discount = 0, TotalPrice = 0;
            bool IsCancelled = false;

            if (clsMembershipsData.GetMembershipInfoByMemberID(MemberID, ref MembershipID, ref StartDate,
                ref ExpirationDate, ref BasePrice, ref Discount, ref TotalPrice,
                ref IsCancelled, ref CancellationDate, ref MembershipPlanID))
            {
                return new clsMembership(MembershipID, StartDate, ExpirationDate, BasePrice,
                    Discount, TotalPrice, IsCancelled, CancellationDate, MembershipPlanID, MemberID);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {
            if (!this.IsCancelled)
            {
                this.CancellationDate = DateTime.MinValue;
            }
            else if (this.CancellationDate == DateTime.MinValue)
            {
                this.CancellationDate = DateTime.Now;
            }

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMembership())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateMembership();
            }
            return false;
        }

        public static DataTable GetAllMemberships()
        {
            return clsMembershipsData.GetAllMemberships();
        }

        public static int GetTotalActiveMembershipsCount()
        {
            return clsMembershipsData.GetTotalActiveMembershipsCount();
        }

        public static int GetTotalExpiredMembershipsCount()
        {
            return clsMembershipsData.GetTotalExpiredMembershipsCount();
        }
    }
}
