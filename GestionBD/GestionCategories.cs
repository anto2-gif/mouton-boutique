using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table `categorie`.
    ///
    /// Les catégories alimentent la liste déroulante du catalogue et sont
    /// gérées depuis l'écran « Catégories » réservé à l'administrateur.
    /// La suppression est autorisée par la base : les produits rattachés
    /// deviennent « sans catégorie » (clé étrangère ON DELETE SET NULL).
    /// </summary>
    public static class GestionCategories
    {
        /// <summary>Liste minimale id / libelle (listes déroulantes).</summary>
        public static DataTable getCategories()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, libelle FROM categorie ORDER BY libelle", "categories");
        }

        /// <summary>Liste des catégories avec le nombre de produits rattachés.</summary>
        public static DataTable getTuplesAvecCompteur()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.libelle, COUNT(p.id) AS nbProduits " +
                "FROM categorie c " +
                "LEFT JOIN produits p ON p.categorie_id = c.id " +
                "GROUP BY c.id, c.libelle " +
                "ORDER BY c.libelle", "categoriesCompteur");
        }

        /// <summary>Catégorie correspondant à l'identifiant, ou null.</summary>
        public static DataRow getTupleById(int idCategorie)
        {
            DataTable table = GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, libelle FROM categorie WHERE id = @id", "categorieById",
                new MySqlParameter("@id", idCategorie));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>Crée une catégorie et renvoie son identifiant.</summary>
        public static int ajouter(string libelle)
        {
            string libelleNormalise = Normaliser(libelle);

            object idCree = GestionBoutique.getResultatRequeteScalaire(
                "INSERT INTO categorie (libelle) VALUES (@libelle); SELECT LAST_INSERT_ID();",
                new MySqlParameter("@libelle", libelleNormalise));

            return idCree == null || idCree == DBNull.Value ? 0 : Convert.ToInt32(idCree);
        }

        /// <summary>Renomme une catégorie existante.</summary>
        public static void modifier(int idCategorie, string libelle)
        {
            string libelleNormalise = Normaliser(libelle);

            GestionBoutique.executerRequeteAction(
                "UPDATE categorie SET libelle = @libelle WHERE id = @id",
                new MySqlParameter("@libelle", libelleNormalise),
                new MySqlParameter("@id", idCategorie));
        }

        /// <summary>
        /// Supprime une catégorie ; ses produits restent au catalogue, sans
        /// catégorie (ON DELETE SET NULL).
        /// </summary>
        public static void supprimer(int idCategorie)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM categorie WHERE id = @id",
                new MySqlParameter("@id", idCategorie));
        }

        /// <summary>
        /// Vérifie qu'un libellé est valide (1 à 50 caractères) et qu'il
        /// n'est pas déjà utilisé par une autre catégorie.
        /// </summary>
        public static bool LibelleDisponible(string libelle, int idCategorie)
        {
            string libelleNormalise = (libelle ?? string.Empty).Trim();

            if (libelleNormalise.Length == 0 || libelleNormalise.Length > 50)
            {
                return false;
            }

            return GestionBoutique.getEntierScalaire(
                "SELECT COUNT(*) FROM categorie WHERE libelle = @libelle AND id <> @id",
                new MySqlParameter("@libelle", libelleNormalise),
                new MySqlParameter("@id", idCategorie)) == 0;
        }

        private static string Normaliser(string libelle)
        {
            string libelleNormalise = (libelle ?? string.Empty).Trim();

            if (libelleNormalise.Length == 0)
            {
                throw new ArgumentException("Le libellé de la catégorie est obligatoire.");
            }

            if (libelleNormalise.Length > 50)
            {
                throw new ArgumentException("Le libellé de la catégorie est limité à 50 caractères.");
            }

            return libelleNormalise;
        }
    }
}
