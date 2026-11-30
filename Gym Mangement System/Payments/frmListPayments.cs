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

namespace Gym_Management_System.Payments
{
    public partial class frmListPayments : Form
    {
        private DataTable _dtAllPayments;
        public frmListPayments()
        {
            InitializeComponent();
        }

        private void frmListPayments_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllPayments = clsPayment.GetAllPayments();
            dgvPayments.DataSource = _dtAllPayments;
            lblRecordsCount.Text = dgvPayments.Rows.Count.ToString();
            if (dgvPayments.Rows.Count > 0)
            {
                dgvPayments.Columns[0].HeaderText = "Payment ID";
                dgvPayments.Columns[0].Width = 120;

                dgvPayments.Columns[1].HeaderText = "Payment Date";
                dgvPayments.Columns[1].Width = 180;

                dgvPayments.Columns[2].HeaderText = "Amount";
                dgvPayments.Columns[2].Width = 140;

                dgvPayments.Columns[3].HeaderText = "Method";
                dgvPayments.Columns[3].Width = 140;

                dgvPayments.Columns[4].HeaderText = "Membership ID";
                dgvPayments.Columns[4].Width = 120;

                dgvPayments.Columns[5].HeaderText = "Created By User ID";
                dgvPayments.Columns[5].Width = 200;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Payment ID":
                    FilterColumn = "PaymentID";
                    break;
                case "Amount":
                    FilterColumn = "Amount";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllPayments.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllPayments.Rows.Count.ToString();
                return;
            }
            if (FilterColumn == "PaymentID" || FilterColumn == "Amount")
                _dtAllPayments.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtAllPayments.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvPayments.Rows.Count.ToString();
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

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Payment ID" || cbFilterBy.Text == "Amount")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void showPaymentInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow == null || dgvPayments.CurrentRow.Cells["PaymentID"].Value == null)
                return;
            frmShowPaymentInfo frm = new frmShowPaymentInfo((int)dgvPayments.CurrentRow.Cells["PaymentID"].Value);
            frm.ShowDialog();
            frmListPayments_Load(null, null);
        }
    }
}
