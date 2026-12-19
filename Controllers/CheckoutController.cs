using Assignment.Data;
using Assignment.Helper;
using Assignment.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using Stripe.FinancialConnections;
using Stripe.Issuing;
using System.Net.Mail;
using System.Net;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Extensions.Configuration;
using System.Security.Policy;
using MimeKit;
using System.IO;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace Assignment.Controllers
{

    [Authorize(Roles = "ProductAdmin,AccountUser")]
    public class CheckoutController : Controller
    {
        [TempData]
        public string TotalAmount { get; set; }

        private readonly ApplicationDbContext _context;

        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment, IConfiguration configuration, ILogger<CheckoutController> logger)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _logger = logger;

        }

        public IActionResult Index()
        {
            var cart = WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart");

            if (cart == null)
            {
                return RedirectToAction("UserView", "Products");
            }
            // Retrieve the email from session
            var email = HttpContext.Session.GetString("UserEmail");
            var userPoints = _context.PointSystems.FirstOrDefault(p => p.Email == email);
            var discount = 0.0m; // Decimal variable to hold the discount percentage
            var freeShipping = false; // Variable to indicate if free shipping is applicable
            var discount_true = false;
            var shippingFee = 5.0m; // Set the default shipping fee

            // Check if the user is in the Points system and assign discount and shipping accordingly
            if (userPoints != null)
            {
                switch (userPoints.Tier)
                {
                    case "Bronze":
                        break;
                    case "Silver":
                        freeShipping = true;
                        break;
                    case "Gold":
                        freeShipping = true;
                        discount_true = true;
                        discount = 0.10m; // 10% discount
                        break;
                    case "Diamond":
                        freeShipping = true;
                        discount_true = true;
                        discount = 0.30m; // 30% discount
                        break;
                }
            }
            if (freeShipping)
            {
                if (discount_true)
                {
                    shippingFee = 0.0m; // Set shipping fee to 0 if free shipping is applicable
                    ViewBag.cart = cart;
                    ViewBag.DollarAmount = cart.Sum(item => item.Product.Price * item.Quantity);
                    var totalAmountWithDiscount = ViewBag.DollarAmount * (1m - discount);
                    ViewBag.total = Math.Round(totalAmountWithDiscount, 2);

                    decimal totalDecimal = ViewBag.total;
                    decimal roundedTotal = Math.Round(totalDecimal / 10) * 10;
                    int roundedoff = Convert.ToInt32(roundedTotal);
                    ViewBag.Round = roundedoff;
                    int total = Convert.ToInt32(totalDecimal);
                    TotalAmount = total.ToString();
                    TempData["TotalAmount"] = TotalAmount;
                }
                else
                {
                    shippingFee = 0.0m; // Set shipping fee to 0 if free shipping is applicable
                    ViewBag.cart = cart;
                    ViewBag.DollarAmount = cart.Sum(item => item.Product.Price * item.Quantity);
                    ViewBag.total = ViewBag.DollarAmount;

                    decimal totalDecimal = ViewBag.total;
                    decimal roundedTotal = Math.Round(totalDecimal / 10) * 10;
                    int roundedoff = Convert.ToInt32(roundedTotal);
                    ViewBag.Round = roundedoff;
                    int total = Convert.ToInt32(totalDecimal);
                    TotalAmount = total.ToString();
                    TempData["TotalAmount"] = TotalAmount;
                }
                
            }
            else {
                ViewBag.cart = cart;
                ViewBag.DollarAmount = cart.Sum(item => item.Product.Price * item.Quantity);
                ViewBag.total = ViewBag.DollarAmount + shippingFee;

                decimal totalDecimal = ViewBag.total;
                decimal roundedTotal = Math.Round(totalDecimal / 10) * 10;
                int roundedoff = Convert.ToInt32(roundedTotal);
                ViewBag.Round = roundedoff;
                int total = Convert.ToInt32(totalDecimal);
                TotalAmount = total.ToString();
                TempData["TotalAmount"] = TotalAmount;
            }

            Random random = new Random();
            int generatedId = random.Next(1000, 9999);
            HttpContext.Session.SetInt32("GeneratedId", generatedId);
            HttpContext.Session.SetInt32("GeneratedIdFromSession", generatedId);

            List<ProductOrder> cartItems = cart.Select(item => new ProductOrder
            {
                ProdName = item.Product.Name,
                Quantity = item.Quantity,
                Total_Price = ((item.Product.Price * item.Quantity) * (discount_true ? (1m - discount) : 1m)) + (freeShipping ? 0.0m : shippingFee),
        }).ToList();

            string allProductNames = string.Empty;
            foreach (var item in cartItems)
            {
                allProductNames += item.ProdName + ", ";
            }

            // Remove the trailing comma and space
            if (!string.IsNullOrEmpty(allProductNames))
            {
                allProductNames = allProductNames.TrimEnd(',', ' ');
            }

            // Store the concatenated ProdName values in TempData or any other storage mechanism
            TempData["AllProductNames"] = allProductNames;

            HttpContext.Session.SetObjectasJson("cartItems", cartItems); // Store cart items in session

            return View();
        }




        public IActionResult Processing(string stripeToken, string stripeEmail)
        {
            // Set your Stripe secret key
            StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";
            var email = HttpContext.Session.GetString("UserEmail");
            _logger.LogInformation(email);
            var optionCust = new CustomerCreateOptions
            {
                Email = email,
                Name = "Sample Customer",
                Phone = "123456789"
            };

            var serviceCust = new CustomerService();
            Customer customer = serviceCust.Create(optionCust);

            var optionsCharge = new ChargeCreateOptions
            {
                Amount = Convert.ToInt64(TempData["TotalAmount"]) * 100,
                Currency = "SGD",
                Description = "Product Selling amount",
                Source = stripeToken,
                ReceiptEmail = email
            };

            var serviceCharge = new ChargeService();

            try
            {
                Charge charge = serviceCharge.Create(optionsCharge);
                int generatedId = HttpContext.Session.GetInt32("GeneratedId") ?? 0; // Retrieve the int value or default to 0 if not found
                Console.WriteLine(generatedId);

                int sessionGeneratedId = HttpContext.Session.GetInt32("GeneratedIdFromSession") ?? 0; // Retrieve the int value from session or default to 0 if not found
                Console.WriteLine(sessionGeneratedId);
                //var test = Convert.ToString(TempData["AllProductNames"]);

                if (generatedId != 0 && generatedId == sessionGeneratedId)
                {
                    if (charge.Status == "succeeded")
                    {
                        ViewBag.AmountPaid = charge.Amount;
                        ViewBag.Customer = customer.Name;

                        var cartItems = HttpContext.Session.GetObjectFromJson<List<ProductOrder>>("cartItems");
                        StringBuilder allProductNames = new StringBuilder();

                        foreach (var item in cartItems)
                        {
                            Random random = new Random();
                            int randomID = random.Next(1000, 9999);
                            item.OrderID = randomID;
                            allProductNames.Append(item.ProdName);
                            allProductNames.Append(", ");
                            item.Email = email; // Set the customer email on the order
                            item.Status = "Completed"; // Set the status to 'Completed'
                            item.OrderDateTime = DateTime.Now;
                            item.ReviewSubmitted = "False";
                            item.Review = null;
                            int pointsEarned = (int)(item.Total_Price / 100); // Calculate the points earned based on the total price
                            var pointSystem = _context.PointSystems.FirstOrDefault(p => p.Email == email);
                            _logger.LogInformation(email);
                            var product = _context.Products.FirstOrDefault(p => p.Name == item.ProdName);
                            if (product != null)
                            {
                                // Set the ProductID property
                                item.ProductID = product.ID;
                            }
                            else
                            {
                                // Handle the error case where no matching product was found
                            }
                            if (pointSystem == null)
                            {
                                // Create a new PointSystem entry for the user if not found
                                pointSystem = new PointSystem
                                {
                                    Email = email,
                                    Points = pointsEarned,
                                    Tier = "Bronze",
                                    Perks = "None"
                                };
                                _context.PointSystems.Add(pointSystem);
                                //error
                            }
                            else
                            {
                                // Update the existing PointSystem entry for the user
                                pointSystem.Points += pointsEarned;

                                // Check if tier change is required
                                if (pointSystem.Points >= 10 && pointSystem.Tier == "Bronze")
                                {
                                    pointSystem.Tier = "Silver";
                                    pointSystem.Perks = "Shipping fee waived";
                                    // Perform additional actions or notifications for tier change to Silver
                                }
                                else if (pointSystem.Points >= 100 && pointSystem.Tier == "Silver")
                                {
                                    pointSystem.Tier = "Gold";
                                    pointSystem.Perks = "Shipping fee waived , 10% discount";
                                    // Perform additional actions or notifications for tier change to Gold
                                }
                                else if (pointSystem.Points >= 1000 && pointSystem.Tier == "Gold")
                                {
                                    pointSystem.Tier = "Diamond";
                                    pointSystem.Perks = "Shipping fee waived , 30% discount";
                                    // Perform additional actions or notifications for tier change to Gold

                                }
                            }
                        }


                        _context.ProductOrders.AddRange(cartItems); // Add all items to the DbSet
                        _context.SaveChanges(); // Save changes after adding ProductOrder items

                        HttpContext.Session.Remove("cart");
                        HttpContext.Session.Remove("cartItems"); // Remove the cart items from session

                        TempData["AllProductNames"] = allProductNames.ToString(); // Store the concatenated product names

                        // Retrieve the necessary information for sending the email
                        string url = "https://localhost:7072/Checkout?email=" + Uri.EscapeDataString(email);

                        using (MailMessage mail = new MailMessage())
                        {
                            mail.From = new MailAddress("your-email@example.com");
                            mail.To.Add(email);
                            mail.Subject = "Purchase Confirmation";
                            Dictionary<string, string> replacements = new Dictionary<string, string>();
                            mail.Body = "<a href='{{url}}' style='background:#b78846;border:15px solid #b78846;padding:0 10px;color:#ffffff;font-family:'brandon-grotesque','Brandon Grotesque',helvetica,arial,sans-serif;text-transform:uppercase;letter-spacing:2px;font-size:16px;line-height:1.1;text-align:center;text-decoration:none;display:block;border-radius:3px;font-weight:bold' class='m_3305083137375821314button-a' target='_blank'> Email Verification </a>";
                            replacements.Add("{{url}}", url);
                            string htmlPath = @"C:\Users\YOUR_NAME\Downloads\Infocomm-Solutions-Project-master change\Views\Checkout\PurConfirm.html";
                            string htmlBody = System.IO.File.ReadAllText(htmlPath);
                            foreach (var replacement in replacements)
                            {
                                htmlBody = htmlBody.Replace(replacement.Key, replacement.Value);
                            }

                            mail.Body = htmlBody;
                            mail.IsBodyHtml = true;

                            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                            {
                                smtp.Credentials = new System.Net.NetworkCredential("your-email@example.com", "YOUR_GMAIL_APP_PASSWORD");
                                smtp.EnableSsl = true;
                                smtp.Send(mail);
                            }

                        }

                        return View("Success");
                    }
                }
            
            
                
            }


            catch (StripeException ex)
            {
                // Log the exception or display a message to the user
                Console.WriteLine($"StripeException caught: {ex.Message}");
                // Redirect the user to a error page or return a view
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }

           

            return View("Error");

        }

        //public IActionResult Processing(string stripeToken, string stripeEmail)
        //{
        //    // Set your Stripe secret key
        //    StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";

        //    var optionCust = new CustomerCreateOptions
        //    {
        //        Email = stripeEmail,
        //        Name = "Sample Customer",
        //        Phone = "123456789"
        //    };

        //    var serviceCust = new CustomerService();
        //    Customer customer = serviceCust.Create(optionCust);

        //    var optionsCharge = new ChargeCreateOptions
        //    {
        //        Amount = Convert.ToInt64(TempData["TotalAmount"]),
        //        Currency = "SGD",
        //        Description = "Product Selling amount",
        //        Source = stripeToken,
        //        ReceiptEmail = stripeEmail
        //    };

        //    var serviceCharge = new ChargeService();
        //    Charge charge = serviceCharge.Create(optionsCharge);

        //    int generatedId = HttpContext.Session.GetInt32("GeneratedId") ?? 0; // Retrieve the int value or default to 0 if not found
        //    Console.WriteLine(generatedId);

        //    if (generatedId != 0)
        //    {
        //        if (charge.Status == "succeeded")
        //        {
        //            ViewBag.AmountPaid = charge.Amount;
        //            ViewBag.Customer = customer.Name;
        //            var order = _context.ProductOrders.FirstOrDefault(po => (int)po.OrderID == generatedId);
        //            // Adjust this line if necessary

        //            if (order != null) // Make sure we found an order
        //            {
        //                order.Email = stripeEmail; // Set the customer email on the order
        //                order.Status = "Completed"; // Set the status to 'Completed'

        //                _context.SaveChanges(); // Save changes to the database
        //            }
        //        }

        //        HttpContext.Session.Remove("cart");
        //        return View("Success");
        //    }

        //    return View("Error"); // Replace "Error" with the name of the view you want to show when there is an error
        //}

        //}
        //public async Task<IActionResult> Processing(string stripeEmail, string stripeToken)
        //    {
        //        // Set your Stripe secret key
        //        StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";

        //        var options = new SessionCreateOptions
        //        {
        //            PaymentMethodTypes = new List<string> { "card" },
        //            LineItems = new List<SessionLineItemOptions>
        //        {
        //            new SessionLineItemOptions
        //            {
        //                PriceData = new SessionLineItemPriceDataOptions
        //                {
        //                    UnitAmount = Convert.ToInt32(TempData["TotalAmount"]),
        //                    Currency = "SGD",
        //                    ProductData = new SessionLineItemPriceDataProductDataOptions
        //                    {
        //                        Name = "Product",
        //                        Description = "Product Selling amount"

        //                    }
        //                },


        //                Quantity = 1,
        //            }
        //        },
        //            Mode = "payment",
        //            SuccessUrl = Url.Action("Success", "Checkout", null, protocol: HttpContext.Request.Scheme),
        //            CancelUrl = Url.Action("Cancel", "Home", null, protocol: HttpContext.Request.Scheme),
        //            CustomerEmail = stripeEmail,

        //    };
        //        ViewBag.AmountPaid = TempData["TotalAmount"];
        //        ViewBag.Customer = stripeEmail; // Assuming customer is accessible here

        //        var service = new SessionService();
        //        Session session = await service.CreateAsync(options);

        //        return new JsonResult(new { id = session.Id });
        //    }
        public IActionResult Success(string stripeEmail)
        {
          

            return View();

        }
        



    }





}

   
