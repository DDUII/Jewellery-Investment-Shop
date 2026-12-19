using Assignment.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assignment.Areas.Identity.Pages.Account
{
    public class UserAccountInformationModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserAccountInformationModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public List<ApplicationUser> Users { get; set; }
        public string SearchTerm { get; set; }

        public async Task OnGetAsync(string searchTerm)
        {
            var accountUsers = await _userManager.GetUsersInRoleAsync("AccountUser");
            if (!string.IsNullOrEmpty(searchTerm))
            {
                accountUsers = accountUsers.Where(u =>
                    u.Email.Contains(searchTerm) ||
                    u.FirstName.Contains(searchTerm) ||
                    u.LastName.Contains(searchTerm) ||
                    u.Id.Contains(searchTerm)
                ).ToList();
            }
            Users = accountUsers.ToList();
        }

        public async Task<IActionResult> OnPostChangeLockoutStatusAsync(string userId, bool lockoutEnabled)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.LockoutEnabled = false;
                user.LockoutEnd = null;
                await _userManager.UpdateAsync(user);

                user.LockoutEnabled = true;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChangeDisabledStatusAsync(string userId, bool accountDisabledStatus)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.AccountDisableStatus = accountDisabledStatus;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToPage();
        }
    }
}
