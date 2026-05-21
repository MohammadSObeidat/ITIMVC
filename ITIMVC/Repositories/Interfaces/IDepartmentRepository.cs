using ITIMVC.Models;

namespace ITIMVC.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task InsertAsync(Department department);
        Task<List<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        void Delete(Department department);
        Task SaveChangesAsync();
    }
}
