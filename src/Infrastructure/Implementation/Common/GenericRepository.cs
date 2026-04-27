
using Application.Contracts.Common;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Implementation.Common
{
    public abstract class GenericRepository<T>(AppDbContext appDbContext) : IGenericRepository<T> where T : class
    {
        public async Task<T> AddAsync(T entity)
        {
            await appDbContext.Set<T>().AddAsync(entity);
            appDbContext.SaveChanges();
            return entity;
        }

        public void Delete(T entity)
        {
            appDbContext.Set<T>().Remove(entity);
            appDbContext.SaveChanges();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await appDbContext.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(string id)
        {
            var t = await appDbContext.Set<T>().FindAsync(id);
            if (t == null)
            {
                throw new Exception("Activity not found");
            }
            return t;

        }

        public async Task UpdateAsync(T entity)
        {
            var t = await appDbContext.Set<T>().FindAsync(entity);
            if (t == null)
            {
                throw new Exception("Activity not found");
            }
            await Task.FromResult(appDbContext.Set<T>().Update(entity));

            appDbContext.SaveChanges();
        }
    }
}
