using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceNET.Models
{
    public class Commande
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NumeroCommande { get; set; } = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Required]
        [StringLength(100)]
        [Display(Name = "Nom complet")]
        public required string NomClient { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public required string EmailClient { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Téléphone")]
        public required string TelephoneClient { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Adresse")]
        public required string AdresseLivraison { get; set; }

        [StringLength(100)]
        [Display(Name = "Ville")]
        public required string Ville { get; set; }

        [StringLength(10)]
        [Display(Name = "Code postal")]
        public required string CodePostal { get; set; }

        public string Statut { get; set; } = "En attente"; // En attente, Confirmée, Expédiée, Livrée, Annulée

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        // Navigation property
        public virtual ICollection<DetailCommande> DetailsCommande { get; set; } = new List<DetailCommande>();
    }

    public class DetailCommande
    {
        [Key]
        public int Id { get; set; }

        public int CommandeId { get; set; }
        public int ProduitId { get; set; }

        [ForeignKey("ProduitId")]
        public required virtual Produit Produit { get; set; }

        public int Quantite { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }
    }
}