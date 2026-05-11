using Microsoft.AspNetCore.Mvc;
using WebApplicationJZ1.DAL;
using Microsoft.EntityFrameworkCore;
namespace WebApplicationJZ1.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var products = _context.Products
                .Where(x => !x.IsDeleted)
                .ToList();

            return View(products);
        }
    }
}
