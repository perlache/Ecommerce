using System.Diagnostics;
using EcommerceNET.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceNET.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var produits = await _context.Produits.ToListAsync();
            return View(produits);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> Acheter()
        {
            var categories = await _context.Categories
                .Include(c => c.Produits)
                .ToListAsync();

            return View(categories);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
