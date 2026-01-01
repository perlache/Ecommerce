using System;
using System.ComponentModel.DataAnnotations;

namespace EcommerceNET.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string MotDePasse { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Telephone { get; set; }

        [StringLength(255)]
        public string? Adresse { get; set; }

        [StringLength(100)]
        public string? Ville { get; set; }

        [StringLength(20)]
        public string? CodePostal { get; set; }

        [StringLength(100)]
        public string? Pays { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.Now;

        public DateTime? DerniereConnexion { get; set; }

        public bool EstActif { get; set; } = true;
    }
}
