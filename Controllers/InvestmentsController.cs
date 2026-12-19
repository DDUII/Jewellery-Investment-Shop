using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment.Models;
using Assignment.Data;
using Stripe.Checkout;
using Stripe;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace Assignment.Controllers
{
	[Authorize(Roles = "AccountUser,InvestAdmin")]

	public class InvestmentsController : Controller
	{
		private readonly InvestmentContext _context;

		public InvestmentsController(InvestmentContext context)
		{
			_context = context;
		}

		// GET: Investments
		public async Task<IActionResult> Index()
		{
			return View(await _context.Investments.ToListAsync());

		}
		public async Task<IActionResult> UserIndex()
		{
			return View(await _context.Investments.ToListAsync());

		}

		public async Task<IActionResult> UserCompareIndex()
		{
			return View(await _context.Investments.ToListAsync());

		}

		public IActionResult ComparePlans(string[] planIds)
		{
			var plansToCompare = _context.Investments.Where(p => planIds.Contains(p.Id.ToString())).ToList();
			return View(plansToCompare);
		}


		public async Task<IActionResult> UserLanding()
		{
			return View();

		}
		public IActionResult Loading()
		{
			return View();
		}


		[HttpGet]
		public IActionResult Pay()
		{
			return View();  
		}

		[HttpPost]
		public async Task<IActionResult> CreateSession(decimal initialDeposit)
		{

			StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";

			var options = new SessionCreateOptions
			{
				PaymentMethodTypes = new List<string>
			{
				"card",
			},
				LineItems = new List<SessionLineItemOptions>
			{
				new SessionLineItemOptions
				{
					PriceData = new SessionLineItemPriceDataOptions
					{
						Currency = "sgd",
						ProductData = new SessionLineItemPriceDataProductDataOptions
						{
							Name = "Initial Deposit",
						},
						UnitAmount = (long)initialDeposit,  // Use the passed value
					},
					Quantity = 1,
				},
			},
				Mode = "payment",
				SuccessUrl = Url.Action("Success", "Investments", null, Request.Scheme),
				CancelUrl = Url.Action("Cancel", "Investments", null, Request.Scheme),
			};

			var service = new SessionService();
		Session session = service.Create(options);

		return Json(new { id = session.Id });
		}



		public IActionResult Success()
		{
			return View(); // Return your success view
		}

		public IActionResult Cancel()
		{
			return RedirectToAction("UserIndex");
		}




		public async Task<IActionResult> UserCalculator(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var investment = await _context.Investments
				.FirstOrDefaultAsync(m => m.Id == id);
			if (investment == null)
			{
				return NotFound();
			}

			return View(investment);

		}

		// GET: Investments/Details/5
		public async Task<IActionResult> Details(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var investment = await _context.Investments
				.FirstOrDefaultAsync(m => m.Id == id);
			if (investment == null)
			{
				return NotFound();
			}

			return View(investment);
		}

		// GET: Investments/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: Investments/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("Id,InvestmentType,Name,InitialDeposit,RegularDeposit,DepositFrequency,CompoundFrequency,NumberOfYears,AnnualInterestRate,Description,StartDate")] Investment investment)
		{
			if (ModelState.IsValid)
			{
				_context.Add(investment);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			return View(investment);
		}

		// GET: Investments/Edit/5
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var investment = await _context.Investments.FindAsync(id);
			if (investment == null)
			{
				return NotFound();
			}
			return View(investment);
		}

		// POST: Investments/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, [Bind("Id,InvestmentType,Name,InitialDeposit,RegularDeposit,DepositFrequency,CompoundFrequency,NumberOfYears,AnnualInterestRate,Description,StartDate")] Investment investment)
		{
			if (id != investment.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(investment);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!InvestmentExists(investment.Id))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(Index));
			}
			return View(investment);
		}

		// GET: Investments/Delete/5
		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var investment = await _context.Investments
				.FirstOrDefaultAsync(m => m.Id == id);
			if (investment == null)
			{
				return NotFound();
			}

			return View(investment);
		}

		// POST: Investments/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var investment = await _context.Investments.FindAsync(id);
			if (investment != null)
			{
				_context.Investments.Remove(investment);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}

		private bool InvestmentExists(int id)
		{
			return _context.Investments.Any(e => e.Id == id);
		}
	}
}
