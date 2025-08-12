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
    public partial class frmProductManagement : Form
    {
        private readonly ProductBUS _productBUS;
        private int _selectedProductId = 0;

        public frmProductManagement()
        {
            InitializeComponent();
            _productBUS = new ProductBUS();
        }

        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadProducts();
            AuthorizeControls();
        }
        private void AuthorizeControls()
        {
            if (Session.CurrentUser == null) return;

            int roleId = Session.CurrentUser.RoleID;

            // Mặc định, cho phép xem
            bool canEditProductDetails = false;
            bool canChangePrice = false;

            if (roleId == 1) // Admin
            {
                canEditProductDetails = true;
                canChangePrice = true;
            }
            else if (roleId == 3) // Warehouse
            {
                // Kho được sửa thông tin chung và số lượng, nhưng không được sửa giá bán
                canEditProductDetails = true;
                canChangePrice = false; // Giả định kho không được quyết định giá bán
            }
            else // Các vai trò khác (ví dụ: Sales)
            {
                // Sales chỉ được xem
                canEditProductDetails = false;
                canChangePrice = false;
            }

            // Áp dụng quyền hạn vào các control
            txtProductCode.ReadOnly = !canEditProductDetails;
            txtProductName.ReadOnly = !canEditProductDetails;
            txtDescription.ReadOnly = !canEditProductDetails;
            txtQuantity.ReadOnly = !canEditProductDetails;

            txtImportPrice.ReadOnly = !canChangePrice;
            txtSellingPrice.ReadOnly = !canChangePrice;

            // Các nút Thêm, Sửa, Xóa cũng bị ảnh hưởng
            btnAdd.Enabled = canEditProductDetails;
            btnUpdate.Enabled = canEditProductDetails;
            btnDelete.Enabled = canEditProductDetails;
        }

        /// <summary>
        /// Configures the DataGridView columns manually for better control.
        /// </summary>
        private void SetupDataGridView()
        {
            // Disable automatic column generation
            dgvProducts.AutoGenerateColumns = false;

            // Clear existing columns to prevent duplication
            dgvProducts.Columns.Clear();

            // Add and define the columns you want to display
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductID",
                DataPropertyName = "ProductID", // Corresponds to the property name in the DTO
                HeaderText = "ID",
                Visible = false // Hide the ID column, but use it for backend operations
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                DataPropertyName = "ProductCode",
                HeaderText = "Product Code"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Product Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // Note: Added missing columns here to match the CellClick event logic
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                DataPropertyName = "Description",
                Visible = false // Hidden, as it's not in the original visible list
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ImportPrice",
                DataPropertyName = "ImportPrice",
                HeaderText = "Import Price",
                DefaultCellStyle = { Format = "N0" }
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SellingPrice",
                DataPropertyName = "SellingPrice",
                HeaderText = "Selling Price",
                DefaultCellStyle = { Format = "N0" }
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InventoryQuantity",
                DataPropertyName = "InventoryQuantity",
                HeaderText = "Inventory"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductImage",
                DataPropertyName = "ProductImage",
                Visible = false // Hidden, as it's not in the original visible list
            });

            dgvProducts.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                DataPropertyName = "IsActive",
                HeaderText = "Active"
            });
        }

        /// <summary>
        /// Loads all products from the database and binds them to the DataGridView.
        /// </summary>
        private void LoadProducts()
        {
            dgvProducts.DataSource = _productBUS.GetAllProducts();
        }

        /// <summary>
        /// Clears all input fields on the form.
        /// </summary>
        private void ClearFields()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtDescription.Clear();
            txtImportPrice.Text = "0";
            txtSellingPrice.Text = "0";
            txtQuantity.Text = "0";
            txtProductImage.Clear();
            chkIsActive.Checked = true;

            // After clearing, also reset the selected ID.
            _selectedProductId = 0;
            // Set focus to the first input field for user convenience.
            txtProductCode.Focus();
        }

        /// <summary>
        /// Handles the CellClick event to populate form fields with the selected product's data.
        /// </summary>
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                // Safely get values from the clicked row
                _selectedProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtProductCode.Text = row.Cells["ProductCode"].Value.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                txtImportPrice.Text = Convert.ToDecimal(row.Cells["ImportPrice"].Value).ToString("N0");
                txtSellingPrice.Text = Convert.ToDecimal(row.Cells["SellingPrice"].Value).ToString("N0");
                txtQuantity.Text = row.Cells["InventoryQuantity"].Value.ToString();
                txtProductImage.Text = row.Cells["ProductImage"].Value?.ToString() ?? "";
                chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product Code and Product Name cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSellingPrice.Text, out decimal sellingPrice) || !decimal.TryParse(txtImportPrice.Text, out decimal importPrice))
            {
                MessageBox.Show("Import price and selling price must be valid numbers!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- Create DTO object ---
            var newProduct = new ProductDTO
            {
                ProductCode = txtProductCode.Text,
                ProductName = txtProductName.Text,
                Description = txtDescription.Text,
                ImportPrice = importPrice,
                SellingPrice = sellingPrice,
                InventoryQuantity = int.TryParse(txtQuantity.Text, out int qty) ? qty : 0,
                ProductImage = txtProductImage.Text,
                IsActive = chkIsActive.Checked
            };

            // --- Call BUS for processing ---
            bool result = _productBUS.AddProduct(newProduct);

            // --- Handle the result ---
            if (result)
            {
                MessageBox.Show("Product added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to add product. Please check business rules (e.g., selling price > import price).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Step 1: Check if a product has been selected
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Please select a product from the list to update.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Step 2: Create a DTO object from the form data
            // It's safer to use TryParse for all numeric conversions
            if (!decimal.TryParse(txtImportPrice.Text, out var importPrice) ||
                !decimal.TryParse(txtSellingPrice.Text, out var sellingPrice) ||
                !int.TryParse(txtQuantity.Text, out var quantity))
            {
                MessageBox.Show("Please enter valid numeric values for prices and quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var updatedProduct = new ProductDTO
            {
                ProductID = _selectedProductId, // Assign the ID of the product to be updated
                ProductCode = txtProductCode.Text,
                ProductName = txtProductName.Text,
                Description = txtDescription.Text,
                ImportPrice = importPrice,
                SellingPrice = sellingPrice,
                InventoryQuantity = quantity,
                ProductImage = txtProductImage.Text,
                IsActive = chkIsActive.Checked
            };

            // Step 3: Call the BUS to perform the update
            if (_productBUS.UpdateProduct(updatedProduct))
            {
                MessageBox.Show("Product updated successfully!", "Success");
                LoadProducts(); // Reload the list
                ClearFields();  // Clear the input fields
            }
            else
            {
                MessageBox.Show("Failed to update product.", "Error");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Step 1: Check if a product has been selected
            if (_selectedProductId == 0)
            {
                MessageBox.Show("Please select a product from the list to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Step 2: Ask for user confirmation
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Step 3: Call the BUS to perform the deletion
                if (_productBUS.DeleteProduct(_selectedProductId))
                {
                    MessageBox.Show("Product deleted successfully!", "Success");
                    LoadProducts();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to delete product. It might be in use in an existing order.", "Error");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
