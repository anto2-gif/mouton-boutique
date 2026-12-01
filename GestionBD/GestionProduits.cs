using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table `produits`.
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
                "SELECT id, name FROM produits ORDER BY name", "nomsProduits");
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
                "SELECT id, name, type, type_label, material, material_label, description, " +
                "       prix, prix_unitaire, stock, uw, dimensions, couleurs, image, active, " +
                "       categorie_id, fournisseur_id " +
                "FROM produits WHERE id = @id",
                "produitById",
                new MySqlParameter("@id", idProduit));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>
        /// Nombre de produits au catalogue.
        /// </summary>
        public static int getNbTuples()
        {
            return GestionBoutique.getEntierScalaire("SELECT COUNT(*) FROM produits");
        }

        /// <summary>
        /// Stock disponible pour un produit donné (0 si le produit n'existe pas).
        /// </summary>
        public static int getStock(int idProduit)
        {
            return GestionBoutique.getEntierScalaire(
                "SELECT stock FROM produits WHERE id = @id",
                new MySqlParameter("@id", idProduit));
        }

        /// <summary>
        /// Ajoute un produit complet au catalogue `produits`.
        /// </summary>
        public static void ajouter(string name, string type, string material, string description,
                                   decimal prixUnitaire, int stock, string uw, string dimensions,
                                   string couleurs, string image, bool active,
                                   int categorieId, int fournisseurId)
        {
            string typeCode = string.IsNullOrWhiteSpace(type) ? "autre" : type.Trim().ToLowerInvariant();
            string matCode = string.IsNullOrWhiteSpace(material) ? "autre" : material.Trim().ToLowerInvariant();

            GestionBoutique.executerRequeteAction(
                "INSERT INTO produits (name, type, material, description, prix, prix_unitaire, stock, " +
                "                      uw, dimensions, couleurs, image, active, categorie_id, fournisseur_id) " +
                "VALUES (@name, @type, @material, @description, NULL, @prixUnitaire, @stock, " +
                "        @uw, @dimensions, @couleurs, @image, @active, @categorieId, @fournisseurId)",
                new MySqlParameter("@name", name),
                new MySqlParameter("@type", typeCode),
                new MySqlParameter("@material", matCode),
                new MySqlParameter("@description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()),
                new MySqlParameter("@prixUnitaire", prixUnitaire),
                new MySqlParameter("@stock", stock),
                new MySqlParameter("@uw", string.IsNullOrWhiteSpace(uw) ? (object)DBNull.Value : uw.Trim()),
                new MySqlParameter("@dimensions", string.IsNullOrWhiteSpace(dimensions) ? (object)DBNull.Value : dimensions.Trim()),
                new MySqlParameter("@couleurs", string.IsNullOrWhiteSpace(couleurs) ? (object)DBNull.Value : couleurs.Trim()),
                new MySqlParameter("@image", string.IsNullOrWhiteSpace(image) ? (object)DBNull.Value : image.Trim()),
                new MySqlParameter("@active", active ? 1 : 0),
                new MySqlParameter("@categorieId", categorieId == 0 ? (object)DBNull.Value : categorieId),
                new MySqlParameter("@fournisseurId", fournisseurId == 0 ? (object)DBNull.Value : fournisseurId));
        }

        /// <summary>
        /// Surcharge simplifiée (compatibilité).
        /// </summary>
        public static void ajouter(string name, string description, decimal prixUnitaire, int stock,
                                   string image, int categorieId, int fournisseurId)
        {
            ajouter(name, "autre", "autre", description, prixUnitaire, stock,
                    null, null, null, image, true, categorieId, fournisseurId);
        }

        /// <summary>
        /// Modifie un produit existant dans `produits`.
        /// </summary>
        public static void modifier(int id, string name, string type, string material, string description,
                                    decimal prixUnitaire, int stock, string uw, string dimensions,
                                    string couleurs, string image, bool active,
                                    int categorieId, int fournisseurId)
        {
            string typeCode = string.IsNullOrWhiteSpace(type) ? "autre" : type.Trim().ToLowerInvariant();
            string matCode = string.IsNullOrWhiteSpace(material) ? "autre" : material.Trim().ToLowerInvariant();

            GestionBoutique.executerRequeteAction(
                "UPDATE produits SET name = @name, type = @type, material = @material, " +
                "description = @description, prix_unitaire = @prixUnitaire, stock = @stock, " +
                "uw = @uw, dimensions = @dimensions, couleurs = @couleurs, image = @image, " +
                "active = @active, categorie_id = @categorieId, fournisseur_id = @fournisseurId " +
                "WHERE id = @id",
                new MySqlParameter("@name", name),
                new MySqlParameter("@type", typeCode),
                new MySqlParameter("@material", matCode),
                new MySqlParameter("@description", string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description.Trim()),
                new MySqlParameter("@prixUnitaire", prixUnitaire),
                new MySqlParameter("@stock", stock),
                new MySqlParameter("@uw", string.IsNullOrWhiteSpace(uw) ? (object)DBNull.Value : uw.Trim()),
                new MySqlParameter("@dimensions", string.IsNullOrWhiteSpace(dimensions) ? (object)DBNull.Value : dimensions.Trim()),
                new MySqlParameter("@couleurs", string.IsNullOrWhiteSpace(couleurs) ? (object)DBNull.Value : couleurs.Trim()),
                new MySqlParameter("@image", string.IsNullOrWhiteSpace(image) ? (object)DBNull.Value : image.Trim()),
                new MySqlParameter("@active", active ? 1 : 0),
                new MySqlParameter("@categorieId", categorieId == 0 ? (object)DBNull.Value : categorieId),
                new MySqlParameter("@fournisseurId", fournisseurId == 0 ? (object)DBNull.Value : fournisseurId),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Surcharge simplifiée (compatibilité).
        /// </summary>
        public static void modifier(int id, string name, string description, decimal prixUnitaire, int stock,
                                    string image, int categorieId, int fournisseurId)
        {
            modifier(id, name, "autre", "autre", description, prixUnitaire, stock,
                     null, null, null, image, true, categorieId, fournisseurId);
        }

        /// <summary>
        /// Supprime un produit. Refusé par la base si le produit est déjà
        /// présent dans une commande.
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM produits WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
