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
    public partial class frmShowMembershipDetails : Form
    {
        int _MembershipID = -1;
        clsMembership _Membership;
        public frmShowMembershipDetails(int MembershipID)
        {
            InitializeComponent();
            _MembershipID = MembershipID;
        }

        private void _LoadData()
        {
            _Membership = clsMembership.Find(_MembershipID);
            if (_Membership == null)
            {
                MessageBox.Show("Membership with ID = " + _MembershipID + "is not found ", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ctrlPersonCard1.LoadData(_Membership.MemberInfo.PersonInfo.PersonID);
            lblMembershipID.Text = _MembershipID.ToString();
            lblMemberID.Text = _Membership.MemberID.ToString();
            lblPlanID.Text = _Membership.MembershipPlanID.ToString();
            lblPlanName.Text = _Membership.PlanInfo.Name;
            lblStartDate.Text = _Membership.StartDate.ToShortDateString();
            lblExpirationDate.Text = _Membership.ExpirationDate.ToShortDateString();
            lblStatus.Text = _Membership.IsCancelled ? "Cancelled" :
                (_Membership.ExpirationDate < DateTime.Now ? "Expired" : "Active");
            lblCreatedBy.Text = _Membership.CreatedByUserID.ToString();
        }

        private void frmShowMembershipDetails_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void lleditMembership_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdateMembership frm = new frmAddUpdateMembership(_MembershipID);
            frm.ShowDialog();
            frmShowMembershipDetails_Load(null, null);
        }
    }
}
