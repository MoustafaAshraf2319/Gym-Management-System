using GymDataAccessLayer;
using System;
using System.Data;
using System.Transactions;

namespace GymBusinessLayer
{
    public class clsMembership
    {
        public enum enSaveResult
        {
            Success,
            InvalidPerson,
            ActiveMembershipExists,
            PlanNotAvailable,
            InvalidDiscount,
            InvalidPayment,
            MemberSaveFailed,
            MembershipSaveFailed,
            PaymentSaveFailed,
            Error          
        }

        public enum enCancelResult { Success, AlreadyCancelled, Expired, Error }

        public enum enActivateResult { Success, AlreadyActive, Expired, ActiveMembershipExists, Error }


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

        private enSaveResult _AddNewMembership()
        {
            if (this.PersonID <= 0) return enSaveResult.InvalidPerson;
            if (this.CreatedByUserID <= 0) return enSaveResult.Error;

            if (IsActiveMembershipExistsForPersonID(this.PersonID))
                return enSaveResult.ActiveMembershipExists;

            clsMembershipPlan plan = clsMembershipPlan.Find(this.MembershipPlanID);
            if (plan == null || !plan.IsActive)
                return enSaveResult.PlanNotAvailable;

            this.StartDate = this.StartDate.Date;
            this.ExpirationDate = this.StartDate.AddMonths(plan.DurationInMonths).AddDays(-1);
            this.BasePrice = plan.Price;

            if (this.Discount < 0 || this.Discount > this.BasePrice)
                return enSaveResult.InvalidDiscount;

            this.TotalPrice = this.BasePrice - this.Discount;

            if (this.TotalPrice > 0 && (this.PaymentInfo == null || this.PaymentInfo.Amount != this.TotalPrice))
                return enSaveResult.InvalidPayment;

            enSaveResult result = enSaveResult.Error;

            try
            {
                TransactionOptions options = new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
                };
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
                {
                    result = _InsertMemberMembershipAndPayment();

                    if (result == enSaveResult.Success)
                        scope.Complete();
                }
            }
            catch (Exception)
            {
                result = enSaveResult.Error;
            }

            if (result != enSaveResult.Success)
            {
                this.MembershipID = -1;
                this.MemberID = -1;
            }

            return result;
        }

        private enSaveResult _InsertMemberMembershipAndPayment()
        {
            clsMember member = clsMember.FindByPersonID(this.PersonID);
            if (member == null)
            {
                member = new clsMember();
                member.PersonID = this.PersonID;
                if (!member.Save())
                    return enSaveResult.MemberSaveFailed;
            }
            this.MemberID = member.MemberID;

            this.MembershipID = clsMembershipsData.AddNewMembership(this.StartDate, this.ExpirationDate,
                this.BasePrice, this.Discount, this.TotalPrice, this.IsCancelled, this.CancellationDate,
                this.MembershipPlanID, this.MemberID, this.CreatedByUserID);

            if (this.MembershipID == -1)
                return enSaveResult.MembershipSaveFailed;

            if (this.TotalPrice > 0)
            {
                this.PaymentInfo.MembershipID = this.MembershipID;
                this.PaymentInfo.PaymentDate = DateTime.Now;
                this.PaymentInfo.CreatedByUserID = this.CreatedByUserID;

                if (!this.PaymentInfo.Save())
                    return enSaveResult.PaymentSaveFailed;
            }

            return enSaveResult.Success;
        }

        private bool _UpdateMembership()
        {
            return clsMembershipsData.UpdateMembership(this.MembershipID, this.StartDate,
                this.ExpirationDate, this.BasePrice, this.Discount, this.TotalPrice, this.IsCancelled,
                this.CancellationDate, this.MembershipPlanID);
        }

        public enSaveResult Save()
        {
            if (!this.IsCancelled)
                this.CancellationDate = DateTime.MinValue;
            else if (this.CancellationDate == DateTime.MinValue)
                this.CancellationDate = DateTime.Now;

            switch (Mode)
            {
                case enMode.AddNew:
                    enSaveResult result = _AddNewMembership();
                    if (result == enSaveResult.Success)
                        Mode = enMode.Update;
                    return result;
                    
                case enMode.Update:
                    return _UpdateMembership() ? enSaveResult.Success : enSaveResult.Error;
            }
            return enSaveResult.Error;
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

        public enCancelResult Cancel()
        {
            if(Mode != enMode.Update)
                return enCancelResult.Error;

            if(this.IsCancelled)
                return enCancelResult.AlreadyCancelled;

            if (this.ExpirationDate.Date < DateTime.Today)
                return enCancelResult.Expired;

            DateTime previousCancellationDate = this.CancellationDate;

            this.IsCancelled = true;
            this.CancellationDate = DateTime.Now;

            if (!_UpdateMembership())
            {
                this.IsCancelled = false;
                this.CancellationDate = previousCancellationDate;
                return enCancelResult.Error;
            }

            return enCancelResult.Success;
        }

        public enActivateResult Activate()
        {
            if (Mode != enMode.Update)
                return enActivateResult.Error;

            if (this.ExpirationDate.Date < DateTime.Today)
                return enActivateResult.Expired;

            if (!this.IsCancelled)
                return enActivateResult.AlreadyActive;

            if (IsActiveMembershipExistsForPersonID(this.PersonID))
                return enActivateResult.ActiveMembershipExists;

            DateTime previousCancellationDate = this.CancellationDate;

            this.IsCancelled = false;
            this.CancellationDate = DateTime.MinValue;

            if (!_UpdateMembership())
            {
                this.IsCancelled = true;
                this.CancellationDate = previousCancellationDate;
                return enActivateResult.Error;
            }

            return enActivateResult.Success;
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
