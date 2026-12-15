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

        private clsMembershipPlan _SelectedPlan;
        private clsMembership _Membership;

        public frmAddUpdateMembership()
        {
            InitializeComponent();
        }

        private void _FillPlansInComboBox()
        {
            cbPlans.Items.Clear();
            DataTable _dtAllPlans = clsMembershipPlan.GetAllActiveMembershipPlans();
            foreach(DataRow row in _dtAllPlans.Rows)
            {
                cbPlans.Items.Add(row["Name"]);
            }
        }

        private void _ResetDefaultValues()
        {
            _FillPlansInComboBox();            
            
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
            cbPaymentMethods.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Now;
            _UpdateTotalLabel();
            txtAmount.Text = lblTotal.Text;
            txtAmount.ReadOnly = true;
        }

        private void frmAddUpdateMembership_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private bool _HandleActiveMembership()
        {
            bool HasActiveMembership = clsMembership.IsActiveMembershipExistsForPersonID
                (ctrlPersonCardWithFilter1.PersonID);

            if (HasActiveMembership)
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
            if (!decimal.TryParse(txtDiscount.Text, out decimal discount))
                discount = 0;

            _Membership.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _Membership.MembershipPlanID = _SelectedPlan.MembershipPlanID;
            _Membership.IsCancelled = false;
            _Membership.Discount = discount;
            _Membership.StartDate = dtpStartDate.Value.Date;
        }

        private decimal _CalculateTotalPrice()
        {
            if (_SelectedPlan == null)
                return 0m;

            if (!decimal.TryParse(txtDiscount.Text.Trim(), out decimal discount) ||
                discount < 0 || discount > _SelectedPlan.Price)
                discount = 0m;

            return _SelectedPlan.Price - discount;
        }

        private void _HandlePaymentInfo()
        {
            _Membership.PaymentInfo.Amount = _CalculateTotalPrice();
            _Membership.PaymentInfo.Method = cbPaymentMethods.Text;
            _Membership.PaymentInfo.CreatedByUserID = clsGlobal.CurrentUser.UserID;
        }       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
                return;            

            if (_SelectedPlan == null)
            {
                MessageBox.Show("Please select a valid plan.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _HandleMembershipInfo();
            _HandlePaymentInfo();
            _Membership.CreatedByUserID = clsGlobal.CurrentUser.UserID;


            clsMembership.enSaveResult result = _Membership.Save();

            if (result != clsMembership.enSaveResult.Success)
            {
                _ShowSaveError(result);
                return;
            }

            lblMembershipID.Text = _Membership.MembershipID.ToString();
            MessageBox.Show("Membership saved successfully", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnSave.Enabled = false;
            tpMembershipInfo.Enabled = false;
            tpPayment.Enabled = false;
            tpPersonInfo.Enabled = false;
        }

        private void _ShowSaveError(clsMembership.enSaveResult result)
        {
            switch (result)
            {
                case clsMembership.enSaveResult.InvalidPerson:
                    MessageBox.Show("Please select a person first.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enSaveResult.ActiveMembershipExists:
                    MessageBox.Show("This person already has an active membership.", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enSaveResult.PlanNotAvailable:
                    MessageBox.Show("The selected plan is not available.", "Invalid Plan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enSaveResult.InvalidDiscount:
                    MessageBox.Show("Discount must be between 0 and the base price.", "Invalid Discount",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enSaveResult.InvalidPayment:
                    MessageBox.Show("The payment amount doesn't match the membership total.", "Invalid Payment",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                default:
                    MessageBox.Show("Failed to save the membership. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void _UpdateTotalLabel()
        {
            if (_SelectedPlan == null)
                return;

            decimal discount;
            if (!decimal.TryParse(txtDiscount.Text.Trim(), out discount) ||
                discount < 0 || discount > _SelectedPlan.Price)
                discount = 0;

            lblTotal.Text = _CalculateTotalPrice().ToString();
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
