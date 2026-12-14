using Gym_Management_System.Attendance;
using Gym_Management_System.Login;
using Gym_Management_System.Members;
using Gym_Management_System.Memberships;
using Gym_Management_System.Payments;
using Gym_Management_System.Users;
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

namespace Gym_Management_System
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private void _RefreshMainForm()
        {
            lblTotalMembers.Text = clsMember.GetTotalMembersCount().ToString();
            lblActiveMemberships.Text = clsMembership.GetTotalActiveMembershipsCount().ToString();
            lblExpiredMemberships.Text = clsMembership.GetTotalExpiredMembershipsCount().ToString();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _RefreshMainForm();           
        }

        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListMembers listMembers = new frmListMembers();
            listMembers.ShowDialog();
            _RefreshMainForm();
        }

        private void membershipsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListMemberships listMemberships = new frmListMemberships();
            listMemberships.ShowDialog();
            _RefreshMainForm();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers listUsers = new frmListUsers();
            listUsers.ShowDialog();
            _RefreshMainForm();
        }

        private void paymentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPayments frm = new frmListPayments();
            frm.ShowDialog();
        }

        private void attendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListAttendance frm = new frmListAttendance();    
            frm.ShowDialog();
        }
    }
}
