using BLL.DTOs.SupplierDTOs;
using BLL.Services.Abstracts;
using DAL.Repositories;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Concretes
{
    public class SupplierService :ISupplierService
    {
        private readonly IBaseRepository<Supplier> _repository;

        public SupplierService(IBaseRepository<Supplier> baseRepository) 
        {
            _repository = baseRepository;
        }

        public async Task<List<SupplierDTO>> GetSupplierAsync()
        {
            var suppliers = _repository.GetAll();
            return suppliers.Select(x => new SupplierDTO
            {
                SupplierId = x.ID,
                CompanyName = x.CompanyName,
                ContactName = x.ContactName
            }).ToList();
        }

        public async Task<SupplierDTO> GetSupplier(int id)
        {
            var supplier = await _repository.GetById(id);
            return new SupplierDTO
            {
                SupplierId = supplier.ID,
                CompanyName = supplier.CompanyName,
                ContactName = supplier.ContactName
            };
        }

        public async Task AddSupplierAsync(AddSupplierDTO addSupplierDTO)
        {
            var supplier = new Supplier
            {
                CompanyName = addSupplierDTO.CompanyName,
                ContactName = addSupplierDTO.ContactName,
                Address = addSupplierDTO.Address,
                PhoneNumber = addSupplierDTO.PhoneNumber,
             
            };
            await _repository.CreateAsync(supplier);
        }

        public async Task UpdateSupplierAsync(UpdateSupplierDTO updateSupplierDTO)
        {
            var supplier = new Supplier
            {
                ID = updateSupplierDTO.SupplierId,
                CompanyName = updateSupplierDTO.CompanyName,
                ContactName = updateSupplierDTO.ContactName,
                Address = updateSupplierDTO.Address,
                PhoneNumber = updateSupplierDTO.PhoneNumber,
                IsActive = updateSupplierDTO.IsActive
            };
            await _repository.UpdateAsync(supplier);
        }

        public async Task DeleteSupplierAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public void DestroySupplier(int id)
        {
            _repository.Destroy(id);
        }

        public void DestroySupplierRange(List<SupplierDTO> items)
        {
            var suppliers = items.Select(x => new Supplier
            {
                ID = x.SupplierId,
                CompanyName = x.CompanyName,
                ContactName = x.ContactName
            }).ToList();
            _repository.DestroyRange(suppliers);
        }
    }
}
