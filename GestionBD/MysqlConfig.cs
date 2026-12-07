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
    ///   - mouton_vendeur : lecture des tables métier et exécution des seules
    ///                      procédures autorisées (profil Vendeur, sans accès à users).
    ///
    /// Les chaînes de connexion sont externalisées dans App.config ; aucun mot
    /// de passe n'est codé en dur dans le code source.
    /// </summary>
    public static class MysqlConfig
    {
        public const string SERVEUR = "localhost";
        public const string BASE = "mouton_boutique";
        public const uint PORT = 3306;

        /// <summary>
        /// Retourne la chaîne de connexion adaptée au rôle depuis App.config.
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

            throw new ConfigurationErrorsException(
                "La chaîne de connexion \"" + nomChaine + "\" est absente ou vide dans le fichier de configuration.");
        }

        /// <summary>
        /// Nom du compte MySQL utilisé pour un rôle (affichage de la session).
        /// </summary>
        /// <param name="role">"admin" ou "user"</param>
        public static string Utilisateur(string role)
        {
            try
            {
                return new MySqlConnectionStringBuilder(ChaineConnexion(role)).UserID;
            }
            catch (Exception)
            {
                return "-";
            }
        }
    }
}
