using Bilet17.Areas.AdminPanel.ViewModel;
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet17.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        public MemberController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Products>productss=_context.products.Where(x=>!x.IsDeleted).ToList();  
            return View(productss);

        }
        public IActionResult Create()
        {
            return View();  
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            Products newMember = new Products
            {
                ImageURL= vm.ImageURL,
                Name= vm.Name,  
                Title= vm.Title,
                Description= vm.Description

            };
            
            await _context.products.AddAsync(newMember);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");


            
        }
        public IActionResult Update()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Update(UpdateVM vm)
        {
            if (!ModelState.IsValid) { 
              return View(vm);  
            
            }
            Products products = _context.products.FirstOrDefault(x => x.Id == vm.ID);
            if (products == null)
            {
                return NotFound();
            }
            products.ImageURL = vm.ImageURL;
            products.Name = vm.Name;    
            products.Title = vm.Title;  
            products.Description = vm.Description;  

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            var product = _context.products.FirstOrDefault(x => x.Id == id);
            if (product == null) {
                return BadRequest("Salam");
            }
            _context.products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        }
}
