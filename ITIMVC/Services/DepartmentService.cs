using Humanizer;
using ITIMVC.Common;
using ITIMVC.Models;
using ITIMVC.Repositories;
using ITIMVC.Repositories.Interfaces;
using ITIMVC.Services.Interfaces;
using ITIMVC.ViewModels.Department;
using NuGet.Protocol.Core.Types;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ITIMVC.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IRepository<Department> repository;

        private readonly IDepartmentRepository departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository, IRepository<Department> repository)
        {
            this.departmentRepository = departmentRepository;
            this.repository = repository;
        }

        public async Task<Result> CreateAsync(DepartmentFormVM departmentFormVM)
        {
            try
            {
                Department department = new Department(departmentFormVM.Name);

                //await departmentRepository.InsertAsync(department);
                await repository.InsertAsync(department);

                //await departmentRepository.SaveChangesAsync();
                 await repository.SaveChangesAsync();

                return Result.Success();
            }
            catch (ArgumentException ex)
            {
                return Result.Failure(ex.Message, ex.ParamName);
            }
        }

        public async Task<Result<List<DepartmentListVM>>> GetAllAsync()
        {
            try
            {
                List<Department> departments = await departmentRepository.GetAllAsync();

                List<DepartmentListVM> departmentsVM = departments.Select(
                    d => new DepartmentListVM
                    {
                        Id = d.Id,
                        Name = d.Name,
                    }
                ).ToList();

                return Result<List<DepartmentListVM>>.Success(departmentsVM);
            }
            catch (Exception ex)
            {
                return Result<List<DepartmentListVM>>.Failure("Failed to retrieve departments.");
            }
        }

        public async Task<Result<DepartmentDetailsVM>> GetByIdAsync(int id)
        {
            try
            {
                Department? department = await departmentRepository.GetByIdAsync(id);

                if (department is null)
                {
                    return Result<DepartmentDetailsVM>.NotFound("Department Not Found");
                }

                DepartmentDetailsVM departmentVM = new DepartmentDetailsVM();
                departmentVM.Id = department.Id;
                departmentVM.Name = department.Name;

                return Result<DepartmentDetailsVM>.Success(departmentVM);
            }
            catch (Exception ex)
            {
                return Result<DepartmentDetailsVM>.Failure("Failed to retrieve department.");
            }
        }

        public async Task<Result> UpdateAsync(int id, DepartmentFormVM departmentFormVM)
        {
            Department? department = await departmentRepository.GetByIdAsync(id);

            if (department is null)
            {
                return Result.Failure("Department not found.");
            }

            try
            {
                department.UpdateName(departmentFormVM.Name);

                await departmentRepository.SaveChangesAsync();

                return Result.Success();
            }
            catch (ArgumentException ex)
            {
                return Result.Failure(ex.Message, ex.ParamName);
            }
        }

        public async Task<Result> DeleteAsync(int id)
        {
            Department? department = await departmentRepository.GetByIdAsync(id);

            if (department is null)
            {
                return Result.Failure("Department not found.");
            }

            departmentRepository.Delete(department);

            await departmentRepository.SaveChangesAsync();

            return Result.Success();
        }
    }
}
