using Microsoft.AspNetCore.Mvc;
using WebApplicationJZ1.DAL;
using WebApplicationJZ1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationJZ1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context,
                                 IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var products = _context.Products
                .Where(x => !x.IsDeleted)
                .ToList();

            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            string fileName = Guid.NewGuid() + product.ImageFile.FileName;

            string path = Path.Combine(_env.WebRootPath,
                "assets/img",
                fileName);

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                product.ImageFile.CopyTo(stream);
            }

            product.ImageUrl = fileName;

            _context.Products.Add(product);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.IsDeleted = true;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}

