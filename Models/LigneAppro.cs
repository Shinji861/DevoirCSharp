namespace DevoirCSharp.Models
{
    public class LigneAppro
    {
        public int Id { get; set; }
        public string ArticleNom { get; set; } = "";
        public int Quantité { get; set; }
        public decimal PrixUnitaire { get; set; }
        public decimal Montant => Quantité * PrixUnitaire;
    }
}
