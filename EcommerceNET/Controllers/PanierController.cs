using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceNET.Models;

namespace EcommerceNET.Controllers
{
    public class PanierController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PanierController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sessionId = GetSessionId();
            var items = await _context.PanierItems
                .Include(p => p.Produit)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            var viewModel = new PanierViewModel
            {
                Items = items
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            var item = await _context.PanierItems.FindAsync(request.ItemId);
            if (item != null)
            {
                item.Quantite = request.Quantite;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Remove([FromBody] RemoveItemRequest request)
        {
            var item = await _context.PanierItems.FindAsync(request.ItemId);
            if (item != null)
            {
                _context.PanierItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return Ok();
        }

        public async Task<IActionResult> GetCartCount()
        {
            var sessionId = GetSessionId();
            var count = await _context.PanierItems
                .Where(p => p.SessionId == sessionId)
                .SumAsync(i => i.Quantite);
            return Json(new { count });
        }

        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] AddToCartRequest request)
        {
            var sessionId = GetSessionId();
            var item = await _context.PanierItems
                .FirstOrDefaultAsync(p => p.SessionId == sessionId && p.ProduitId == request.ProduitId);

            if (item == null)
            {
                item = new PanierItem
                {
                    SessionId = sessionId,
                    ProduitId = request.ProduitId,
                    Produit = null!, // EF will handle this
                    Quantite = request.Quantite
                };
                _context.PanierItems.Add(item);
            }
            else
            {
                item.Quantite += request.Quantite;
            }

            await _context.SaveChangesAsync();

            var cartCount = await _context.PanierItems
                .Where(p => p.SessionId == sessionId)
                .SumAsync(i => i.Quantite);

            return Json(new { success = true, cartCount });
        }

        private string GetSessionId()
        {
            var sessionId = HttpContext.Session.GetString("SessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("SessionId", sessionId);
            }
            return sessionId;
        }

        public class AddToCartRequest
        {
            public int ProduitId { get; set; }
            public int Quantite { get; set; }
        }

        public class UpdateQuantityRequest
        {
            public int ItemId { get; set; }
            public int Quantite { get; set; }
        }

        public class RemoveItemRequest
        {
            public int ItemId { get; set; }
        }
    }
}
