using System;
using System.Collections.Generic;

namespace DevoirCSharp.Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        public string Référence { get; set; } = "";
        public DateTime Date { get; set; }
        public string Status { get; set; } = "";
        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }
        public List<Article> Articles { get; set; } = new List<Article>();
        public decimal MontantTotal { get; set; }
        public string Observations { get; set; } = "";
    }
}

