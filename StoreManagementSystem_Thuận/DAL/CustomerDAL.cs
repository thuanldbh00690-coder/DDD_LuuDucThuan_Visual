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
    public class CustomerDAL : DBConnection
    {
        // Phương thức lấy tất cả khách hàng
        public DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();
            // Chỉ lấy các cột cần thiết cho ComboBox
            string query = "SELECT CustomerID, FullName, PhoneNumber, Address, CreatedAt FROM Customers WHERE IsActive = 1 ORDER BY FullName";
            try
            {
                Connect();
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                da.Fill(dt);
            }
            catch (System.Exception ex)
            {
                // Ghi log lỗi ở đây nếu cần
                System.Console.WriteLine("Error in GetAllCustomers: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }
            return dt;
        }
        public bool AddCustomer(CustomerDTO customer)
        {
            try
            {
                Connect();
                string query = "INSERT INTO Customers (FullName, PhoneNumber, Address) VALUES (@FullName, @PhoneNumber, @Address)";
                SqlCommand cmd = new SqlCommand(query, _conn);

                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = customer.FullName;
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.VarChar).Value = (object)customer.PhoneNumber ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = (object)customer.Address ?? DBNull.Value;

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }

        public bool UpdateCustomer(CustomerDTO customer)
        {
            try
            {
                Connect();
                string query = "UPDATE Customers SET FullName = @FullName, PhoneNumber = @PhoneNumber, Address = @Address WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, _conn);

                cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = customer.FullName;
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.VarChar).Value = (object)customer.PhoneNumber ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = (object)customer.Address ?? DBNull.Value;

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }

        public bool DeleteCustomer(int customerId)
        {
            try
            {
                Connect();
                // Lưu ý: Xóa khách hàng có thể gây lỗi nếu khách hàng đó đã có trong bảng Orders.
                // Cần xử lý ràng buộc khóa ngoại cẩn thận.
                string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception) { return false; }
            finally { Disconnect(); }
        }
    }
}

