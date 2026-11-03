using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table client.
    /// Toutes les requêtes sont paramétrées ; la recherche utilise la
    /// procédure stockée de consultation sp_rechercher_clients.
    /// </summary>
    public class GestionClients
    {
        /// <summary>
        /// Retourne la liste de tous les clients.
        /// </summary>
        public static DataTable getTuples()
        {
            return getTuplesByRecherche(string.Empty, string.Empty);
        }

        /// <summary>
        /// Recherche avancée : mot clé libre (nom, prénom, e-mail, téléphone)
        /// et filtre sur la ville. Les deux critères sont facultatifs.
        /// </summary>
        public static DataTable getTuplesByRecherche(string motCle, string ville)
        {
            return GestionBoutique.getTuplesProcedure(
                "sp_rechercher_clients",
                "clients",
                new MySqlParameter("@p_motCle", (object)motCle ?? DBNull.Value),
                new MySqlParameter("@p_ville", (object)ville ?? DBNull.Value));
        }

        /// <summary>
        /// Retourne le client correspondant à l'identifiant, ou null s'il n'existe pas.
        /// </summary>
        public static DataRow getTupleById(int idClient)
        {
            DataTable table = GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, nom, prenom, rue, codePostal, ville, tel, email " +
                "FROM client WHERE id = @id",
                "clientById",
                new MySqlParameter("@id", idClient));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>
        /// Retourne les identifiants et patronymes des clients (listes déroulantes).
        /// </summary>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, CONCAT(UPPER(nom), ' ', prenom) AS Patronyme FROM client ORDER BY nom, prenom",
                "patronymesClients");
        }

        /// <summary>
        /// Retourne la liste des villes distinctes (filtre de recherche).
        /// </summary>
        public static DataTable getVilles()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT DISTINCT ville FROM client WHERE ville IS NOT NULL AND ville <> '' ORDER BY ville",
                "villesClients");
        }

        /// <summary>
        /// Nombre total de clients.
        /// </summary>
        public static int getNbTuples()
        {
            return GestionBoutique.getEntierScalaire("SELECT COUNT(*) FROM client");
        }

        /// <summary>
        /// Vrai si l'adresse e-mail est déjà utilisée par un autre client.
        /// </summary>
        /// <param name="email">Adresse à tester</param>
        /// <param name="idExclu">Client à ignorer (cas d'une modification)</param>
        public static bool emailExiste(string email, int idExclu)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            int nombre = GestionBoutique.getEntierScalaire(
                "SELECT COUNT(*) FROM client WHERE email = @email AND id <> @id",
                new MySqlParameter("@email", email.Trim()),
                new MySqlParameter("@id", idExclu));

            return nombre > 0;
        }

        /// <summary>
        /// Ajoute un client par appel de la procédure stockée d'action
        /// sp_ajouter_client (paramètre de sortie : identifiant généré).
        /// </summary>
        /// <returns>Identifiant du client créé.</returns>
        public static int ajouter(string nom, string prenom, string rue, string codePostal,
                                  string ville, string tel, string email)
        {
            MySqlParameter idGenere = new MySqlParameter("@p_idClient", MySqlDbType.Int32)
            {
                Direction = ParameterDirection.Output
            };

            GestionBoutique.executerProcedure(
                "sp_ajouter_client",
                new MySqlParameter("@p_nom", nom),
                new MySqlParameter("@p_prenom", prenom),
                new MySqlParameter("@p_rue", (object)rue ?? DBNull.Value),
                new MySqlParameter("@p_codePostal", (object)codePostal ?? DBNull.Value),
                new MySqlParameter("@p_ville", (object)ville ?? DBNull.Value),
                new MySqlParameter("@p_tel", (object)tel ?? DBNull.Value),
                new MySqlParameter("@p_email", (object)email ?? DBNull.Value),
                idGenere);

            return idGenere.Value == null || idGenere.Value == DBNull.Value
                ? 0
                : Convert.ToInt32(idGenere.Value);
        }

        /// <summary>
        /// Modifie les informations d'un client.
        /// </summary>
        public static void modifier(int id, string nom, string prenom, string rue, string codePostal,
                                    string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE client SET nom = @nom, prenom = @prenom, rue = @rue, " +
                "codePostal = @codePostal, ville = @ville, tel = @tel, email = @email " +
                "WHERE id = @id",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@prenom", prenom),
                new MySqlParameter("@rue", (object)rue ?? DBNull.Value),
                new MySqlParameter("@codePostal", (object)codePostal ?? DBNull.Value),
                new MySqlParameter("@ville", (object)ville ?? DBNull.Value),
                new MySqlParameter("@tel", (object)tel ?? DBNull.Value),
                new MySqlParameter("@email", (object)email ?? DBNull.Value),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Supprime un client. La suppression est refusée par la base si le
        /// client possède des commandes (intégrité référentielle).
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM client WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
