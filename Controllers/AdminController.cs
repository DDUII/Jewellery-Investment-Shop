using Assignment.Areas.Identity.Data;
using Assignment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Assignment.Controllers
{
    [Authorize(Roles = "AccountAdmin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> UserAccountCreationChart(string range = "yearly", int? year = null)
        {
            DateTime startDate, endDate;
            endDate = DateTime.UtcNow;

            if (!year.HasValue)
            {
                year = endDate.Year;
            }

            startDate = new DateTime(year.Value, 1, 1);
            endDate = new DateTime(year.Value, 12, 31);

            var usersWithinDateRange = await _userManager.Users
                .Where(u => u.CreationDate >= startDate && u.CreationDate <= endDate)
                .ToListAsync();

            var accountUsers = new List<ApplicationUser>();
            foreach (var user in usersWithinDateRange)
            {
                if (await _userManager.IsInRoleAsync(user, "AccountUser"))
                {
                    accountUsers.Add(user);
                }
            }

            List<UserCreationDateModel> groupedData;

            if (range == "monthly")
            {
                groupedData = accountUsers
                    .GroupBy(u => new DateTime(u.CreationDate.Year, u.CreationDate.Month, 1))
                    .Select(g => new UserCreationDateModel { Date = g.Key, Count = g.Count() })
                    .OrderBy(g => g.Date)
                    .ToList();

                // Ensure all months are represented
                for (int month = 1; month <= 12; month++)
                {
                    var date = new DateTime(year.Value, month, 1);
                    if (!groupedData.Any(g => g.Date == date))
                    {
                        groupedData.Add(new UserCreationDateModel { Date = date, Count = 0 });
                    }
                }
                groupedData = groupedData.OrderBy(g => g.Date).ToList();
            }
            else
            {
                groupedData = accountUsers
                    .GroupBy(u => u.CreationDate.Date)
                    .Select(g => new UserCreationDateModel { Date = g.Key, Count = g.Count() })
                    .OrderBy(g => g.Date)
                    .ToList();
            }

            ViewBag.Year = year.HasValue ? year.Value : DateTime.UtcNow.Year;
            ViewBag.Range = range;

            return View(groupedData);
        }

    }
}
