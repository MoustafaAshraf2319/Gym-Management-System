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

        private void _SetColumn(string name, string header, int width)
        {
            dgvMemberships.Columns[name].HeaderText = header;
            dgvMemberships.Columns[name].Width = width;
        }

        private void _ConfigureColumns()
        {
            if (dgvMemberships.Columns.Count == 0)
                return;
            _SetColumn("MembershipID", "Membership ID", 150);
            _SetColumn("MemberID", "Member ID", 120);
            _SetColumn("FullName", "Full Name", 200);
            _SetColumn("MembershipPlan", "Membership Plan", 160);
            _SetColumn("StartDate", "Start Date", 120);
            _SetColumn("EndDate", "Expiration Date", 160);
            _SetColumn("Status", "Status", 120);
            _SetColumn("CreatedByUserID", "Created By User ID", 170);
        }

        private void _RefreshData()
        {
            _dtAllMemberships = clsMembership.GetAllMemberships();
            dgvMemberships.DataSource = _dtAllMemberships;
            _ConfigureColumns();
        }

        private void frmListMemberships_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _RefreshData();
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
            _RefreshData();
        }

        private void showMembershipDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowMembershipDetails frm = new frmShowMembershipDetails((int)dgvMemberships.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshData();
        }

        private void addNewMembershipToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateMembership addMembership = new frmAddUpdateMembership();
            addMembership.ShowDialog();
            _RefreshData();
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

            clsMembership Membership = clsMembership.Find(MembershipID);

            if (Membership == null)
            {
                MessageBox.Show("Membership not found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            switch(Membership.Cancel())
            {
                case clsMembership.enCancelResult.Success:
                    MessageBox.Show("Membership cancelled successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshData();
                    break;
                case clsMembership.enCancelResult.AlreadyCancelled:
                    MessageBox.Show("This membership is already cancelled", "Already Cancelled",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enCancelResult.Expired:
                    MessageBox.Show("Expired memberships can't be cancelled", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                default:
                    MessageBox.Show("Failed to cancel this membership", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void activateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to activate this membership ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int MembershipID = (int)dgvMemberships.CurrentRow.Cells[0].Value;

            clsMembership Membership = clsMembership.Find(MembershipID);

            if (Membership == null)
            {
                MessageBox.Show("Membership not found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            switch (Membership.Activate())
            {
                case clsMembership.enActivateResult.Success:
                    MessageBox.Show("Membership activated successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshData();
                    break;
                case clsMembership.enActivateResult.AlreadyActive:
                    MessageBox.Show("This membership is already active", "Already Active",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enActivateResult.Expired:
                    MessageBox.Show("Expired memberships can't be activated", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case clsMembership.enActivateResult.ActiveMembershipExists:
                    MessageBox.Show("This person already has another active membership", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                default:
                    MessageBox.Show("Failed to activate the membership", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Membership ID" || cbFilterBy.Text == "Member ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cmsMemberships_Opening(object sender, CancelEventArgs e)
        {
            DataGridViewRow row = dgvMemberships.CurrentRow;
            if (row == null)
            {
                e.Cancel = true;
                return;
            }

            string status = row.Cells["Status"].Value?.ToString();

            cancelToolStripMenuItem.Enabled = (status == "Active");
            activateToolStripMenuItem.Enabled = (status == "Cancelled");
        }

        private void dgvMemberships_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                dgvMemberships.CurrentCell = dgvMemberships[e.ColumnIndex, e.RowIndex];
        }
    }
}
