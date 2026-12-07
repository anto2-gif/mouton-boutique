using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using GestionBD.MySQL;
using MySqlConnector;

namespace MoutonBoutique
{
    /// <summary>
    /// Vérification automatique de la chaîne complète, sans interface.
    ///
    /// Utilisation :  MoutonBoutique.exe --selftest
    ///
    /// Contrôle la connexion, la politique de mots de passe et l'authentification
    /// PBKDF2 avec des comptes éphémères (aucun compte de démonstration),
    /// les procédures stockées sur `produits` et `client`, la fonction,
    /// les triggers (stock et total) et le moindre privilège MySQL.
    /// </summary>
    internal static class AutoTest
    {
        private static readonly List<string> lignes = new List<string>();
        private static int echecs;

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processusParent);

        public static int Executer()
        {
            AttachConsole(-1);
            lignes.Clear();
            echecs = 0;

            Ecrire("=== Verification automatique - Mouton Boutique ===");
            Ecrire("Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            Ecrire(string.Empty);

            try
            {
                TesterConnexionEtStatistiques();
                TesterAuthentification();
                TesterRecherche();
                TesterRechercheAvancee();
                TesterCategories();
                TesterReapprovisionnement();
                TesterCrudClients();
                TesterClientsSansEmail();
                TesterComptesClients();
                TesterCrudProduits();
                TesterFormulePanier();
                TesterCreationCommande();
                TesterAnnulationCommande();
                TesterDroitsVendeur();
            }
            catch (Exception ex)
            {
                echecs++;
                Ecrire("[ECHEC] Exception non gérée : " + ex.Message);
            }
            finally
            {
                try
                {
                    GestionBoutique.seConnecter("admin");
                }
                catch (Exception)
                {
                    // ignoré : le rapport est déjà écrit
                }
            }

            Ecrire(string.Empty);
            Ecrire(echecs == 0
                ? "RESULTAT : tous les controles sont passes."
                : "RESULTAT : " + echecs + " controle(s) en echec.");

            EcrireFichier();

            try
            {
                Console.WriteLine(string.Join(Environment.NewLine, lignes));
            }
            catch (Exception)
            {
                // pas de console attachée : le fichier selftest.log suffit
            }

            return echecs == 0 ? 0 : 1;
        }

        #region scénarios

        private static void TesterConnexionEtStatistiques()
        {
            Ecrire("-- Connexion et procedure de statistiques --");

            GestionBoutique.seConnecter("admin");
            Verifier("connexion MySQL (compte administrateur)", GestionBoutique.EstConnecte);

            int nbClients;
            int nbProduits;
            int nbCommandes;
            decimal chiffreAffaires;

            GestionCommandes.getStatistiques(out nbClients, out nbProduits,
                                             out nbCommandes, out chiffreAffaires);

            Verifier("sp_stats_boutique : nombre de clients > 0", nbClients > 0);
            Verifier("sp_stats_boutique : nombre de produits > 0", nbProduits > 0);
            Ecrire("   clients = " + nbClients + ", produits = " + nbProduits +
                   ", commandes = " + nbCommandes + ", CA = " + chiffreAffaires.ToString("N2") + " EUR");
        }

        private static void TesterAuthentification()
        {
            Ecrire("-- Authentification (PBKDF2, politique stricte, zero compte demo) --");

            string errFaible;
            Verifier("mot de passe faible refuse par la politique",
                     !GestionUtilisateurs.MotDePasseRobuste("admin123", out errFaible));

            string suffixe = Guid.NewGuid().ToString("N").Substring(0, 8);
            string idAdmin = "__selftest_admin_" + suffixe;
            string idVendeur = "__selftest_user_" + suffixe;
            string mdpAdmin = "Adm!" + Guid.NewGuid().ToString("N").Substring(0, 10) + "9A";
            string mdpVendeur = "Vnd!" + Guid.NewGuid().ToString("N").Substring(0, 10) + "9B";

            int pkAdmin = 0;
            int pkVendeur = 0;

            try
            {
                pkAdmin = GestionUtilisateurs.CreerUtilisateur(idAdmin, "Audit Admin", mdpAdmin, "admin");
                pkVendeur = GestionUtilisateurs.CreerUtilisateur(idVendeur, "Audit Vendeur", mdpVendeur, "user");

                Verifier("creation compte administrateur ephemere", pkAdmin > 0);
                Verifier("creation compte vendeur ephemere", pkVendeur > 0);

                Utilisateur admin = GestionUtilisateurs.verifierIdentifiants(idAdmin, mdpAdmin);
                Verifier("authentification administrateur PBKDF2", admin != null && admin.EstAdmin);

                Utilisateur vendeur = GestionUtilisateurs.verifierIdentifiants(idVendeur, mdpVendeur);
                Verifier("authentification vendeur PBKDF2", vendeur != null && !vendeur.EstAdmin);

                Utilisateur intrus = GestionUtilisateurs.verifierIdentifiants(idAdmin, "MauvaisMotDePasse!99");
                Verifier("mot de passe errone refuse", intrus == null);

                Utilisateur inconnu = GestionUtilisateurs.verifierIdentifiants("inconnu_" + suffixe, mdpAdmin);
                Verifier("identifiant inconnu refuse", inconnu == null);
            }
            finally
            {
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM users WHERE identifiant LIKE '__selftest_%'");
            }
        }

        private static void TesterRecherche()
        {
            Ecrire("-- Procedure de consultation sp_rechercher_clients --");

            int total = GestionClients.getTuples().Rows.Count;
            int trouve = GestionClients.getTuplesByRecherche("mart", string.Empty).Rows.Count;
            int parVille = GestionClients.getTuplesByRecherche(string.Empty, "Angers").Rows.Count;

            Verifier("recherche vide : tous les clients", total > 0);
            Verifier("recherche 'mart' : au moins un client", trouve >= 1);
            Verifier("filtre ville 'Angers' : au moins un client", parVille >= 1);
            Ecrire("   " + total + " clients, " + trouve + " pour 'mart', " +
                   parVille + " a Angers");
        }

        private static void TesterRechercheAvancee()
        {
            Ecrire("-- Recherche avancee : prix, materiau, dates, reference --");

            int tous = GestionProduits.getTuplesByRecherche(string.Empty, 0).Rows.Count;
            int chers = GestionProduits.getTuplesByRecherche(
                string.Empty, 0, 500m, null, null).Rows.Count;
            int bois = GestionProduits.getTuplesByRecherche(
                string.Empty, 0, null, null, "bois").Rows.Count;

            Verifier("filtre de prix (>= 500 EUR) inferieur au total", chers < tous);
            Verifier("filtre par materiau (bois) inferieur au total", bois < tous);

            DataTable futures = GestionCommandes.getCommandesByRecherche(
                string.Empty, string.Empty, DateTime.Today.AddDays(1), null, 100);
            Verifier("filtre par date (commandes futures) : aucune ligne",
                     futures.Rows.Count == 0);

            DataTable passees = GestionCommandes.getCommandesByRecherche(
                string.Empty, string.Empty, DateTime.Today.AddYears(-1), null, 100);
            Verifier("filtre par date (12 derniers mois) : commandes visibles",
                     passees.Rows.Count > 0);

            string reference = GestionCommandes.getReference(1);
            Verifier("reference lisible de la commande 1 (CMD-AAAA-0001)",
                     reference.StartsWith("CMD-") && reference.EndsWith("-0001"));

            DataTable parReference = GestionCommandes.getCommandesByRecherche(
                reference, string.Empty, 100);
            Verifier("recherche par reference lisible", parReference.Rows.Count == 1);

            Ecrire("   " + tous + " produits, " + chers + " a plus de 500 EUR, " +
                   bois + " en bois, reference " + reference);
        }

        private static void TesterCategories()
        {
            Ecrire("-- CRUD categorie --");

            int avant = GestionCategories.getTuplesAvecCompteur().Rows.Count;
            string libelle = "Catégorie de test " + Guid.NewGuid().ToString("N").Substring(0, 6);
            int id = 0;

            try
            {
                id = GestionCategories.ajouter(libelle);
                Verifier("creation d'une categorie", id > 0);
                Verifier("categorie creee visible dans la liste",
                         GestionCategories.getTuplesAvecCompteur().Rows.Count == avant + 1);

                GestionCategories.modifier(id, libelle + " (renommee)");
                DataRow fiche = GestionCategories.getTupleById(id);
                Verifier("renommage de la categorie", fiche != null &&
                         Convert.ToString(fiche["libelle"]).EndsWith("(renommee)"));

                Verifier("unicite du libelle refusee",
                         !GestionCategories.LibelleDisponible(libelle + " (renommee)", 0));
                Verifier("libelle vide refuse", !GestionCategories.LibelleDisponible("", 0));
            }
            finally
            {
                if (id > 0)
                {
                    GestionCategories.supprimer(id);
                }
                else
                {
                    GestionBoutique.executerRequeteAction(
                        "DELETE FROM categorie WHERE libelle LIKE 'Catégorie de test%'");
                }
            }

            Verifier("categorie de test supprimee",
                     GestionCategories.getTuplesAvecCompteur().Rows.Count == avant);
        }

        private static void TesterReapprovisionnement()
        {
            Ecrire("-- Procedure sp_produits_a_reapprovisionner --");

            DataTable produits = GestionProduits.getProduitsAReapprovisionner();
            bool tousSousLeSeuil = true;

            foreach (DataRow ligne in produits.Rows)
            {
                int stock = Convert.ToInt32(ligne["stock"]);
                int seuil = Convert.ToInt32(ligne["seuil"]);

                if (stock > seuil || seuil < 0)
                {
                    tousSousLeSeuil = false;
                    break;
                }
            }

            Verifier("toutes les lignes sont sous le seuil", tousSousLeSeuil);
            Verifier("compteur du menu coherent avec la liste",
                     GestionProduits.getNbProduitsAReapprovisionner() == produits.Rows.Count);

            Ecrire("   " + produits.Rows.Count + " produit(s) a reapprovisionner");
        }

        private static void TesterCrudClients()
        {
            Ecrire("-- CRUD client (procedure d'action + parametres) --");

            GestionBoutique.executerRequeteAction(
                "DELETE FROM client WHERE email = 'audit.client@example.fr'");

            int id = 0;

            try
            {
                id = GestionClients.ajouter("Audit", "Verification", "1 rue du Test", "01000",
                                           "Testville", "0611111111", "audit.client@example.fr");
                Verifier("sp_ajouter_client : client cree (identifiant genere)", id > 0);

                DataRow fiche = GestionClients.getTupleById(id);
                Verifier("lecture du client cree", fiche != null &&
                         Convert.ToString(fiche["nom"]) == "Audit");

                GestionClients.modifier(id, "Audit", "Modifie", "2 rue du Test", "01000",
                                        "Testville", "0622222222", "audit.client@example.fr");
                fiche = GestionClients.getTupleById(id);
                Verifier("modification du client", fiche != null &&
                         Convert.ToString(fiche["prenom"]) == "Modifie");

                Verifier("controle d'unicite de l'e-mail",
                         GestionClients.emailExiste("audit.client@example.fr", 0));

                bool clientCommandeProtege = false;
                try
                {
                    GestionClients.supprimer(1);
                }
                catch (Exception)
                {
                    clientCommandeProtege = true;
                }

                Verifier("suppression d'un client commande refusee par la base",
                         clientCommandeProtege);
            }
            finally
            {
                if (id > 0)
                {
                    GestionClients.supprimer(id);
                }

                GestionBoutique.executerRequeteAction(
                    "DELETE FROM client WHERE email = 'audit.client@example.fr'");
            }

            Verifier("suppression du client de test", GestionClients.getTupleById(id) == null);
        }

        /// <summary>
        /// Un client créé depuis l'application reçoit un compte pour le site :
        /// identifiant unique et mot de passe stocké sous forme d'empreinte
        /// PBKDF2 (jamais en clair).
        /// </summary>
        private static void TesterComptesClients()
        {
            Ecrire("-- Compte du site cree avec la fiche client --");

            const string email = "audit.compte@example.fr";
            GestionBoutique.executerRequeteAction(
                "DELETE FROM client WHERE email = @email",
                new MySqlParameter("@email", email));

            int id = 0;

            try
            {
                CompteClient compte = GestionClients.ajouterAvecCompte(
                    "Compte", "Audit", "3 rue du Test", "01000", "Testville",
                    "0633333333", email);
                id = compte.IdClient;

                Verifier("fiche client creee avec un identifiant",
                         id > 0 && !string.IsNullOrEmpty(compte.Identifiant));
                Verifier("identifiant unique dans la table client",
                         GestionClients.identifiantExiste(compte.Identifiant));

                DataTable table = GestionBoutique.getTuplesRequeteSelect(
                    "SELECT identifiant, password FROM client WHERE id = @id",
                    "compteClient",
                    new MySqlParameter("@id", id));

                Verifier("une seule fiche pour le compte", table.Rows.Count == 1);

                if (table.Rows.Count == 1)
                {
                    string identifiant = Convert.ToString(table.Rows[0]["identifiant"]);
                    string empreinte = Convert.ToString(table.Rows[0]["password"]);

                    Verifier("identifiant enregistre", identifiant == compte.Identifiant);
                    Verifier("mot de passe stocke hache (PBKDF2)",
                             empreinte.StartsWith("PBKDF2$", StringComparison.Ordinal));
                    Verifier("mot de passe verifiable",
                             GestionUtilisateurs.MotDePasseValide(compte.MotDePasse, empreinte));
                    Verifier("empreinte d'un autre format signalee",
                             GestionUtilisateurs.VerifierMotDePasse(
                                 compte.MotDePasse,
                                 "$2y$10$0123456789012345678901234567890123456789012345678901")
                             == EtatEmpreinte.FormatInattendu);
                    Verifier("empreinte vide signalee",
                             GestionUtilisateurs.VerifierMotDePasse(compte.MotDePasse, string.Empty)
                             == EtatEmpreinte.FormatInattendu);
                    Verifier("mot de passe different d'un tirage a l'autre",
                             GestionClients.genererMotDePasse() != GestionClients.genererMotDePasse());

                    Ecrire("   compte " + identifiant + " (mot de passe non affiche)");
                }
            }
            finally
            {
                if (id > 0)
                {
                    try
                    {
                        GestionClients.supprimer(id);
                    }
                    catch
                    {
                        // La fiche est de toute facon supprimee par l'e-mail ci-dessous.
                    }
                }

                GestionBoutique.executerRequeteAction(
                    "DELETE FROM client WHERE email = @email",
                    new MySqlParameter("@email", email));
            }
        }

        private static void TesterClientsSansEmail()
        {
            Ecrire("-- Clients sans e-mail (colonne unique : NULL attendu) --");

            int premier = 0;
            int second = 0;

            try
            {
                premier = GestionClients.ajouter("SansMail", "Premier", string.Empty, string.Empty,
                                                 string.Empty, string.Empty, string.Empty);
                second = GestionClients.ajouter("SansMail", "Second", string.Empty, string.Empty,
                                                string.Empty, string.Empty, "   ");

                Verifier("deux clients sans e-mail acceptes", premier > 0 && second > 0);

                DataRow fiche = GestionClients.getTupleById(second);
                Verifier("e-mail vide enregistre en NULL", fiche != null && fiche["email"] == DBNull.Value);

                GestionClients.modifier(second, "SansMail", "Second", string.Empty, string.Empty,
                                        string.Empty, string.Empty, string.Empty);
                fiche = GestionClients.getTupleById(second);
                Verifier("effacer l'e-mail le remet a NULL", fiche != null && fiche["email"] == DBNull.Value);
            }
            finally
            {
                if (premier > 0)
                {
                    GestionClients.supprimer(premier);
                }

                if (second > 0)
                {
                    GestionClients.supprimer(second);
                }
            }

            Verifier("clients de test sans e-mail supprimes",
                     GestionClients.getTupleById(premier) == null &&
                     GestionClients.getTupleById(second) == null);
        }

        private static void TesterCrudProduits()
        {
            Ecrire("-- CRUD produits (table unifiee `produits`) --");

            GestionBoutique.executerRequeteAction(
                "DELETE FROM produits WHERE name LIKE 'Produit de test%'");

            int nombreAvant = GestionProduits.getNbTuples();

            try
            {
                GestionProduits.ajouter("Produit de test", "fenetre", "bois",
                                        "Cree par la verification", 125.50m, 3,
                                        "Uw 1.1 W/m²K", "100x120 cm", "Chene",
                                        string.Empty, true, 1, 1);

                Verifier("creation d'un produit dans `produits`", GestionProduits.getNbTuples() == nombreAvant + 1);

                DataTable recherche = GestionProduits.getTuplesByRecherche("Produit de test", 0);
                Verifier("recherche du produit cree (sp_rechercher_produits)", recherche.Rows.Count == 1);

                if (recherche.Rows.Count >= 1)
                {
                    int id = Convert.ToInt32(recherche.Rows[0]["id"]);

                    GestionProduits.modifier(id, "Produit de test modifie", "porte", "alu",
                                             "Modifie", 159.90m, 7, "Uw 0.9 W/m²K",
                                             "90x215 cm", "Anthracite", string.Empty, true, 2, 2);

                    DataRow fiche = GestionProduits.getTupleById(id);
                    Verifier("modification du produit dans `produits`", fiche != null &&
                             Convert.ToDecimal(fiche["prix_unitaire"]) == 159.90m &&
                             Convert.ToInt32(fiche["stock"]) == 7 &&
                             Convert.ToString(fiche["material_label"]) == "Aluminium");

                    Verifier("seuil de reapprovisionnement par defaut (5)",
                             fiche != null && Convert.ToInt32(fiche["seuil"]) == 5);

                    GestionProduits.supprimer(id);
                    Verifier("suppression du produit", GestionProduits.getNbTuples() == nombreAvant);
                }
            }
            finally
            {
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM produits WHERE name LIKE 'Produit de test%'");
            }
        }

        private static void TesterFormulePanier()
        {
            Ecrire("-- Classe metier Panier --");

            Panier panier = new Panier();
            panier.Ajouter(11, "Poignee aluminium", 19.90m, 3, 80);

            Verifier("total du panier (3 x 19,90 = 59,70)", panier.Total == 59.70m);

            panier.ModifierQuantite(11, 1, 80);
            Verifier("modification de quantite (1 x 19,90 = 19,90)", panier.Total == 19.90m);

            bool stockRefuse = false;
            try
            {
                panier.Ajouter(11, "Poignee aluminium", 19.90m, 500, 80);
            }
            catch (InvalidOperationException)
            {
                stockRefuse = true;
            }

            Verifier("stock insuffisant refuse par le panier", stockRefuse);

            panier.Vider();
            Verifier("vidage du panier", panier.EstVide);

            GestionBoutique.seConnecter("admin");
        }

        private static void TesterCreationCommande()
        {
            Ecrire("-- Commande : procedures, transaction, fonction et triggers --");

            const int idProduit = 11;
            const int quantite = 2;

            int stockAvant = GestionProduits.getStock(idProduit);
            int nombreAvant = GestionCommandes.getNbCommandes();
            int idCommande = 0;

            try
            {
                List<LigneCommande> lignesCommande = new List<LigneCommande>
                {
                    new LigneCommande
                    {
                        IdProduit = idProduit,
                        Nom = "Poignee aluminium",
                        PrixUnitaire = 19.90m,
                        Quantite = quantite
                    }
                };

                idCommande = GestionCommandes.creerCommande(1, lignesCommande);

                Verifier("sp_creer_commande : commande creee", idCommande > 0);
                Verifier("nombre de commandes incremente",
                         GestionCommandes.getNbCommandes() == nombreAvant + 1);

                decimal total = GestionCommandes.getTotalCommande(idCommande);
                Verifier("fn_total_commande (2 x 19,90 = 39,80)", total == 39.80m);

                int stockApres = GestionProduits.getStock(idProduit);
                Verifier("trigger : stock decremente de " + quantite,
                         stockApres == stockAvant - quantite);
                Ecrire("   commande n° " + idCommande + ", total = " + total.ToString("N2") +
                       " EUR, stock " + stockAvant + " -> " + stockApres);

                GestionCommandes.modifierStatut(idCommande, "en preparation");
                DataTable rechercheCmd = GestionCommandes.getCommandesByRecherche(
                    idCommande.ToString(), "en preparation", 10);
                Verifier("recherche commande et modification statut", rechercheCmd.Rows.Count == 1);

                GestionCommandes.supprimerLigne(idCommande, idProduit);
                Verifier("trigger AFTER DELETE : stock restitue",
                         GestionProduits.getStock(idProduit) == stockAvant);
            }
            finally
            {
                if (idCommande > 0)
                {
                    GestionCommandes.supprimerCommande(idCommande);
                }
            }

            Verifier("commande de test nettoyee",
                     GestionCommandes.getNbCommandes() == nombreAvant);
            Verifier("stock final identique au stock initial",
                     GestionProduits.getStock(idProduit) == stockAvant);
        }

        private static void TesterAnnulationCommande()
        {
            Ecrire("-- Annulation d'une commande : restitution du stock --");

            DataTable disponibles = GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, name, prix_unitaire, stock FROM produits " +
                "WHERE active = 1 AND stock > 0 ORDER BY id LIMIT 1", "produitAnnulation");

            if (disponibles.Rows.Count == 0)
            {
                Verifier("produit disponible pour tester l'annulation", false);
                return;
            }

            DataRow produit = disponibles.Rows[0];
            int idProduit = Convert.ToInt32(produit["id"]);
            string nom = Convert.ToString(produit["name"]);
            decimal prix = Convert.ToDecimal(produit["prix_unitaire"]);
            int stockAvant = GestionProduits.getStock(idProduit);
            int idCommande = 0;

            int nbClients;
            int nbProduits;
            int nbCommandes;
            decimal caAvant;
            GestionCommandes.getStatistiques(out nbClients, out nbProduits, out nbCommandes, out caAvant);

            try
            {
                idCommande = GestionCommandes.creerCommande(1, new List<LigneCommande>
                {
                    new LigneCommande
                    {
                        IdProduit = idProduit,
                        Nom = nom,
                        PrixUnitaire = prix,
                        Quantite = 1
                    }
                });

                Verifier("commande creee : stock decremente",
                         GestionProduits.getStock(idProduit) == stockAvant - 1);

                decimal caApresCreation;
                GestionCommandes.getStatistiques(out nbClients, out nbProduits, out nbCommandes,
                                                 out caApresCreation);
                Verifier("CA : la commande validee est comptee",
                         caApresCreation == caAvant + prix);

                GestionCommandes.modifierStatut(idCommande, "annulee");
                Verifier("annulation : stock restitue",
                         GestionProduits.getStock(idProduit) == stockAvant);

                decimal caApresAnnulation;
                GestionCommandes.getStatistiques(out nbClients, out nbProduits, out nbCommandes,
                                                 out caApresAnnulation);
                Verifier("CA : la commande annulee est exclue", caApresAnnulation == caAvant);

                GestionCommandes.modifierStatut(idCommande, "validee");
                Verifier("reouverture : stock de nouveau decremente",
                         GestionProduits.getStock(idProduit) == stockAvant - 1);

                GestionCommandes.modifierStatut(idCommande, "annulee");
                Verifier("seconde annulation : stock restitue",
                         GestionProduits.getStock(idProduit) == stockAvant);

                GestionCommandes.supprimerCommande(idCommande);
                idCommande = 0;

                Verifier("suppression d'une commande annulee : pas de double restitution",
                         GestionProduits.getStock(idProduit) == stockAvant);
            }
            finally
            {
                if (idCommande > 0)
                {
                    GestionCommandes.supprimerCommande(idCommande);
                }
            }

            Verifier("stock final identique au stock initial",
                     GestionProduits.getStock(idProduit) == stockAvant);
        }

