namespace ITIMVC.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task InsertAsync(T entity);
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        void Delete(T entity);
        Task SaveChangesAsync();
    }
}
