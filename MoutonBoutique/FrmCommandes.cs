using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionBD.MySQL;
using MySqlConnector;

namespace MoutonBoutique
{
    /// <summary>
    /// Prise de commande.
    ///
    /// Le panier est géré par la classe métier Panier ; l'enregistrement passe
    /// par GestionCommandes (procédures stockées dans une transaction) ; le
    /// récapitulatif est généré au format PDF.
    /// </summary>
    public class FrmCommandes : Form
    {
        private readonly Utilisateur utilisateur;
        private readonly Panier panier = new Panier();

        private ComboBox cbClients;
        private TextBox txtRecherche;
        private DataGridView dgvProduits;
        private DataGridView dgvPanier;
        private NumericUpDown numQuantite;
        private Label lblTotal;
        private Label lblStatut;
        private Button btnAjouter;
        private Button btnModifierQuantite;
        private Button btnRetirer;
        private Button btnVider;
        private Button btnValider;
        private Button btnApercu;
        private Button btnGenererPDF;

        private int derniereCommande;

        public FrmCommandes(Utilisateur utilisateur)
        {
            this.utilisateur = utilisateur;
            InitializeComponent();
            ChargerClients();
            ChargerProduits();
            RafraichirPanier();
        }

        #region interface

        private void InitializeComponent()
        {
            this.Text = "Nouvelle commande - Mouton Boutique";
            this.ClientSize = new Size(1180, 740);
            this.MinimumSize = new Size(980, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);

            // ---- Zone produits (remplit l'espace restant) ----------------
            Panel pnlGauche = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 10, 10, 10),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            Label lblProduits = new Label
            {
                Text = "Catalogue",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            FlowLayoutPanel barreProduits = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 4)
            };

