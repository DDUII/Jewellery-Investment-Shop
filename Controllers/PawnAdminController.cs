using Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;

namespace Assignment.Controllers
{
    [Authorize(Roles = "PawningAdmin")]
    public class PawnAdminController : Controller
    {
        private readonly EliteDbContext _context;
        public PawnAdminController(EliteDbContext context)
        {
            _context = context;
        }

        public void SendMailOffer(string amount, string interest, string duration, string Email)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("your-email@example.com");
            mail.Subject = "Congraluations! Elite Equities has made an offer! ";
            string htmlBody = "<html><body><p>Hello, <strong>Customer</strong>!</p>" +
                "</br>" +
                "<p> Elite Equties has made an offer at these terms:<p></br>"
                + "<p> Amount(SGD): " + amount + "</br>"
                + "<p> Interest Rate(%): " + interest + "</br>"
                + "<p> Duration Months(%): " + duration + "</br>"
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
        public IActionResult RetrievePawn()
        {
            List<AllPawn> items = _context.AllPawns.ToList();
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

        [HttpGet]
        public IActionResult Offer(int id)
        {
            var item = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);
            return View("OfferPortal", item);
        }

        [HttpPost]
        public IActionResult OfferProcess(int pawnId, string offerAmount, string interestRate, string durationMonth)
        {
            string emailID = null;
            var existingPawn = _context.AllPawns.FirstOrDefault(p => p.PawnId == pawnId);

            if (existingPawn != null)
            {
                if (existingPawn.Category == "Bag")
                {
                    var getMailId = _context.BagPawns.FirstOrDefault(p => p.PawnId == pawnId);
                    emailID = getMailId?.Email;
                }
                else if (existingPawn.Category == "Watch")
                {
                    var item = _context.WatchPawns.FirstOrDefault(p => p.PawnId == pawnId);
                    emailID = item?.Email;
                }
                else if (existingPawn.Category == "Jewellery")
                {
                    var item = _context.JewelleryPawns.FirstOrDefault(p => p.PawnId == pawnId);
                    emailID = item?.Email;
                }

                existingPawn.OfferAmount = offerAmount;
                existingPawn.InterestRate = interestRate;
                existingPawn.DurationMonth = durationMonth;
                existingPawn.LastModified = DateTime.Now;
                existingPawn.Status = "Elite Equities Offered";
                int duration = Convert.ToInt32(durationMonth);
                decimal principal = Convert.ToDecimal(offerAmount);
                decimal interestRateDecimal = Convert.ToDecimal(interestRate) / 100;

                decimal interest = principal * interestRateDecimal * duration;
                existingPawn.TotalAmount = (principal + interest).ToString();

                if (emailID != null)
                {
                    SendMailOffer(existingPawn.OfferAmount, existingPawn.InterestRate, existingPawn.DurationMonth, emailID);
                }

                _context.SaveChanges();
            }

            return RedirectToAction("RetrievePawn");
        }

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var item = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);
            return View("UpdateStatus", item);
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

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            string emailID = null;
            var existingPawn = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);
            if (existingPawn != null)
            {
                if (existingPawn.Category == "Bag")
                {
                    var getMailId = _context.BagPawns.FirstOrDefault(p => p.PawnId == id);
                    emailID = getMailId?.Email;
                }
                else if (existingPawn.Category == "Watch")
                {
                    var item = _context.WatchPawns.FirstOrDefault(p => p.PawnId == id);
                    emailID = item?.Email;
                }
                else if (existingPawn.Category == "Jewellery")
                {
                    var item = _context.JewelleryPawns.FirstOrDefault(p => p.PawnId == id);
                    emailID = item?.Email;
                }

                SendMailStatusUpdate(status, id.ToString(), emailID);
                existingPawn.Status = status;
                existingPawn.LastModified = DateTime.Now;
                _context.SaveChanges();
            }

            // Redirect to a success page or perform any other necessary actions
            return RedirectToAction("RetrievePawn");
        }

        [HttpGet]
        public IActionResult Archive(int id, ArchivedRecord model)
        {
            var existingPawn = _context.AllPawns.FirstOrDefault(p => p.PawnId == id);
            var task = _context.AllPawns.Find(id);
            model.PawnId = id;
            model.ItemName = existingPawn.ItemName;
            model.Category = existingPawn.Category;
            model.OfferAmount = existingPawn.OfferAmount;
            model.InterestRate = existingPawn.InterestRate;
            model.DurationMonth = existingPawn?.DurationMonth;
            _context.ArchivedRecords.Add(model);
            _context.AllPawns.Remove(task);
            _context.SaveChanges();
            return RedirectToAction("RetrievePawn");
        }
    }
}

