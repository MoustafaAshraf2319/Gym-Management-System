using GymBusinessLayer;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public class clsGlobal
    {
        public static clsUser CurrentUser;
        private const string RegistryKeyPath = @"HKEY_CURRENT_USER\Software\GymManagementSystem";
        public static bool RememberUsername(string Username)
        {
            try
            {
                if (string.IsNullOrEmpty(Username))
                {
                    Registry.SetValue(RegistryKeyPath, "Username", "");
                    return true;
                }

                Registry.SetValue(RegistryKeyPath, "Username", Username);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public static bool GetStoredCredential(ref string Username)
        {
            try
            {
                object storedUsername = Registry.GetValue(RegistryKeyPath, "Username", null);

                if (storedUsername == null || string.IsNullOrEmpty(storedUsername.ToString()))
                    return false;

                Username = storedUsername.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}
