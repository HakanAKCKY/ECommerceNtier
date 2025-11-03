using BLL.ServiceManagers.Abstracts;
using DAL.Repositories;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.ServiceManagers.Concretes
{
    public class ServiceManager<T> : IServiceManager<T> where T : BaseEntity
    {
        #region Dependency Injection
        private readonly IBaseRepository<T> _baseRepository;

        public ServiceManager(IBaseRepository<T> baseRepository)
        {
            _baseRepository = baseRepository;
        }
        #endregion
        public async Task CreateAsync(T entity)
        {
            try
            {
               await _baseRepository.CreateAsync(entity);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public  async Task CreateRangeAsync(List<T> entities)
        {
            try
            {
                await _baseRepository.CreateRangeAsync(entities);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                await _baseRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public async Task DeleteRangeAsync(List<T> items)
        {
            try
            {
                await _baseRepository.DeleteRangeAsync(items);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public void Destroy(int id)
        {
            try
            {
                _baseRepository.Destroy(id);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public void DestroyRange(List<T> items)
        {
            try
            {
                _baseRepository.DestroyRange(items);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }

        public List<T> GetActives()
        {
            return _baseRepository.GetActives().ToList();
        }

        public List<T> GetAll()
        {
            return _baseRepository.GetAll().ToList();
        }

        public async Task<T> GetById(int id)
        {
            return await _baseRepository.GetById(id);
        }

        public List<T> GetPassives()
        {
            return _baseRepository.GetPassives().ToList();
        }

        public async Task UpdateAsync(T entity)
        {
            try
            {
                await _baseRepository.UpdateAsync(entity);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);

            }
        }

        public async Task UpdateRangeAsync(List<T> entities)
        {
            try
            {
                await _baseRepository.UpdateRangeAsync(entities);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);

            }
        }
     




    }
}
