using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superstore.Areas.Identity.Data;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
    [Authorize(Roles = SD.Role_Company)]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StaffController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;

        }

        public async Task< IActionResult> Index(string searchString)
        {
            var users = await _context.applicationUsers.Cast<ApplicationUser>().ToListAsync();
            var user=from m in users select m;
            if (!string.IsNullOrEmpty(searchString))
            {
                user = user.Where(s=>s.FirstName!.ToUpper().Contains(searchString.ToUpper()));
            }
            return View(user);
        }
        public async Task<IActionResult> AssignRole()
        {
            var users = await _userManager.Users.ToListAsync();
            var roles = await _roleManager.Roles.ToListAsync();
            var viewModel = new RoleAssVm
            {
                Users = users,
                Roles = roles
            };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(RoleAssVm model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                var role = await _roleManager.FindByNameAsync(model.RoleName);
                if (user != null && role != null)
                {
                    var result = await _userManager.AddToRoleAsync(user, role.Name);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Role Addition failed");
                    }
                }
            }
            var users = await _userManager.Users.ToListAsync();
            var roles = await _roleManager.Roles.ToListAsync();
            model.Roles = roles;
            model.Users = users;
            return View(model);
        }

    }
}
