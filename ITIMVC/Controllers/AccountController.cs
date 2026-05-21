using ITIMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ITIMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }

            try
            {
                ApplicationUser user = new ApplicationUser(registerVM.Address);
                user.Email = registerVM.Email;
                user.UserName = registerVM.Email;
                //user.PasswordHash = registerVM.Password;

                var result = await userManager.CreateAsync(user, registerVM.Password);

                if (result.Succeeded)
                {
                    // Add Role
                    await userManager.AddToRoleAsync(user, "Admin");

                    TempData["Success"] = "Register Succsessfuly";

                    return RedirectToAction("Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(registerVM);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(ex.ParamName, ex.Message);

                return View(registerVM);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            bool? user = HttpContext?.User?.Identity?.IsAuthenticated;

            if (user != null && user == true)
            {
                return RedirectToAction("Index", "Department");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
            {
                return View(loginVM);
            }

            var user = await userManager.FindByEmailAsync(loginVM.Email);

            if (user == null)
            {
                TempData["Error"] = "Invalid Email or Password";
                return View(loginVM);
            }

            var result = await signInManager.PasswordSignInAsync(
                user,
                loginVM.Password,
                loginVM.RememberMe,
                false
                );

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Department");
            }

            TempData["Error"] = "Invalid Email or Password";
            return View(loginVM);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}
