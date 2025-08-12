using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DAL;

namespace StoreManagementSystem_Thuận.BUS
{
    public class RoleBUS
    {
        private readonly RoleDAL _roleDAL;

        public RoleBUS()
        {
            _roleDAL = new RoleDAL();
        }

        public DataTable GetAllRoles()
        {
            // Gọi xuống lớp DAL để lấy dữ liệu
            return _roleDAL.GetAllRoles();
        }
    }
}
