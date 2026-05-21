using ITIMVC.Common;
using ITIMVC.ViewModels.Employee;

namespace ITIMVC.Services.Interfaces
{
    public interface IEmployeeService
    {
        // Queries
        Task<Result<List<EmployeeListVM>>> GetAllAsync();
        Task<Result<EmployeeDetailsVM>> GetByIdAsync(int id);

        // Commands 
        Task<Result> CreateAsync(EmployeeFormVM employeeFormVM);
        Task<Result> UpdateAsync(int id, EmployeeFormVM employeeFormVM);
        Task<Result> DeleteAsync(int id);
    }
}
