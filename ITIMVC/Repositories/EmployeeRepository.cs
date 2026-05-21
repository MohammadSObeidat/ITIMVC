using ITIMVC.Data;
using ITIMVC.Models;
using ITIMVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ITIContext context;

        public EmployeeRepository(ITIContext context)
        {
            this.context = context;
        }

        public async Task InsertAsync(Employee employee)
        {
            await context.Employees.AddAsync(employee);
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            List<Employee> employees = await context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .ToListAsync();

            return employees;
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            Employee? employee = await context.Employees
                .Include (e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            return employee;
        }

        public void Delete(Employee employee)
        {
            context.Employees.Remove(employee);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
