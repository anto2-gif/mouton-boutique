using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Vérification automatique de la chaîne complète, sans interface.
    ///
    /// Utilisation :  MoutonBoutique.exe --selftest
    ///
    /// Contrôle la connexion, l'authentification, les procédures stockées,
    /// la fonction, les triggers (stock et total) et les droits MySQL des
    /// deux comptes. Le rapport est écrit dans selftest.log ; le code de
    /// sortie vaut 0 si tous les contrôles passent, 1 sinon.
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
                TesterCrudClients();
                TesterCrudProduits();
                TesterFormulePanier();
                TesterCreationCommande();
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
            Ecrire("-- Authentification (table users, PBKDF2) --");

            Utilisateur admin = GestionUtilisateurs.verifierIdentifiants("grandChef", "Admin@2026");
            Verifier("connexion grandChef / Admin@2026", admin != null);
            Verifier("role administrateur reconnu", admin != null && admin.EstAdmin);

            Utilisateur vendeur = GestionUtilisateurs.verifierIdentifiants("petitChef", "Vendeur@2026");
            Verifier("connexion petitChef / Vendeur@2026", vendeur != null);
            Verifier("role vendeur reconnu", vendeur != null && !vendeur.EstAdmin);

            Utilisateur intrus = GestionUtilisateurs.verifierIdentifiants("grandChef", "mauvais");
            Verifier("mot de passe erroné refusé", intrus == null);

            Utilisateur inconnu = GestionUtilisateurs.verifierIdentifiants("inconnu", "Admin@2026");
            Verifier("identifiant inconnu refusé", inconnu == null);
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

        private static void TesterCrudClients()
        {
            Ecrire("-- CRUD client (procedure d'action + parametres) --");

            // Nettoyage préalable en cas d'exécution interrompue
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

        private static void TesterCrudProduits()
        {
            Ecrire("-- CRUD produit --");

            // Nettoyage préalable en cas d'exécution interrompue
            GestionBoutique.executerRequeteAction(
                "DELETE FROM produit WHERE nom LIKE 'Produit de test%'");

            int nombreAvant = GestionProduits.getNbTuples();

            try
            {
                GestionProduits.ajouter("Produit de test", "Cree par la verification", 12.50m, 3,
                                        string.Empty, 1, 1);

                Verifier("creation d'un produit", GestionProduits.getNbTuples() == nombreAvant + 1);

                DataTable recherche = GestionProduits.getTuplesByRecherche("Produit de test", 0);
                Verifier("recherche du produit cree (procedure)", recherche.Rows.Count == 1);

                if (recherche.Rows.Count >= 1)
                {
                    int id = Convert.ToInt32(recherche.Rows[0]["id"]);

                    GestionProduits.modifier(id, "Produit de test modifie", "Modifie", 15.90m, 7,
                                             string.Empty, 2, 2);

                    DataRow fiche = GestionProduits.getTupleById(id);
                    Verifier("modification du produit", fiche != null &&
                             Convert.ToDecimal(fiche["prix"]) == 15.90m &&
                             Convert.ToInt32(fiche["stock"]) == 7);

                    GestionProduits.supprimer(id);
                    Verifier("suppression du produit", GestionProduits.getNbTuples() == nombreAvant);
                }
            }
            finally
            {
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM produit WHERE nom LIKE 'Produit de test%'");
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

        private static void TesterDroitsVendeur()
        {
            Ecrire("-- Droits MySQL du compte vendeur --");

            GestionBoutique.seConnecter("user");
            Verifier("connexion MySQL (compte vendeur)", GestionBoutique.EstConnecte);

            int lecture = GestionProduits.getNbTuples();
            Verifier("le vendeur peut consulter le catalogue", lecture > 0);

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

            try
            {
                commandeCreee = GestionCommandes.creerCommande(1, new List<LigneCommande>());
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

            Verifier("le vendeur ne peut pas supprimer une commande (droits MySQL)",
                     suppressionRefusee);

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
