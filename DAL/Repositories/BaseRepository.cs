using DAL.Context;
using DAL.Utils;
using Microsoft.EntityFrameworkCore;
using Model.Entities;



namespace DAL.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly EcommerceContext _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(EcommerceContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }


        public async Task CreateAsync(T entity)
        {

            //IPadress çağrılacak.
            entity.IpAddress=IPAddress.GetLocalIPAddress();
            _dbSet.Add(entity);
           await _context.SaveChangesAsync();
        }

        public async Task CreateRangeAsync(List<T> entities)
        {
          _dbSet.AddRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            //silmek istenilen entity içerisinde bulunan isActive false olarak. istek Update'e gönderilecek.
            T entity =await GetById(id);
            entity.IsActive = false;
            await UpdateAsync(entity);

        }

        public async Task DeleteRangeAsync(List<T> items)
        {
            foreach (var item in items)
            {
                item.IsActive = false;
            }
            await UpdateRangeAsync(items);
        }

        public async void Destroy(int id)
        {
            T deleted=await GetById(id);
            _dbSet.Remove(deleted);
            await _context.SaveChangesAsync();
        }

        public async void DestroyRange(List<T> items)
        {
            foreach(var item in items)
            {
                _dbSet.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public IQueryable<T> GetActives()
        {
            return _dbSet.Where(x=>x.IsActive==true);
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet;
        }

        public async Task<T> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public IQueryable<T> GetPassives()
        {
            return  _dbSet.Where(x => x.IsActive == false);
        }

        public async Task UpdateAsync(T entity)
        {
            entity.ModifiedDate=DateTime.Now;
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync(List<T> entities)
        {
            foreach (var entity in entities)
            {
                entity.ModifiedDate = DateTime.Now;
              _dbSet.Update(entity);
            }
            await _context.SaveChangesAsync();
        }
    }
}
