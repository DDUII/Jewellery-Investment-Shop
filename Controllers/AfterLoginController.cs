using Assignment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using Stripe.Checkout;
using Stripe;
using Microsoft.AspNetCore.Authorization;

namespace Assignment.Controllers
{
    [Authorize(Roles = "AccountUser")]
    public class AfterLoginController : Controller
    {
        private readonly EliteDbContext _context;
        public string imageUrl;

        public AfterLoginController(EliteDbContext context)
        {
            _context = context;
        }

        public IActionResult SuccessCreation()
        {
            return View();
        }

        public int IDGen()
        {
            Random random = new Random();
            int randomNumber = random.Next(100_000_000, 999_999_999);
            return randomNumber;
        }

        public int TIDGen()
        {
            Random random = new Random();
            int randomNumber = random.Next(100_000, 999_999);
            return randomNumber;
        }

        public void SendMailCreation(int id, string Name, string Email)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("your-email@example.com");
            mail.Subject = "Elite Equities Confirmation of Pawn Item " + id;
            string htmlBody = "<html><body><p>Hello, <strong>" + Name + "</strong>!</p>" +
                "</br>" +
                "<p> This is the confirmation number of your application to Pawn your item at Elite Equities " + id + "</body></html>";
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
            mail.AlternateViews.Add(htmlView);
            mail.To.Add(Email);

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.Credentials = new NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
            smtpClient.EnableSsl = true;
            smtpClient.Send(mail);
            smtpClient.UseDefaultCredentials = false;
        }

        [HttpGet]
        public IActionResult Bag()
        {
            BagPawn model = new BagPawn();
            return View(model);
        }

