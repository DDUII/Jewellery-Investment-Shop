using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Assignment.Areas.Identity.Data;
using Assignment.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Areas.Identity.Pages.Account
{
    public class AdminLoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AdminLoginModel> _logger;
        private readonly AuthDbContext _dbContext;

        public AdminLoginModel(SignInManager<ApplicationUser> signInManager, ILogger<AdminLoginModel> logger, AuthDbContext dbContext)
        {
            _signInManager = signInManager;
            _logger = logger;
            _dbContext = dbContext;
        }

        [BindProperty]
        public AdminLogin Input { get; set; }

        public class AdminLogin
        {
            [Required]
            [EmailAddress]
            public string Admin_Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Admin_Password { get; set; }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/Home/AdminIndex");

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(Input.Admin_Email, Input.Admin_Password, false, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    var user = await _signInManager.UserManager.FindByEmailAsync(Input.Admin_Email);
                    if (user != null)
                    {
                        bool isAdmin = await _signInManager.UserManager.IsInRoleAsync(user, "ProductAdmin") ||
                                       await _signInManager.UserManager.IsInRoleAsync(user, "InvestAdmin") ||
                                       await _signInManager.UserManager.IsInRoleAsync(user, "PawningAdmin") ||
                                       await _signInManager.UserManager.IsInRoleAsync(user, "AccountAdmin");

                        if (!isAdmin)
                        {
                            await _signInManager.SignOutAsync(); // Sign out the user immediately
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                            return Page();
                        }
                        _logger.LogInformation("Admin logged in.");
                        HttpContext.Session.SetString("UserEmail", Input.Admin_Email);
                        return LocalRedirect(returnUrl);
                    }
                }
                else
                {
                    _logger.LogInformation("Invalid login attempt.");
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }

            return Page();
        }


    }
}
