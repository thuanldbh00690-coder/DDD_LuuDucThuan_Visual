using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using StoreManagementSystem_Thuận.BUS;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem // Changed from StoreManagementSystem_Thuận
{
    public partial class frmCreateOrder : Form
    {
        private readonly ProductBUS _productBUS;
        private readonly CustomerBUS _customerBUS;
        private readonly OrderBUS _orderBUS;

        // Declare a list (shopping cart) to hold the selected products
        private readonly BindingList<OrderDetailDTO> _cart;

        public frmCreateOrder()
        {
            InitializeComponent();
            _productBUS = new ProductBUS();
            _customerBUS = new CustomerBUS();
            _orderBUS = new OrderBUS();
            _cart = new BindingList<OrderDetailDTO>();
        }

        private void frmCreateOrder_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Set up the UI for the grids BEFORE loading data
                SetupProductSearchDataGridView();
                SetupCartDataGridView();

                // 2. Load initial data
                LoadAllProducts();
                LoadAllCustomers();

                // 3. Bind the cart (_cart) to the cart grid (dgvCart)
                dgvCart.DataSource = _cart;

                // 4. Display the employee's name
                if (Session.CurrentUser != null)
                {
                    lblEmployeeName.Text = Session.CurrentUser.FullName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Setup Methods

        private void SetupCartDataGridView()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Product Name", Name = "colProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Quantity", Name = "colQuantity", Width = 80 }); // Quantity is editable
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Unit Price", Name = "colUnitPrice", DefaultCellStyle = { Format = "N0" }, ReadOnly = true, Width = 120 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subtotal", HeaderText = "Subtotal", Name = "colSubtotal", DefaultCellStyle = { Format = "N0" }, ReadOnly = true, Width = 150 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductID", Name = "colProductID", Visible = false });
        }

        private void SetupProductSearchDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductID", DataPropertyName = "ProductID", Visible = false });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductCode", DataPropertyName = "ProductCode", HeaderText = "Code", Width = 100 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Product Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellingPrice", DataPropertyName = "SellingPrice", HeaderText = "Price", DefaultCellStyle = { Format = "N0" }, Width = 120 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "InventoryQuantity", DataPropertyName = "InventoryQuantity", HeaderText = "Stock", Width = 80 });
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        #endregion

        #region Data Loading Methods

        private void LoadAllProducts()
        {
            dgvProducts.DataSource = _productBUS.GetAvailableProducts();
        }

        private void LoadAllCustomers()
        {
            cboCustomers.DataSource = _customerBUS.GetAllCustomers();
            cboCustomers.DisplayMember = "FullName";
            cboCustomers.ValueMember = "CustomerID";
            cboCustomers.SelectedItem = null; // Default to no customer selected
        }

        #endregion

        #region Cart Management

        private void AddProductToCart(DataGridViewRow productRow)
        {
            int productId = Convert.ToInt32(productRow.Cells["ProductID"].Value);
            int stock = Convert.ToInt32(productRow.Cells["InventoryQuantity"].Value);

            if (stock <= 0)
            {
                MessageBox.Show("This product is out of stock.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the product is already in the cart
            var existingItem = _cart.FirstOrDefault(item => item.ProductID == productId);

            if (existingItem != null)
            {
                // If it exists, check stock before incrementing quantity
                if (existingItem.Quantity < stock)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    MessageBox.Show("The requested quantity exceeds the available stock.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // If not, create a new item and add it to the cart
                var newItem = new OrderDetailDTO
                {
                    ProductID = productId,
                    ProductName = productRow.Cells["ProductName"].Value.ToString(),
                    Quantity = 1,
                    UnitPrice = Convert.ToDecimal(productRow.Cells["SellingPrice"].Value)
                };
                _cart.Add(newItem);
            }

            // Refresh the cart grid and update the total amount
            dgvCart.ResetBindings();
            UpdateTotalAmount();
        }

        private void UpdateTotalAmount()
        {
            decimal total = _cart.Sum(item => item.Subtotal);
            lblTotalAmount.Text = total.ToString("N0") + " VND";
        }

        #endregion

        #region Event Handlers

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the user clicked on a valid row
            if (e.RowIndex >= 0)
            {
                AddProductToCart(dgvProducts.Rows[e.RowIndex]);
            }
        }

        private void dgvCart_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Fired when the user edits a cell, typically the quantity
            if (e.RowIndex < 0 || e.ColumnIndex != dgvCart.Columns["colQuantity"].Index) return;

            // Recalculate subtotal for the edited row and update the total
            dgvCart.InvalidateRow(e.RowIndex);
            UpdateTotalAmount();
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                // Get the selected item from the cart
                var selectedItem = (OrderDetailDTO)dgvCart.SelectedRows[0].DataBoundItem;
                _cart.Remove(selectedItem);
                UpdateTotalAmount();
            }
            else
            {
                MessageBox.Show("Please select a product in the cart to remove.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Any())
            {
                if (MessageBox.Show("Are you sure you want to clear the entire cart?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _cart.Clear();
                    UpdateTotalAmount();
                }
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (!_cart.Any())
            {
                MessageBox.Show("The cart is empty. Cannot proceed to checkout.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newOrder = new OrderDTO
            {
                OrderDate = DateTime.Now,
                EmployeeID = Session.CurrentUser.EmployeeID,
                CustomerID = (cboCustomers.SelectedValue != null) ? (int?)cboCustomers.SelectedValue : null,
                OrderDetails = _cart.ToList()
            };

            bool result = _orderBUS.CreateOrder(newOrder);

            if (result)
            {
                MessageBox.Show("Order created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                UpdateTotalAmount();
                // Reload the product list to update inventory counts on the UI
                LoadAllProducts();
            }
            else
            {
                MessageBox.Show("Failed to create order. This may be due to a connection error or invalid data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchProduct.Text.Trim();
            dgvProducts.DataSource = _productBUS.SearchProducts(keyword);
        }

        #endregion
    }
}
