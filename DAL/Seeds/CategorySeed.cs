using DAL.Utils;
using Model.Entities;

namespace DAL.Seeds
{
    public class CategorySeed
    {
        public static IEnumerable<Category> Seed()
        {
            return new List<Category>
            {
                new Category { ID = 1, CategoryName = "Beverages", Description = "Soft drinks, coffees, teas, beers, and ales",IpAddress=IPAddress.GetLocalIPAddress() },
                new Category { ID = 2, CategoryName = "Condiments", Description = "Sweet and savory sauces, relishes, spreads, and seasonings",IpAddress=IPAddress.GetLocalIPAddress() }
            };
        }
    }
}
