using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem_Thuận.DAL
{
    public class OrderDAL : DBConnection
    {
        public bool CreateOrder(OrderDTO order)
        {
            Connect();
            // Bắt đầu một giao dịch để đảm bảo tất cả các thao tác đều thành công hoặc không có gì cả.
            SqlTransaction transaction = _conn.BeginTransaction();

            try
            {
                // Bước 1: Thêm bản ghi vào bảng Orders
                string orderQuery = @"INSERT INTO Orders (OrderDate, CustomerID, EmployeeID, TotalAmount) 
                                      VALUES (@OrderDate, @CustomerID, @EmployeeID, @TotalAmount);
                                      SELECT SCOPE_IDENTITY();"; // Lấy ID của đơn hàng vừa tạo

                SqlCommand cmdOrder = new SqlCommand(orderQuery, _conn, transaction);
                cmdOrder.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                cmdOrder.Parameters.AddWithValue("@CustomerID", (object)order.CustomerID ?? DBNull.Value);

                // === SỬA LỖI TẠI ĐÂY ===
                // Tên biến đúng phải là "cmdOrder", không phải "cmd".
                cmdOrder.Parameters.AddWithValue("@EmployeeID", order.EmployeeID);
                cmdOrder.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);

                // Thực thi và lấy về OrderID mới
                int newOrderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                // Nếu không tạo được OrderID (có lỗi) thì dừng lại
                if (newOrderId <= 0)
                {
                    throw new Exception("Failed to create the order header.");
                }

                // Bước 2: Dùng vòng lặp để thêm từng chi tiết đơn hàng
                foreach (var detail in order.OrderDetails)
                {
                    string detailQuery = @"INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice) 
                                           VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";

                    SqlCommand cmdDetail = new SqlCommand(detailQuery, _conn, transaction);
                    cmdDetail.Parameters.AddWithValue("@OrderID", newOrderId);
                    cmdDetail.Parameters.AddWithValue("@ProductID", detail.ProductID);
                    cmdDetail.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);

                    cmdDetail.ExecuteNonQuery();
                    // Trigger trong CSDL sẽ tự động cập nhật số lượng tồn kho
                }

                // Nếu tất cả các thao tác trên thành công, xác nhận giao dịch
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Nếu có bất kỳ lỗi nào xảy ra, hủy bỏ toàn bộ giao dịch
                Console.WriteLine("Error in CreateOrder DAL: " + ex.Message);
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rbEx)
                {
                    // Ghi log lỗi rollback nếu có
                    Console.WriteLine("Rollback failed: " + rbEx.Message);
                }
                return false;
            }
            finally
            {
                // Luôn luôn đóng kết nối dù thành công hay thất bại
                Disconnect();
            }
        }
        public DataTable GetRevenueByDateRange(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            // CAST(OrderDate AS DATE) removes the time part for accurate grouping
            string query = @"SELECT CAST(OrderDate AS DATE) AS SaleDate, 
                            SUM(TotalAmount) AS DailyRevenue
                     FROM Orders
                     WHERE OrderDate BETWEEN @StartDate AND @EndDate
                     GROUP BY CAST(OrderDate AS DATE)
                     ORDER BY SaleDate ASC";

            try
            {
                Connect();
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                da.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                da.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetRevenueByDateRange: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }

            return dt;
        }
    }
}
