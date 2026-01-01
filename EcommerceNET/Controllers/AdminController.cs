using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceNET.Models;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceNET.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string AdminSessionKey = "IsAdmin";
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Check if user is logged in as admin
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString(AdminSessionKey) == "true";
        }

        // Login GET
        public IActionResult Login()
        {
            if (IsAdminLoggedIn())
            {
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // Login POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(AdminLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Username == AdminUsername && model.Password == AdminPassword)
                {
                    HttpContext.Session.SetString(AdminSessionKey, "true");
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Nom d'utilisateur ou mot de passe incorrect");
            }
            return View(model);
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(AdminSessionKey);
            return RedirectToAction("Index", "Home");
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            if (!IsAdminLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }

            ViewBag.ProductCount = await _context.Produits.CountAsync();
            ViewBag.CategoryCount = await _context.Categories.CountAsync();
            ViewBag.OrderCount = await _context.Commandes.CountAsync();
            
            var recentOrders = await _context.Commandes
                .OrderByDescending(c => c.DateCommande)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
        }

        // Product Management
        public async Task<IActionResult> Products()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            var products = await _context.Produits
                .Include(p => p.Categorie)
                .OrderByDescending(p => p.DateCreation)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> ProductCreate()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View("ProductForm", new Produit { Nom = "", Description = "", DescriptionCourte = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductCreate(Produit produit)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));
            if (ModelState.IsValid)
            {
                _context.Add(produit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Products));
            }
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View("ProductForm", produit);
        }

        public async Task<IActionResult> ProductEdit(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return NotFound();
            
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View("ProductForm", produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductEdit(int id, Produit produit)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));
            if (id != produit.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(produit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProduitExists(produit.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Products));
            }
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View("ProductForm", produit);
        }

        [HttpPost]
        public async Task<IActionResult> ProductDelete(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));
            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Products));
        }

        // Category Management
        public async Task<IActionResult> Categories()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CategoryCreate(string nom)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));
            if (!string.IsNullOrEmpty(nom))
            {
                _context.Categories.Add(new Categorie { Nom = nom });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        public async Task<IActionResult> CategoryDelete(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Categories));
        }

        // Order Management
        public async Task<IActionResult> Orders()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            var orders = await _context.Commandes.OrderByDescending(c => c.DateCommande).ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction(nameof(Login));

            var order = await _context.Commandes
                .Include(c => c.DetailsCommande)
                .ThenInclude(d => d.Produit)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (order == null) return NotFound();
            return View(order);
        }

        private bool ProduitExists(int id)
        {
            return _context.Produits.Any(e => e.Id == id);
        }
    }
}
