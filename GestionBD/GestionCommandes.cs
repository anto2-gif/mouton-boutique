using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Ligne du panier / de la commande.
    /// </summary>
    public class LigneCommande
    {
        public int IdProduit { get; set; }
        public string Nom { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }

        public decimal SousTotal
        {
            get { return PrixUnitaire * Quantite; }
        }
    }

    /// <summary>
    /// Gestion des commandes.
    ///
    /// La création s'appuie sur deux procédures stockées d'action
    /// (sp_creer_commande et sp_ajouter_ligne_commande) exécutées dans une
    /// transaction : soit toute la commande est enregistrée, soit rien.
    /// Le total et le stock sont mis à jour automatiquement par les triggers.
    /// </summary>
    public class GestionCommandes
    {
        /// <summary>
        /// Enregistre une commande complète.
        /// </summary>
        /// <param name="idClient">Client qui passe la commande</param>
        /// <param name="lignes">Lignes du panier</param>
        /// <returns>Numéro de la commande créée.</returns>
        public static int creerCommande(int idClient, IEnumerable<LigneCommande> lignes)
        {
            if (lignes == null)
            {
                throw new ArgumentNullException("lignes");
            }

            MySqlConnection connexion = GestionBoutique.MaConnexion;
            int idCommande;

            using (MySqlTransaction transaction = connexion.BeginTransaction())
            {
                try
                {
                    // 1. Entête de commande (procédure stockée d'action + paramètre de sortie)
                    using (MySqlCommand cmd = new MySqlCommand("sp_creer_commande", connexion, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_idClient", idClient);

                        MySqlParameter idSortie = new MySqlParameter("@p_idCommande", MySqlDbType.Int32)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(idSortie);

                        cmd.ExecuteNonQuery();
                        idCommande = Convert.ToInt32(idSortie.Value);
                    }

                    // 2. Lignes de commande (contrôle du stock par le trigger BEFORE INSERT)
                    foreach (LigneCommande ligne in lignes)
                    {
                        using (MySqlCommand cmd = new MySqlCommand("sp_ajouter_ligne_commande", connexion, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@p_idCommande", idCommande);
                            cmd.Parameters.AddWithValue("@p_idProduit", ligne.IdProduit);
                            cmd.Parameters.AddWithValue("@p_quantite", ligne.Quantite);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return idCommande;
        }

        /// <summary>
        /// Montant total d'une commande, calculé par la FONCTION stockée
        /// fn_total_commande.
        /// </summary>
        public static decimal getTotalCommande(int idCommande)
        {
            object valeur = GestionBoutique.getValeurFonction(
                "fn_total_commande",
                new MySqlParameter("@id", idCommande));

            return (valeur == null || valeur == DBNull.Value) ? 0m : Convert.ToDecimal(valeur);
        }

        /// <summary>
        /// Retourne les dernières commandes (entête + client).
        /// </summary>
        /// <param name="limite">Nombre maximum de commandes retournées</param>
        public static DataTable getCommandes(int limite)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id AS Numero, c.`date` AS DateCommande, c.total AS Total, c.statut AS Statut, " +
                "       cl.nom AS Nom, cl.prenom AS Prenom, cl.id AS IdClient " +
                "FROM commande c " +
                "INNER JOIN client cl ON cl.id = c.idClient " +
                "ORDER BY c.id DESC LIMIT @limite",
                "commandes",
                new MySqlParameter("@limite", limite));
        }

        /// <summary>
        /// Entête complète d'une commande (récapitulatif / facture).
        /// </summary>
        public static DataRow getEnteteCommande(int idCommande)
        {
            DataTable table = GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.`date` AS dateCommande, c.total, c.statut, " +
                "       cl.nom, cl.prenom, cl.rue, cl.codePostal, cl.ville, cl.email, cl.tel " +
                "FROM commande c " +
                "INNER JOIN client cl ON cl.id = c.idClient " +
                "WHERE c.id = @id",
                "enteteCommande",
                new MySqlParameter("@id", idCommande));

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        /// <summary>
        /// Détail d'une commande (lignes + produits).
        /// </summary>
        public static DataTable getLignesCommande(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT l.idProduit, p.name AS Produit, l.quantite AS Quantite, " +
                "       l.prixUnitaire AS PrixUnitaire, (l.quantite * l.prixUnitaire) AS SousTotal " +
                "FROM lignedecommande l " +
                "INNER JOIN produits p ON p.id = l.idProduit " +
                "WHERE l.idCommande = @id ORDER BY p.name",
                "lignesCommande",
                new MySqlParameter("@id", idCommande));
        }

        /// <summary>
        /// Nombre total de commandes enregistrées.
        /// </summary>
        public static int getNbCommandes()
        {
            return GestionBoutique.getEntierScalaire("SELECT COUNT(*) FROM commande");
        }

        /// <summary>
        /// Chiffre d'affaires cumulé.
        /// </summary>
        public static decimal getChiffreAffaires()
        {
            return GestionBoutique.getDecimalScalaire("SELECT IFNULL(SUM(total), 0) FROM commande");
        }

        /// <summary>
        /// Statistiques du tableau de bord, calculées par la procédure
        /// stockée sp_stats_boutique (quatre paramètres de sortie).
        /// </summary>
        public static void getStatistiques(out int nbClients, out int nbProduits,
                                           out int nbCommandes, out decimal chiffreAffaires)
        {
            MySqlParameter pClients = new MySqlParameter("@p_nbClients", MySqlDbType.Int32)
            { Direction = ParameterDirection.Output };
            MySqlParameter pProduits = new MySqlParameter("@p_nbProduits", MySqlDbType.Int32)
            { Direction = ParameterDirection.Output };
            MySqlParameter pCommandes = new MySqlParameter("@p_nbCommandes", MySqlDbType.Int32)
            { Direction = ParameterDirection.Output };
            MySqlParameter pCa = new MySqlParameter("@p_chiffreAffaire", MySqlDbType.Decimal)
            { Direction = ParameterDirection.Output };

            GestionBoutique.executerProcedure("sp_stats_boutique", pClients, pProduits, pCommandes, pCa);

            nbClients = pClients.Value == null || pClients.Value == DBNull.Value ? 0 : Convert.ToInt32(pClients.Value);
            nbProduits = pProduits.Value == null || pProduits.Value == DBNull.Value ? 0 : Convert.ToInt32(pProduits.Value);
            nbCommandes = pCommandes.Value == null || pCommandes.Value == DBNull.Value ? 0 : Convert.ToInt32(pCommandes.Value);
            chiffreAffaires = pCa.Value == null || pCa.Value == DBNull.Value ? 0m : Convert.ToDecimal(pCa.Value);
        }

        /// <summary>
        /// Supprime une ligne de commande : le trigger AFTER DELETE restitue
        /// automatiquement le stock et recalcule le total.
        /// </summary>
        public static void supprimerLigne(int idCommande, int idProduit)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM lignedecommande WHERE idCommande = @idCommande AND idProduit = @idProduit",
                new MySqlParameter("@idCommande", idCommande),
                new MySqlParameter("@idProduit", idProduit));
        }

        /// <summary>
        /// Supprime une commande et ses lignes (transaction).
        /// </summary>
        public static void supprimerCommande(int idCommande)
        {
            MySqlConnection connexion = GestionBoutique.MaConnexion;

            using (MySqlTransaction transaction = connexion.BeginTransaction())
            {
                try
                {
                    using (MySqlCommand cmd = new MySqlCommand(
                               "DELETE FROM lignedecommande WHERE idCommande = @id", connexion, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", idCommande);
                        cmd.ExecuteNonQuery();
                    }

                    using (MySqlCommand cmd = new MySqlCommand(
                               "DELETE FROM commande WHERE id = @id", connexion, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", idCommande);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
