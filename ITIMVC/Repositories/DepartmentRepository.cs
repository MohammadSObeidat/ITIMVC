using ITIMVC.Data;
using ITIMVC.Models;
using ITIMVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ITIMVC.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ITIContext context;
        public DepartmentRepository(ITIContext context)
        {
            this.context = context;
        }

        public async Task InsertAsync(Department department)
        {
            await context.Departments.AddAsync(department);
        }

        public async Task<List<Department>> GetAllAsync()
        {
            List<Department> departments = await context.Departments
                .AsNoTracking()
                .ToListAsync();

            return departments;
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            Department? department = await context.Departments.FindAsync(id);

            return department;
        }

        public void Delete(Department department)
        {
            context.Departments.Remove(department);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
