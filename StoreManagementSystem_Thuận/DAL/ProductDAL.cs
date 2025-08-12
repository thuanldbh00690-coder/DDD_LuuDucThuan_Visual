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
    public class ProductDAL : DBConnection
    {
        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            string query = "SELECT ProductID, ProductCode, ProductName, SellingPrice, InventoryQuantity, IsActive FROM Products";

            try
            {
                Connect();
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllProducts: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }

            return dt;
        }

        public bool AddProduct(ProductDTO product)
        {
            string query = "INSERT INTO Products (ProductCode, ProductName, Description, ImportPrice, SellingPrice, InventoryQuantity, ProductImage, IsActive) " +
                           "VALUES (@ProductCode, @ProductName, @Description, @ImportPrice, @SellingPrice, @InventoryQuantity, @ProductImage, @IsActive)";

            try
            {
                Connect();
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value); // Handle null
                cmd.Parameters.AddWithValue("@ImportPrice", product.ImportPrice);
                cmd.Parameters.AddWithValue("@SellingPrice", product.SellingPrice);
                cmd.Parameters.AddWithValue("@InventoryQuantity", product.InventoryQuantity);
                cmd.Parameters.AddWithValue("@ProductImage", product.ProductImage ?? (object)DBNull.Value); // Handle null
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in AddProduct: " + ex.Message);
                return false;
            }
            finally
            {
                Disconnect();
            }
        }

        // You should also create UpdateProduct and DeleteProduct methods here.
        // public bool UpdateProduct(ProductDTO product) { ... }
        // public bool DeleteProduct(int productId) { ... }

        public bool UpdateProduct(ProductDTO product)
        {
            string query = @"UPDATE Products 
                     SET ProductCode = @ProductCode, 
                         ProductName = @ProductName, 
                         Description = @Description, 
                         ImportPrice = @ImportPrice, 
                         SellingPrice = @SellingPrice, 
                         InventoryQuantity = @InventoryQuantity, 
                         ProductImage = @ProductImage, 
                         IsActive = @IsActive 
                     WHERE ProductID = @ProductID";

            try
            {
                Connect();
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@ProductID", product.ProductID); // Crucial for WHERE clause
                cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Description", product.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ImportPrice", product.ImportPrice);
                cmd.Parameters.AddWithValue("@SellingPrice", product.SellingPrice);
                cmd.Parameters.AddWithValue("@InventoryQuantity", product.InventoryQuantity);
                cmd.Parameters.AddWithValue("@ProductImage", product.ProductImage ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateProduct: " + ex.Message);
                return false;
            }
            finally
            {
                Disconnect();
            }
        }
        public bool DeleteProduct(int productId)
        {
            // Đây là "xóa mềm"
            string query = "UPDATE Products SET IsActive = 0 WHERE ProductID = @ProductID";

            try
            {
                Connect();
                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in DeleteProduct: " + ex.Message);
                return false;
            }
            finally
            {
                Disconnect();
            }
        }
        public DataTable SearchProducts(string keyword)
        {
            DataTable dt = new DataTable();
            // Use LIKE operator for searching
            // The '%' are wildcards, meaning "any characters"
            string query = "SELECT * FROM Products WHERE ProductName LIKE @Keyword OR ProductCode LIKE @Keyword AND IsActive = 1";

            try
            {
                Connect();
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                // Add the keyword with wildcards
                da.SelectCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in SearchProducts: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }

            return dt;
        }
        public DataTable GetAvailableProducts()
        {
            DataTable dt = new DataTable();
            try
            {
                Connect();
                string query = "SELECT ProductID, ProductCode, ProductName, SellingPrice, InventoryQuantity, IsActive FROM Products WHERE IsActive = 1 AND InventoryQuantity > 0";
                SqlCommand cmd = new SqlCommand(query, _conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                // Handle or log the exception
                Console.WriteLine("Error in GetAvailableProducts: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }
            return dt;
        }
    }
}
