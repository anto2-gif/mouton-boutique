using System;
using System.Configuration;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Paramètres de connexion à la base mouton_boutique.
    ///
    /// Deux comptes MySQL aux droits différents sont utilisés :
    ///   - mouton_admin   : tous les droits (profil Administrateur) ;
    ///   - mouton_vendeur : lecture + exécution des procédures (profil Vendeur).
    ///
    /// L'application ouvre la connexion avec le compte correspondant au rôle
    /// de l'utilisateur authentifié : les droits sont donc réellement portés
    /// par le SGBD, et pas seulement par l'interface.
    /// </summary>
    public static class MysqlConfig
    {
        public const string SERVEUR = "localhost";
        public const string BASE = "mouton_boutique";
        public const uint PORT = 3306;

        public const string UTILISATEUR_ADMIN = "mouton_admin";
        public const string MOT_DE_PASSE_ADMIN = "AdminBoutique2026!";

        public const string UTILISATEUR_VENDEUR = "mouton_vendeur";
        public const string MOT_DE_PASSE_VENDEUR = "VendeurBoutique2026!";

        /// <summary>
        /// Retourne la chaîne de connexion adaptée au rôle.
        /// Les chaînes sont définies dans App.config ; à défaut, elles sont
        /// reconstruites à partir des constantes ci-dessus.
        /// </summary>
        /// <param name="role">"admin" ou "user"</param>
        public static string ChaineConnexion(string role)
        {
            bool estAdmin = string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase);
            string nomChaine = estAdmin ? "MoutonBoutiqueAdmin" : "MoutonBoutiqueVendeur";

            ConnectionStringSettings parametrage = ConfigurationManager.ConnectionStrings[nomChaine];
            if (parametrage != null && !string.IsNullOrWhiteSpace(parametrage.ConnectionString))
            {
                return parametrage.ConnectionString;
            }

            return Construire(estAdmin ? UTILISATEUR_ADMIN : UTILISATEUR_VENDEUR,
                              estAdmin ? MOT_DE_PASSE_ADMIN : MOT_DE_PASSE_VENDEUR);
        }

        /// <summary>
        /// Construit une chaîne de connexion propre (jamais par concaténation),
        /// ce qui évite toute injection dans les paramètres de connexion.
        /// </summary>
        public static string Construire(string utilisateur, string motDePasse)
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            builder.Server = SERVEUR;
            builder.Port = PORT;
            builder.Database = BASE;
            builder.UserID = utilisateur;
            builder.Password = motDePasse;
            builder.CharacterSet = "utf8mb4";
            builder.SslMode = MySqlSslMode.Preferred;
            builder.ConnectionTimeout = 10;
            builder.DefaultCommandTimeout = 30;
            builder.AllowUserVariables = true;
            return builder.ConnectionString;
        }
    }
}
