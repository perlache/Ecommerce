using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceNET.Models
{
    public class PanierItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string SessionId { get; set; }

        [Required]
        public int ProduitId { get; set; }

        [ForeignKey("ProduitId")]
        public required virtual Produit Produit { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "La quantité doit être entre 1 et 100")]
        public int Quantite { get; set; } = 1;

        public DateTime DateAjout { get; set; } = DateTime.Now;
    }
}