        [HttpPost]
        public IActionResult Bag(BagPawn bagPawn, IFormFile imageFile, AllPawn newPawn)
        {
            int id = 0;
            bool idExists = true;
            while (idExists)
            {
                id = IDGen();
                var existingBagPawn = _context.AllPawns.FirstOrDefault(b => b.PawnId == id);
                if (existingBagPawn == null)
                {
                    idExists = false;
                    bagPawn.PawnId = id;
                }
            }
            var email = HttpContext.Session.GetString("UserEmail");
            bagPawn.Name = "Sample Customer";
            bagPawn.Email = email;
            bagPawn.Nric = "S0000000A";
            bagPawn.PhoneNumber = "80000000";
            bagPawn.Category = "Bag";
            bagPawn.Brand = Request.Form["Brand"];
            bagPawn.ItemName = Request.Form["itemName"];
            bagPawn.Condition = Request.Form["condition"];
            bagPawn.HaveAuthenticityCard = Request.Form.ContainsKey("haveAuthenticityCard") ? "true" : "false";
            bagPawn.HaveDustBag = Request.Form.ContainsKey("haveDustBag") ? "true" : "false";
            bagPawn.HaveOriginalBox = Request.Form.ContainsKey("haveOriginalBox") ? "true" : "false";
            bagPawn.HaveReceipt = Request.Form.ContainsKey("haveReceipt") ? "true" : "false";
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = id.ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(fileStream);
                }
                bagPawn.ItemImage = "/Images/" + fileName;
            }
            _context.BagPawns.Add(bagPawn);
            _context.SaveChanges();
            newPawn.PawnId = id;
            newPawn.Email = email;
            newPawn.ItemName = Request.Form["itemName"];
            newPawn.Category = "Bag";
            newPawn.Status = "Record Created";
            newPawn.LastModified = DateTime.Now;
            _context.AllPawns.Add(newPawn);
            _context.SaveChanges();
            SendMailCreation(id, bagPawn.Name, bagPawn.Email);
            return RedirectToAction("SuccessCreation");
        }

        [HttpGet]
        public IActionResult Watch()
        {
            WatchPawn model = new WatchPawn();
            return View(model);
        }

        [HttpPost]
        public IActionResult Watch(WatchPawn model, IFormFile imageFile, AllPawn newPawn)
        {
            int id = 0;
            bool idExists = true;
            while (idExists)
            {
                id = IDGen();
                var existingWatchPawn = _context.AllPawns.FirstOrDefault(b => b.PawnId == id);
                if (existingWatchPawn == null)
                {
                    idExists = false;
                    model.PawnId = id;
                }
            }
            var email = HttpContext.Session.GetString("UserEmail");
            model.Name = "Sample Customer";
            model.Email = email;
            model.Nric = "S0000000A";
            model.PhoneNumber = "80000000";
            model.Category = "Watch";
            model.Brand = Request.Form["Brand"];
            model.ItemName = Request.Form["itemName"];
            model.Condition = Request.Form["condition"];
            model.HaveAuthenticityCard = Request.Form.ContainsKey("haveAuthenticityCard") ? "true" : "false";
            model.HaveDustBag = Request.Form.ContainsKey("haveDustBag") ? "true" : "false";
            model.HaveOriginalBox = Request.Form.ContainsKey("haveOriginalBox") ? "true" : "false";
            model.HaveReceipt = Request.Form.ContainsKey("haveReceipt") ? "true" : "false";
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = id.ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(fileStream);
                }
                model.ItemImage = "/Images/" + fileName;
            }
            _context.WatchPawns.Add(model);
            _context.SaveChanges();
            newPawn.PawnId = id;
            newPawn.Email = email;
            newPawn.ItemName = Request.Form["itemName"];
            newPawn.Category = "Watch";
            newPawn.Status = "Record Created";
            newPawn.LastModified = DateTime.Now;
            _context.AllPawns.Add(newPawn);
            _context.SaveChanges();
            SendMailCreation(id, model.Name, model.Email);
            return RedirectToAction("SuccessCreation");
        }

        public double PrintGoldPrice()
        {
            string apiUrl = "https://api.metalpriceapi.com/v1/latest?api_key=YOUR_METALPRICE_API_KEY&base=SGD&currencies=XAU";

            using (var client = new WebClient())
            {
                string response = client.DownloadString(apiUrl);
                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(response);
                string goldPrice = json.rates.XAU.ToString();
                return Convert.ToDouble(goldPrice);
            }
        }

        public double priceCalcultor(string gram)
        {
            double OneOunce = 1 / PrintGoldPrice();
            double perGm = OneOunce / 28.3495;
            double totalprice = Convert.ToDouble(gram) * perGm;
            return totalprice;
        }

        [HttpGet]
        public async Task<IActionResult> Jewellery()
        {
            JewelleryPawn model = new JewelleryPawn();
            return View(model);
        }

        [HttpGet]
        public JsonResult CalculatePrice(string gram)
        {
            double totalprice = priceCalcultor(gram); // Assuming this method is in the same controller

            return Json(new { totalPrice = totalprice });
        }

        [HttpPost]
        public IActionResult Jewellery(JewelleryPawn model, IFormFile imageFile, AllPawn newPawn)
        {
            int id = 0;
            bool idExists = true;
            while (idExists)
            {
                id = IDGen();
                var existingJewelleryPawn = _context.AllPawns.FirstOrDefault(b => b.PawnId == id);
                if (existingJewelleryPawn == null)
                {
                    idExists = false;
                    model.PawnId = id;
                }
            }
            var email = HttpContext.Session.GetString("UserEmail");
            model.Name = "Sample Customer";
            model.Email = email;
            model.Nric = "S0000000A";
            model.PhoneNumber = "80000000";
            model.Category = "Jewellery";
            model.JewelleryType = Request.Form["JewelleryType"];
            model.ItemBrand = Request.Form["Brand"];
            model.GoldType = Request.Form["GoldType"];
            model.Weight = Request.Form["Weight"];
            model.Condition = Request.Form["Condition"];
            model.HaveCertificate = Request.Form.ContainsKey("HaveCertificate") ? "true" : "false";
            model.HaveReceipt = Request.Form.ContainsKey("HaveReceipt") ? "true" : "false";
            model.HaveJewelleryBox = Request.Form.ContainsKey("HaveJewelleryBox") ? "true" : "false";
            model.HaveAuthenticityCard = Request.Form.ContainsKey("HaveAuthenticityCard") ? "true" : "false";
            model.ItemDescription = Request.Form["Description"];
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = id.ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", fileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(fileStream);
                }
                model.ItemImage = "/Images/" + fileName;
            }
            _context.JewelleryPawns.Add(model);
            _context.SaveChanges();
            newPawn.PawnId = id;
            newPawn.Email = email;
            newPawn.ItemName = Request.Form["Brand"] + " " + Request.Form["JewelleryType"];
            newPawn.Category = "Jewellery";
            newPawn.Status = "Record Created";
            newPawn.LastModified = DateTime.Now;
            _context.AllPawns.Add(newPawn);
            _context.SaveChanges();
            SendMailCreation(id, model.Name, model.Email);
            return RedirectToAction("SuccessCreation");
        }

        [HttpGet]
        public async Task<ActionResult> CustomerView()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            List<AllPawn> items = _context.AllPawns.Where(p => p.Email == email).ToList();
            return View(items);
        }

        [HttpGet]
        public IActionResult Details(int id, string category)
        {
            if (category == "Bag")
            {
                var item = _context.BagPawns.FirstOrDefault(p => p.PawnId == id);
                return View("DetailsBag", item);
            }
            else if (category == "Watch")
            {
                var item = _context.WatchPawns.FirstOrDefault(p => p.PawnId == id);
                return View("DetailsWatch", item);
            }
            else if (category == "Jewellery")
            {
                var item = _context.JewelleryPawns.FirstOrDefault(p => p.PawnId == id);
                return View("DetailsJewellery", item);
            }
            return NotFound();
        }

        public void SendMailStatusUpdate(string status, string id, string Email)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("your-email@example.com");
            mail.Subject = "[Important] Status Update ";
            string htmlBody = "<html><body><p>Hello, <strong>Customer</strong>!</p>" +
                "</br>" +
                "<p>Current Status of Pawn " + id + ": " + status + "<p></br>"
                + "</body></html>";
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
            mail.AlternateViews.Add(htmlView);
            mail.To.Add(Email);

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.Credentials = new NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
            smtpClient.EnableSsl = true;
            smtpClient.Send(mail);
            smtpClient.UseDefaultCredentials = false;
        }

        [HttpGet]
        public IActionResult AcceptOffer(int id)
        {
            var offer = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);
            return View(offer);
        }

        [HttpPost]
        public IActionResult AcceptOffer(int id, string decision)
        {
            var offer = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);

            if (offer == null)
            {
                return NotFound();
            }

            if (decision == "Accept")
            {
                offer.Status = "Processing";
            }
            else if (decision == "Decline")
            {
                offer.Status = "Cancelled";
            }

            _context.Update(offer);
            _context.SaveChanges();
            SendMailStatusUpdate(offer.Status, offer.PawnId.ToString(), offer.Email);

            return RedirectToAction("CustomerView");
        }

        [HttpGet]
        public IActionResult Repayment(int id)
        {
            List<Repayment> repayments = _context.Repayments.Where(r => r.PawnId == id).ToList();
            decimal totalPaid = repayments.Sum(r => Convert.ToDecimal(r.AmountPaid));
            ViewBag.TotalPaid = Math.Round(totalPaid, 2);
            var pawn = _context.AllPawns.SingleOrDefault(p => p.PawnId == id);
            ViewBag.TotalAmount = Math.Round(Convert.ToDecimal(pawn.TotalAmount), 2);
            decimal remaaining = Convert.ToDecimal(pawn.TotalAmount) - totalPaid;
            ViewBag.remaining = Math.Round(remaaining, 2);
            ViewBag.id = id;
            return View(repayments);
        }

        [HttpGet]
        public IActionResult Back()
        {
            return RedirectToAction("CustomerView");
        }

        [HttpGet]
        public IActionResult Pay(int id, decimal totalpaid, decimal totalAmount, decimal remaining)
        {
            ViewBag.PawnId = id;
            return View();
        }

        public class PaymentRequest
        {
            public decimal Amount { get; set; }
            public int PawnId { get; set; }
        }

        [HttpPost]
        public IActionResult CreateCheckoutSession([FromBody] PaymentRequest paymentRequest)
        {
            StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";
            decimal amount = paymentRequest.Amount;
            int pawnId = paymentRequest.PawnId;
            var productOptions = new ProductCreateOptions
            {
                Name = "Custom Product",
                Type = "service"
            };

            var productService = new ProductService();
            var product = productService.Create(productOptions);
            var priceOptions = new PriceCreateOptions
            {
                UnitAmountDecimal = amount * 100,
                Currency = "sgd",
                Product = product.Id
            };
            var priceService = new PriceService();
            Price price;
            try
            {
                price = priceService.Create(priceOptions);
            }
            catch (StripeException ex)
            {
                return Json(new { error = ex.Message });
            }
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = price.Id,
                Quantity = 1
            }
        },
                Mode = "payment",
                SuccessUrl = $"https://localhost:44353/AfterLogin/PaymentSuccessPage?pawnId={pawnId}&amtPaid={amount}",
                CancelUrl = "https://localhost:44353/AfterLogin/CustomerView"
            };
            var service = new SessionService();
            var session = service.Create(options);
            return Json(new { id = session.Id });
        }

        [HttpGet]
        public IActionResult PaymentSuccessPage([FromQuery] int pawnId, decimal amtPaid)
        {
            ViewBag.PawnId = pawnId;
            ViewBag.amtPaid = amtPaid;

            var model = new Repayment();
            model.PaidDate = DateTime.Now;
            model.PawnId = pawnId;
            model.AmountPaid = amtPaid.ToString();
            model.TransactionId = TIDGen();
            _context.Repayments.Add(model);
            _context.SaveChanges();

            List<Repayment> repayments = _context.Repayments.Where(r => r.PawnId == pawnId).ToList();
            decimal totalPaid = repayments.Sum(r => Convert.ToDecimal(r.AmountPaid));
            var pawn = _context.AllPawns.SingleOrDefault(p => p.PawnId == pawnId);
            decimal remaaining = Convert.ToDecimal(pawn.TotalAmount) - totalPaid;
            if (remaaining == 0)
            {
                var newPawn = _context.AllPawns.SingleOrDefault(p => p.PawnId == pawnId);
                newPawn.Status = "Repaid";
                _context.Update(newPawn);
                _context.SaveChanges();
                SendMailStatusUpdate("Repaid", pawnId.ToString(), newPawn.Email);
            }

            return View();
        }

    }
}
