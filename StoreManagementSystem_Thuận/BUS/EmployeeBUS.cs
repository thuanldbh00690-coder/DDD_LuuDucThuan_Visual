using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DAL;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem_Thuận.BUS
{
    public class EmployeeBUS
    {
        private readonly EmployeeDAL _employeeDAL;

        public EmployeeBUS()
        {
            _employeeDAL = new EmployeeDAL();
        }

        #region Phương thức xử lý logic Đăng nhập (Đã sửa lỗi và cải thiện bảo mật)

        // Hàm xử lý logic đăng nhập
        public bool Login(string username, string password)
        {
            // Kiểm tra đầu vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            // 1. Lấy thông tin user từ CSDL
            EmployeeDTO employee = _employeeDAL.GetEmployeeByUsername(username);

            // Nếu không tìm thấy user, trả về false
            if (employee == null)
            {
                return false;
            }

            // 2. DÙNG HÀM VERIFY ĐỂ SO SÁNH (KHÔNG HASH LẠI)
            try
            {
                // BCrypt.Verify sẽ tự làm tất cả các bước phức tạp
                bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, employee.PasswordHash);

                if (isPasswordCorrect)
                {
                    // Nếu mật khẩu khớp, lưu thông tin và trả về true
                    Session.CurrentUser = employee;
                    return true;
                }
            }
            catch (Exception)
            {
                // Bắt lỗi nếu chuỗi hash trong CSDL không hợp lệ
                return false;
            }

            // Nếu mật khẩu không khớp, trả về false
            return false;
        }

        // Phương thức HashPassword (rất quan trọng)
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        #endregion

        #region Các phương thức CRUD cho Nhân viên (Bổ sung phần bị thiếu)

        public DataTable GetAllEmployees()
        {
            // Giả định phương thức này đã có trong EmployeeDAL
            return _employeeDAL.GetAllEmployees();
        }

        public bool AddEmployee(EmployeeDTO employee)
        {
            // Kiểm tra nghiệp vụ cơ bản
            if (string.IsNullOrWhiteSpace(employee.FullName) || string.IsNullOrWhiteSpace(employee.Username))
            {
                return false;
            }
            // Gọi DAL để thêm
            employee.PasswordHash = HashPassword(employee.PasswordHash);
            return _employeeDAL.AddEmployee(employee);
        }

        public bool UpdateEmployee(EmployeeDTO employee)
        {
            if (employee.EmployeeID <= 0) return false;
            if (string.IsNullOrWhiteSpace(employee.FullName) || string.IsNullOrWhiteSpace(employee.Username)) return false;
            // Gọi DAL để cập nhật
            return _employeeDAL.UpdateEmployee(employee);
        }

        public bool DeleteEmployee(int employeeId)
        {
            if (employeeId <= 0) return false;
            if (Session.CurrentUser != null && employeeId == Session.CurrentUser.EmployeeID)
            {
                // Trả về một thông điệp lỗi sẽ tốt hơn
                return false;
            }
            // Gọi DAL để xóa mềm
            return _employeeDAL.DeleteEmployee(employeeId);
        }

        public bool ResetPassword(int employeeId)
        {
            if (employeeId <= 0) return false;

            // Đặt lại mật khẩu về giá trị mặc định và hash nó
            string defaultPassword = "12345";
            string hashedPassword = HashPassword(defaultPassword);

            // Gọi DAL để cập nhật mật khẩu mới
            // Giả định phương thức này đã có trong EmployeeDAL
            return _employeeDAL.UpdatePassword(employeeId, hashedPassword);
        }

        #endregion
    }

    // Lớp static để lưu thông tin phiên đăng nhập (giữ nguyên)
    public static class Session
    {
        public static EmployeeDTO CurrentUser { get; set; }
    }
}
