using GymBusinessLayer;
using System;
using System.Windows.Forms;

namespace Gym_Management_System.Attendance
{
    public partial class frmCheck_In : Form
    {
        private int _MemberID = -1;
        public frmCheck_In()
        {
            InitializeComponent();
        }

        private void _ResetMembershipLabels()
        {
            _MemberID = -1;
            lblMembershipID.Text = "[????]";
            lblStatus.Text = "[????]";
            btnCheckIn.Enabled = false;
        }

        private void _LoadMembershipData(int memberID)
        {
            if (memberID <= 0)
            {
                _ResetMembershipLabels();
                return;
            }

            int activeMembershipID = clsMembership.GetActiveMembershipIDByMemberID(memberID);
            if (activeMembershipID == -1)
            {
                _ResetMembershipLabels();
                lblStatus.Text = "No Active Membership";
                btnCheckIn.Enabled = false;
                return;
            }

            clsMembership membership = clsMembership.Find(activeMembershipID);
            if (membership == null)
            {
                _ResetMembershipLabels();
                lblStatus.Text = "Not Found";
                btnCheckIn.Enabled = false;
                return;
            }

            lblMembershipID.Text = membership.MembershipID.ToString();
            lblStatus.Text = "Active";
            btnCheckIn.Enabled = true;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            clsAttendance.enCheckInResult status = clsAttendance.CheckIn(_MemberID, clsGlobal.CurrentUser.UserID);        
            switch(status)
            {
                case clsAttendance.enCheckInResult.Success:
                    MessageBox.Show("Checked in successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnCheckIn.Enabled = false;
                    break;
                case clsAttendance.enCheckInResult.MemberNotFound:
                    MessageBox.Show("Member not found", "No Member Selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case clsAttendance.enCheckInResult.NoActiveMembership:
                    MessageBox.Show("Member doesn't have an active membership", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                case clsAttendance.enCheckInResult.AlreadyCheckedInToday:
                    MessageBox.Show("Member Already Checked in today", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;             
                default:
                    MessageBox.Show("Unexpected error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void ctrlMemberInfo1_OnMemberSelected(object sender, int memberID)
        {
            _MemberID = memberID;
            _LoadMembershipData(memberID);
        }
    }
}
