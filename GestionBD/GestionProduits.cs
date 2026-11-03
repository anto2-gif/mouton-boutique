using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table produit.
    /// La recherche passe par la procédure stockée de consultation
    /// sp_rechercher_produits (mot clé + catégorie).
    /// </summary>
    public class GestionProduits
    {
        /// <summary>
        /// Liste complète du catalogue.
        /// </summary>
        public static DataTable getTuples()
        {
            return getTuplesByRecherche(string.Empty, 0);
        }

        /// <summary>
        /// Recherche avancée : mot clé et/ou catégorie (0 = toutes).
        /// </summary>
        public static DataTable getTuplesByRecherche(string motCle, int idCategorie)
        {
            return GestionBoutique.getTuplesProcedure(
                "sp_rechercher_produits",
                "produits",
                new MySqlParameter("@p_motCle", (object)motCle ?? DBNull.Value),
                new MySqlParameter("@p_idCategorie", idCategorie));
        }

        /// <summary>
        /// Liste minimale id / nom (listes déroulantes).
        /// </summary>
        public static DataTable getNomsProduits()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, nom FROM produit ORDER BY nom", "nomsProduits");
        }

        /// <summary>
        /// Catégories disponibles.
        /// </summary>
        public static DataTable getCategories()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, libelle FROM categorie ORDER BY libelle", "categories");
        }

        /// <summary>
        /// Fournisseurs disponibles.
        /// </summary>
        public static DataTable getFournisseurs()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, nom FROM fournisseur ORDER BY nom", "fournisseurs");
        }

        /// <summary>
        /// Retourne le produit correspondant à l'identifiant, ou null.
        /// </summary>
        public static DataRow getTupleById(int idProduit)
        {
            DataTable table = GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, nom, description, prix, stock, image, idCategorie, idFournisseur " +
                "FROM produit WHERE id = @id",
                "produitById",
                new MySqlParameter("@id", idProduit));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>
        /// Nombre de produits au catalogue.
        /// </summary>
        public static int getNbTuples()
        {
            return GestionBoutique.getEntierScalaire("SELECT COUNT(*) FROM produit");
        }

        /// <summary>
        /// Stock disponible pour un produit donné (0 si le produit n'existe pas).
        /// </summary>
        public static int getStock(int idProduit)
        {
            return GestionBoutique.getEntierScalaire(
                "SELECT stock FROM produit WHERE id = @id",
                new MySqlParameter("@id", idProduit));
        }

        /// <summary>
        /// Ajoute un produit au catalogue.
        /// </summary>
        public static void ajouter(string nom, string description, decimal prix, int stock,
                                   string image, int idCategorie, int idFournisseur)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO produit (nom, description, prix, stock, image, idCategorie, idFournisseur) " +
                "VALUES (@nom, @description, @prix, @stock, @image, @idCategorie, @idFournisseur)",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@description", (object)description ?? DBNull.Value),
                new MySqlParameter("@prix", prix),
                new MySqlParameter("@stock", stock),
                new MySqlParameter("@image", (object)image ?? DBNull.Value),
                new MySqlParameter("@idCategorie", idCategorie == 0 ? (object)DBNull.Value : idCategorie),
                new MySqlParameter("@idFournisseur", idFournisseur == 0 ? (object)DBNull.Value : idFournisseur));
        }

        /// <summary>
        /// Modifie un produit existant.
        /// </summary>
        public static void modifier(int id, string nom, string description, decimal prix, int stock,
                                    string image, int idCategorie, int idFournisseur)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE produit SET nom = @nom, description = @description, prix = @prix, " +
                "stock = @stock, image = @image, idCategorie = @idCategorie, idFournisseur = @idFournisseur " +
                "WHERE id = @id",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@description", (object)description ?? DBNull.Value),
                new MySqlParameter("@prix", prix),
                new MySqlParameter("@stock", stock),
                new MySqlParameter("@image", (object)image ?? DBNull.Value),
                new MySqlParameter("@idCategorie", idCategorie == 0 ? (object)DBNull.Value : idCategorie),
                new MySqlParameter("@idFournisseur", idFournisseur == 0 ? (object)DBNull.Value : idFournisseur),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Supprime un produit. Refusé par la base si le produit est déjà
        /// présent dans une commande.
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM produit WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
