using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagementSystem_Thuận.DTO
{
    public class ProductDTO
    {
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int InventoryQuantity { get; set; }
        public string ProductImage { get; set; }
        public bool IsActive { get; set; }
    }
}
