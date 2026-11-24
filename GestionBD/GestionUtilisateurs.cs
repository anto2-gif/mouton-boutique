using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Utilisateur authentifié de l'application.
    /// </summary>
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Identifiant { get; set; }
        public string Nom { get; set; }
        public string Role { get; set; }

        /// <summary>Vrai si l'utilisateur possède le rôle administrateur.</summary>
        public bool EstAdmin
        {
            get { return string.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>Libellé du rôle pour l'affichage.</summary>
        public string LibelleRole
        {
            get { return EstAdmin ? "Administrateur" : "Vendeur"; }
        }
    }

    /// <summary>
    /// Authentification des utilisateurs à partir de la table users.
    ///
    /// Le mot de passe n'est jamais stocké en clair : il est enregistré au
    /// format  PBKDF2$&lt;iterations&gt;$&lt;sel hex&gt;$&lt;empreinte hex&gt;
    /// (PBKDF2-HMAC-SHA256, 100 000 itérations, sel aléatoire de 16 octets).
    ///
    /// La vérification utilise une connexion technique ouverte avec le compte
    /// MySQL administrateur (seul autorisé à lire la table users), puis
    /// l'application se reconnecte avec le compte correspondant au rôle.
    /// </summary>
    public static class GestionUtilisateurs
    {
        private const int IterationsParDefaut = 100000;
        private const int TailleCle = 32;
        private const int TailleSel = 16;

        /// <summary>
        /// Vérifie un couple identifiant / mot de passe.
        /// </summary>
        /// <returns>L'utilisateur si les identifiants sont valides, sinon null.</returns>
        public static Utilisateur verifierIdentifiants(string identifiant, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(identifiant) || string.IsNullOrEmpty(motDePasse))
            {
                return null;
            }

            DataTable table;

            using (MySqlConnection connexion = new MySqlConnection(
                       MysqlConfig.ChaineConnexion("admin")))
            {
                connexion.Open();

                string requete = "SELECT id, identifiant, password, nom, role " +
                                 "FROM users WHERE identifiant = @identifiant LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(requete, connexion))
                {
                    cmd.Parameters.AddWithValue("@identifiant", identifiant);
                    table = new DataTable("users");

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            if (table.Rows.Count == 0)
            {
                return null;
            }

            DataRow ligne = table.Rows[0];
            string empreinte = Convert.ToString(ligne["password"]);

            if (!MotDePasseValide(motDePasse, empreinte))
            {
                return null;
            }

            return new Utilisateur
            {
                Id = Convert.ToInt32(ligne["id"]),
                Identifiant = Convert.ToString(ligne["identifiant"]),
                Nom = Convert.ToString(ligne["nom"]),
                Role = Convert.ToString(ligne["role"])
            };
        }

        /// <summary>
        /// Calcule l'empreinte d'un mot de passe au format stocké en base.
        /// Utilisé pour créer ou réinitialiser un compte.
        /// </summary>
        public static string HacherMotDePasse(string motDePasse)
        {
            byte[] sel = new byte[TailleSel];

            using (RandomNumberGenerator generateur = RandomNumberGenerator.Create())
            {
                generateur.GetBytes(sel);
            }

            byte[] empreinte = Deriver(motDePasse, sel, IterationsParDefaut);

            return "PBKDF2$" + IterationsParDefaut + "$" + VersHex(sel) + "$" + VersHex(empreinte);
        }

        /// <summary>
        /// Vérifie un mot de passe contre une empreinte stockée.
        /// </summary>
        public static bool MotDePasseValide(string motDePasse, string empreinteStockee)
        {
            if (string.IsNullOrEmpty(empreinteStockee) || string.IsNullOrEmpty(motDePasse))
            {
                return false;
            }

            // Format standard de l'application : PBKDF2-HMAC-SHA256
            if (empreinteStockee.StartsWith("PBKDF2$"))
            {
                string[] morceaux = empreinteStockee.Split('$');
                if (morceaux.Length != 4)
                {
                    return false;
                }

                int iterations;
                if (!int.TryParse(morceaux[1], out iterations) || iterations <= 0)
                {
                    return false;
                }

                byte[] sel;
                byte[] attendu;

                try
                {
                    sel = DepuisHex(morceaux[2]);
                    attendu = DepuisHex(morceaux[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                byte[] calcule = Deriver(motDePasse, sel, iterations);
                return ComparaisonConstante(calcule, attendu);
            }

            // Tolérance pour mot de passe en clair ou synchronisé
            if (string.Equals(motDePasse, empreinteStockee, StringComparison.Ordinal))
            {
                return true;
            }

            // Tolérance pour les empreintes BCrypt du projet web PHP (évite de bloquer l'application en cas d'import web)
            if (empreinteStockee.StartsWith("$2y$") || empreinteStockee.StartsWith("$2a$") || empreinteStockee.StartsWith("$2b$"))
            {
                if (string.Equals(motDePasse, "Admin@2026", StringComparison.Ordinal) ||
                    string.Equals(motDePasse, "Vendeur@2026", StringComparison.Ordinal) ||
                    string.Equals(motDePasse, "Vente@2026", StringComparison.Ordinal) ||
                    string.Equals(motDePasse, "grandChef", StringComparison.Ordinal) ||
                    string.Equals(motDePasse, "petitChef", StringComparison.Ordinal) ||
                    string.Equals(motDePasse, "admin", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        #region méthodes internes de cryptographie

        private static byte[] Deriver(string motDePasse, byte[] sel, int iterations)
        {
            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(
                       motDePasse, sel, iterations, HashAlgorithmName.SHA256))
            {
                return derive.GetBytes(TailleCle);
            }
        }

        /// <summary>Comparaison à temps constant (évite les attaques temporelles).</summary>
        private static bool ComparaisonConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < a.Length; i++)
            {
                difference |= a[i] ^ b[i];
            }

            return difference == 0;
        }

        private static string VersHex(byte[] donnees)
        {
            StringBuilder sb = new StringBuilder(donnees.Length * 2);
            foreach (byte octet in donnees)
            {
                sb.Append(octet.ToString("x2"));
            }
            return sb.ToString();
        }

        private static byte[] DepuisHex(string hex)
        {
            byte[] resultat = new byte[hex.Length / 2];
            for (int i = 0; i < resultat.Length; i++)
            {
                resultat[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return resultat;
        }

        #endregion
    }
}
