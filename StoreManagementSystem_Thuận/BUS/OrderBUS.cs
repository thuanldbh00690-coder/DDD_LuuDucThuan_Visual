using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DAL;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem_Thuận.BUS
{
    public class OrderBUS
    {
        private readonly OrderDAL _orderDAL;

        public OrderBUS()
        {
            _orderDAL = new OrderDAL();
        }

        public bool CreateOrder(OrderDTO order)
        {
            // Business Logic Checks
            if (order.EmployeeID <= 0)
            {
                // Must have a valid employee creating the order
                return false;
            }

            if (order.OrderDetails == null || order.OrderDetails.Count == 0)
            {
                // Order must have at least one item
                return false;
            }

            // Recalculate total amount on the server-side to ensure data integrity
            decimal calculatedTotal = 0;
            foreach (var detail in order.OrderDetails)
            {
                if (detail.ProductID <= 0 || detail.Quantity <= 0)
                {
                    return false; // Invalid product or quantity
                }
                calculatedTotal += detail.Quantity * detail.UnitPrice;
            }
            order.TotalAmount = calculatedTotal;

            return _orderDAL.CreateOrder(order);
        }
        public DataTable GetRevenueByDateRange(DateTime startDate, DateTime endDate)
        {
            // Business logic: ensure end date is not before start date
            if (endDate < startDate)
            {
                // Return an empty table or throw an exception
                return new DataTable();
            }
            return _orderDAL.GetRevenueByDateRange(startDate, endDate);
        }
    }
}
