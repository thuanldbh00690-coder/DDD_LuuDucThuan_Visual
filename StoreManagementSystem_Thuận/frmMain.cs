using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreManagementSystem_Thuận;
using StoreManagementSystem_Thuận.BUS;

namespace StoreManagementSystem // Changed from StoreManagementSystem_Thuận
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Check if a user session exists
            if (Session.CurrentUser != null)
            {
                // Display a welcome message in the status bar
                lblCurrentUser.Text = $"Welcome, {Session.CurrentUser.FullName} (Role: {Session.CurrentUser.RoleName})";
                // Apply role-based permissions to the menu
                ApplyAuthorization();
            }
            else
            {
                // If for some reason no user is in the session, inform the user and close the main form.
                MessageBox.Show("Login session not found. The application will now exit.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); // This will trigger the FormClosed event
            }
        }

        /// <summary>
        /// Shows or hides menu items based on the current user's role.
        /// </summary>
        private void ApplyAuthorization()
        {
            if (Session.CurrentUser == null) return;

            int roleId = Session.CurrentUser.RoleID;

            // Ẩn tất cả các menu nhạy cảm trước
            mnuEmployeeManagement.Visible = false;
            mnuCustomerManagement.Visible = false;
            mnuCreateOrder.Visible = false;
            mnuReports.Visible = false;
            mnuProductManagement.Visible = false; // Cũng ẩn đi mặc định

            // Bật lại menu dựa trên vai trò
            if (roleId == 1) // Admin
            {
                // Admin thấy tất cả
                mnuEmployeeManagement.Visible = true;
                mnuCustomerManagement.Visible = true;
                mnuCreateOrder.Visible = true;
                mnuReports.Visible = true;
                mnuProductManagement.Visible = true;
            }
            else if (roleId == 2) // Sales
            {
                // Sales thấy chức năng bán hàng, QL khách hàng và xem sản phẩm
                mnuCreateOrder.Visible = true;
                mnuCustomerManagement.Visible = true;
                mnuProductManagement.Visible = true; // Sales cũng cần xem sản phẩm
            }
            else if (roleId == 3) // Warehouse
            {
                // Warehouse chỉ thấy chức năng Quản lý sản phẩm
                mnuProductManagement.Visible = true;
            }
        }

        /// <summary>
        /// A helper method to open a child form within the main content panel.
        /// It ensures only one form is open at a time.
        /// </summary>
        /// <param name="childForm">The form instance to open.</param>
        private void OpenChildForm(Form childForm)
        {
            // If there's an existing form in the panel, close it first.
            if (this.pnlMainContent.Controls.Count > 0)
            {
                var existingForm = this.pnlMainContent.Controls[0] as Form;
                existingForm?.Close();
                this.pnlMainContent.Controls.Clear();
            }

            // Configure the child form to be displayed within the panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Add the child form to the panel and display it
            this.pnlMainContent.Controls.Add(childForm);
            this.pnlMainContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        #region Menu Click Events

        // --- System Menu ---
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            // The intention is to log out and return to the login screen.
            // By simply closing this form, the logic in Program.cs or the FormClosed event
            // will determine the next step.
            // A common pattern is to set a flag here to prevent the application from exiting.
            // For now, we follow the simple close approach.
            this.Close();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            // Exits the entire application.
            Application.Exit();
        }

        // --- Management Menu ---
        private void mnuProductManagement_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmProductManagement());
        }

        private void mnuEmployeeManagement_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmEmployeeManagement());
        }

        private void mnuCustomerManagement_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmCustomerManagement());
        }

        // --- Operations Menu ---
        private void mnuCreateOrder_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmCreateOrder());
        }

        // --- Reports Menu ---
        private void mnuSalesReport_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmSalesReport());
        }

        #endregion

        /// <summary>
        /// Handles the main form's closing event.
        /// </summary>
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            // By default, closing the main form should end the application.
            // To return to the login screen instead, this logic (and the logic in Program.cs)
            // would need to be modified, for example, by using Application.Restart() or a loop in Program.cs.
            // For this implementation, closing the main form exits the application.

            // To prevent a recursive loop with Application.Exit(), we can let the natural closing process handle it.
            // If you want to ensure the application truly exits (e.g., if other non-UI threads are running),
            // Application.Exit() is more forceful.
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }
        
    }
}
