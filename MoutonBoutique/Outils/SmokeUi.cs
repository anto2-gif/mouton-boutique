using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Vérification de l'interface, sans affichage.
    ///
    /// Utilisation :  MoutonBoutique.exe --smokeui
    ///
    /// Utilise un compte administrateur éphémère (supprimé en fin de test)
    /// pour construire chaque formulaire et vérifier le chargement de `produits`,
    /// `client`, `commande`, `users` et la génération du PDF.
    /// </summary>
    internal static class SmokeUi
    {
        private static readonly List<string> lignes = new List<string>();
        private static int echecs;

        public static int Executer()
        {
            lignes.Clear();
            echecs = 0;

            Ecrire("=== Verification de l'interface - Mouton Boutique ===");
            Ecrire("Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            Ecrire(string.Empty);

            string idTemp = "__smokeui_admin_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string mdpTemp = "Smk!" + Guid.NewGuid().ToString("N").Substring(0, 10) + "9Z";
            Utilisateur admin = null;

            try
            {
                GestionBoutique.seConnecter("admin");
                GestionUtilisateurs.CreerUtilisateur(idTemp, "Smoke Test Admin", mdpTemp, "admin");
                admin = GestionUtilisateurs.verifierIdentifiants(idTemp, mdpTemp);

                if (admin == null)
                {
                    throw new InvalidOperationException("Authentification de test impossible.");
                }

                Ecrire("[ OK ] authentification administrateur (compte ephemere)");

                FrmDemarrage principal = null;

                Etape("FrmDemarrage : construction", () =>
                {
                    principal = new FrmDemarrage(admin);
                    principal.CreateControl();
                });

                if (principal != null)
                {
                    foreach (string page in new[]
                             { "ShowDashboard", "ShowClients", "ShowProduits", "ShowCommandes", "ShowCategories", "ShowUtilisateurs", "ShowDashboard" })
                    {
                        string nomPage = page;

                        Etape("page " + nomPage, () =>
                        {
                            MethodInfo methode = typeof(FrmDemarrage).GetMethod(
                                nomPage, BindingFlags.NonPublic | BindingFlags.Instance);
                            methode.Invoke(principal, null);
                        });
                    }
                }

                FrmCommandes commandes = null;

                Etape("FrmCommandes : construction et chargement", () =>
                {
                    commandes = new FrmCommandes(admin);
                    commandes.CreateControl();
                });

                Etape("FrmAjoutModifClient : ajout", () =>
                {
                    using (FrmAjoutModifClient formulaire = new FrmAjoutModifClient(admin, null))
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifClient : modification (id 1)", () =>
                {
                    using (FrmAjoutModifClient formulaire = new FrmAjoutModifClient(admin, 1))
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifProduit : ajout", () =>
                {
                    using (FrmAjoutModifProduit formulaire = new FrmAjoutModifProduit(admin, null))
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifProduit : modification (id 1)", () =>
                {
                    using (FrmAjoutModifProduit formulaire = new FrmAjoutModifProduit(admin, 1))
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifUser : creation", () =>
                {
                    using (FrmAjoutModifUser formulaire = new FrmAjoutModifUser())
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifCategorie : creation", () =>
                {
                    using (FrmAjoutModifCategorie formulaire = new FrmAjoutModifCategorie())
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FrmAjoutModifCategorie : renommage (id 1)", () =>
                {
                    using (FrmAjoutModifCategorie formulaire = new FrmAjoutModifCategorie(1))
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("ExportCsv : export de deux commandes", () =>
                {
                    using (DataGridView grille = OutilsUi.CreerGrille())
                    {
                        grille.Columns.Add("Numero", "N° commande");
                        grille.Columns.Add("Total", "Total TTC");
                        grille.Columns.Add("Interne", "Interne");
                        grille.Columns["Interne"].Visible = false;

                        grille.Rows.Add("CMD-2026-0001", "1 379,60", 1);
                        grille.Rows.Add("CMD-2026-0002", "1 200,00", 2);

                        string chemin = Path.Combine(Path.GetTempPath(), "smokeui_commandes.csv");
                        int nb = ExportCsv.Exporter(grille, chemin);

                        string[] contenu = File.ReadAllLines(chemin);
                        File.Delete(chemin);

                        if (nb != 2 || contenu.Length != 3 ||
                            contenu[0] != "N° commande;Total TTC" ||
                            !contenu[1].StartsWith("CMD-2026-0001;1 379,60") ||
                            contenu[2].Contains("Interne"))
                        {
                            throw new InvalidOperationException(
                                "contenu CSV inattendu (" + nb + " ligne(s))");
                        }

                        Ecrire("        export : " + nb + " ligne(s), colonne masquee exclue");
                    }
                });

                Etape("FrmLogin : construction", () =>
                {
                    using (FrmLogin formulaire = new FrmLogin())
                    {
                        formulaire.CreateControl();
                    }
                });

                Etape("FacturePdf : generation du PDF de la commande 1", () =>
                {
                    string chemin = FacturePdf.Generer(1);

                    if (!File.Exists(chemin))
                    {
                        throw new IOException("fichier PDF absent : " + chemin);
                    }

                    Ecrire("        fichier : " + chemin + " (" + new FileInfo(chemin).Length + " octets)");
                });

                Etape("Apercu du recapitulatif (mise en page)", () =>
                {
                    using (FactureDocument doc = new FactureDocument
                    {
                        Entete = GestionCommandes.getEnteteCommande(1),
                        Lignes = GestionCommandes.getLignesCommande(1),
                        NumeroCommande = 1
                    })
                    {
                        using (System.Drawing.Bitmap image = new System.Drawing.Bitmap(850, 1100))
                        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(image))
                        {
                            g.Clear(System.Drawing.Color.White);

                            System.Drawing.Printing.PrintPageEventArgs args =
                                new System.Drawing.Printing.PrintPageEventArgs(
                                    g, new System.Drawing.Rectangle(0, 0, 850, 1100),
                                    new System.Drawing.Rectangle(50, 50, 750, 1000),
                                    new System.Drawing.Printing.PageSettings());
                            doc.PrintController = new System.Drawing.Printing.StandardPrintController();
                            typeof(FactureDocument)
                                .GetMethod("OnPrintPage", BindingFlags.NonPublic | BindingFlags.Instance)
                                .Invoke(doc, new object[] { args });

                            string apercu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                         "apercu_facture.png");
                            image.Save(apercu, System.Drawing.Imaging.ImageFormat.Png);
                            Ecrire("        apercu : " + apercu);
                        }
                    }
                });

                commandes?.Dispose();
                principal?.Dispose();
            }
            catch (Exception ex)
            {
                echecs++;
                Ecrire("[ECHEC] Verification interrompue : " + ex.Message);
            }
            finally
            {
                try
                {
                    GestionBoutique.seConnecter("admin");
                    GestionBoutique.executerRequeteAction(
                        "DELETE FROM users WHERE identifiant LIKE '__smokeui_%'");
                }
                catch (Exception)
                {
                    // ignoré
                }
            }

            Ecrire(string.Empty);
            Ecrire(echecs == 0
                ? "RESULTAT : tous les formulaires se construisent correctement."
                : "RESULTAT : " + echecs + " controle(s) en echec.");

            EcrireFichier();
            return echecs == 0 ? 0 : 1;
        }

        private static void Etape(string libelle, Action action)
        {
            try
            {
                action();
                Ecrire("[ OK ] " + libelle);
            }
            catch (TargetInvocationException ex)
            {
                echecs++;
                Ecrire("[ECHEC] " + libelle + " -> " +
                       (ex.InnerException == null ? ex.Message : ex.InnerException.Message));
            }
            catch (Exception ex)
            {
                echecs++;
                Ecrire("[ECHEC] " + libelle + " -> " + ex.Message);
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
                string chemin = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "smokeui.log");
                File.WriteAllLines(chemin, lignes, Encoding.UTF8);
            }
            catch (Exception)
            {
                // le rapport reste disponible dans la console
            }
        }
    }
}
