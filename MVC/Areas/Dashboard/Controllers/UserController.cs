using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Entities.AppUsers;

namespace MVC.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    public class UserController : Controller
    {
        private readonly RoleManager<AppUserRole> _roleManager;

        public UserController(RoleManager<AppUserRole> roleManager)
        {
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Role()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Role(AppUserRole appUserRole)
        {
            if (!ModelState.IsValid)
            {
                return View(appUserRole);
            }

            var result = await _roleManager.CreateAsync(appUserRole);
            if (result.Succeeded)
            {
                TempData["Success"] = "Role created successfully.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(appUserRole);
        }
    }
}
