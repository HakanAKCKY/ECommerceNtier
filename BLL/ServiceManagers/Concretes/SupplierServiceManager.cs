using BLL.DTOs.SupplierDTOs;
using BLL.ServiceManagers.Abstracts;
using DAL.Context;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.ServiceManagers.Concretes
{
    public class SupplierServiceManager : ServiceManager<Supplier>, ISupplierServiceManager
    {
        private readonly IBaseRepository<Supplier> _repository;

        public SupplierServiceManager(IBaseRepository<Supplier> baseRepository) : base(baseRepository) 
        {
            _repository = baseRepository;
        }

        public async Task<SupplierDTO> GetSupplier(int id)
        {
            var supplierDTO = await _repository.GetById(id);

            return new SupplierDTO
            {
                SupplierId = supplierDTO.ID,
                CompanyName = supplierDTO.CompanyName,
                ContactName = supplierDTO.ContactName,

            };
        }

        public async Task<List<SupplierDTO>> GetSupplierAsync()
        {
            var supplierDTO =_repository.GetAll().Select(x => new SupplierDTO
            {
                SupplierId = x.ID,
                CompanyName = x.CompanyName,
                ContactName = x.ContactName,
            }).ToList();

            return supplierDTO;
        }

       
    }
}
