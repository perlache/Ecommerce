using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcommerceNET.Models
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est requis")]
        [StringLength(50, ErrorMessage = "Le nom ne peut dépasser 50 caractères")]
        [Display(Name = "Nom de la catégorie")]
        public required string Nom { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        public virtual ICollection<Produit>? Produits { get; set; }
    }
}