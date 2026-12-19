using System;
using System.Threading.Tasks;
using Assignment.Areas.Identity.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace AuthSystem.Areas.Identity.Pages.Account.Manage
{
    public class DisablePersonalDataModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<DisablePersonalDataModel> _logger;

        public DisablePersonalDataModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<DisablePersonalDataModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        public bool AccountDisableStatus { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            // Set the AccountDisableStatus to true
            user.AccountDisableStatus = true;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Unexpected error occurred disabling the account with ID '{user.Id}'.");
            }

            _logger.LogInformation("User with ID '{UserId}' disabled their account.", user.Id);

            // Sign out the user and redirect to the login page
            await _signInManager.SignOutAsync();
            TempData["StatusMessage"] = "Your account has been disabled. Please contact the administrator to re-enable your account.";

            return RedirectToPage("/Account/Login");
        }
    }
}
