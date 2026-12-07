using System;
using System.Data;
using System.Linq;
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
    /// Authentification et gestion sécurisée des comptes dans la table users.
    ///
    /// Les mots de passe sont exclusivement stockés et vérifiés au format :
    ///   PBKDF2$&lt;iterations&gt;$&lt;sel hex&gt;$&lt;empreinte hex&gt;
    /// (PBKDF2-HMAC-SHA256, minimum 100 000 itérations, sel aléatoire de 16 octets).
    ///
    /// Aucun compte de démonstration ni mot de passe en clair n'est toléré.
    /// </summary>
    public static class GestionUtilisateurs
    {
        private const int IterationsParDefaut = 100000;
        private const int LongueurMinimaleMotDePasse = 12;
        private const int TailleCle = 32;
        private const int TailleSel = 16;

        // Sel factice utilisé lorsque l'identifiant est inconnu afin d'égaliser
        // le temps de calcul et d'empêcher l'énumération des comptes.
        private static readonly byte[] SelFactice = new byte[TailleSel];

        /// <summary>
        /// Vérifie un couple identifiant / mot de passe.
        /// </summary>
        /// <returns>L'utilisateur si les identifiants sont valides, sinon null.</returns>
        public static Utilisateur verifierIdentifiants(string identifiant, string motDePasse)
        {
            EtatEmpreinte etat;
            return verifierIdentifiants(identifiant, motDePasse, out etat);
        }

        /// <summary>
        /// Vérifie un couple identifiant / mot de passe et indique, en cas
        /// d'échec, si l'empreinte stockée était dans un format non géré.
        /// </summary>
        /// <returns>L'utilisateur si les identifiants sont valides, sinon null.</returns>
        public static Utilisateur verifierIdentifiants(string identifiant, string motDePasse, out EtatEmpreinte etat)
        {
            etat = EtatEmpreinte.CompteInconnu;

            if (string.IsNullOrWhiteSpace(identifiant) || string.IsNullOrEmpty(motDePasse))
            {
                return null;
            }

            string identifiantNormalise = identifiant.Trim();
            DataTable table;

            using (MySqlConnection connexion = new MySqlConnection(
                       MysqlConfig.ChaineConnexion("admin")))
            {
                connexion.Open();

                string requete = "SELECT id, identifiant, password, nom, role " +
                                 "FROM users WHERE identifiant = @identifiant LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(requete, connexion))
                {
                    cmd.Parameters.AddWithValue("@identifiant", identifiantNormalise);
                    table = new DataTable("users");

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            if (table.Rows.Count == 0)
            {
                // Dérivation factice pour éviter la fuite d'information par timing.
                Deriver(motDePasse, SelFactice, IterationsParDefaut);
                return null;
            }

            DataRow ligne = table.Rows[0];
            string empreinte = Convert.ToString(ligne["password"]);

            etat = VerifierMotDePasse(motDePasse, empreinte);

            if (etat != EtatEmpreinte.Valide)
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
        /// Nombre de comptes administrateurs enregistrés.
        /// Permet de déclencher l'assistant d'initialisation au premier lancement.
        /// </summary>
        public static int NombreAdministrateurs()
        {
            using (MySqlConnection connexion = new MySqlConnection(
                       MysqlConfig.ChaineConnexion("admin")))
            {
                connexion.Open();
                using (MySqlCommand cmd = new MySqlCommand(
                           "SELECT COUNT(*) FROM users WHERE role = 'admin'", connexion))
                {
                    object res = cmd.ExecuteScalar();
                    return res == null || res == DBNull.Value ? 0 : Convert.ToInt32(res);
                }
            }
        }

        /// <summary>
        /// Vérifie si un identifiant est déjà utilisé.
        /// </summary>
        public static bool IdentifiantExiste(string identifiant)
        {
            if (string.IsNullOrWhiteSpace(identifiant))
            {
                return false;
            }

            using (MySqlConnection connexion = new MySqlConnection(
                       MysqlConfig.ChaineConnexion("admin")))
            {
                connexion.Open();
                using (MySqlCommand cmd = new MySqlCommand(
                           "SELECT COUNT(*) FROM users WHERE identifiant = @identifiant", connexion))
                {
                    cmd.Parameters.AddWithValue("@identifiant", identifiant.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Liste les comptes utilisateurs (sans jamais exposer les empreintes).
        /// </summary>
        public static DataTable GetUtilisateurs()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, identifiant, nom, role, created_at " +
                "FROM users ORDER BY role, identifiant",
                "utilisateurs");
        }

        /// <summary>
        /// Crée un compte utilisateur avec validation stricte du mot de passe
        /// et hachage PBKDF2-HMAC-SHA256.
        /// </summary>
        public static int CreerUtilisateur(string identifiant, string nom, string motDePasse, string role)
        {
            if (string.IsNullOrWhiteSpace(identifiant))
            {
                throw new ArgumentException("L'identifiant est obligatoire.");
            }

            string erreur;
            if (!MotDePasseRobuste(motDePasse, out erreur))
            {
                throw new ArgumentException(erreur);
            }

            string roleNormalise = string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase)
                ? "admin"
                : "user";

            string hash = HacherMotDePasse(motDePasse);

            using (MySqlConnection connexion = new MySqlConnection(
                       MysqlConfig.ChaineConnexion("admin")))
            {
                connexion.Open();
                using (MySqlCommand cmd = new MySqlCommand(
                           "INSERT INTO users (identifiant, password, nom, role) " +
                           "VALUES (@identifiant, @password, @nom, @role); " +
                           "SELECT LAST_INSERT_ID();", connexion))
                {
                    cmd.Parameters.AddWithValue("@identifiant", identifiant.Trim());
                    cmd.Parameters.AddWithValue("@password", hash);
                    cmd.Parameters.AddWithValue("@nom", string.IsNullOrWhiteSpace(nom) ? identifiant.Trim() : nom.Trim());
                    cmd.Parameters.AddWithValue("@role", roleNormalise);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Met à jour le mot de passe d'un utilisateur existant.
        /// </summary>
        public static void ChangerMotDePasse(int idUtilisateur, string nouveauMotDePasse)
        {
            string erreur;
            if (!MotDePasseRobuste(nouveauMotDePasse, out erreur))
            {
                throw new ArgumentException(erreur);
            }

            string hash = HacherMotDePasse(nouveauMotDePasse);

            GestionBoutique.executerRequeteAction(
                "UPDATE users SET password = @password WHERE id = @id",
                new MySqlParameter("@password", hash),
                new MySqlParameter("@id", idUtilisateur));
        }

        /// <summary>
        /// Supprime un compte utilisateur en empêchant de supprimer son propre
        /// compte ou le dernier administrateur.
        /// </summary>
        public static void SupprimerUtilisateur(int idUtilisateur, int idUtilisateurCourant)
        {
            if (idUtilisateur == idUtilisateurCourant)
            {
                throw new InvalidOperationException("Vous ne pouvez pas supprimer votre propre compte connecté.");
            }

            DataTable cible = GestionBoutique.getTuplesRequeteSelect(
                "SELECT role FROM users WHERE id = @id",
                "cibleUser",
                new MySqlParameter("@id", idUtilisateur));

            if (cible.Rows.Count == 0)
            {
                return;
            }

            string role = Convert.ToString(cible.Rows[0]["role"]);
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase) && NombreAdministrateurs() <= 1)
            {
                throw new InvalidOperationException("Impossible de supprimer le dernier administrateur.");
            }

            GestionBoutique.executerRequeteAction(
                "DELETE FROM users WHERE id = @id",
                new MySqlParameter("@id", idUtilisateur));
        }

        /// <summary>
        /// Contrôle la robustesse d'un mot de passe :
        /// 12 caractères min., majuscule, minuscule, chiffre et caractère spécial.
        /// </summary>
        public static bool MotDePasseRobuste(string motDePasse, out string messageErreur)
        {
            if (string.IsNullOrEmpty(motDePasse) || motDePasse.Length < LongueurMinimaleMotDePasse)
            {
                messageErreur = "Le mot de passe doit contenir au moins " + LongueurMinimaleMotDePasse + " caractères.";
                return false;
            }

            if (!motDePasse.Any(char.IsUpper) ||
                !motDePasse.Any(char.IsLower) ||
                !motDePasse.Any(char.IsDigit) ||
                !motDePasse.Any(c => !char.IsLetterOrDigit(c)))
            {
                messageErreur = "Le mot de passe doit contenir au moins une majuscule, une minuscule, un chiffre et un caractère spécial.";
                return false;
            }

            messageErreur = string.Empty;
            return true;
        }

        /// <summary>
        /// Calcule l'empreinte d'un mot de passe au format stocké en base.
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
        /// Vérifie un mot de passe contre une empreinte PBKDF2-HMAC-SHA256 stockée.
        /// </summary>
        public static bool MotDePasseValide(string motDePasse, string empreinteStockee)
        {
            return VerifierMotDePasse(motDePasse, empreinteStockee) == EtatEmpreinte.Valide;
        }

        /// <summary>
        /// Vérifie un mot de passe et distingue trois cas : mot de passe
        /// correct, mot de passe incorrect, ou empreinte qui n'est pas au
        /// format attendu (PBKDF2-HMAC-SHA256, 100 000 itérations au moins).
        ///
        /// Le dernier cas mérite un message à part : aucun mot de passe ne
        /// pourrait être vérifié tant que le compte n'a pas été réinitialisé.
        /// </summary>
        public static EtatEmpreinte VerifierMotDePasse(string motDePasse, string empreinteStockee)
        {
            if (string.IsNullOrEmpty(empreinteStockee) ||
                string.IsNullOrEmpty(motDePasse) ||
                !empreinteStockee.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                return EtatEmpreinte.FormatInattendu;
            }

            string[] morceaux = empreinteStockee.Split('$');
            if (morceaux.Length != 4)
            {
                return EtatEmpreinte.FormatInattendu;
            }

            int iterations;
            if (!int.TryParse(morceaux[1], out iterations) || iterations < IterationsParDefaut)
            {
                return EtatEmpreinte.FormatInattendu;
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
                return EtatEmpreinte.FormatInattendu;
            }

            if (sel.Length < 8 || attendu.Length != TailleCle)
            {
                return EtatEmpreinte.FormatInattendu;
            }

            byte[] calcule = Deriver(motDePasse, sel, iterations);
            return ComparaisonConstante(calcule, attendu)
                ? EtatEmpreinte.Valide
                : EtatEmpreinte.Incorrecte;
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
            if (string.IsNullOrEmpty(hex) || hex.Length % 2 != 0)
            {
                throw new FormatException("Chaîne hexadécimale invalide.");
            }

            byte[] resultat = new byte[hex.Length / 2];
            for (int i = 0; i < resultat.Length; i++)
            {
                resultat[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return resultat;
        }

        #endregion
    }

    /// <summary>
    /// État d'une empreinte de mot de passe lue en base.
    /// </summary>
    public enum EtatEmpreinte
    {
        /// <summary>Empreinte au format attendu, mot de passe correct.</summary>
        Valide,

        /// <summary>Empreinte au format attendu, mais mot de passe incorrect.</summary>
        Incorrecte,

        /// <summary>Empreinte absente ou dans un format non géré (BCRYPT, corrompue...).</summary>
        FormatInattendu,

        /// <summary>Aucun compte ne porte cet identifiant.</summary>
        CompteInconnu
    }
}
