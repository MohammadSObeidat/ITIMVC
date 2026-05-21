using ITIMVC.Models;

namespace ITIMVC.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task InsertAsync(Employee employee);
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        void Delete(Employee employee);
        Task SaveChangesAsync();
    }
}
