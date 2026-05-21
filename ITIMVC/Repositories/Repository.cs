using ITIMVC.Data;
using ITIMVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ITIContext context;

        public Repository(ITIContext context)
        {
            this.context = context;
        }

        public async Task InsertAsync(T entity)
        {
            await context.Set<T>().AddAsync(entity);
        }

        public async Task<List<T>> GetAllAsync()
        {
            List<T> values = await context.Set<T>()
                .AsNoTracking()
                .ToListAsync();

            return values;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            T? value = await context.Set<T>().FindAsync(id);

            return value;
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
