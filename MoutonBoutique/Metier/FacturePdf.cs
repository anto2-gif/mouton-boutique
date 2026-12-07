using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Génération du récapitulatif de commande au format PDF.
    ///
    /// Le document est construit avec PrintDocument puis envoyé vers
    /// l'imprimante virtuelle « Microsoft Print to PDF » (livrée avec
    /// Windows 10/11) : aucun composant externe n'est nécessaire.
    /// L'aperçu avant impression utilise le même document.
    /// </summary>
    public static class FacturePdf
    {
        private const string ImprimantePdf = "Microsoft Print to PDF";

        /// <summary>Dossier de destination des factures.</summary>
        public static string DossierFactures
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "MoutonBoutique", "Factures");
            }
        }

        /// <summary>
        /// Génère le PDF d'une commande et retourne le chemin du fichier créé.
        /// </summary>
        public static string Generer(int idCommande)
        {
            if (!ImprimanteInstallee(ImprimantePdf))
            {
                throw new InvalidOperationException(
                    "L'imprimante virtuelle \"" + ImprimantePdf + "\" n'est pas installée sur ce poste.\n" +
                    "Utilisez l'aperçu avant impression, ou installez cette imprimante " +
                    "(Paramètres Windows > Imprimantes).");
            }

            Directory.CreateDirectory(DossierFactures);

            string nomFichier = string.Format("Facture_{0:D5}_{1:yyyyMMdd_HHmmss}.pdf",
                                              idCommande, DateTime.Now);
            string chemin = Path.Combine(DossierFactures, nomFichier);

            using (FactureDocument document = CreerDocument(idCommande))
            {
                document.PrinterSettings.PrinterName = ImprimantePdf;
                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = chemin;
                document.PrintController = new StandardPrintController();
                document.Print();
            }

            // L'imprimante virtuelle écrit le fichier via le spouleur : le
            // document n'est pas disponible immédiatement après Print().
            if (!AttendreFichier(chemin, 8000))
            {
                throw new IOException(
                    "Le fichier PDF n'a pas pu être créé.\n" +
                    "Vérifiez que l'imprimante \"" + ImprimantePdf + "\" est disponible.");
            }

            return chemin;
        }

        /// <summary>
        /// Ouvre l'aperçu avant impression d'une commande.
        /// </summary>
        public static void Apercu(int idCommande)
        {
            using (FactureDocument document = CreerDocument(idCommande))
            using (PrintPreviewDialog apercu = new PrintPreviewDialog())
            {
                apercu.Document = document;
                apercu.Width = 900;
                apercu.Height = 700;
                apercu.Text = "Aperçu du récapitulatif de commande n° " + idCommande;
                apercu.ShowDialog();
            }
        }

        /// <summary>
        /// Imprime directement le récapitulatif sur l'imprimante choisie
        /// (boîte de dialogue d'impression de Windows).
        /// </summary>
        public static void Imprimer(int idCommande)
        {
            using (FactureDocument document = CreerDocument(idCommande))
            using (PrintDialog dialogue = new PrintDialog())
            {
                dialogue.Document = document;
                dialogue.UseEXDialog = true;

                if (dialogue.ShowDialog() == DialogResult.OK)
                {
                    document.Print();
                }
            }
        }

        /// <summary>
        /// Ouvre le PDF généré avec le lecteur par défaut.
        /// </summary>
        public static void Ouvrir(string chemin)
        {
            if (File.Exists(chemin))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(chemin)
                {
                    UseShellExecute = true
                });
            }
        }

        private static FactureDocument CreerDocument(int idCommande)
        {
            DataRow entete = GestionCommandes.getEnteteCommande(idCommande);

            if (entete == null)
            {
                throw new InvalidOperationException("Commande n° " + idCommande + " introuvable.");
            }

            return new FactureDocument
            {
                Entete = entete,
                Lignes = GestionCommandes.getLignesCommande(idCommande),
                NumeroCommande = idCommande,
                Reference = GestionCommandes.getReference(idCommande),
                Annulee = string.Equals(Convert.ToString(entete["statut"]), "annulee",
                                        StringComparison.OrdinalIgnoreCase)
            };
        }

        /// <summary>
        /// Attend que le spouleur ait fini d'écrire le fichier (durée bornée).
        /// </summary>
        private static bool AttendreFichier(string chemin, int delaiMaxMs)
        {
            int ecoule = 0;

            while (ecoule < delaiMaxMs)
            {
                if (File.Exists(chemin) && new FileInfo(chemin).Length > 0)
                {
                    return true;
                }

                System.Threading.Thread.Sleep(150);
                ecoule += 150;
            }

            return File.Exists(chemin) && new FileInfo(chemin).Length > 0;
        }

        private static bool ImprimanteInstallee(string nom)
        {
            foreach (string imprimante in PrinterSettings.InstalledPrinters)
            {
                if (string.Equals(imprimante, nom, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>
    /// Document imprimable du récapitulatif de commande.
    /// Gère la pagination (e.HasMorePages) et libère ses ressources.
    /// </summary>
    internal class FactureDocument : PrintDocument
    {
        public DataRow Entete { get; set; }
        public DataTable Lignes { get; set; }
        public int NumeroCommande { get; set; }

        /// <summary>Référence lisible (CMD-AAAA-0001), vide si inconnue.</summary>
        public string Reference { get; set; }

        /// <summary>True si la commande est annulée (affichage d'un bandeau).</summary>
        public bool Annulee { get; set; }

        private int indexLigne;
        private int numeroPage;

        private readonly Font policeTitre = new Font("Segoe UI", 20F, FontStyle.Bold);
        private readonly Font policeSociete = new Font("Segoe UI", 9F);
        private readonly Font policeSection = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font policeTexte = new Font("Segoe UI", 10F);
        private readonly Font policeEnteteTableau = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Font policeTotal = new Font("Segoe UI", 13F, FontStyle.Bold);
        private readonly Font policePied = new Font("Segoe UI", 8F, FontStyle.Italic);
        private readonly Font policeAnnulation = new Font("Segoe UI", 16F, FontStyle.Bold);

        public FactureDocument()
        {
            DefaultPageSettings.Margins = new Margins(70, 70, 70, 70);
            DocumentName = "Récapitulatif de commande";
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            indexLigne = 0;
            numeroPage = 0;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);

            numeroPage++;
            Graphics g = e.Graphics;
            Rectangle zone = e.MarginBounds;

            float y = zone.Top;

            // ---- En-tête société -----------------------------------------
            g.DrawString("MOUTON BOUTIQUE", policeTitre, Brushes.Black, zone.Left, y);
            y += policeTitre.GetHeight(g) + 4;

            g.DrawString("Menuiserie - fabrication et pose", policeSociete, Brushes.DimGray,
                         zone.Left, y);
            y += policeSociete.GetHeight(g);
            g.DrawString("12 rue des Artisans - 49000 Angers", policeSociete, Brushes.DimGray,
                         zone.Left, y);
            y += policeSociete.GetHeight(g);
            g.DrawString("Tél. 02 41 00 00 00 - contact@mouton-boutique.fr", policeSociete,
                         Brushes.DimGray, zone.Left, y);

            // ---- Numéro de facture (à droite) ----------------------------
            string numero = Annulee
                ? "RÉCAPITULATIF ANNULÉ — " + (string.IsNullOrEmpty(Reference)
                    ? NumeroCommande.ToString("D5")
                    : Reference)
                : "FACTURE N° " + (string.IsNullOrEmpty(Reference)
                    ? NumeroCommande.ToString("D5")
                    : Reference);
            StringFormat aligneDroite = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString(numero, policeSection, Annulee ? Brushes.Firebrick : Brushes.Black,
                         new RectangleF(zone.Left, zone.Top, zone.Width, 30), aligneDroite);
            g.DrawString("Date : " + Convert.ToDateTime(Entete["dateCommande"]).ToString("dd/MM/yyyy"),
                         policeTexte, Brushes.Black,
                         new RectangleF(zone.Left, zone.Top + 26, zone.Width, 24), aligneDroite);

            // ---- Bandeau d'annulation ------------------------------------
            if (Annulee)
            {
                y += policeSociete.GetHeight(g) + 8;
                RectangleF bandeau = new RectangleF(zone.Left, y, zone.Width, policeAnnulation.GetHeight(g) + 14);
                using (SolidBrush fond = new SolidBrush(Color.FromArgb(255, 235, 235)))
                {
                    g.FillRectangle(fond, bandeau);
                }
                using (Pen bordure = new Pen(Color.Firebrick, 2F))
                {
                    g.DrawRectangle(bordure, bandeau.X, bandeau.Y, bandeau.Width, bandeau.Height);
                }
                StringFormat centre = new StringFormat { Alignment = StringAlignment.Center,
                                                        LineAlignment = StringAlignment.Center };
                g.DrawString("⚠  COMMANDE ANNULÉE — AUCUNE VALEUR COMPTABLE  ⚠",
                             policeAnnulation, Brushes.Firebrick, bandeau, centre);
                y += bandeau.Height + 16;
            }
            else
            {
                y += policeSociete.GetHeight(g) + 30;
            }

            // ---- Coordonnées du client -----------------------------------
            g.DrawString("CLIENT", policeEnteteTableau, Brushes.DimGray, zone.Left, y);
            y += 18;
            g.DrawString(Convert.ToString(Entete["prenom"]) + " " + Convert.ToString(Entete["nom"]),
                         policeSection, Brushes.Black, zone.Left, y);
            y += policeSection.GetHeight(g) + 2;

            g.DrawString(Convert.ToString(Entete["rue"]), policeTexte, Brushes.Black, zone.Left, y);
            y += policeTexte.GetHeight(g);
            g.DrawString(Convert.ToString(Entete["codePostal"]) + " " +
                         Convert.ToString(Entete["ville"]), policeTexte, Brushes.Black, zone.Left, y);
            y += policeTexte.GetHeight(g);
            g.DrawString(Convert.ToString(Entete["email"]), policeTexte, Brushes.DimGray, zone.Left, y);
            y += policeTexte.GetHeight(g) + 26;

            // ---- Colonnes du tableau -------------------------------------
            float colDesignation = zone.Left;
            float colQuantite = zone.Left + zone.Width * 0.58f;
            float colPrix = zone.Left + zone.Width * 0.70f;
            float colTotal = zone.Left + zone.Width * 0.88f;
            float hauteurLigne = policeTexte.GetHeight(g) + 10;

            g.DrawLine(Pens.Black, zone.Left, y, zone.Right, y);
            y += 4;
            g.DrawString("Désignation", policeEnteteTableau, Brushes.Black, colDesignation, y);
            g.DrawString("Qté", policeEnteteTableau, Brushes.Black, colQuantite, y);
            g.DrawString("P.U. TTC", policeEnteteTableau, Brushes.Black, colPrix, y);
            g.DrawString("Montant", policeEnteteTableau, Brushes.Black, colTotal, y);
            y += hauteurLigne;
            g.DrawLine(Pens.Black, zone.Left, y - 6, zone.Right, y - 6);

            // ---- Lignes de la commande -----------------------------------
            while (indexLigne < Lignes.Rows.Count)
            {
                // Prévoir la place du total (3 lignes) sur la dernière page
                if (y + hauteurLigne * 3 > zone.Bottom - 10)
                {
                    e.HasMorePages = true;
                    DrawPiedDePage(g, zone);
                    return;
                }

                DataRow ligne = Lignes.Rows[indexLigne];

                g.DrawString(Convert.ToString(ligne["Produit"]), policeTexte, Brushes.Black,
                             colDesignation, y);
                g.DrawString(Convert.ToString(ligne["Quantite"]), policeTexte, Brushes.Black,
                             colQuantite, y);
                g.DrawString(FormaterMontant(ligne["PrixUnitaire"]), policeTexte, Brushes.Black,
                             colPrix, y);
                g.DrawString(FormaterMontant(ligne["SousTotal"]), policeTexte, Brushes.Black,
                             colTotal, y);

                y += hauteurLigne;
                indexLigne++;
            }

            // ---- Totaux ---------------------------------------------------
            y += 8;
            g.DrawLine(Pens.Black, zone.Left, y, zone.Right, y);
            y += 10;

            decimal total = Convert.ToDecimal(Entete["total"]);
            decimal tva = total - (total / 1.20m);

            if (Annulee)
            {
                // Montant barré pour ne pas ressembler à une vente valide
                string montantBarre = "TOTAL TTC : " + total.ToString("N2", CultureInfo.CurrentCulture) + " €";
                g.DrawString(montantBarre, policeTotal, Brushes.Firebrick, colPrix - 30, y);
                SizeF taille = g.MeasureString(montantBarre, policeTotal);
                float yBarre = y + taille.Height / 2f;
                g.DrawLine(new Pen(Color.Firebrick, 2F), colPrix - 30, yBarre,
                           colPrix - 30 + taille.Width, yBarre);

                y += policeTotal.GetHeight(g) + 6;
                g.DrawString("Commande annulée : aucun encaissement, aucun montant dû.",
                             policePied, Brushes.Firebrick, colDesignation, y);
                y += policePied.GetHeight(g) + 18;
            }
            else
            {
                g.DrawString("TVA 20 % incluse : " + total.ToString("N2", CultureInfo.CurrentCulture) + " - " +
                             tva.ToString("N2", CultureInfo.CurrentCulture) + " €",
                             policePied, Brushes.DimGray, colDesignation, y + 6);

                g.DrawString("TOTAL TTC : " + total.ToString("N2", CultureInfo.CurrentCulture) + " €",
                             policeTotal, Brushes.Black, colPrix - 30, y);

                y += policeTotal.GetHeight(g) + 24;
            }
            g.DrawString("Merci de votre confiance.", policePied, Brushes.DimGray, zone.Left, y);

            DrawPiedDePage(g, zone);
            e.HasMorePages = false;
        }

        private void DrawPiedDePage(Graphics g, Rectangle zone)
        {
            string pied = "Mouton Boutique - SIRET 000 000 000 00000 - Page " + numeroPage;
            StringFormat centre = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(pied, policePied, Brushes.Gray,
                         new RectangleF(zone.Left, zone.Bottom - 18, zone.Width, 18), centre);
        }

        private static string FormaterMontant(object valeur)
        {
            return Convert.ToDecimal(valeur).ToString("N2", CultureInfo.CurrentCulture) + " €";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                policeTitre.Dispose();
                policeSociete.Dispose();
                policeSection.Dispose();
                policeTexte.Dispose();
                policeEnteteTableau.Dispose();
                policeTotal.Dispose();
                policePied.Dispose();
                policeAnnulation.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
