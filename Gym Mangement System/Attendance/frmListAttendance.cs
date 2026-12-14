using GymBusinessLayer;
using System;
using System.Data;
using System.Globalization;

using System.Windows.Forms;

namespace Gym_Management_System.Attendance
{
    public partial class frmListAttendance : Form
    {
        private DataTable _dtAttendance; 
        public frmListAttendance()
        {
            InitializeComponent();
        }

        private void _SetColumn(string name, string header, int width)
        {
            dgvAttendance.Columns[name].HeaderText = header;
            dgvAttendance.Columns[name].Width = width;
        }

        private void _ConfigureColumns()
        {
            if (dgvAttendance.Columns.Count == 0)
                return;

            dgvAttendance.Columns["CheckInTime"].DefaultCellStyle.Format = @"hh\:mm";

            _SetColumn("AttendanceID", "Attendance ID", 130);
            _SetColumn("MemberID", "Member ID", 120);
            _SetColumn("FullName", "Full Name", 250);
            _SetColumn("MembershipID", "Membership ID", 150);
            _SetColumn("CheckInTime", "Check-In Time", 150);
            _SetColumn("CheckInDate", "Check-In Date", 150);
            _SetColumn("CreatedByUserID", "Created By User ID", 150);
        }

        private void _RefreshData()
        {
            _dtAttendance = clsAttendance.GetAllAttendance();
            dgvAttendance.DataSource = _dtAttendance;
            _ConfigureColumns();
            _ApplyFilter();
        }

        private void frmListAttendance_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 1;
            _RefreshData();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isDayFilter = (cbFilterBy.Text == "Day");

            txtFilterValue.Visible = !isDayFilter;
            dtpDay.Visible = isDayFilter;

            if (!isDayFilter)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _ApplyFilter();
        }

        private void _ApplyFilter()
        {
            if (_dtAttendance == null)
                return;

            if (cbFilterBy.Text == "Day")
            {
                string selectedDate = dtpDay.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                _dtAttendance.DefaultView.RowFilter = string.Format("[CheckInDate] = #{0}#", selectedDate);
            }
            else if (cbFilterBy.Text == "Member ID")
            {
                string filterValue = txtFilterValue.Text.Trim();
                if (string.IsNullOrEmpty(filterValue))
                    _dtAttendance.DefaultView.RowFilter = "";
                else if (int.TryParse(filterValue, out int memberId))
                    _dtAttendance.DefaultView.RowFilter = string.Format("[MemberID] = {0}", memberId);
                else
                    _dtAttendance.DefaultView.RowFilter = "1 = 0";
            }
            else
            {
                _dtAttendance.DefaultView.RowFilter = "";
            }

            lblRecordsCount.Text = _dtAttendance.DefaultView.Count.ToString();
        }

        private void dtpDay_ValueChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Day")
                _ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text != "Day")
                _ApplyFilter();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Member ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnAddAttendance_Click(object sender, EventArgs e)
        {
            frmCheck_In frm = new frmCheck_In();
            frm.ShowDialog();
            _RefreshData();
        }
    }
}
