using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Assignment.Data;
using Assignment.Models;
using X.PagedList;
using Microsoft.AspNetCore.Authorization;

namespace Assignment.Controllers
{
    [Authorize(Roles = "ProductAdmin,AccountUser")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly IWebHostEnvironment _hostingEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> ProductOrder(int? page)
        {
            var pageNumber = page ?? 1; // If no page was specified in the querystring, default to the first page (1)
            var onePageOfProducts = await _context.ProductOrders.OrderByDescending(o => o.OrderDateTime).ToPagedListAsync(pageNumber, 10); // Will only contain 10 ProductOrders per page

            return View(onePageOfProducts);
        }
        [HttpPost]
        public async Task<IActionResult> ProductOrder(int orderId, string review, int starRating)
        {
            // Fetch the order with the given ID from the database
            var order = await _context.ProductOrders.FindAsync(orderId);
            if (order == null)
            {
                // Order not found
                return NotFound();
            }

            // Update the order's review and review submitted status
            order.Review = review;
            order.ReviewSubmitted = "True";
            order.StarRating = starRating;

            // Save the changes to the database
            _context.Update(order);
            await _context.SaveChangesAsync();

            // Redirect to the ProductOrder GET action method to show the updated list of orders
            return RedirectToAction(nameof(ProductOrder));
        }

        public async Task<IActionResult> AdminProductOrder(int? page)
        {
            var pageNumber = page ?? 1; // If no page was specified in the querystring, default to the first page (1)
            var onePageOfProducts = await _context.ProductOrders.OrderByDescending(o => o.OrderDateTime).ToPagedListAsync(pageNumber, 10); // Will only contain 10 ProductOrders per page

            return View(onePageOfProducts);
        }


        public async Task<IActionResult> UserView()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> UserProgress(int? minPoints, int? maxPoints, string tier, string sort)
        {
            IQueryable<PointSystem> progression = _context.PointSystems;

            if (!String.IsNullOrEmpty(tier))
            {
                progression = progression.Where(p => p.Tier == tier);
            }

            if (!String.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "Ascending":
                        progression = progression.OrderBy(s => s.Points);
                        break;
                    case "Descending":
                        progression = progression.OrderByDescending(s => s.Points);
                        break;
                }
            }

            return View(await progression.ToListAsync());
        }


        public async Task<IActionResult> AdminUserProgress(int? minPoints, int? maxPoints, string tier, string sort)
        {
            IQueryable<PointSystem> progression = _context.PointSystems;

            if (!String.IsNullOrEmpty(tier))
            {
                progression = progression.Where(p => p.Tier == tier);
            }

            if (!String.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "Ascending":
                        progression = progression.OrderBy(s => s.Points);
                        break;
                    case "Descending":
                        progression = progression.OrderByDescending(s => s.Points);
                        break;
                }
            }

            return View(await progression.ToListAsync());
        }



        public async Task<IActionResult> ViewDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.ID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        public async Task<IActionResult> ProductDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.Include(p => p.ProductOrders).FirstOrDefaultAsync(m => m.ID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }


        [HttpGet("Products/CreateProducts")]
        public IActionResult CreateProducts()
        {
            return View("CreateProducts");
        }


       

        [HttpPost("Products/CreateProducts")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProducts(Product product)
        {
            if (ModelState.IsValid)
            {
                // Generate a random 4-digit number for the Id
                Random random = new Random();
                int generatedId = random.Next(1000, 9999);
                product.ID = generatedId;


                string wwwRootPath = _hostingEnvironment.WebRootPath;
                string fileName = Path.GetFileNameWithoutExtension(product.Photo.FileName);
                string extension = Path.GetExtension(product.Photo.FileName);
                product.Image=fileName = fileName +DateTime.Now.ToString("yymmssfff") + extension;
                string path = Path.Combine(wwwRootPath + "/Images/", fileName);
                // Save the uploaded photo to a directory or cloud storage


                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    await product.Photo.CopyToAsync(fileStream);
                }

                // Set the photo path to the product
                
                Console.WriteLine((product.Image));
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View("CreateProducts", product);
        }



        [HttpGet("Products/EditProducts/{id}")]
        public async Task<IActionResult> EditProducts(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View("EditProducts", product);
        }

        [HttpPost("Products/EditProducts/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProducts(int id, [Bind("ID,Name,Price,Description,Photo")] Product product)
        {
            if (id != product.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing product from the database
                    var existingProduct = await _context.Products.FindAsync(id);
                    if (existingProduct == null)
                    {
                        return NotFound();
                    }

                    // Remove the existing image file from the wwwroot folder
                    string existingImagePath = Path.Combine(_hostingEnvironment.WebRootPath, "Images", existingProduct.Image);
                    if (System.IO.File.Exists(existingImagePath))
                    {
                        System.IO.File.Delete(existingImagePath);
                    }

                    // Generate a new file name for the uploaded photo
                    string fileName = Path.GetFileNameWithoutExtension(product.Photo.FileName);
                    string extension = Path.GetExtension(product.Photo.FileName);
                    string newFileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                    string newFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "Images", newFileName);

                    // Save the uploaded photo to the new file path
                    using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                    {
                        await product.Photo.CopyToAsync(fileStream);
                    }

                    // Update the product properties with the new file name
                    existingProduct.Name = product.Name;
                    existingProduct.Price = product.Price;
                    existingProduct.Description = product.Description;
                    existingProduct.Image = newFileName;

                    _context.Update(existingProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ID))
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
            return View("EditProducts", product);
        }





        // GET: Products/DeleteProducts/5
        // GET: Products/DeleteProducts/5
        [HttpGet("Products/DeleteProducts/{id}")]
        public async Task<IActionResult> DeleteProducts(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.ID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View("DeleteProducts", product); // Return DeleteProducts view
        }



        // POST: Products/DeleteProducts/5
        [HttpPost("Products/DeleteProducts/{id}"), ActionName("DeleteProducts")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Remove the image file from the wwwroot folder
            string imagePath = Path.Combine(_hostingEnvironment.WebRootPath, "Images", product.Image);
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ID == id);
        }
    }
}
