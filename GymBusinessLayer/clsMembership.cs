using GymDataAccessLayer;
using System;
using System.Data;
using System.Transactions;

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
        public int PersonID { get; set; }

        public int CreatedByUserID { get; set; }

        public clsMember MemberInfo { get;  set; }
        public clsMembershipPlan PlanInfo { get;  set; }
        public clsPayment PaymentInfo { get; set; }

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
            this.CreatedByUserID = -1;
            this.MemberInfo = null;
            this.PlanInfo = null;
            this.PaymentInfo = new clsPayment();

            Mode = enMode.AddNew;
        }

        private clsMembership(int MembershipID, DateTime StartDate, DateTime ExpirationDate,
            decimal BasePrice, decimal Discount, decimal TotalPrice, bool IsCancelled,
            DateTime CancellationDate, int MembershipPlanID, int MemberID, int CreatedByUserID,
            clsMember memberInfo, clsMembershipPlan planInfo, clsPayment paymentInfo)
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
            this.PersonID = memberInfo.PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.MemberInfo = memberInfo;
            this.PlanInfo = planInfo;
            this.PaymentInfo = paymentInfo;

            Mode = enMode.Update;            
        }

        private bool _AddNewMembership()
        {
            if (this.PersonID <= 0) return false;

            if (IsActiveMembershipExistsForPersonID(this.PersonID))
                return false;

            clsMembershipPlan plan = clsMembershipPlan.Find(this.MembershipPlanID);
            if (plan == null || !plan.IsActive)
                return false;

            // 1) Validate Discount & calculate TotalPrice in BL
            if (this.Discount < 0 || this.Discount > this.BasePrice)
                return false;

            this.TotalPrice = this.BasePrice - this.Discount;

            // 2) Checking Payment
            if (this.TotalPrice > 0)
            {
                if (this.PaymentInfo == null)
                    return false;

                if (this.PaymentInfo.Amount != this.TotalPrice)
                    return false;
            }

            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
            };

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                bool isNewMember = false;

                // 3) Member
                clsMember member = clsMember.FindByPersonID(this.PersonID);
                if (member == null)
                {
                    member = new clsMember();
                    member.PersonID = this.PersonID;
                    if (!member.Save())
                    {
                        this.MemberID = -1;
                        return false;
                    }
                    isNewMember = true;
                }
                this.MemberID = member.MemberID;

                // 4) Membership
                this.MembershipID = clsMembershipsData.AddNewMembership(this.StartDate, this.ExpirationDate,
                    this.BasePrice, this.Discount, this.TotalPrice, this.IsCancelled, this.CancellationDate,
                    this.MembershipPlanID, this.MemberID, this.CreatedByUserID);

                if (this.MembershipID == -1)
                {
                    if (isNewMember)
                        this.MemberID = -1;
                    return false;
                }

                // 5) Payment
                if (this.TotalPrice > 0)
                {
                    this.PaymentInfo.MembershipID = this.MembershipID;
                    this.PaymentInfo.PaymentDate = DateTime.Now;

                    if (!this.PaymentInfo.Save())
                    {
                        this.MembershipID = -1;
                        if (isNewMember)
                            this.MemberID = -1;
                        return false;
                    }
                }
                scope.Complete();
                return true;
            }
        }

        private bool _UpdateMembership()
        {
            return clsMembershipsData.UpdateMembership(this.MembershipID, this.StartDate,
                this.ExpirationDate, this.BasePrice, this.Discount, this.TotalPrice, this.IsCancelled,
                this.CancellationDate, this.MembershipPlanID);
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

        public static clsMembership Find(int MembershipID)
        {
            DateTime StartDate = DateTime.Now, ExpirationDate = DateTime.Now, CancellationDate = DateTime.MinValue;
            decimal BasePrice = 0, Discount = 0, TotalPrice = 0;
            bool IsCancelled = false;
            int MembershipPlanID = -1, MemberID = -1, CreatedByUserID = -1;

            if (!clsMembershipsData.GetMembershipInfoByMembershipID(MembershipID, ref StartDate,
                ref ExpirationDate, ref BasePrice, ref Discount, ref TotalPrice,
                ref IsCancelled, ref CancellationDate, ref MembershipPlanID, ref MemberID, ref CreatedByUserID))
                return null;

            clsMember member = clsMember.FindByMemberID(MemberID);
            clsMembershipPlan plan = clsMembershipPlan.Find(MembershipPlanID);
            clsPayment payment = clsPayment.FindByMembershipID(MembershipID);

            if (member == null || plan == null)
                return null;

            return new clsMembership(MembershipID, StartDate, ExpirationDate, BasePrice, Discount,
                TotalPrice, IsCancelled, CancellationDate, MembershipPlanID, MemberID, CreatedByUserID,
                member, plan, payment);
        }

        public static clsMembership FindByMemberID(int MemberID)
        {
            int MembershipID = -1, MembershipPlanID = -1, CreatedByUserID = -1;
            DateTime StartDate = DateTime.Now, ExpirationDate = DateTime.Now, CancellationDate = DateTime.MinValue;
            decimal BasePrice = 0, Discount = 0, TotalPrice = 0;
            bool IsCancelled = false;

            if (!clsMembershipsData.GetMembershipInfoByMemberID(MemberID, ref MembershipID, ref StartDate,
                ref ExpirationDate, ref BasePrice, ref Discount, ref TotalPrice,
                ref IsCancelled, ref CancellationDate, ref MembershipPlanID, ref CreatedByUserID))
                return null;

            clsMember member = clsMember.FindByMemberID(MemberID);
            clsMembershipPlan plan = clsMembershipPlan.Find(MembershipPlanID);
            clsPayment payment = clsPayment.FindByMembershipID(MembershipID);

            if (member == null || plan == null)
                return null;

            return new clsMembership(MembershipID, StartDate, ExpirationDate, BasePrice, Discount,
                TotalPrice, IsCancelled, CancellationDate, MembershipPlanID, MemberID, CreatedByUserID,
                member, plan, payment);
        }

        public  bool Cancel()
        {
            if (Mode != enMode.Update || this.IsCancelled)
                return false;

            bool previousIsCancelled = this.IsCancelled;
            DateTime previousCancellationDate = this.CancellationDate;

            this.IsCancelled = true;
            this.CancellationDate = DateTime.Now;

            if (!_UpdateMembership())
            {
                this.IsCancelled = previousIsCancelled;
                this.CancellationDate = previousCancellationDate;
                return false;
            }

            return true;
        }

        public bool Delete()
        { 
            return clsMembershipsData.DeleteMembership(this.MembershipID);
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

        public static int GetTotalExpiredSoonMembershipsCount()
        {
            return clsMembershipsData.GetExpiringSoonMembersCount();
        }

        public static bool IsActiveMembershipExistsForPersonID(int PersonID)
        {
            return clsMembershipsData.IsActiveMembershipExistsForPersonID(PersonID);
        }

        public static int GetActiveMembershipIDByMemberID(int MemberID)
        {
            return clsMembershipsData.GetActiveMembershipIDByMemberID(MemberID);
        }

    }
}
