using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagementSystem_Thuận.DAL
{
    public class RoleDAL : DBConnection
    {
        public DataTable GetAllRoles()
        {
            DataTable dt = new DataTable();
            string query = "SELECT RoleID, RoleName FROM Roles";

            try
            {
                Connect();
                SqlDataAdapter da = new SqlDataAdapter(query, _conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAllRoles: " + ex.Message);
                // Trả về một DataTable rỗng nếu có lỗi
                return new DataTable();
            }
            finally
            {
                Disconnect();
            }

            return dt;
        }
    }
}
