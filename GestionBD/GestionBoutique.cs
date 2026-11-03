using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Point d'accès unique à la base de données.
    ///
    /// Toute la couche métier passe par cette classe, qui centralise :
    ///   - l'ouverture de la connexion avec le compte MySQL correspondant au rôle ;
    ///   - les requêtes de CONSULTATION (getTuplesRequeteSelect) ;
    ///   - les requêtes SCALAIRES (getResultatRequeteScalaire) ;
    ///   - les requêtes d'ACTION (executerRequeteAction) ;
    ///   - les appels de PROCEDURES STOCKEES (getTuplesProcedure / executerProcedure).
    ///
    /// Toutes les méthodes acceptent des paramètres MySqlParameter : aucune
    /// valeur saisie par l'utilisateur n'est concaténée dans le texte SQL.
    /// </summary>
    public static class GestionBoutique
    {
        #region champs statiques

        private static MySqlConnection maConnexion = new MySqlConnection();
        private static string roleConnecte = "admin";

        #endregion

        #region propriétés

        /// <summary>Rôle utilisé pour la connexion courante ("admin" ou "user").</summary>
        public static string RoleConnecte
        {
            get { return roleConnecte; }
        }

        /// <summary>Vrai si la connexion est ouverte.</summary>
        public static bool EstConnecte
        {
            get { return maConnexion != null && maConnexion.State == ConnectionState.Open; }
        }

        /// <summary>
        /// Connexion courante. Elle est rouverte automatiquement si le serveur
        /// a été redémarré entre deux requêtes.
        /// </summary>
        public static MySqlConnection MaConnexion
        {
            get
            {
                if (maConnexion == null || maConnexion.State != ConnectionState.Open)
                {
                    seConnecter(roleConnecte);
                }

                return maConnexion;
            }
        }

        #endregion

        #region connexion

        /// <summary>
        /// Ouvre la connexion avec le compte MySQL correspondant au rôle fourni.
        /// Un changement de rôle ferme la connexion précédente.
        /// </summary>
        /// <param name="role">"admin" ou "user"</param>
        public static void seConnecter(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                role = "user";
            }

            if (maConnexion != null &&
                maConnexion.State == ConnectionState.Open &&
                string.Equals(roleConnecte, role, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // On repart toujours d'un objet neuf : une connexion interrompue
            // (état Connecting, réseau coupé...) ne peut pas être réutilisée.
            libererConnexion();

            roleConnecte = role;
            maConnexion = new MySqlConnection(MysqlConfig.ChaineConnexion(role));
            maConnexion.Open();
        }

        private static void libererConnexion()
        {
            if (maConnexion == null)
            {
                return;
            }

            try
            {
                if (maConnexion.State != ConnectionState.Closed)
                {
                    maConnexion.Close();
                }
            }
            catch (Exception)
            {
                // une connexion déjà rompue n'a pas besoin d'être fermée
            }

            try
            {
                maConnexion.Dispose();
            }
            catch (Exception)
            {
                // ignoré : l'objet est de toute façon abandonné
            }

            maConnexion = null;
        }

        /// <summary>Ferme la connexion courante.</summary>
        public static void seDeconnecter()
        {
            libererConnexion();
        }

        /// <summary>
        /// Teste la disponibilité de la base et renvoie un message lisible.
        /// Utilisé au démarrage pour afficher une erreur claire plutôt qu'un plantage.
        /// </summary>
        public static bool testerConnexion(out string message)
        {
            try
            {
                seConnecter(roleConnecte);
                using (MySqlCommand cmd = new MySqlCommand("SELECT 1", MaConnexion))
                {
                    cmd.ExecuteScalar();
                }

                message = "Connexion à la base \"" + MysqlConfig.BASE + "\" établie.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Impossible de joindre la base de données \"" + MysqlConfig.BASE + "\".\n\n"
                        + "Vérifiez que le service MySQL (WAMP) est démarré, puis réessayez.\n\n"
                        + "Détail technique : " + ex.Message;
                return false;
            }
        }

        #endregion

        #region FACTORISATION : consultation, scalaire, action

        /// <summary>
        /// Récupère le résultat d'une requête SELECT.
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL (avec @parametres)</param>
        /// <param name="nomDataTable">Nom de la DataTable retournée</param>
        /// <param name="parametres">Paramètres de la requête (facultatifs)</param>
        public static DataTable getTuplesRequeteSelect(string texteRequete, string nomDataTable,
                                                      params MySqlParameter[] parametres)
        {
            DataTable table = new DataTable(nomDataTable);

            using (MySqlCommand cmd = new MySqlCommand(texteRequete, MaConnexion))
            {
                if (parametres != null && parametres.Length > 0)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                using (MySqlDataAdapter remplisseur = new MySqlDataAdapter(cmd))
                {
                    remplisseur.Fill(table);
                }
            }

            return table;
        }

        /// <summary>
        /// Récupère le résultat d'une requête scalaire (COUNT, SUM, MAX...).
        /// </summary>
        public static object getResultatRequeteScalaire(string texteRequete,
                                                        params MySqlParameter[] parametres)
        {
            using (MySqlCommand cmd = new MySqlCommand(texteRequete, MaConnexion))
            {
                if (parametres != null && parametres.Length > 0)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                object resultat = cmd.ExecuteScalar();
                return resultat == null ? null : resultat;
            }
        }

        /// <summary>Variante typée : entier (0 si aucune valeur).</summary>
        public static int getEntierScalaire(string texteRequete, params MySqlParameter[] parametres)
        {
            object resultat = getResultatRequeteScalaire(texteRequete, parametres);
            return (resultat == null || resultat == DBNull.Value) ? 0 : Convert.ToInt32(resultat);
        }

        /// <summary>Variante typée : décimal (0 si aucune valeur).</summary>
        public static decimal getDecimalScalaire(string texteRequete, params MySqlParameter[] parametres)
        {
            object resultat = getResultatRequeteScalaire(texteRequete, parametres);
            return (resultat == null || resultat == DBNull.Value) ? 0m : Convert.ToDecimal(resultat);
        }

        /// <summary>
        /// Exécute une requête d'ACTION (INSERT, UPDATE, DELETE).
        /// </summary>
        /// <returns>Nombre de lignes affectées.</returns>
        public static int executerRequeteAction(string texteRequete, params MySqlParameter[] parametres)
        {
            using (MySqlCommand cmd = new MySqlCommand(texteRequete, MaConnexion))
            {
                if (parametres != null && parametres.Length > 0)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                return cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region APPEL DES PROCEDURES ET FONCTIONS STOCKEES

        /// <summary>
        /// Appelle une procédure stockée qui renvoie un jeu de résultats.
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure (sans CALL)</param>
        /// <param name="nomDataTable">Nom de la DataTable retournée</param>
        /// <param name="parametres">Paramètres d'entrée et de sortie</param>
        public static DataTable getTuplesProcedure(string nomProcedure, string nomDataTable,
                                                    params MySqlParameter[] parametres)
        {
            DataTable table = new DataTable(nomDataTable);

            using (MySqlCommand cmd = new MySqlCommand(nomProcedure, MaConnexion))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parametres != null && parametres.Length > 0)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                using (MySqlDataAdapter remplisseur = new MySqlDataAdapter(cmd))
                {
                    remplisseur.Fill(table);
                }
            }

            return table;
        }

        /// <summary>
        /// Appelle une procédure stockée d'action (aucun jeu de résultats attendu).
        /// Les paramètres de sortie sont lisibles dans le tableau passé en argument.
        /// </summary>
        public static void executerProcedure(string nomProcedure, params MySqlParameter[] parametres)
        {
            using (MySqlCommand cmd = new MySqlCommand(nomProcedure, MaConnexion))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parametres != null && parametres.Length > 0)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Appelle une FONCTION stockée et renvoie sa valeur.
        /// Exemple : SELECT fn_total_commande(@id)
        /// </summary>
        public static object getValeurFonction(string nomFonction, params MySqlParameter[] parametres)
        {
            string texte = "SELECT " + nomFonction + "(";

            if (parametres != null)
            {
                for (int i = 0; i < parametres.Length; i++)
                {
                    texte += (i == 0 ? "" : ", ") + parametres[i].ParameterName;
                }
            }

            texte += ")";

            using (MySqlCommand cmd = new MySqlCommand(texte, MaConnexion))
            {
                if (parametres != null)
                {
                    cmd.Parameters.AddRange(parametres);
                }

                return cmd.ExecuteScalar();
            }
        }

        #endregion
    }
}
