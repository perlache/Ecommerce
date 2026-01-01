using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceNET.Models;
using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace EcommerceNET.Controllers
{
    public class CommandeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommandeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Checkout()
        {
            var sessionId = HttpContext.Session.GetString("SessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                return RedirectToAction("Index", "Panier");
            }

            var items = await _context.PanierItems
                .Include(p => p.Produit)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            if (!items.Any())
            {
                return RedirectToAction("Index", "Panier");
            }

            var viewModel = new PanierViewModel
            {
                Items = items
            };

            ViewBag.CartTotal = viewModel.Total;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PasserCommande(Commande commande)
        {
            var sessionId = HttpContext.Session.GetString("SessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                return RedirectToAction("Index", "Panier");
            }

            var items = await _context.PanierItems
                .Include(p => p.Produit)
                .Where(p => p.SessionId == sessionId)
                .ToListAsync();

            if (!items.Any())
            {
                return RedirectToAction("Index", "Panier");
            }

            // Sync required properties from items to the order
            commande.DateCommande = DateTime.Now;
            commande.Total = items.Sum(i => i.Produit.Prix * i.Quantite);
            commande.Statut = "En attente";
            commande.NumeroCommande = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            foreach (var item in items)
            {
                commande.DetailsCommande.Add(new DetailCommande
                {
                    ProduitId = item.ProduitId,
                    Produit = item.Produit,
                    Quantite = item.Quantite,
                    PrixUnitaire = item.Produit.Prix
                });
            }

            _context.Add(commande);
            _context.PanierItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Confirmation), new { id = commande.Id });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _context.Commandes
                .Include(c => c.DetailsCommande)
                .ThenInclude(d => d.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
