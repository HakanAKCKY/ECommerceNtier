using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IBaseRepository<T> where T: BaseEntity
    {
       
        //List
        IQueryable<T> GetAll();
        IQueryable<T> GetActives();
        IQueryable<T> GetPassives();



        //Created
        Task CreateAsync(T entity);
        Task CreateRangeAsync(List<T> entities);

        //Get
        Task<T> GetById(int id);
     

        //Updated
        Task UpdateAsync(T entity);
        Task UpdateRangeAsync(List<T> entities);


        //Deleted
        Task DeleteAsync(int id); //veri silinmeyecek aslında güncelleme yapılacak.
        Task DeleteRangeAsync(List<T> items);

        void Destroy(int id); //bu metot sadece yönetici tarafında aktif olacak.
        void DestroyRange(List<T> items);
    }
}
