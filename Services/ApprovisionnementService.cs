using System;
using System.Collections.Generic;
using System.Linq;
using DevoirCSharp.Models;

namespace DevoirCSharp.Services
{
    public class ApprovisionnementService
    {
        private List<Approvisionnement> approvisionnements = new List<Approvisionnement>();
        private List<Fournisseur> fournisseurs = new List<Fournisseur>();
        private List<Article> articles = new List<Article>();

        public ApprovisionnementService()
        {
            // Initialiser les fournisseurs
            fournisseurs.Add(new Fournisseur { Id = 1, Nom = "Textiles Dakar SARL" });
            fournisseurs.Add(new Fournisseur { Id = 2, Nom = "Mercerie Centrale" });

            // Initialiser les articles
            articles.Add(new Article { Id = 1, Nom = "Tissu Cire", PrixUnitaire = 5000 });
            articles.Add(new Article { Id = 2, Nom = "Fil à coudre", PrixUnitaire = 1000 });

            // Ajouter des données de test
            var appro1 = new Approvisionnement
            {
                Id = 1,
                Référence = "APP-2023-001",
                Date = new DateTime(2023, 4, 15),
                Status = "Reçu",
                FournisseurId = 1,
                Fournisseur = fournisseurs[0],
                Articles = new List<Article> { new Article { Id = 1, Nom = "Tissu Cire", Quantité = 10, PrixUnitaire = 5000 } },
                MontantTotal = 50000
            };
            approvisionnements.Add(appro1);

            var appro2 = new Approvisionnement
            {
                Id = 2,
                Référence = "APP-2023-002",
                Date = new DateTime(2023, 4, 10),
                Status = "Reçu",
                FournisseurId = 2,
                Fournisseur = fournisseurs[1],
                Articles = new List<Article> { new Article { Id = 2, Nom = "Fil à coudre", Quantité = 5, PrixUnitaire = 1000 } },
                MontantTotal = 5000
            };
            approvisionnements.Add(appro2);
        }

        public List<Approvisionnement> ListerApprovisionnements()
        {
            return approvisionnements;
        }

        public List<Approvisionnement> RechercherApprovisionnementsParDate(DateTime dateDebut, DateTime dateFin)
        {
            return approvisionnements.Where(app => app.Date >= dateDebut && app.Date <= dateFin).ToList();
        }

        public List<Fournisseur> ObtenirFournisseurs()
        {
            return fournisseurs;
        }

        public List<Article> ObtenirArticles()
        {
            return articles;
        }

        public void AjouterApprovisionnement(Approvisionnement appro)
        {
            appro.Id = approvisionnements.Count + 1;
            approvisionnements.Add(appro);
        }
    }
}
