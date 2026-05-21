using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<RoleListVM> roles = await roleManager.Roles
                .AsNoTracking()
                .Select(r => new RoleListVM { Id = r.Id, Name = r.Name })
                .ToListAsync();

            return View(roles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["isEdit"] = false;

            return View("FormView");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(RoleFormVM model)
        {
            ViewData["isEdit"] = false;

            if (!ModelState.IsValid)
            {
                return View("FormView", model);
            }

            bool roleExists = await roleManager.RoleExistsAsync(model.Name);

            if (roleExists)
            {
                ModelState.AddModelError(model.Name, $"Role '{model.Name}' already exists.");
                return View("FormView", model);
            }

            IdentityRole role = new IdentityRole();
            role.Name = model.Name;

            var result = await roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                TempData["Success"] = $"Role '{model.Name}' created successfully.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View("FormView", model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            ViewData["isEdit"] = true;

            var role = await roleManager.FindByIdAsync(id);

            if (role is null)
            {
                TempData["Error"] = "Role not found.";
                return RedirectToAction("Index");
            }

            var formVM = new RoleFormVM { 
                Id = role.Id, 
                Name = role.Name
            };

            return View("FormView", formVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, RoleFormVM model)
        {
            ViewData["isEdit"] = true;

            if (!ModelState.IsValid)
            {
                return View("FormView", model);
            }

            var role = await roleManager.FindByIdAsync(id);

            if (role is null)
            {
                TempData["Error"] = "Role not found.";
                return RedirectToAction("Index");
            }

            // Prevent duplicate name (exclude current role from check)
            var existingRole = await roleManager.FindByNameAsync(model.Name);

            if (existingRole is not null && existingRole.Id != id)
            {
                ModelState.AddModelError(model.Name, $"Role '{model.Name}' already exists.");
                return View("FormView", model);
            }

            role.Name = model.Name;

            var result = await roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                TempData["Success"] = "Role updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View("FormView", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await roleManager.FindByIdAsync(id);

            if (role is null)
            {
                TempData["Error"] = "Role not found.";
                return RedirectToAction("Index");
            }

            var result = await roleManager.DeleteAsync(role);

            if (result.Succeeded)
            {
                TempData["Success"] = $"Role '{role.Name}' deleted successfully.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                TempData["Error"] = error.Description;
            }

            return RedirectToAction("Index");
        }
    }
}
