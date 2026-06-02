using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet17.Controllers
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
            List<Products>productss=_context.products.Where(x=>!x.IsDeleted).ToList();
            return View(productss);
        }
    }
}
