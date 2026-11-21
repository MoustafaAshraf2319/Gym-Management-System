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

namespace Gym_Mangement_System.Memberships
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
                dgvMemberships.Columns[0].Width = 120;

                dgvMemberships.Columns[1].HeaderText = "Member ID";
                dgvMemberships.Columns[1].Width = 120;

                dgvMemberships.Columns[2].HeaderText = "Full Name";
                dgvMemberships.Columns[2].Width = 300;

                dgvMemberships.Columns[3].HeaderText = "Start Date";
                dgvMemberships.Columns[3].Width = 120;

                dgvMemberships.Columns[4].HeaderText = "Expiration Date";
                dgvMemberships.Columns[4].Width = 160;

                dgvMemberships.Columns[5].HeaderText = "Membership Plan";
                dgvMemberships.Columns[5].Width = 160;

                dgvMemberships.Columns[6].HeaderText = "Is Cancelled";
                dgvMemberships.Columns[6].Width = 120;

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
    }
}
