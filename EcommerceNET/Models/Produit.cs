using EcommerceNET.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceNET.Models
{
    public class Produit
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut dépasser 100 caractères")]
        [Display(Name = "Nom du produit")]
        public required string Nom { get; set; }

        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public required string Description { get; set; }

        [StringLength(200)]
        [Display(Name = "Description courte")]
        public required string DescriptionCourte { get; set; }

        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0.01, 10000, ErrorMessage = "Le prix doit être entre 0.01 et 10000")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Prix promotionnel")]
        public decimal? PrixPromotionnel { get; set; }

        [Display(Name = "En stock")]
        public int Stock { get; set; } = 0;

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Catégorie")]
        public int CategorieId { get; set; }

        [ForeignKey("CategorieId")]
        public virtual Categorie? Categorie { get; set; }

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [Display(Name = "Mis à jour le")]
        public DateTime? DateModification { get; set; }

        [Display(Name = "Est en vedette")]
        public bool EstEnVedette { get; set; } = false;

        [Display(Name = "Est actif")]
        public bool EstActif { get; set; } = true;
    }
}