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
    public partial class frmListMemberships : Form
    {
        private static DataTable _dtAllMemberships;
        public frmListMemberships()
        {
            InitializeComponent();
        }

        private void frmListMemberships_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllMemberships = clsMembership.GetAllMemberships();
            dgvMemberships.DataSource = _dtAllMemberships;
            lblRecordsCount.Text = dgvMemberships.Rows.Count.ToString();
            if (dgvMemberships.Rows.Count > 0)
            {
                dgvMemberships.Columns[0].HeaderText = "Membership ID";
                dgvMemberships.Columns[0].Width = 150;

                dgvMemberships.Columns[1].HeaderText = "Member ID";
                dgvMemberships.Columns[1].Width = 120;

                dgvMemberships.Columns[2].HeaderText = "Full Name";
                dgvMemberships.Columns[2].Width = 200;

                dgvMemberships.Columns[3].HeaderText = "Membership Plan";
                dgvMemberships.Columns[3].Width = 160;

                dgvMemberships.Columns[4].HeaderText = "Start Date";
                dgvMemberships.Columns[4].Width = 120;

                dgvMemberships.Columns[5].HeaderText = "Expiration Date";
                dgvMemberships.Columns[5].Width = 160;               

                dgvMemberships.Columns[6].HeaderText = "Status";
                dgvMemberships.Columns[6].Width = 120;

                dgvMemberships.Columns[7].HeaderText = "Created By User ID";
                dgvMemberships.Columns[7].Width = 170;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");
            if(txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch(cbFilterBy.Text)
            {
                case "Member ID":
                    FilterColumn = "MemberID";
                    break;
                case "Membership ID":
                    FilterColumn = "MembershipID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Membership Plan":
                    FilterColumn = "MembershipPlan";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if(txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllMemberships.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvMemberships.Rows.Count.ToString();
                return;
            }
            if (FilterColumn == "MemberID" || FilterColumn == "MembershipID")
                _dtAllMemberships.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllMemberships.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvMemberships.Rows.Count.ToString();
        }

        private void btnAddNewMembership_Click(object sender, EventArgs e)
        {
            frmAddUpdateMembership addMembership = new frmAddUpdateMembership();
            addMembership.ShowDialog();
            frmListMemberships_Load(null,null);
        }

        private void showMembershipDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowMembershipDetails frm = new frmShowMembershipDetails((int)dgvMemberships.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListMemberships_Load(null, null);
        }

        private void addNewMembershipToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateMembership addMembership = new frmAddUpdateMembership();
            addMembership.ShowDialog();
            frmListMemberships_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateMembership addMembership = new frmAddUpdateMembership((int)dgvMemberships.CurrentRow.Cells[0].Value);
            addMembership.ShowDialog();
            frmListMemberships_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this membership", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;
            clsMembership Membership = clsMembership.Find((int)dgvMemberships.CurrentRow.Cells[0].Value);
            if (Membership != null)
            {
                if (Membership.Delete())
                {
                    MessageBox.Show("Membership Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListMemberships_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not delete application, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Could not find this membership", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to Cancel this membership ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int MembershipID = (int)dgvMemberships.CurrentRow.Cells[0].Value;

            clsMembership _Membership = clsMembership.Find(MembershipID);

            if (_Membership != null)
            {
                if (_Membership.Cancel())
                {
                    MessageBox.Show("Membership Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListMemberships_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not cancel membership.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Failed to find this membership.", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Membership ID" || cbFilterBy.Text == "Member ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
