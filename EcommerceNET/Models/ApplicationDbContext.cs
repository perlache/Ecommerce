using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EcommerceNET.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produit> Produits { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<PanierItem> PanierItems { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<DetailCommande> DetailsCommande { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);

            // Données de test - Catégories
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Apple", Description = "iPhones et accessoires Apple" },
                new Categorie { Id = 2, Nom = "Samsung", Description = "Smartphones Galaxy et accessoires" },
                new Categorie { Id = 3, Nom = "Google", Description = "Pixel phones et écosystème Google" },
                new Categorie { Id = 4, Nom = "Xiaomi", Description = "Smartphones au meilleur rapport qualité/prix" },
                new Categorie { Id = 5, Nom = "Accessoires", Description = "Coques, chargeurs et écouteurs" }
            );

            // Données de test - Produits
            modelBuilder.Entity<Produit>().HasData(
                // Apple
                new Produit
                {
                    Id = 1,
                    Nom = "iPhone 15 Pro Max",
                    Description = "Le titane forge le design. La puce A17 Pro change la donne. Un système photo pro plus polyvalent que jamais.",
                    DescriptionCourte = "Titane. A17 Pro. 48 Mpx.",
                    Prix = 1479.00m,
                    CategorieId = 1,
                    Stock = 50,
                    EstEnVedette = true,
                    ImageUrl = "/images/products/iphone-15-pro-max.png",
                    EstActif = true
                },
                new Produit
                {
                    Id = 2,
                    Nom = "iPhone 15",
                    Description = "Dynamic Island. Appareil photo principal 48 Mpx. Design résistant en aluminium et verre teinté.",
                    DescriptionCourte = "Superbe. Puissant. Durable.",
                    Prix = 969.00m,
                    CategorieId = 1,
                    Stock = 100,
                    EstEnVedette = false,
                    ImageUrl = "/images/products/iphone-15.png",
                    EstActif = true
                },

                // Samsung
                new Produit
                {
                    Id = 3,
                    Nom = "Samsung Galaxy S24 Ultra",
                    Description = "L'ère de l'IA mobile est là. Avec Galaxy AI, de nouvelles façons de créer, de se connecter et de communiquer s'ouvrent à vous.",
                    DescriptionCourte = "Galaxy AI est là.",
                    Prix = 1469.00m,
                    CategorieId = 2,
                    Stock = 45,
                    EstEnVedette = true,
                    ImageUrl = "/images/products/samsung-s24-ultra.png",
                    EstActif = true
                },
                new Produit
                {
                    Id = 4,
                    Nom = "Samsung Galaxy Z Flip5",
                    Description = "Le smartphone pliable qui tient dans votre poche. Écran externe plus grand, expérience selfie améliorée.",
                    DescriptionCourte = "Rejoignez le côté Flip.",
                    Prix = 1199.00m,
                    CategorieId = 2,
                    Stock = 30,
                    PrixPromotionnel = 999.00m,
                    EstEnVedette = true,
                    ImageUrl = "/images/products/samsung-z-flip5.png",
                    EstActif = true
                },

                // Google
                new Produit
                {
                    Id = 5,
                    Nom = "Google Pixel 8 Pro",
                    Description = "Le téléphone conçu par Google. Il est équipé de la puce Google Tensor G3 et de l'IA Google pour des photos et vidéos incroyables.",
                    DescriptionCourte = "La magie Google, en version Pro.",
                    Prix = 1099.00m,
                    CategorieId = 3,
                    Stock = 60,
                    EstEnVedette = true,
                    ImageUrl = "/images/products/pixel-8-pro.png",
                    EstActif = true
                },

                // Xiaomi
                new Produit
                {
                    Id = 6,
                    Nom = "Xiaomi 13T Pro",
                    Description = "Système photo professionnel Leica. Charge HyperCharge 120W. Écran CrystalRes AMOLED 144Hz.",
                    DescriptionCourte = "Le chef-d'œuvre en point de mire.",
                    Prix = 799.00m,
                    CategorieId = 4,
                    Stock = 80,
                    ImageUrl = "/images/products/xiaomi-13t-pro.png",
                    EstActif = true
                },

                // Accessoires
                new Produit
                {
                    Id = 7,
                    Nom = "AirPods Pro (2ᵉ gén)",
                    Description = "Jusqu'à 2x plus de réduction active du bruit. Transparence adaptative. Audio spatial personnalisé.",
                    DescriptionCourte = "Une redéfinition du son.",
                    Prix = 279.00m,
                    CategorieId = 5,
                    Stock = 150,
                    EstEnVedette = false,
                     ImageUrl = "/images/products/airpods-pro-2.png",
                     EstActif = true
                 },
                new Produit
                {
                    Id = 8,
                    Nom = "AirPods (3ᵉ gén)",
                    Description = "Audio spatial avec suivi dynamique des mouvements de la tête. Égalisation adaptative.",
                    DescriptionCourte = "Tout frais. Tout magique.",
                    Prix = 199.00m,
                    CategorieId = 5,
                    Stock = 120,
                     ImageUrl = "/images/products/airpods-3.png",
                     EstActif = true
                 },
                 // New Highlights
                 new Produit
                 {
                     Id = 10,
                     Nom = "iPad Air",
                     Description = "Maintenant suralimenté par la puce M3. Écran Liquid Retina immersif de 11 ou 13 pouces.",
                     DescriptionCourte = "M3. Liquid Retina. Polyvalence.",
                     Prix = 699.00m,
                     CategorieId = 1,
                     Stock = 75,
                     EstEnVedette = true,
                     ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?q=80&w=800",
                     EstActif = true
                 },
                 new Produit
                 {
                     Id = 11,
                     Nom = "Apple Watch Series 11",
                     Description = "La façon ultime de surveiller votre santé. Plus de capteurs, plus de puissance, plus de vie.",
                     DescriptionCourte = "Santé. Fitness. Connectivité.",
                     Prix = 449.00m,
                     CategorieId = 5,
                     Stock = 120,
                     EstEnVedette = true,
                     ImageUrl = "https://images.unsplash.com/photo-1546868871-7041f2a55e12?q=80&w=800",
                     EstActif = true
                 }
            );
        }
    }
}