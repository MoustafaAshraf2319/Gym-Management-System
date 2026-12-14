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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Gym_Management_System.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtPassword.Focus();
            string Username = "";
            if (clsGlobal.GetStoredCredential(ref Username))
            {
                txtUserName.Text = Username;
                chkRememberMe.Checked = true;
            }
            else
                chkRememberMe.Checked = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            clsUser User = clsUser.FindByUsername(userName);
            if (User != null && User.IsPasswordCorrect(password))
            {
                if (!User.IsActive)
                {
                    txtPassword.Text = "";
                    MessageBox.Show("This account is deactivated. Contact the administrator.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (chkRememberMe.Checked)
                    clsGlobal.RememberUsername(userName);
                else
                    clsGlobal.RememberUsername("");

                txtPassword.Text = "";

                clsGlobal.CurrentUser = User;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();
                clsGlobal.CurrentUser = null;
                this.Show();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }
    }
}
