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
    public partial class frmCustomerManagement : Form
    {
        // Object to interface with the Business Logic Layer
        private readonly CustomerBUS _customerBUS;

        // Variable to store the ID of the customer currently selected in the grid
        private int _selectedCustomerId = 0;

        public frmCustomerManagement()
        {
            // This line runs the code from the .Designer.cs file to create the UI
            InitializeComponent();

            // Initialize the BUS object
            _customerBUS = new CustomerBUS();
        }

        // Event that fires when the form is first loaded
        private void frmCustomerManagement_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadCustomers();
            AuthorizeControls();
        }

        #region Helper Methods

        /// <summary>
        /// Configures the DataGridView columns manually for full control.
        /// </summary>
        private void SetupDataGridView()
        {
            // Disable automatic column generation
            dgvCustomers.AutoGenerateColumns = false;

            // Clear any old columns to avoid duplication
            dgvCustomers.Columns.Clear();

            // Add and define each column explicitly
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerID",
                DataPropertyName = "CustomerID", // Corresponds to the property name in the DTO
                HeaderText = "ID",
                Width = 80
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                DataPropertyName = "FullName",
                HeaderText = "Full Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PhoneNumber",
                DataPropertyName = "PhoneNumber",
                HeaderText = "Phone Number",
                Width = 150
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                DataPropertyName = "Address",
                HeaderText = "Address",
                Width = 250
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedAt",
                DataPropertyName = "CreatedAt",
                HeaderText = "Date Registered",
                Width = 150,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });
        }

        /// <summary>
        /// Loads customer data from the database and populates the DataGridView.
        /// </summary>
        private void LoadCustomers()
        {
            try
            {
                // Call the BUS to get the list of customers.
                dgvCustomers.DataSource = _customerBUS.GetAllCustomers();
            }
            catch (Exception ex)
            {
                // Display an error message if something goes wrong
                MessageBox.Show("An error occurred while loading customer data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears all input fields and resets the form to its initial state.
        /// </summary>
        private void ClearFields()
        {
            // Clear the textboxes
            txtCustomerFullName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();

            // Reset the selected ID and set focus to the first field
            _selectedCustomerId = 0;
            txtCustomerFullName.Focus();
        }

        #endregion

        #region Event Handlers

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the user clicked on a valid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                // Get the ID and store it in the _selectedCustomerId variable
                _selectedCustomerId = Convert.ToInt32(row.Cells["CustomerID"].Value);

                // Display the information from the selected row in the input fields
                txtCustomerFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            }
        }

        // Event handler for the "Add" button click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate the input
            if (string.IsNullOrWhiteSpace(txtCustomerFullName.Text))
            {
                MessageBox.Show("Customer name cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerFullName.Focus();
                return;
            }

            // Create a DTO object from the form data
            var newCustomer = new CustomerDTO
            {
                FullName = txtCustomerFullName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            // Call the BUS to perform the addition
            if (_customerBUS.AddCustomer(newCustomer))
            {
                MessageBox.Show("Customer added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers(); // Reload the grid
                ClearFields();   // Clear the input fields
            }
            else
            {
                MessageBox.Show("Failed to add customer. The phone number may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler for the "Update" button click
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if a customer has been selected
            if (_selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the list to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate the input
            if (string.IsNullOrWhiteSpace(txtCustomerFullName.Text))
            {
                MessageBox.Show("Customer name cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerFullName.Focus();
                return;
            }

            // Create a DTO with the updated information
            var updatedCustomer = new CustomerDTO
            {
                CustomerID = _selectedCustomerId, // The ID of the customer to update
                FullName = txtCustomerFullName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            // Call the BUS to perform the update
            if (_customerBUS.UpdateCustomer(updatedCustomer))
            {
                MessageBox.Show("Customer information updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler for the "Delete" button click
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the list to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm before deleting
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this customer? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Call the BUS to perform the deletion
                if (_customerBUS.DeleteCustomer(_selectedCustomerId))
                {
                    MessageBox.Show("Customer deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to delete customer. This customer might have existing orders.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Event handler for the "Clear" button click
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Event handler for the "Close" button click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
        private void AuthorizeControls()
        {
            // Luôn kiểm tra xem có phiên đăng nhập hợp lệ không
            if (Session.CurrentUser == null)
            {
                // Nếu không có session, vô hiệu hóa tất cả để bảo mật
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                return;
            }

            int roleId = Session.CurrentUser.RoleID;

            // Giả định vai trò: 1 = Admin, 2 = Sales

            // Nút "Thêm mới" (Add New): Cả Admin và Sales đều có thể thêm khách hàng mới
            bool canAddNew = (roleId == 1 || roleId == 2);

            // Nút "Cập nhật" và "Xóa": Chỉ Admin mới có quyền
            bool canUpdateOrDelete = (roleId == 1);

            // Áp dụng các quyền hạn vào các nút trên giao diện
            btnAdd.Enabled = canAddNew;
            btnUpdate.Enabled = canUpdateOrDelete;
            btnDelete.Enabled = canUpdateOrDelete;
        }
    }
}