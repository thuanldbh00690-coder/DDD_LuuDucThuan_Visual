using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreManagementSystem_Thuận.DAL;
using StoreManagementSystem_Thuận.DTO;

namespace StoreManagementSystem_Thuận.BUS
{
    public class ProductBUS
    {
        private readonly ProductDAL _productDAL;

        public ProductBUS()
        {
            _productDAL = new ProductDAL();
        }

        public DataTable GetAllProducts()
        {
            return _productDAL.GetAllProducts();
        }

        public bool AddProduct(ProductDTO product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductCode) || string.IsNullOrWhiteSpace(product.ProductName))
            {
                return false;
            }

            if (product.SellingPrice <= product.ImportPrice)
            {
                return false;
            }

            return _productDAL.AddProduct(product);
        }
        public bool UpdateProduct(ProductDTO product)
        {
            if (product.ProductID <= 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(product.ProductCode) || string.IsNullOrWhiteSpace(product.ProductName))
            {
                return false;
            }

            if (product.SellingPrice <= product.ImportPrice)
            {
                return false;
            }

            return _productDAL.UpdateProduct(product);
        }
        public bool DeleteProduct(int productId)
        {
            if (productId <= 0)
            {
                return false;
            }

            return _productDAL.DeleteProduct(productId);
        }
        public DataTable SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return GetAllProducts();
            }
            return _productDAL.SearchProducts(keyword);
        }
        public DataTable GetAvailableProducts()
        {
            return _productDAL.GetAvailableProducts();
        }
    }
}