        private static void TesterDroitsVendeur()
        {
            Ecrire("-- Droits MySQL du compte vendeur (moindre privilege) --");

            GestionBoutique.seConnecter("user");
            Verifier("connexion MySQL (compte vendeur)", GestionBoutique.EstConnecte);

            int lecture = GestionProduits.getNbTuples();
            Verifier("le vendeur peut consulter le catalogue `produits`", lecture > 0);

            bool lectureUsersRefusee = false;
            try
            {
                GestionBoutique.getEntierScalaire("SELECT COUNT(*) FROM users");
            }
            catch (Exception)
            {
                lectureUsersRefusee = true;
            }
            Verifier("le vendeur ne peut pas lire la table `users` (droits MySQL)", lectureUsersRefusee);

            bool ecritureRefusee = false;
            try
            {
                GestionBoutique.executerRequeteAction(
                    "INSERT INTO client (nom, prenom) VALUES ('Test', 'Droits')");
            }
            catch (Exception)
            {
                ecritureRefusee = true;
            }
            Verifier("le vendeur ne peut pas inserer un client (droits MySQL)", ecritureRefusee);

            int nombreAvant = GestionCommandes.getNbCommandes();
            int commandeCreee = 0;

            bool commandeVideRefusee = false;

            try
            {
                GestionCommandes.creerCommande(1, new List<LigneCommande>());
            }
            catch (InvalidOperationException)
            {
                commandeVideRefusee = true;
            }

            Verifier("commande sans ligne refusee", commandeVideRefusee);

            try
            {
                commandeCreee = GestionCommandes.creerCommande(1, new List<LigneCommande>
                {
                    new LigneCommande
                    {
                        IdProduit = 11,
                        Nom = "Poignee aluminium",
                        PrixUnitaire = 19.90m,
                        Quantite = 1
                    }
                });
            }
            catch (Exception ex)
            {
                Ecrire("   detail : " + ex.Message);
            }

            Verifier("le vendeur peut creer une commande (procedure autorisee)", commandeCreee > 0);

            bool suppressionRefusee = false;
            try
            {
                GestionCommandes.supprimerCommande(commandeCreee);
            }
            catch (Exception)
            {
                suppressionRefusee = true;
            }
            Verifier("le vendeur ne peut pas supprimer une commande (droits MySQL)", suppressionRefusee);

            // Nettoyage avec le compte administrateur uniquement
            GestionBoutique.seConnecter("admin");

            if (commandeCreee > 0)
            {
                GestionCommandes.supprimerCommande(commandeCreee);
            }

            Verifier("commande de test nettoyee",
                     GestionCommandes.getNbCommandes() == nombreAvant);
        }

        #endregion

        #region rapport

        private static void Verifier(string libelle, bool condition)
        {
            if (condition)
            {
                Ecrire("[ OK ] " + libelle);
            }
            else
            {
                echecs++;
                Ecrire("[ECHEC] " + libelle);
            }
        }

        private static void Ecrire(string texte)
        {
            lignes.Add(texte);
        }

        private static void EcrireFichier()
        {
            try
            {
                string chemin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "selftest.log");
                File.WriteAllLines(chemin, lignes, Encoding.UTF8);
            }
            catch (Exception)
            {
                // le rapport reste disponible dans la console
            }
        }

        #endregion
    }
}
