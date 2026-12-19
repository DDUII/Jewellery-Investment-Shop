using Assignment.Data;
using Assignment.Helper;
using Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [Authorize(Roles = "AccountUser")]
    public class CartController : Controller
    {
        private ApplicationDbContext _context;
        public CartController (ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var cart = WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart");
            if (cart == null)
            {
                return RedirectToAction("UserView", "Products");
            }

            var email = HttpContext.Session.GetString("UserEmail");
            var userPoints = _context.PointSystems.FirstOrDefault(p => p.Email == email);
            var discount = 0.0m;
            var shippingFee = 5.0m;
            var discount_true = false;
            var freeShipping = false;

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
                        discount = 0.10m;
                        break;
                    case "Diamond":
                        freeShipping = true;
                        discount_true = true;
                        discount = 0.30m;
                        break;
                }
            }

            ViewBag.cart = cart;
            ViewBag.DollarAmount = cart.Sum(item => item.Product.Price * item.Quantity);

            if (freeShipping)
            {
                shippingFee = 0.0m;
            }

            if (discount_true)
            {
                var totalAmountWithDiscount = ViewBag.DollarAmount * (1m - discount);
                ViewBag.total = Math.Round(totalAmountWithDiscount, 2);
            }
            else
            {
                ViewBag.total = ViewBag.DollarAmount;
            }

            ViewBag.shippingFee = shippingFee;
            ViewBag.discount = discount_true ? discount : 0.0m;

            decimal totalAmountWithShipping = ViewBag.total + ViewBag.shippingFee;
            ViewBag.totalWithShipping = totalAmountWithShipping;

            int total = Convert.ToInt32(totalAmountWithShipping);
            string TotalAmount = total.ToString();
            TempData["TotalAmount"] = TotalAmount;

            return View();
        }

        public async Task<IActionResult> Buy(int Id, int quantity)
        {
            //    ProductModelproductModel = new ProductModel();
            var pet = _context.Products.FirstOrDefault(m => m.ID == Id);


            if (WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart") == null)
            {
                List<SelectedProduct> cart = new List<SelectedProduct>();
                cart.Add(new SelectedProduct { Product = await _context.Products.FindAsync(Id), Quantity = quantity });
                WorkingWithSession.SetObjectasJson(HttpContext.Session, "cart", cart);
            }
            else
            {
                List<SelectedProduct> cart = WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart");
                int index = IsExist(Id);
                if (index != -1)
                {
                    cart[index].Quantity += quantity;
                }
                else
                {
                    cart.Add(new SelectedProduct { Product = await _context.Products.FindAsync(Id), Quantity = quantity });
                }
                WorkingWithSession.SetObjectasJson(HttpContext.Session, "cart", cart);
            }
            return RedirectToAction("Index");
        }


        private int IsExist(int Id)
        {
            List<SelectedProduct> cart = WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart");
            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i].Product.ID.Equals(Id))
                {
                    return i;
                }
            }
            return -1;
        }
        public IActionResult Remove(int Id)
        {
            List<SelectedProduct> cart = WorkingWithSession.GetObjectFromJson<List<SelectedProduct>>(HttpContext.Session, "cart");
            int index = IsExist(Id);
            if (index != -1)
            {
                cart.RemoveAt(index);
            }
            WorkingWithSession.SetObjectasJson(HttpContext.Session, "cart", cart);
            return RedirectToAction("Index");
        }

    }
}
