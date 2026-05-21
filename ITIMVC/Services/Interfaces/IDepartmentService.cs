using ITIMVC.Common;

namespace ITIMVC.Services.Interfaces
{
    public interface IDepartmentService
    {
        // Queries 
        Task<Result<List<DepartmentListVM>>> GetAllAsync();
        Task<Result<DepartmentDetailsVM>> GetByIdAsync(int id);

        // Commands 
        Task<Result> CreateAsync(DepartmentFormVM departmentFormVM);
        Task<Result> UpdateAsync(int id, DepartmentFormVM departmentFormVM);
        Task<Result> DeleteAsync(int id);
    }
}
