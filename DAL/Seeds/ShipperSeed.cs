using DAL.Utils;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Seeds
{
    public class ShipperSeed
    {
        
        public static IEnumerable<Shipper> Seed()
        {
            List<Shipper> shippers=new List<Shipper>
            {
                new Shipper
                {
                    ID = 1,
                    CompanyName = "Speedy Express",
                    PhoneNumber = "5035559831",
                    IpAddress=IPAddress.GetLocalIPAddress()
                },
                new Shipper
                {
                    ID = 2,
                    CompanyName = "United Package",
                    PhoneNumber = "5035559832",
                    IpAddress=IPAddress.GetLocalIPAddress()
                },
                new Shipper
                {
                    ID = 3,
                    CompanyName = "Federal Shipping",
                     PhoneNumber = "5035559833",
                    IpAddress=IPAddress.GetLocalIPAddress()
                }
            };
            return shippers;
        }

    }
}
