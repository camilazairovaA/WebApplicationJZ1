using Microsoft.AspNetCore.Mvc;
using WebApplicationJZ1.DAL;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationJZ1.Controllers
{

    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Products
                .Include(x => x.Reviews)
                .FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
