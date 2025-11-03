using BLL.DTOs.SupplierDTOs;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.ServiceManagers.Abstracts
{
    public interface ISupplierServiceManager : IServiceManager<Supplier>
    {
        //Burada sadece tedarikçi temsil eden özel metotlar tanımlanır.
        Task <List<SupplierDTO>> GetSupplierAsync();

        Task<SupplierDTO> GetSupplier(int id);
        
    }
}
