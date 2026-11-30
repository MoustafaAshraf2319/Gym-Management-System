using GymDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymBusinessLayer
{
    public class clsPayment
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }

        public int PaymentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }
        public int MembershipID { get; set; }

        public int CreatedByUserID { get; set; }

        public clsPayment()
        {
            this.PaymentID = -1;
            this.PaymentDate = DateTime.Now;
            this.Amount = 0m;
            this.Method = "";
            this.MembershipID = -1;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsPayment(int paymentID, DateTime paymentDate, decimal amount,
            string method, int membershipID, int CreatedByUserID)
        {
            this.PaymentID = paymentID;
            this.PaymentDate = paymentDate;
            this.Amount = amount;
            this.Method = method;
            this.MembershipID = membershipID;
            this.CreatedByUserID = CreatedByUserID;

            Mode = enMode.Update;
        }

        private bool _AddNewPayment()
        {
            this.PaymentID = clsPaymentData.AddNewPayment(this.PaymentDate, this.Amount,
                this.Method, this.MembershipID, this.CreatedByUserID);

            return (this.PaymentID != -1);
        }

        private bool _UpdatePayment()
        {
            return clsPaymentData.UpdatePayment(this.PaymentID, this.PaymentDate, this.Amount,
                this.Method, this.MembershipID, this.CreatedByUserID);
        }

        public static clsPayment Find(int paymentID)
        {
            DateTime paymentDate = DateTime.MinValue;
            decimal amount = 0m;
            string method = "";
            int membershipID = -1, CreatedByUserID = -1;

            bool isFound = clsPaymentData.GetPaymentInfoByID(paymentID, ref paymentDate, ref amount,
                ref method, ref membershipID, ref CreatedByUserID);

            if (isFound)
            {
                return new clsPayment(paymentID, paymentDate, amount, method, membershipID, CreatedByUserID);
            }

            return null;
        }

        public static clsPayment FindByMembershipID(int membershipID)
        {
            DateTime paymentDate = DateTime.MinValue;
            decimal amount = 0m;
            string method = "";
            int paymentID = -1, CreatedByUserID = -1;

            bool isFound = clsPaymentData.GetPaymentInfoByMembershipID(membershipID, ref paymentID, 
                ref paymentDate, ref amount, ref method, ref CreatedByUserID);

            if (isFound)
            {
                return new clsPayment(paymentID, paymentDate, amount, method, membershipID, CreatedByUserID);
            }

            return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPayment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdatePayment();

                default:
                    return false;
            }
        }

        public static DataTable GetAllPayments()
        {
            return clsPaymentData.GetAllPayments();
        }

        public static bool IsPaymentExistsByMembershipID(int membershipID)
        {
            return clsPaymentData.IsPaymentExistsByMembershipID(membershipID);
        }

        public static bool DeletePayment(int paymentID)
        {
            return clsPaymentData.DeletePayment(paymentID);
        }

    }
}
