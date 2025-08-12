using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DTO;
using StoreManagementSystem_Thuận.DAL;

namespace StoreManagementSystem_Thuận.BUS
{
    public class CustomerBUS
    {
        // Khai báo đối tượng DAL, readonly để đảm bảo chỉ khởi tạo 1 lần.
        private readonly CustomerDAL _customerDAL;

        // Constructor: Khởi tạo đối tượng DAL khi lớp BUS được tạo.
        public CustomerBUS()
        {
            _customerDAL = new CustomerDAL();
        }

        #region Các phương thức xử lý nghiệp vụ (Bổ sung phần bị thiếu)

        /// <summary>
        /// Lấy toàn bộ danh sách khách hàng.
        /// </summary>
        /// <returns>Một DataTable chứa danh sách khách hàng.</returns>
        public DataTable GetAllCustomers()
        {
            // Chỉ đơn giản gọi xuống lớp DAL tương ứng.
            return _customerDAL.GetAllCustomers();
        }

        /// <summary>
        /// Thêm một khách hàng mới vào hệ thống.
        /// </summary>
        /// <param name="customer">Đối tượng CustomerDTO chứa thông tin khách hàng mới.</param>
        /// <returns>True nếu thêm thành công, False nếu thất bại.</returns>
        public bool AddCustomer(CustomerDTO customer)
        {
            // Đây là nơi để kiểm tra các quy tắc nghiệp vụ.
            // Ví dụ: Tên khách hàng không được để trống.
            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                // Nếu quy tắc bị vi phạm, trả về false ngay lập tức mà không cần gọi DAL.
                return false;
            }

            // Nếu tất cả quy tắc đều hợp lệ, gọi DAL để thêm vào CSDL.
            return _customerDAL.AddCustomer(customer);
        }

        /// <summary>
        /// Cập nhật thông tin của một khách hàng đã có.
        /// </summary>
        /// <param name="customer">Đối tượng CustomerDTO chứa thông tin cần cập nhật.</param>
        /// <returns>True nếu cập nhật thành công, False nếu thất bại.</returns>
        public bool UpdateCustomer(CustomerDTO customer)
        {
            // Kiểm tra nghiệp vụ: Phải có ID hợp lệ để biết cần cập nhật khách hàng nào.
            if (customer.CustomerID <= 0)
            {
                return false;
            }
            // Tên khách hàng cũng không được để trống khi cập nhật.
            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                return false;
            }

            return _customerDAL.UpdateCustomer(customer);
        }

        /// <summary>
        /// Xóa một khách hàng khỏi hệ thống.
        /// </summary>
        /// <param name="customerId">ID của khách hàng cần xóa.</param>
        /// <returns>True nếu xóa thành công, False nếu thất bại.</returns>
        public bool DeleteCustomer(int customerId)
        {
            // Kiểm tra nghiệp vụ: ID phải hợp lệ.
            if (customerId <= 0)
            {
                return false;
            }

            // Có thể thêm các quy tắc phức tạp hơn ở đây, ví dụ:
            // "Không cho xóa khách hàng nếu khách hàng đó đã có đơn hàng."
            // (Điều này đòi hỏi phải truy vấn thêm bảng Orders).

            return _customerDAL.DeleteCustomer(customerId);
        }

        #endregion
    }
}
