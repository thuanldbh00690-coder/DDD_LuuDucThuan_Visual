using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagementSystem_Thuận.DTO
{
    public class OrderDTO
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public int? CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public decimal TotalAmount { get; set; }

        // ==========================================================
        // ====>   THÊM THUỘC TÍNH NÀY VÀO ĐỂ SỬA LỖI   <====
        // ==========================================================
        // Thuộc tính này sẽ chứa danh sách các sản phẩm trong đơn hàng.
        public List<OrderDetailDTO> OrderDetails { get; set; }


        // Thêm hàm khởi tạo để tự động tạo mới danh sách này.
        // Điều này tránh lỗi "Object reference not set to an instance of an object".
        public OrderDTO()
        {
            OrderDetails = new List<OrderDetailDTO>();
        }
    }
}
