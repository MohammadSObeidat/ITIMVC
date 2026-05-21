using ITIMVC.Common;
using ITIMVC.Helper;
using ITIMVC.Models;
using ITIMVC.Repositories.Interfaces;
using ITIMVC.Services.Interfaces;
using ITIMVC.ViewModels.Employee;
using static System.Net.Mime.MediaTypeNames;

namespace ITIMVC.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async Task<Result> CreateAsync(EmployeeFormVM employeeFormVM)
        {
            string? image = null;

            if (employeeFormVM.Profile != null && employeeFormVM.Profile.Length > 0)
            {
                image = Upload.UploadFile("Files", employeeFormVM.Profile);
            }

            try
            {
                Employee employee = new Employee(
                    employeeFormVM.FirstName,
                    employeeFormVM.LastName,
                    employeeFormVM.Salary,
                    image,
                    employeeFormVM.DepartmentId
                );

                await employeeRepository.InsertAsync(employee);

                await employeeRepository.SaveChangesAsync();

                return Result.Success();
            }
            catch (ArgumentException ex)
            {
                return Result.Failure(ex.Message, ex.ParamName);
            }
        }

        public async Task<Result<List<EmployeeListVM>>> GetAllAsync()
        {
            try
            {
                List<Employee> employees = await employeeRepository.GetAllAsync();

                List<EmployeeListVM> employeeListVM = employees.Select(
                    e => new EmployeeListVM
                    {
                        Id = e.Id,
                        FirstName = e.FirstName,
                        LastName = e.LastName,
                        Salary = e.Salary,
                        ImageUrl = e.ImageUrl,
                        DepartmentName = e.Department.Name
                    }).ToList();

                return Result<List<EmployeeListVM>>.Success(employeeListVM);
            }
            catch (Exception ex)
            {
                return Result<List<EmployeeListVM>>.Failure("Failed to retrieve employees.");
            }
        }

        public async Task<Result<EmployeeDetailsVM>> GetByIdAsync(int id)
        {
            try
            {
                Employee? employee = await employeeRepository.GetByIdAsync(id);

                if (employee is null)
                {
                    return Result<EmployeeDetailsVM>.NotFound("Employee Not Found");
                }

                EmployeeDetailsVM employeeDetailsVM = new EmployeeDetailsVM();
                employeeDetailsVM.Id = id;
                employeeDetailsVM.FirstName = employee.FirstName;
                employeeDetailsVM.LastName = employee.LastName;
                employeeDetailsVM.Salary = employee.Salary;
                employeeDetailsVM.ImageUrl = employee.ImageUrl;
                employeeDetailsVM.DepartmentName = employee.Department.Name;
                employeeDetailsVM.DepartmentId = employee.DepartmentId;

                return Result<EmployeeDetailsVM>.Success(employeeDetailsVM);
            }
            catch (Exception ex)
            {
                return Result<EmployeeDetailsVM>.Failure("Failed to retrieve employee.");
            }
        }

        public async Task<Result> UpdateAsync(int id, EmployeeFormVM employeeFormVM)
        {
            Employee? employee = await employeeRepository.GetByIdAsync(id);

            if (employee is null)
            {
                return Result.Failure("Employee not found.");
            }

            try
            {
                employee.UpdateName(employeeFormVM.FirstName, employeeFormVM.LastName);
                employee.UpdateSalary(employeeFormVM.Salary);
                employee.UpdateDepartment(employeeFormVM.DepartmentId);

                if (employeeFormVM.Profile != null && employeeFormVM.Profile.Length > 0)
                {
                    Upload.RemoveFile("Files", employee.ImageUrl);

                    string newImage = Upload.UploadFile("Files", employeeFormVM.Profile);

                    employee.UpdateImage(newImage);
                }

                await employeeRepository.SaveChangesAsync();

                return Result.Success();
            }
            catch (ArgumentException ex)
            {
                return Result.Failure(ex.Message, ex.ParamName);
            }
        }

        public async Task<Result> DeleteAsync(int id)
        {
            Employee? employee = await employeeRepository.GetByIdAsync(id);

            if (employee is null)
            {
                return Result.Failure("Employee not found.");
            }

            Upload.RemoveFile("Files", employee.ImageUrl);

            employeeRepository.Delete(employee);


            await employeeRepository.SaveChangesAsync();

            return Result.Success();
        }
    }
}
