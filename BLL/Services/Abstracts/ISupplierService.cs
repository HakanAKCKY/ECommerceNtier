using BLL.DTOs.SupplierDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Abstracts
{
    public interface ISupplierService
    {
        Task<List<SupplierDTO>> GetSupplierAsync();
        Task<SupplierDTO> GetSupplier(int id);
        Task AddSupplierAsync(AddSupplierDTO addSupplierDTO);
        Task UpdateSupplierAsync(UpdateSupplierDTO updateSupplierDTO);
        Task DeleteSupplierAsync(int id);
        void DestroySupplier(int id);
        void DestroySupplierRange(List<SupplierDTO> items);
    }
}
