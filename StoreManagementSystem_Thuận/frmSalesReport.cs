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

namespace StoreManagementSystem // Changed from StoreManagementSystem_Thuận
{
    public partial class frmSalesReport : Form
    {
        private readonly OrderBUS _orderBUS;

        public frmSalesReport()
        {
            // This call is required by the Windows Form Designer and initializes all UI components.
            InitializeComponent();
            _orderBUS = new OrderBUS();
        }

        private void frmSalesReport_Load(object sender, EventArgs e)
        {
            // Set default values for the DateTimePickers
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpEndDate.Value = DateTime.Now;

            // Assign the Click event for the button here (or in the Designer as already done)
            // If you haven't assigned it in the Designer, you can add this line:
            // this.btnViewReport.Click += new System.EventHandler(this.btnViewReport_Click);

            // Automatically load the report for the first time
            btnViewReport.PerformClick();
        }

        private void btnViewReport_Click_1(object sender, EventArgs e)
        {
            // Get the start and end dates from the pickers.
            // .Date gets the date part only (time is 00:00:00).
            DateTime startDate = dtpStartDate.Value.Date;
            // Get the end of the selected day (23:59:59.999) to include all orders from that day.
            DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddTicks(-1);

            if (startDate > endDate)
            {
                // Translated MessageBox
                MessageBox.Show("The start date cannot be later than the end date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Retrieve the report data using the business logic layer
            DataTable reportData = _orderBUS.GetRevenueByDateRange(startDate, endDate);

            // Bind the data to the DataGridView
            dgvReport.DataSource = reportData;

            // Customize the grid columns after data binding
            if (dgvReport.Columns["SaleDate"] != null)
            {
                dgvReport.Columns["SaleDate"].HeaderText = "Sale Date"; // Translated from "Ngày Bán"
            }
            if (dgvReport.Columns["DailyRevenue"] != null)
            {
                dgvReport.Columns["DailyRevenue"].HeaderText = "Revenue (VND)"; // Translated from "Doanh Thu (VND)"
                dgvReport.Columns["DailyRevenue"].DefaultCellStyle.Format = "N0"; // Format as number with no decimals
            }

            // Bind the data to the chart and refresh it
            chartRevenue.DataSource = reportData;
            chartRevenue.DataBind();
        }

    }
}
