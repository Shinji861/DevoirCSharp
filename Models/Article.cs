namespace DevoirCSharp.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public int Quantité { get; set; }
        public decimal PrixUnitaire { get; set; }
    }
}
