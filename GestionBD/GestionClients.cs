using System;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;

namespace GestionBD.MySQL
{
        /// <summary>
    /// Compte de connexion au site attribué à un client : identifiant et mot de
    /// passe en clair (affiché une seule fois, jamais stocké tel quel).
    /// </summary>
    public class CompteClient
    {
        public int IdClient { get; set; }
        public string Identifiant { get; set; }
        public string MotDePasse { get; set; }
    }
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
        /// Convertit un texte facultatif en NULL lorsqu'il est vide.
        ///
        /// La colonne client.email porte une clé UNIQUE : une adresse vide ne
        /// doit donc jamais être écrite telle quelle, sinon la base refuse le
        /// deuxième client sans adresse (doublon sur la chaîne vide).
        /// </summary>
        private static object TexteOuNull(string valeur)
        {
            return string.IsNullOrWhiteSpace(valeur) ? (object)DBNull.Value : valeur.Trim();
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
                new MySqlParameter("@p_email", TexteOuNull(email)),
                idGenere);

                        return idGenere.Value == null || idGenere.Value == DBNull.Value
                ? 0
                : Convert.ToInt32(idGenere.Value);
        }
        /// <summary>
        /// Crée un client ET son compte sur le site (identifiant + mot de passe).
        ///
        /// La fiche est créée par sp_ajouter_client, puis ses identifiants sont
        /// enregistrés par sp_definir_identifiants_client. Si la seconde étape
        /// échoue, la fiche est supprimée : aucun client ne reste sans accès.
        ///
        /// Le mot de passe est tiré au hasard et renvoyé en clair une seule fois
        /// (l'application l'affiche au vendeur qui le communique au client) ; la
        /// base ne conserve que son empreinte PBKDF2.
        /// </summary>
        /// <returns>Identifiant de la fiche et couple de connexion créé.</returns>
        public static CompteClient ajouterAvecCompte(string nom, string prenom, string rue,
                                                    string codePostal, string ville,
                                                    string tel, string email)
        {
            int id = ajouter(nom, prenom, rue, codePostal, ville, tel, email);
            if (id <= 0)
            {
                throw new InvalidOperationException("Le client n'a pas pu être créé.");
            }
            string identifiant = proposerIdentifiant(prenom, nom);
            string motDePasse = genererMotDePasse();
            try
            {
                definirIdentifiants(id, identifiant, GestionUtilisateurs.HacherMotDePasse(motDePasse));
            }
            catch
            {
                try
                {
                    supprimer(id);
                }
                catch
                {
                    // La suppression est elle aussi impossible : on remonte
                    // l'erreur d'origine à l'appelant.
                }
                throw;
            }
            return new CompteClient
            {
                IdClient = id,
                Identifiant = identifiant,
                MotDePasse = motDePasse
            };
        }
        /// <summary>
        /// Enregistre les identifiants de connexion d'un client.
        /// </summary>
        /// <param name="empreinteMotDePasse">Empreinte PBKDF2 (jamais le mot de passe en clair).</param>
        public static void definirIdentifiants(int idClient, string identifiant, string empreinteMotDePasse)
        {
            GestionBoutique.executerProcedure(
                "sp_definir_identifiants_client",
                new MySqlParameter("@p_idClient", idClient),
                new MySqlParameter("@p_identifiant", identifiant),
                new MySqlParameter("@p_password", empreinteMotDePasse));
        }
        /// <summary>
        /// Vrai si l'identifiant de connexion est déjà pris par un client.
        /// </summary>
        public static bool identifiantExiste(string identifiant)
        {
            if (string.IsNullOrWhiteSpace(identifiant))
            {
                return false;
            }
            int nombre = GestionBoutique.getEntierScalaire(
                "SELECT COUNT(*) FROM client WHERE identifiant = @identifiant",
                new MySqlParameter("@identifiant", identifiant.Trim()));
            return nombre > 0;
        }
        /// <summary>
        /// Propose un identifiant libre de la forme « prenom.nom ».
        /// </summary>
        public static string proposerIdentifiant(string prenom, string nom)
        {
            string baseIdentifiant = NormaliserIdentifiant(prenom) + "." + NormaliserIdentifiant(nom);
            baseIdentifiant = baseIdentifiant.Trim('.');
            if (baseIdentifiant.Length < 3)
            {
                baseIdentifiant = "client";
            }
            string candidat = baseIdentifiant;
            int suffixe = 1;
            while (identifiantExiste(candidat))
            {
                suffixe++;
                candidat = baseIdentifiant + suffixe;
            }
            return candidat;
        }
        /// <summary>
        /// Tire un mot de passe de 14 caractères : majuscule, minuscule,
        /// chiffre et caractère spécial garantis (politique de la table client).
        /// </summary>
        public static string genererMotDePasse()
        {
            const string majuscules = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string minuscules = "abcdefghijkmnpqrstuvwxyz";
            const string chiffres = "23456789";
            const string speciaux = "!@#%&=?";
            const string tous = majuscules + minuscules + chiffres + speciaux;
            char[] motDePasse = new char[14];
            using (RandomNumberGenerator generateur = RandomNumberGenerator.Create())
            {
                motDePasse[0] = TirerCaractere(generateur, majuscules);
                motDePasse[1] = TirerCaractere(generateur, minuscules);
                motDePasse[2] = TirerCaractere(generateur, chiffres);
                motDePasse[3] = TirerCaractere(generateur, speciaux);
                for (int i = 4; i < motDePasse.Length; i++)
                {
                    motDePasse[i] = TirerCaractere(generateur, tous);
                }
                // Mélange de Fisher-Yates : les quatre classes garanties ne
                // restent pas aux quatre premières places.
                for (int i = motDePasse.Length - 1; i > 0; i--)
                {
                    int j = TirerIndex(generateur, i + 1);
                    char tampon = motDePasse[i];
                    motDePasse[i] = motDePasse[j];
                    motDePasse[j] = tampon;
                }
            }
            return new string(motDePasse);
        }
        private static char TirerCaractere(RandomNumberGenerator generateur, string alphabet)
        {
            return alphabet[TirerIndex(generateur, alphabet.Length)];
        }
        /// <summary>
        /// Entier aléatoire sans biais : les valeurs au-delà du dernier multiple
        /// de « maximum » sont retirées (rejet).
        /// </summary>
        private static int TirerIndex(RandomNumberGenerator generateur, int maximum)
        {
            byte[] tampon = new byte[1];
            int limite = 256 - (256 % maximum);
            int valeur;
            do
            {
                generateur.GetBytes(tampon);
                valeur = tampon[0];
            }
            while (valeur >= limite);
            return valeur % maximum;
        }
        /// <summary>
        /// Réduit un nom à sa forme d'identifiant : sans accent, en minuscules,
        /// seuls les lettres et les chiffres sont conservés.
        /// </summary>
        private static string NormaliserIdentifiant(string valeur)
        {
            string decompose = (valeur ?? string.Empty).Normalize(NormalizationForm.FormD);
            StringBuilder resultat = new StringBuilder();
            foreach (char caractere in decompose)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caractere) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }
                char minuscule = char.ToLowerInvariant(caractere);
                if ((minuscule >= 'a' && minuscule <= 'z') || (minuscule >= '0' && minuscule <= '9'))
                {
                    resultat.Append(minuscule);
                }
            }
            return resultat.ToString();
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
                new MySqlParameter("@email", TexteOuNull(email)),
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
