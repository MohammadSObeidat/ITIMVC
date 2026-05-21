using ITIMVC.Common;
using ITIMVC.Data;
using ITIMVC.Models;
using ITIMVC.Services;
using ITIMVC.Services.Interfaces;
using ITIMVC.ViewModels.Department;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ITIMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await departmentService.GetAllAsync();

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.ErrorMessage;
                return View("Index", result.Value);
            }

            return View("Index", result.Value);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["isEdit"] = false;

            return View("FormView");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(DepartmentFormVM departmentFormVM)
        {
            ViewData["isEdit"] = false;

            if (!ModelState.IsValid)
            {
                return View("FormView", departmentFormVM);
            }

            Result result = await departmentService.CreateAsync(departmentFormVM);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(result.ErrorParamName, result.ErrorMessage);

                return View("FormView", departmentFormVM);
            }

            TempData["Success"] = "Department Added successfully";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["isEdit"] = true;

            var result = await departmentService.GetByIdAsync(id);

            if (result.IsNotFound)
            {
                TempData["Error"] = "Department not found.";
                return RedirectToAction("Index");
            }

            if (!result.IsSuccess)
            {
                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction("Index");
            }

            DepartmentFormVM departmentFormVM = new DepartmentFormVM
            {
                Id = result.Value.Id,
                Name = result.Value.Name
            };

            return View("FormView", departmentFormVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, DepartmentFormVM departmentFormVM)
        {
            ViewData["isEdit"] = true;

            if (!ModelState.IsValid)
            {
                return View("FormView", departmentFormVM);
            }

            Result result = await departmentService.UpdateAsync(id, departmentFormVM);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(result.ErrorParamName, result.ErrorMessage);
                return View("FormView", departmentFormVM);
            }

            TempData["Success"] = "Department updated successfully";

            return RedirectToAction("Index");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Result result = await departmentService.DeleteAsync(id);

            TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess
                 ? "Department deleted successfully."
                 : result.ErrorMessage;

            return RedirectToAction("Index");
        }
    }
}
