using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem_Thuận.DAL
{
    public class EmployeeDAL : DBConnection
    {
        // Phương thức lấy tất cả nhân viên từ CSDL
        public DataTable GetAllEmployees()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT 
                        e.EmployeeID, 
                        e.EmployeeCode, 
                        e.FullName, 
                        e.Username, 
                        e.RoleID, 
                        r.RoleName,  
                        e.IsActive 
                     FROM 
                        Employees e
                     JOIN 
                        Roles r ON e.RoleID = r.RoleID";


            try
            {
                Connect(); // Mở kết nối
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                da.Fill(dt); // Đổ dữ liệu từ query vào DataTable
            }
            catch (Exception ex)
            {
                // Có thể ghi log lỗi ở đây
                Console.WriteLine("Error in GetAllEmployees: " + ex.Message);
            }
            finally
            {
                Disconnect(); // Luôn luôn đóng kết nối
            }

            return dt;
        }

        // Phương thức kiểm tra đăng nhập
        public EmployeeDTO GetEmployeeByUsername(string username)
        {
            EmployeeDTO employee = null;
            string query = "SELECT * FROM Employees WHERE Username = @Username AND IsActive = 1";

            try
            {
                Connect();
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        employee = new EmployeeDTO
                        {
                            EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                            EmployeeCode = reader["EmployeeCode"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Username = reader["Username"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            RoleID = Convert.ToInt32(reader["RoleID"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetEmployeeByUsername: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }

            return employee;
        }

        // Bạn có thể viết thêm các phương thức khác ở đây:
        // public bool AddEmployee(EmployeeDTO emp) { ... }
        // public bool UpdateEmployee(EmployeeDTO emp) { ... }
        // public bool DeleteEmployee(int employeeId) { ... }

        public bool AddEmployee(EmployeeDTO employee)
        {
            try
            {
                Connect();
                string query = "INSERT INTO Employees (EmployeeCode, FullName, Username, PasswordHash, RoleID, IsActive) VALUES (@EmployeeCode, @FullName, @Username, @PasswordHash, @RoleID, @IsActive)";
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode);
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@Username", employee.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", employee.PasswordHash);
                cmd.Parameters.AddWithValue("@RoleID", employee.RoleID);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; } // Username có thể bị trùng
            finally { Disconnect(); }
        }

        public bool UpdateEmployee(EmployeeDTO employee)
        {
            try
            {
                Connect();
                string query = "UPDATE Employees SET EmployeeCode = @EmployeeCode, FullName = @FullName, Username = @Username, RoleID = @RoleID, IsActive = @IsActive WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
                cmd.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode);
                cmd.Parameters.AddWithValue("@FullName", employee.FullName);
                cmd.Parameters.AddWithValue("@Username", employee.Username);
                cmd.Parameters.AddWithValue("@RoleID", employee.RoleID);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }

        public bool DeleteEmployee(int employeeId) // Xóa mềm
        {
            try
            {
                Connect();
                string query = "UPDATE Employees SET IsActive = 0 WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }

        public bool UpdatePassword(int employeeId, string newPasswordHash)
        {
            try
            {
                Connect();
                string query = "UPDATE Employees SET PasswordHash = @PasswordHash WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }
    }
}

