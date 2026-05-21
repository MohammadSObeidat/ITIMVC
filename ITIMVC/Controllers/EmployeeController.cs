using ITIMVC.Common;
using ITIMVC.Services.Interfaces;
using ITIMVC.ViewModels.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ITIMVC.Controllers
{
    [Authorize(Roles ="Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService;

        public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await employeeService.GetAllAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.ErrorMessage;
                return View("Index", result.Value);
            }

            return View("Index", result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["isEdit"] = false;

            EmployeeFormVM employeeFormVM = new EmployeeFormVM();

            var result = await departmentService.GetAllAsync();

            employeeFormVM.Departments = result.Value;

            return View("FormView", employeeFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(EmployeeFormVM employeeFormVM)
        {
            ViewData["isEdit"] = false;

            if (!ModelState.IsValid)
            {
                var departments = await departmentService.GetAllAsync();

                employeeFormVM.Departments = departments.Value;

                return View("FormView", employeeFormVM);
            }

            Result result = await employeeService.CreateAsync(employeeFormVM);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(result.ErrorParamName, result.ErrorMessage);

                var departments = await departmentService.GetAllAsync();

                employeeFormVM.Departments = departments.Value;

                return View("FormView", employeeFormVM);
            }

            TempData["Success"] = "Employee Added successfully";

            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["isEdit"] = true;

           var result = await employeeService.GetByIdAsync(id);

            if (result.IsNotFound)
            {
                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction("Index");
            }

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction("Index");
            }

            EmployeeFormVM employeeFormVM = new EmployeeFormVM();
            employeeFormVM.Id = result.Value.Id;
            employeeFormVM.FirstName = result.Value.FirstName;
            employeeFormVM.LastName = result.Value.LastName;
            employeeFormVM.Salary = result.Value.Salary;
            employeeFormVM.ImageUrl = result.Value.ImageUrl;
            employeeFormVM.DepartmentId = result.Value.DepartmentId;

            var departments = await departmentService.GetAllAsync();

            employeeFormVM.Departments = departments.Value;

            return View("FormView", employeeFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, EmployeeFormVM employeeFormVM)
        {
            ViewData["isEdit"] = true;

            if (!ModelState.IsValid)
            {
                var departments = await departmentService.GetAllAsync();

                employeeFormVM.Departments = departments.Value;

                return View("FormView", employeeFormVM);
            }

            Result result = await employeeService.UpdateAsync(id, employeeFormVM);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(result.ErrorParamName, result.ErrorMessage);

                var departments = await departmentService.GetAllAsync();

                employeeFormVM.Departments = departments.Value;

                return View("FormView", employeeFormVM);
            }

            TempData["Success"] = "Employee Updated successfully";


            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Result result = await employeeService.DeleteAsync(id);

            TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess
                 ? "Employee deleted successfully."
                 : result.ErrorMessage;

            return RedirectToAction("Index");
        }
    }
}
