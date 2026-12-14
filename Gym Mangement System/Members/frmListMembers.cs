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

namespace Gym_Management_System.Members
{
    public partial class frmListMembers : Form
    {
        private static DataTable _dtAllMembers;
        public frmListMembers()
        {
            InitializeComponent();
        }

        private void frmListMembers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllMembers = clsMember.GetAllMembers(); 
            dgvMembers.DataSource = _dtAllMembers;
            lblRecordsCount.Text = dgvMembers.Rows.Count.ToString();
            if (dgvMembers.Rows.Count > 0)
            {
                dgvMembers.Columns[0].HeaderText = "Member ID";
                dgvMembers.Columns[0].Width = 80;

                dgvMembers.Columns[1].HeaderText = "Person ID";
                dgvMembers.Columns[1].Width = 80;

                dgvMembers.Columns[2].HeaderText = "Full Name";
                dgvMembers.Columns[2].Width = 250;

                dgvMembers.Columns[3].HeaderText = "Date Of Birth";
                dgvMembers.Columns[3].Width = 150;

                dgvMembers.Columns[4].HeaderText = "Gender";
                dgvMembers.Columns[4].Width = 150;

                dgvMembers.Columns[5].HeaderText = "Phone";
                dgvMembers.Columns[5].Width = 150;

                dgvMembers.Columns[6].HeaderText = "Address";
                dgvMembers.Columns[6].Width = 150;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");
            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "Member ID":
                    FilterColumn = "MemberID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;             
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllMembers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvMembers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "PersonID" || FilterColumn == "MemberID")
                _dtAllMembers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllMembers.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvMembers.Rows.Count.ToString();
        }

        private void deleteMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete person with ID [" + dgvMembers.CurrentRow.Cells[1].Value + "]", "Confirm", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsPerson.DeletePerson((int)dgvMembers.CurrentRow.Cells[1].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Person was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson updateMember = new frmAddUpdatePerson((int)dgvMembers.CurrentRow.Cells[1].Value);
            updateMember.ShowDialog();
            frmListMembers_Load(null, null);
        }

        private void showMemberInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonInfo frm = new frmPersonInfo((int)dgvMembers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmListMembers_Load(null, null);
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "Member ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