            Label lblRecherche = new Label
            {
                Text = "Rechercher :",
                AutoSize = true,
                Margin = new Padding(0, 10, 6, 0)
            };
            txtRecherche = new TextBox
            {
                Width = 240,
                Margin = new Padding(0, 6, 0, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtRecherche.TextChanged += (s, e) => ChargerProduits();

            barreProduits.Controls.Add(lblRecherche);
            barreProduits.Controls.Add(txtRecherche);

            dgvProduits = CreerGrille();
            dgvProduits.MultiSelect = false;
            dgvProduits.DoubleClick += (s, e) => AjouterAuPanier();

            Panel pnlAjout = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(0, 8, 0, 0)
            };

            Label lblQte = new Label
            {
                Text = "Quantité :",
                Location = new Point(0, 15),
                AutoSize = true
            };
            numQuantite = new NumericUpDown
            {
                Location = new Point(80, 11),
                Width = 70,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Font = new Font("Segoe UI", 11F)
            };
            btnAjouter = CreerBouton("Ajouter au panier →", 160, 8, 190, Color.FromArgb(52, 152, 219));
            btnAjouter.Click += (s, e) => AjouterAuPanier();

            pnlAjout.Controls.Add(lblQte);
            pnlAjout.Controls.Add(numQuantite);
            pnlAjout.Controls.Add(btnAjouter);

            pnlGauche.Controls.Add(dgvProduits);   // Fill
            pnlGauche.Controls.Add(pnlAjout);      // Bottom
            pnlGauche.Controls.Add(barreProduits); // Top
            pnlGauche.Controls.Add(lblProduits);   // Top

            // ---- Zone panier ---------------------------------------------
            Panel pnlDroite = new Panel
            {
                Dock = DockStyle.Right,
                Width = 520,
                Padding = new Padding(10, 10, 18, 10),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            Label lblPanier = new Label
            {
                Text = "Panier de la commande",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            dgvPanier = CreerGrille();
            dgvPanier.MultiSelect = false;
            dgvPanier.ReadOnly = true;
            dgvPanier.DataBindingComplete += (s, e) => MettreEnFormePanier();
            dgvPanier.SelectionChanged += DgvPanier_SelectionChanged;

            Panel pnlActionsPanier = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(0, 8, 0, 0)
            };

            btnModifierQuantite = CreerBouton("Modifier la qté", 0, 8, 150, Color.FromArgb(52, 73, 94));
            btnModifierQuantite.Click += BtnModifierQuantite_Click;

            btnRetirer = CreerBouton("Retirer", 160, 8, 120, Color.FromArgb(192, 57, 43));
            btnRetirer.Click += BtnRetirer_Click;

            btnVider = CreerBouton("Vider", 290, 8, 110, Color.FromArgb(149, 165, 166));
            btnVider.Click += (s, e) =>
            {
                if (panier.EstVide)
                {
                    return;
                }

                if (MessageBox.Show("Vider le panier ?", "Confirmation",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    panier.Vider();
                    RafraichirPanier();
                }
            };

            numQuantite.ValueChanged += (s, e) => { };
            pnlActionsPanier.Controls.Add(btnModifierQuantite);
            pnlActionsPanier.Controls.Add(btnRetirer);
            pnlActionsPanier.Controls.Add(btnVider);

            pnlDroite.Controls.Add(dgvPanier);          // Fill
            pnlDroite.Controls.Add(pnlActionsPanier);   // Bottom
            pnlDroite.Controls.Add(lblPanier);          // Top

            // ---- Bas de fenêtre : total et validation --------------------
            Panel pnlBas = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 86,
                BackColor = Color.White,
                Padding = new Padding(18, 12, 18, 12)
            };

            lblTotal = new Label
            {
                Text = "Total : 0,00 €",
                Location = new Point(18, 26),
                AutoSize = true,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43)
            };

            lblStatut = new Label
            {
                Text = "Panier vide",
                Location = new Point(18, 58),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            btnApercu = CreerBouton("Aperçu", 640, 22, 110, Color.FromArgb(52, 73, 94));
            btnApercu.Click += (s, e) => AfficherApercu();

            btnGenererPDF = CreerBouton("📄 Générer le PDF", 760, 22, 180, Color.FromArgb(230, 126, 34));
            btnGenererPDF.Click += (s, e) => GenererPdf();

            btnValider = CreerBouton("✅ Valider la commande", 950, 22, 200, Color.FromArgb(39, 174, 96));
            btnValider.Click += BtnValider_Click;

            pnlBas.Controls.Add(lblTotal);
            pnlBas.Controls.Add(lblStatut);
            pnlBas.Controls.Add(btnApercu);
            pnlBas.Controls.Add(btnGenererPDF);
            pnlBas.Controls.Add(btnValider);

            // ---- En-tête : client ----------------------------------------
            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.White,
                Padding = new Padding(18, 12, 18, 12)
            };

            Label lblTitle = new Label
            {
                Text = "🛒 Nouvelle commande",
                Location = new Point(18, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            Label lblClient = new Label
            {
                Text = "Client *",
                Location = new Point(18, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            cbClients = new ComboBox
            {
                Location = new Point(90, 52),
                Width = 360,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // L'ordre d'affectation est impose par WinForms : la source doit
            // etre definie avant le mode d'autocompletion.
            cbClients.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbClients.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            Label lblDate = new Label
            {
                Text = "Date : " + DateTime.Now.ToString("dd/MM/yyyy"),
                Location = new Point(470, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray
            };

            Label lblVendeur = new Label
            {
                Text = "Vendeur : " + (utilisateur == null ? "-" : utilisateur.Nom),
                Location = new Point(620, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray
            };

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblClient);
            pnlTop.Controls.Add(cbClients);
            pnlTop.Controls.Add(lblDate);
            pnlTop.Controls.Add(lblVendeur);

            // Ordre d'ajout important pour le Dock
            this.Controls.Add(pnlGauche);  // Fill
            this.Controls.Add(pnlDroite);  // Right
            this.Controls.Add(pnlBas);     // Bottom
            this.Controls.Add(pnlTop);     // Top
        }

        private static DataGridView CreerGrille()
        {
            DataGridView grille = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 34
            };

            grille.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            grille.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grille.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grille.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 73, 94);
            grille.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grille.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            grille.DefaultCellStyle.SelectionForeColor = Color.White;
            grille.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 247);
            grille.RowTemplate.Height = 30;

            return grille;
        }

        private static Button CreerBouton(string texte, int x, int y, int largeur, Color couleur)
        {
            Button bouton = new Button
            {
                Text = texte,
                Location = new Point(x, y),
                Size = new Size(largeur, 40),
                BackColor = couleur,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            bouton.FlatAppearance.BorderSize = 0;
            return bouton;
        }

        #endregion

        #region chargement des données

        private void ChargerClients()
        {
            try
            {
                GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(),
                                                 "Patronyme", "id");
                cbClients.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les clients :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerProduits()
        {
            try
            {
                dgvProduits.DataSource = GestionProduits.getTuplesByRecherche(
                    txtRecherche.Text.Trim(), 0);

                MettreEnFormeProduits();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger le catalogue :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MettreEnFormeProduits()
        {
            if (dgvProduits.Columns.Count == 0)
            {
                return;
            }

            string[] colonnesCachees =
            {
                "id", "type", "material", "description", "prix", "uw", "dimensions",
                "couleurs", "image", "active", "categorie_id", "fournisseur_id",
                "libelleCategorie", "nomFournisseur"
            };

            foreach (string col in colonnesCachees)
            {
                if (dgvProduits.Columns.Contains(col))
                {
                    dgvProduits.Columns[col].Visible = false;
                }
            }

            dgvProduits.Columns["name"].HeaderText = "Désignation";
            dgvProduits.Columns["name"].FillWeight = 180;
            dgvProduits.Columns["type_label"].HeaderText = "Type";
            dgvProduits.Columns["type_label"].FillWeight = 70;
            dgvProduits.Columns["material_label"].HeaderText = "Matériau";
            dgvProduits.Columns["material_label"].FillWeight = 70;
            dgvProduits.Columns["prix_unitaire"].HeaderText = "Prix TTC";
            dgvProduits.Columns["prix_unitaire"].FillWeight = 65;
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Format = "C2";
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvProduits.Columns["stock"].HeaderText = "Stock";
            dgvProduits.Columns["stock"].FillWeight = 45;
            dgvProduits.Columns["stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        private void RafraichirPanier()
        {
            dgvPanier.DataSource = null;
            dgvPanier.DataSource = panier.Lignes.ToList();

            lblTotal.Text = "Total : " + panier.Total.ToString("N2") + " €";
            lblStatut.Text = panier.EstVide
                ? "Panier vide"
                : panier.NombreLignes + " ligne(s) - " + panier.NombreArticles + " article(s)";

            bool panierRempli = !panier.EstVide;
            btnValider.Enabled = panierRempli;
            btnRetirer.Enabled = panierRempli;
            btnVider.Enabled = panierRempli;
            btnModifierQuantite.Enabled = panierRempli;
            btnApercu.Enabled = derniereCommande > 0;
            btnGenererPDF.Enabled = derniereCommande > 0;
        }

        private void MettreEnFormePanier()
        {
            if (dgvPanier.Columns.Count == 0)
            {
                return;
            }

            dgvPanier.Columns["IdProduit"].Visible = false;
            dgvPanier.Columns["Nom"].HeaderText = "Produit";
            dgvPanier.Columns["Nom"].FillWeight = 180;
            dgvPanier.Columns["Quantite"].HeaderText = "Qté";
            dgvPanier.Columns["Quantite"].FillWeight = 40;
            dgvPanier.Columns["Quantite"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvPanier.Columns["PrixUnitaire"].HeaderText = "Prix unit.";
            dgvPanier.Columns["PrixUnitaire"].DefaultCellStyle.Format = "C2";
            dgvPanier.Columns["PrixUnitaire"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvPanier.Columns["SousTotal"].HeaderText = "Sous-total";
            dgvPanier.Columns["SousTotal"].DefaultCellStyle.Format = "C2";
            dgvPanier.Columns["SousTotal"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        #endregion

        #region actions sur le panier

        private void AjouterAuPanier()
        {
            if (dgvProduits.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez d'abord un produit dans le catalogue.",
                                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataGridViewRow ligne = dgvProduits.CurrentRow;
                int idProduit = Convert.ToInt32(ligne.Cells["id"].Value);
                string nom = Convert.ToString(ligne.Cells["name"].Value);
                decimal prix = Convert.ToDecimal(ligne.Cells["prix_unitaire"].Value);
                int stock = Convert.ToInt32(ligne.Cells["stock"].Value);
                int quantite = Convert.ToInt32(numQuantite.Value);

                panier.Ajouter(idProduit, nom, prix, quantite, stock);
                RafraichirPanier();
                numQuantite.Value = 1;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuffisant",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ajout impossible : " + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPanier_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPanier.CurrentRow == null || dgvPanier.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            LigneCommande ligne = dgvPanier.CurrentRow.DataBoundItem as LigneCommande;

            if (ligne != null)
            {
                decimal valeur = ligne.Quantite;
                numQuantite.Value = Math.Min(numQuantite.Maximum, Math.Max(numQuantite.Minimum, valeur));
            }
        }

        private void BtnModifierQuantite_Click(object sender, EventArgs e)
        {
            LigneCommande ligne = LigneSelectionnee();

            if (ligne == null)
            {
                return;
            }

            try
            {
                int stock = GestionProduits.getStock(ligne.IdProduit);
                panier.ModifierQuantite(ligne.IdProduit, Convert.ToInt32(numQuantite.Value), stock);
                RafraichirPanier();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuffisant",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRetirer_Click(object sender, EventArgs e)
        {
            LigneCommande ligne = LigneSelectionnee();

            if (ligne == null)
            {
                return;
            }

            panier.Supprimer(ligne.IdProduit);
            RafraichirPanier();
        }

        private LigneCommande LigneSelectionnee()
        {
            return dgvPanier.CurrentRow == null
                ? null
                : dgvPanier.CurrentRow.DataBoundItem as LigneCommande;
        }

        #endregion

        #region validation et PDF

        private void BtnValider_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedIndex < 0)
            {
                MessageBox.Show("Sélectionnez le client qui passe la commande.",
                                "Client manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbClients.Focus();
                return;
            }

            if (panier.EstVide)
            {
                MessageBox.Show("Le panier est vide.", "Panier vide",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    "Valider la commande de " + panier.NombreArticles + " article(s) " +
                    "pour un total de " + panier.Total.ToString("N2") + " € ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                int idClient = Convert.ToInt32(cbClients.SelectedValue);
                int numero = GestionCommandes.creerCommande(idClient, panier.Lignes);

                derniereCommande = numero;
                decimal total = GestionCommandes.getTotalCommande(numero);

                panier.Vider();
                RafraichirPanier();
                ChargerProduits();

                MessageBox.Show(
                    "Commande n° " + numero + " enregistrée.\n\n" +
                    "Montant total : " + total.ToString("N2") + " €\n" +
                    "Le stock a été mis à jour automatiquement.",
                    "Commande validée", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("Générer le récapitulatif PDF ?", "Récapitulatif",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    GenererPdf();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "La commande n'a pas été enregistrée.\n\n" + ex.Message,
                    "Commande refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void GenererPdf()
        {
            if (derniereCommande <= 0)
            {
                MessageBox.Show("Validez d'abord la commande.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                string chemin = FacturePdf.Generer(derniereCommande);

                MessageBox.Show("Récapitulatif PDF généré :\n\n" + chemin,
                                "PDF créé", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FacturePdf.Ouvrir(chemin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Génération PDF impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void AfficherApercu()
        {
            if (derniereCommande <= 0)
            {
                return;
            }

            try
            {
                FacturePdf.Apercu(derniereCommande);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aperçu impossible : " + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
