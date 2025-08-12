using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreManagementSystem_Thuận.BUS;
using BCrypt.Net;

namespace StoreManagementSystem // Changed from StoreManagementSystem_Thuận
{
    public partial class frmLogin : Form
    {
        private readonly EmployeeBUS _employeeBUS = new EmployeeBUS();

        public frmLogin()
        {
            InitializeComponent();
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            // --- Developer Tool: Password Hash Generator ---

            // To use this:
            // 1. Uncomment the lines below.
            // 2. Run the application.
            // 3. Copy the hash string from the popup.
            // 4. Paste the hash into the 'PasswordHash' column in your Employees table.
            // 5. Comment out or delete these lines again before deploying.

            /*
            // THE PASSWORD YOU WANT TO USE
            string myPassword = "123";

            // GENERATE A HASH FROM THAT PASSWORD
            string correctHash = BCrypt.Net.BCrypt.HashPassword(myPassword);

            // DISPLAY THE HASH SO YOU CAN COPY IT
            MessageBox.Show(correctHash, "Copy This Hash String for Database");
            */
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Get username and password from textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 2. Validate the input
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your username.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus(); // Set focus back to the username field
                return; // Stop execution
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your password.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // 3. Call the Login method from the Business Logic Layer (BUS)
            bool loginResult = _employeeBUS.Login(username, password);

            // 4. Handle the result
            if (loginResult)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the main form and hide the login form
                frmMain mainForm = new frmMain();
                mainForm.Show();
                this.Hide(); // Hide the current form instead of closing it
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear(); // Clear the password field for security
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Confirm with the user before exiting the application
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Close the entire application
            }
        }

        /// <summary>
        /// IMPORTANT NOTE: This event contains code to generate a BCrypt password hash.
        /// This is a developer tool and should be REMOVED or COMMENTED OUT in the final application.
        /// Leaving this active will show a popup every time the login form loads.
        /// </summary>
        
    }
}
