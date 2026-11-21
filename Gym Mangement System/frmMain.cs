using Gym_Mangement_System.Members;
using Gym_Mangement_System.Memberships;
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

namespace Gym_Mangement_System
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void _RefreshMainForm()
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblTotalMembers.Text = clsMember.GetTotalMembersCount().ToString();
        }

        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListMembers listMembers = new frmListMembers();
            listMembers.ShowDialog();
        }

        private void membershipsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListMemberships listMemberships = new frmListMemberships();
            listMemberships.ShowDialog();
        }
    }
}
