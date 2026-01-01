using System.Collections.Generic;
using System.Linq;

namespace EcommerceNET.Models
{
    public class PanierViewModel
    {
        public List<PanierItem> Items { get; set; } = new List<PanierItem>();
        public decimal Total => Items.Sum(i => i.Prix * i.Quantite);
    }

    public class PanierItem
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; }
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public string ImageUrl { get; set; }
    }
}