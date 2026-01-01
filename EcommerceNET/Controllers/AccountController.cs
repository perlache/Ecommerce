using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceNET.Models;
using System.Security.Cryptography;
using System.Text;

namespace EcommerceNET.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string UserSessionKey = "UserId";
        private const string UserNameSessionKey = "UserName";

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper method to hash passwords
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Check if user is logged in
        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32(UserSessionKey).HasValue;
        }

        // Get current user ID
        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32(UserSessionKey);
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                    return View(model);
                }

                // Create new user
                var user = new User
                {
                    Nom = model.Nom,
                    Prenom = model.Prenom,
                    Email = model.Email,
                    MotDePasse = HashPassword(model.MotDePasse),
                    Telephone = model.Telephone,
                    DateInscription = DateTime.Now,
                    EstActif = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Auto login after registration
                HttpContext.Session.SetInt32(UserSessionKey, user.Id);
                HttpContext.Session.SetString(UserNameSessionKey, $"{user.Prenom} {user.Nom}");

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        // GET: Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var hashedPassword = HashPassword(model.MotDePasse);
                var user = await _context.Users.FirstOrDefaultAsync(u => 
                    u.Email == model.Email && u.MotDePasse == hashedPassword && u.EstActif);

                if (user != null)
                {
                    // Update last login
                    user.DerniereConnexion = DateTime.Now;
                    await _context.SaveChangesAsync();

                    // Set session
                    HttpContext.Session.SetInt32(UserSessionKey, user.Id);
                    HttpContext.Session.SetString(UserNameSessionKey, $"{user.Prenom} {user.Nom}");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Email ou mot de passe incorrect");
            }

            return View(model);
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(UserSessionKey);
            HttpContext.Session.Remove(UserNameSessionKey);
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return RedirectToAction(nameof(Login));
            }

            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Account/Edit
        public async Task<IActionResult> Edit()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
            {
                return RedirectToAction(nameof(Login));
            }

            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Account/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User model)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue || userId.Value != model.Id)
            {
                return RedirectToAction(nameof(Login));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _context.Users.FindAsync(model.Id);
                    if (user != null)
                    {
                        user.Nom = model.Nom;
                        user.Prenom = model.Prenom;
                        user.Telephone = model.Telephone;
                        user.Adresse = model.Adresse;
                        user.Ville = model.Ville;
                        user.CodePostal = model.CodePostal;
                        user.Pays = model.Pays;

                        await _context.SaveChangesAsync();
                        
                        // Update session name
                        HttpContext.Session.SetString(UserNameSessionKey, $"{user.Prenom} {user.Nom}");
                        
                        return RedirectToAction(nameof(Profile));
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    ModelState.AddModelError("", "Une erreur s'est produite lors de la mise à jour");
                }
            }

            return View(model);
        }
    }
}
