using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.Areas.Admin.Viewmodels.Product;
using Pronia.DAL;
using Pronia.Models;
using Pronia.Utilities.Image;
namespace Pronia.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _db;

        public ProductController(IWebHostEnvironment env, AppDbContext db)
        {
            _env = env;
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products
                .Include(p => p.Tags)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Tags = await _db.Tags.ToListAsync();
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            ViewBag.Tags = await _db.Tags.ToListAsync();

            if (!ModelState.IsValid) return View(productVM);
            //ViewBag.Tags = await _db.Tags.ToListAsync();
            Product product = new Product()
            {
                Title = productVM.Title,
                Price = productVM.Price,

            };

            if (productVM.TagIds is not null)
            {
                product.Tags = await _db.Tags.Where(t => productVM.TagIds.Contains(t.Id)).ToListAsync();

            }
            if (!productVM.ImageFile.ContentType.Contains("image/"))
            if (productVM.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View(productVM);
            }

            if (!ModelState.IsValid)
            {

                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(productVM);
            }

            
            product.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }

        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Tags = await _db.Tags.ToListAsync();

            Product product = await _db.Products
             .Include(p => p.Tags)
             .FirstOrDefaultAsync(p => p.Id == id);

            UpdateProductVM productVM = new UpdateProductVM()
            {
                Id = product.Id,
                Title = product.Title,
                Price = product.Price,
                TagIds = product.Tags.Select(t => t.Id).ToList()
            };

            return View(productVM);

        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM productVM)
        {
            if (!ModelState.IsValid) return View();
            ViewBag.Tags = await _db.Tags.ToListAsync();

            Product oldProduct = await _db.Products
             .Include(p => p.Tags)
             .FirstOrDefaultAsync(p => p.Id == productVM.Id);

            oldProduct.Title = productVM.Title;
            oldProduct.Price = productVM.Price;

            oldProduct.Tags.Clear();
            if (productVM.TagIds is not null)
            {
                oldProduct.Tags = await _db.Tags.Where(t => productVM.TagIds.Contains(t.Id)).ToListAsync();
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Restore(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
