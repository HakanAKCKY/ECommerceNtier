using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs.CartDTOs
{
    public class CartItemDTO
    {
        public CartItemDTO()
        {
            Quantity = 1;
        }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { 
            get
            {
                return Quantity * UnitPrice;
            }
        }
    }
}
