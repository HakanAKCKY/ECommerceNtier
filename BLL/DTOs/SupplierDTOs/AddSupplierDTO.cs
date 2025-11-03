using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs.SupplierDTOs
{
   
    public class AddSupplierDTO
    {
        [Display(Name ="Şirket Ad")]
        public string CompanyName { get; set; }

        [Display(Name = "Çalışan Ad")]
        public string ContactName { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Telefon No")]
        public string? PhoneNumber { get; set; }
    }
}
