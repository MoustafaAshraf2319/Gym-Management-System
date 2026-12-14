using GymBusinessLayer;
using System;
using System.Windows.Forms;

namespace Gym_Management_System.Members
{
    public partial class ctrlMemberInfo : UserControl
    {
        private clsMember _Member;
        private int _MemberID = -1;
        public ctrlMemberInfo()
        {
            InitializeComponent();
        }

        public event EventHandler<int> OnMemberSelected;

        protected virtual void RaiseOnMemberSelected(int memberID)
        {
            OnMemberSelected?.Invoke(this, memberID);
        }

        public int MemberID { get { return _MemberID; } }

        private void _LoadData()
        {
            _MemberID = _Member.MemberID;
            ctrlPersonCard1.LoadData(_Member.PersonID);
            RaiseOnMemberSelected(_MemberID);
        }

        private void FindNow()
        {   
            _LoadData();            
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtFilterValue.Text, out int memberID))
                return;

            _Member = clsMember.FindByMemberID(memberID);
            if(_Member == null)
            {
                MessageBox.Show("Couldn't Found Member", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FindNow();
        }

        private void ctrlMemberInfo_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }
    }
}
