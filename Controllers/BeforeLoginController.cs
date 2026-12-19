using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [Authorize(Roles = "ProductAdmin,AccountUser,AccountAdmin,InvestAdmin,PawningAdmin")]
    public class BeforeLoginController : Controller
    {
        private readonly ILogger<BeforeLoginController> _logger;

        public BeforeLoginController(ILogger<BeforeLoginController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult LogIn() { } Code the LogIn Process here

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}
