using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagementSystem_Thuận.DTO
{
    public class EmployeeDTO
    {
        // Các thuộc tính tương ứng với các cột trong bảng Employees
        public int EmployeeID { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; } // Chỉ dùng để truyền dữ liệu, không lưu trữ password thật
        public int RoleID { get; set; }
        public bool IsActive { get; set; }
        public string RoleName { get; set; }
    }
}
