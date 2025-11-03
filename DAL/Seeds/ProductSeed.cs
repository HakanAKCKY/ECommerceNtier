using DAL.Utils;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Seeds
{
    public class ProductSeed
    {
        public static IEnumerable<Product> Seed()
        {
            return new List<Product>
            {
                new Product
                {
                    ID = 1,
                    ProductName = "Chai",
                    UnitPrice = 18,
                    UnitsInStock = 39,
                    CategoryId = 1, // Beverages
                    SupplierId = 1, // Exotic Liquids
                    Description = "A spicy tea beverage",
                    IpAddress=IPAddress.GetLocalIPAddress()
                },
                new Product
                {
                    ID = 2,
                    ProductName = "Aniseed Syrup",
                    UnitPrice = 10,
                    UnitsInStock = 13,
                    CategoryId = 2, // Condiments
                    SupplierId = 1, // Exotic Liquids
                    Description = "Sweet syrup with aniseed flavor",
                    IpAddress=IPAddress.GetLocalIPAddress()
                },
                new Product
                {
                    ID = 3,
                    ProductName = "Chef Anton's Cajun Seasoning",
                    UnitPrice = 22,
                    UnitsInStock = 53,
                    CategoryId = 2, // Condiments
                    SupplierId = 2, // New Orleans Cajun Delights
                    Description = "Spicy Cajun seasoning",
                    IpAddress=IPAddress.GetLocalIPAddress()
                }
            };
        }
    }
}
