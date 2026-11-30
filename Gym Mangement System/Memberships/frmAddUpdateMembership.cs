using Gym_Management_System.Payments;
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

namespace Gym_Management_System.Memberships
{
    public partial class frmAddUpdateMembership : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        private clsMembershipPlan _SelectedPlan;
        private clsMembership _Membership;

        private int _MembershipID = -1;
        public frmAddUpdateMembership()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateMembership(int MembershipID)
        {
            InitializeComponent();
            _MembershipID = MembershipID;
            _Mode = enMode.Update;
        }

        private void _FillPlansInComboBox()
        {
            DataTable _dtAllPlans = clsMembershipPlan.GetAllActiveMembershipPlans();
            foreach(DataRow row in _dtAllPlans.Rows)
            {
                cbPlans.Items.Add(row["Name"]);
            }
        }

        private void _ResetDefaultValues()
        {
            _FillPlansInComboBox();            
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Membership";
                this.Text = lblTitle.Text;
                _Membership = new clsMembership();
                _Membership.PaymentInfo = new clsPayment();
                ctrlPersonCardWithFilter1.FilterFocus();
                txtDiscount.Text = "0";
                tpMembershipInfo.Enabled = false;
                tpPayment.Enabled = false;

                if(cbPlans.Items.Count > 0) 
                    cbPlans.SelectedIndex = 0;

                _SelectedPlan = clsMembershipPlan.Find(cbPlans.Text);
                chkIsActive.Checked = true;
                cbPaymentMethods.SelectedIndex = 0;
                dtpStartDate.Value = DateTime.Now;
                _UpdateTotalLabel();
                txtAmount.Text = lblTotal.Text;
                txtAmount.ReadOnly = true;
                chkIsActive.Enabled = false;
            }
            else
            {
                lblTitle.Text = "Update Membership";
                this.Text = lblTitle.Text;
                btnSave.Enabled = true;
                txtAmount.Enabled = false;
                cbPaymentMethods.Enabled = false;
                cbPlans.Enabled = false;
                txtDiscount.ReadOnly = true;
                dtpStartDate.Enabled = false;
            }
        }

        private void _LoadData()
        {
            
            _Membership = clsMembership.Find(_MembershipID);
            
            if (_Membership == null)
            {
                MessageBox.Show("No Membership with ID = " + _MembershipID, " Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            ctrlPersonCardWithFilter1.LoadData(_Membership.MemberInfo.PersonID);

            _SelectedPlan = _Membership.PlanInfo;
            string planName = _Membership.PlanInfo.Name;
            if (cbPlans.FindStringExact(planName) == -1)
                cbPlans.Items.Add(planName);            // Inactive Plan
            cbPlans.SelectedIndex = cbPlans.FindStringExact(planName);

            lblPlanID.Text = _Membership.MembershipPlanID.ToString();
            lblPlanName.Text = _Membership.PlanInfo.Name;
            lblIsActive.Text = _Membership.PlanInfo.IsActive ? "Yes" : "No";
            lblPrice.Text = _Membership.BasePrice.ToString();
            lblDescription.Text = _Membership.PlanInfo.Description;
            lblMembershipID.Text = _Membership.MembershipID.ToString();
            lblMemberID.Text = _Membership.MemberID.ToString();
            dtpStartDate.Value = _Membership.StartDate;
            lblExpirationDate.Text = _Membership.ExpirationDate.ToShortDateString();
            txtDiscount.Text = _Membership.Discount.ToString();
            chkIsActive.Checked = !_Membership.IsCancelled;
            lblTotal.Text = _Membership.TotalPrice.ToString();
            txtDiscount.CausesValidation = false;
            // Condition if discount 100% there is no payment 
            if (_Membership.PaymentInfo != null)
            {
                txtAmount.Text = _Membership.PaymentInfo.Amount.ToString();
                cbPaymentMethods.SelectedItem = _Membership.PaymentInfo.Method;
            }
            else
                txtAmount.Text = "0";
        }

        private void frmAddUpdateMembership_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (_Mode == enMode.Update)
                _LoadData();
        }

        private bool _HandleActiveMembership()
        {
            bool HasActiveMembership = clsMembership.IsActiveMembershipExistsForPersonID
                (ctrlPersonCardWithFilter1.PersonID);

            if (HasActiveMembership && _Mode == enMode.AddNew)
            {
                MessageBox.Show("Person Already has an active membership, Please choose another person",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
                return false;
            }

            return true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
                return;
            }

            if (!_HandleActiveMembership())
                return;

            tpMembershipInfo.Enabled = true;
            tcMembership.SelectedTab = tcMembership.TabPages["tpMembershipInfo"];

            if (_Mode == enMode.AddNew)
                txtDiscount.Focus();

        }

        private void _UpdateExpirationLabel()
        {
            if (_SelectedPlan == null) return;
            lblExpirationDate.Text = dtpStartDate.Value.Date
                .AddMonths(_SelectedPlan.DurationInMonths).ToShortDateString();
        }

        private void _HandleMembershipInfo()
        {
            decimal discount = decimal.Parse(txtDiscount.Text);

            _Membership.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _Membership.PlanInfo = _SelectedPlan;
            _Membership.IsCancelled = !chkIsActive.Checked;
            _Membership.BasePrice = _SelectedPlan.Price;
            _Membership.Discount = discount;
            _Membership.TotalPrice = _SelectedPlan.Price - discount;
            _Membership.StartDate = dtpStartDate.Value.Date;
            _Membership.ExpirationDate = _Membership.StartDate.AddMonths(_SelectedPlan.DurationInMonths);
            _Membership.MembershipPlanID = _SelectedPlan.MembershipPlanID;
        }

        private void _HandlePaymentInfo()
        {
            _Membership.PaymentInfo.Amount = decimal.Parse(txtAmount.Text);
            _Membership.PaymentInfo.Method = cbPaymentMethods.Text;
            _Membership.PaymentInfo.CreatedByUserID = clsGlobal.CurrentUser.UserID;
        }       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
                return;            

            if (_Mode == enMode.AddNew)
            {
                if (_SelectedPlan == null)
                {
                    MessageBox.Show("Please select a valid plan.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _HandleMembershipInfo();
                _HandlePaymentInfo();
            }
            else
            {
                _Membership.IsCancelled = !chkIsActive.Checked;
            }
            _Membership.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (_Membership.Save())
            {
                lblMembershipID.Text = _Membership.MembershipID.ToString();
                _Mode = enMode.Update;
                MessageBox.Show("Membership saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                tpMembershipInfo.Enabled = false;
                tpPayment.Enabled = false;
                tpPersonInfo.Enabled = false;
            }
            else
                MessageBox.Show("Failed to save Membership", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);            
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void _UpdateTotalLabel()
        {
            if (_Mode == enMode.Update || _SelectedPlan == null)
                return;

            decimal discount;
            if (!decimal.TryParse(txtDiscount.Text.Trim(), out discount) ||
                discount < 0 || discount > _SelectedPlan.Price)
                discount = 0;

            lblTotal.Text = (_SelectedPlan.Price - discount).ToString();
            txtAmount.Text = lblTotal.Text;
        }

        private void cbPlans_SelectedIndexChanged(object sender, EventArgs e)
        {
            _SelectedPlan = clsMembershipPlan.Find(cbPlans.Text);
            if (_SelectedPlan == null)
            { 
                return;
            }

            lblPlanID.Text = _SelectedPlan.MembershipPlanID.ToString();
            lblPlanName.Text = _SelectedPlan.Name;
            lblIsActive.Text = _SelectedPlan.IsActive ? "Yes" : "No";
            lblPrice.Text = _SelectedPlan.Price.ToString();
            lblDescription.Text = _SelectedPlan.Description;
            
            _UpdateExpirationLabel();
            _UpdateTotalLabel();
        }

        private void txtDiscount_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDiscount, "This field is required!");
                return;
            }

            if (!decimal.TryParse(txtDiscount.Text.Trim(), out decimal discount) || discount < 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDiscount, "Please enter a valid non-negative number.");
                return;
            }

            if (_SelectedPlan != null && discount > _SelectedPlan.Price)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDiscount, "Discount cannot exceed the plan price.");
                return;
            }

            errorProvider1.SetError(txtDiscount, null);
            _UpdateTotalLabel();
        }

        private void btnNextPayment_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtAmount.Text = lblTotal.Text;
            tpPayment.Enabled = true;
            tcMembership.SelectedTab = tcMembership.TabPages["tpPayment"];
            btnSave.Enabled = true;
        }

        private void btnBackToMembership_Click(object sender, EventArgs e)
        {
            tcMembership.SelectedTab = tcMembership.TabPages["tpMembershipInfo"];
        }

        private void btnBackToPersonInfo_Click(object sender, EventArgs e)
        {
            tcMembership.SelectedTab = tcMembership.TabPages["tpPersonInfo"];
        }

        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {
            _UpdateExpirationLabel();
        }
    }
}
