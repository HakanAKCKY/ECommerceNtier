using DAL.Utils;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Seeds
{
    public static class SupplierSeed
    {
        public static IEnumerable<Supplier> Seed()
        {
            return new List<Supplier>
            {
                new Supplier
                {
                    ID = 1,
                    CompanyName = "Exotic Liquids",
                    ContactName = "Charlotte Cooper",
                    IpAddress=IPAddress.GetLocalIPAddress()
                },
                new Supplier
                {
                    ID = 2,
                    CompanyName = "New Orleans Cajun Delights",
                    ContactName = "Shelley Burke",
                    IpAddress=IPAddress.GetLocalIPAddress()
                }
            };
        }
    }
}
