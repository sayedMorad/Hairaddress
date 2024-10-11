using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HairDresser.Classes;

namespace HairDresser.Servieces
{
    public class ProductService
    {
        public List<Products> GetAllProducts()
        {
            // استرجاع جميع المنتجات من قاعدة البيانات
            return new List<Products>
        {
            //new Products { Id = 1, Name = "Shampoo", Price = 10.00m, Stock = 20, CategoryId = 1 },
            //new Products { Id = 2, Name = "Conditioner", Price = 12.00m, Stock = 15, CategoryId = 1 }
        };
        }

        public bool CheckStock(Products product)
        {
            return product.Qty > 0;
        }
    }
}
