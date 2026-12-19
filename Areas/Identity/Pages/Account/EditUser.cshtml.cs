using Assignment.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace Assignment.Areas.Identity.Pages.Account
{
    public class EditUserModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public EditUserModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public ApplicationUser User { get; set; }

        public async Task OnGetAsync(string id)
        {
            User = await _userManager.FindByIdAsync(id);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userInDb = await _userManager.FindByIdAsync(User.Id);
            if (userInDb == null)
            {
                return NotFound();
            }

            userInDb.Email = User.Email;
            userInDb.UserName = User.Email; //UserName typically mirrors Email in default Identity setup.
            userInDb.FirstName = User.FirstName;
            userInDb.LastName = User.LastName;
            userInDb.PhoneNumber = User.PhoneNumber;

            var result = await _userManager.UpdateAsync(userInDb);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            return RedirectToPage("./UserAccountInformation");
        }
    }
}
