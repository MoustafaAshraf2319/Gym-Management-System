using GymBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System.Payments
{
    public partial class frmShowPaymentInfo : Form
    {
        private int _PaymentID = -1;
        private clsPayment _Payment;
        public frmShowPaymentInfo(int PaymentID)
        {
            InitializeComponent();
            _PaymentID = PaymentID;
        }

        private void _LoadPaymentInfo()
        {
            lblPaymentID.Text = _PaymentID.ToString();
            lblDate.Text = _Payment.PaymentDate.ToShortDateString();
            lblAmount.Text = _Payment.Amount.ToString();
            lblMethod.Text = _Payment.Method.ToString();
            lblMembershipID.Text = _Payment.MembershipID.ToString();
            lblCreatedByUserID.Text = _Payment.CreatedByUserID.ToString();
        }

        private void frmShowPaymentInfo_Load(object sender, EventArgs e)
        {
            _Payment = clsPayment.Find(_PaymentID);
            if (_Payment == null)
            {
                MessageBox.Show("Cannot find payment","Fail",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            _LoadPaymentInfo();
        }
    }
}
