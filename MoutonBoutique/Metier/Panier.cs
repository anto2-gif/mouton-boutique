using System;
using System.Collections.Generic;
using System.Linq;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Panier de la commande en cours.
    ///
    /// Classe métier indépendante de l'interface : elle gère les lignes,
    /// les quantités, le contrôle du stock et le total. L'interface ne fait
    /// qu'afficher son contenu et appeler ses méthodes.
    /// </summary>
    public class Panier
    {
        private readonly List<LigneCommande> lignes = new List<LigneCommande>();

        /// <summary>Lignes du panier (lecture seule).</summary>
        public IReadOnlyList<LigneCommande> Lignes
        {
            get { return lignes; }
        }

        /// <summary>Nombre de lignes distinctes.</summary>
        public int NombreLignes
        {
            get { return lignes.Count; }
        }

        /// <summary>Nombre total d'articles (somme des quantités).</summary>
        public int NombreArticles
        {
            get { return lignes.Sum(l => l.Quantite); }
        }

        /// <summary>Montant total du panier.</summary>
        public decimal Total
        {
            get { return lignes.Sum(l => l.SousTotal); }
        }

        /// <summary>Vrai si le panier ne contient aucune ligne.</summary>
        public bool EstVide
        {
            get { return lignes.Count == 0; }
        }

        /// <summary>
        /// Ajoute un produit au panier, ou augmente sa quantité s'il y est déjà.
        /// </summary>
        /// <param name="stockDisponible">Stock réel du produit (contrôle)</param>
        public void Ajouter(int idProduit, string nom, decimal prixUnitaire, int quantite,
                            int stockDisponible)
        {
            if (quantite <= 0)
            {
                throw new ArgumentException("La quantité doit être supérieure à zéro.");
            }

            LigneCommande existante = lignes.FirstOrDefault(l => l.IdProduit == idProduit);
            int quantiteDemandee = quantite + (existante == null ? 0 : existante.Quantite);

            if (quantiteDemandee > stockDisponible)
            {
                throw new InvalidOperationException(
                    "Stock insuffisant : il reste " + stockDisponible +
                    " article(s) en stock pour \"" + nom + "\".");
            }

            if (existante == null)
            {
                lignes.Add(new LigneCommande
                {
                    IdProduit = idProduit,
                    Nom = nom,
                    PrixUnitaire = prixUnitaire,
                    Quantite = quantite,
                    StockDisponible = stockDisponible
                });
            }
            else
            {
                existante.Quantite = quantiteDemandee;
                existante.StockDisponible = stockDisponible;
            }
        }

        /// <summary>
        /// Modifie la quantité d'une ligne déjà présente.
        /// </summary>
        public void ModifierQuantite(int idProduit, int nouvelleQuantite, int stockDisponible)
        {
            LigneCommande ligne = lignes.FirstOrDefault(l => l.IdProduit == idProduit);

            if (ligne == null)
            {
                return;
            }

            if (nouvelleQuantite <= 0)
            {
                lignes.Remove(ligne);
                return;
            }

            if (nouvelleQuantite > stockDisponible)
            {
                throw new InvalidOperationException(
                    "Stock insuffisant : il reste " + stockDisponible + " article(s) en stock.");
            }

            ligne.Quantite = nouvelleQuantite;
            ligne.StockDisponible = stockDisponible;
        }

        /// <summary>Supprime une ligne du panier.</summary>
        public void Supprimer(int idProduit)
        {
            LigneCommande ligne = lignes.FirstOrDefault(l => l.IdProduit == idProduit);

            if (ligne != null)
            {
                lignes.Remove(ligne);
            }
        }

        /// <summary>Vide entièrement le panier.</summary>
        public void Vider()
        {
            lignes.Clear();
        }

        /// <summary>Quantité déjà présente pour un produit (0 s'il est absent).</summary>
        public int QuantiteDe(int idProduit)
        {
            LigneCommande ligne = lignes.FirstOrDefault(l => l.IdProduit == idProduit);
            return ligne == null ? 0 : ligne.Quantite;
        }
    }
}
