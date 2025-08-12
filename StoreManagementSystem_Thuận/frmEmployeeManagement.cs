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
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem // Changed from StoreManagementSystem_Thuận
{
    public partial class frmEmployeeManagement : Form
    {
        // Declare necessary Business Logic Layer (BUS) objects
        private readonly EmployeeBUS _employeeBUS;
        private readonly RoleBUS _roleBUS;

        // Variable to store the ID of the currently selected employee
        private int _selectedEmployeeId = 0;

        public frmEmployeeManagement()
        {
            // Initializes all UI components from the .Designer.cs file
            InitializeComponent();

            // Initialize BUS objects
            _employeeBUS = new EmployeeBUS();
            _roleBUS = new RoleBUS();
        }

        // Event that occurs when the Form is first loaded
        private void frmEmployeeManagement_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadEmployees();
            LoadRoles();
        }

        /// <summary>
        /// Configures the DataGridView columns manually for better control over display.
        /// </summary>
        private void SetupDataGridView()
        {
            // Disable automatic column generation
            dgvEmployees.AutoGenerateColumns = false;

            // Clear existing columns to prevent duplication
            dgvEmployees.Columns.Clear();

            // Add and define the columns you want to display
            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmployeeID",
                DataPropertyName = "EmployeeID",
                Visible = false // Hide the ID column, but use it for backend operations
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmployeeCode",
                DataPropertyName = "EmployeeCode", // Corresponds to the property name in the DTO
                HeaderText = "Code"
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                DataPropertyName = "FullName",
                HeaderText = "Full Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Username",
                DataPropertyName = "Username",
                HeaderText = "Username"
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RoleName", // **IMPORTANT**
                DataPropertyName = "RoleName", // This name comes from the JOIN in the SQL query
                HeaderText = "Role"
            });

            dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RoleID",
                DataPropertyName = "RoleID",
                Visible = false // Hide for a cleaner UI
            });

            dgvEmployees.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                DataPropertyName = "IsActive",
                HeaderText = "Active"
            });
        }

        #region Data Handling Methods

        private void LoadEmployees()
        {
            // Load the employee list and display it in the DataGridView
            dgvEmployees.DataSource = _employeeBUS.GetAllEmployees();
        }

        private void LoadRoles()
        {
            // Load the list of roles and display it in the ComboBox
            cboRoles.DataSource = _roleBUS.GetAllRoles();
            cboRoles.DisplayMember = "RoleName"; // The column to display
            cboRoles.ValueMember = "RoleID";   // The actual value
        }

        private void ClearFields()
        {
            _selectedEmployeeId = 0;
            txtEmployeeCode.Clear();
            txtFullName.Clear();
            txtUsername.Clear();
            cboRoles.SelectedIndex = -1; // Unselect any item
            chkIsActive.Checked = true;
            txtEmployeeCode.Focus();
        }

        #endregion

        #region Control Event Handlers

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                // Store the ID and display the information in the input controls
                _selectedEmployeeId = Convert.ToInt32(row.Cells["EmployeeID"].Value);
                txtEmployeeCode.Text = row.Cells["EmployeeCode"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                cboRoles.SelectedValue = Convert.ToInt32(row.Cells["RoleID"].Value);
                chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate input data
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter the full name and username.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboRoles.SelectedValue == null)
            {
                MessageBox.Show("Please select a role for the new employee.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create a DTO object from the form data
            var newEmployee = new EmployeeDTO
            {
                EmployeeCode = txtEmployeeCode.Text,
                FullName = txtFullName.Text,
                Username = txtUsername.Text,
                RoleID = (int)cboRoles.SelectedValue,
                IsActive = chkIsActive.Checked,
                // Set a default password; in a real application, this should be more secure
                PasswordHash = _employeeBUS.HashPassword("123")
            };

            // Call BUS to add the employee
            if (_employeeBUS.AddEmployee(newEmployee))
            {
                MessageBox.Show("Employee added successfully. The default password is '123'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to add employee. The username may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create DTO object
            var updatedEmployee = new EmployeeDTO
            {
                EmployeeID = _selectedEmployeeId,
                EmployeeCode = txtEmployeeCode.Text,
                FullName = txtFullName.Text,
                Username = txtUsername.Text,
                RoleID = (int)cboRoles.SelectedValue,
                IsActive = chkIsActive.Checked
            };

            // Call BUS to update (password is not updated here)
            if (_employeeBUS.UpdateEmployee(updatedEmployee))
            {
                MessageBox.Show("Employee information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to deactivate.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prevent a user from deactivating their own account
            if (_selectedEmployeeId == Session.CurrentUser.EmployeeID)
            {
                MessageBox.Show("You cannot deactivate your own account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to deactivate this account?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Call BUS to "delete" (which actually updates the IsActive flag)
                if (_employeeBUS.DeleteEmployee(_selectedEmployeeId))
                {
                    MessageBox.Show("Account deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployees();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Operation failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (_selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to reset the password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to reset this employee's password to the default ('123')?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_employeeBUS.ResetPassword(_selectedEmployeeId))
                {
                    MessageBox.Show("Password reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Password reset failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        #endregion
    }
}
