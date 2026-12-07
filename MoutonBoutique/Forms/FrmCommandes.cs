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
    /// Prise de commande intuitive.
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
        private Button btnNouveauClient;
        private TextBox txtRecherche;
        private ComboBox cbCategories;
        private TextBox txtPrixMin;
        private TextBox txtPrixMax;
        private ComboBox cbMateriaux;
        private Button btnEffacerFiltre;
        private Button btnEffacerFiltres;
        private DataGridView dgvProduits;
        private DataGridView dgvPanier;
        private NumericUpDown numQuantite;
        private NumericUpDown numQuantitePanier;
        private Label lblInfoStock;
        private Label lblTotal;
        private Label lblStatut;
        private Button btnAjouter;
        private Button btnMoinsUn;
        private Button btnPlusUn;
        private Button btnAppliquerQte;
        private Button btnRetirer;
        private Button btnVider;
        private Button btnValider;
        private Button btnApercu;
        private Button btnGenererPDF;

        private Timer timerRecherche;
        private ToolTip infoBullePanier;
        private bool chargementEnCours;
        private int derniereCommande;
        private string referenceDerniereCommande = string.Empty;

        public FrmCommandes(Utilisateur utilisateur)
        {
            this.utilisateur = utilisateur;
            InitializeComponent();
            ChargerClients();
            ChargerCategories();
            ChargerMateriaux();
            ChargerProduits();
            RafraichirPanier();
        }

        #region interface

        private void InitializeComponent()
        {
            this.Text = "Nouvelle commande - Mouton Boutique";
            OutilsUi.AjusterTaille(this, new Size(1240, 760), new Size(1020, 660));
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            // Interface dessinée en pixels : pas de mise à l'échelle automatique,
            // sinon la fenêtre regrossit et dépasse l'écran après le bornage.
            this.AutoScaleMode = AutoScaleMode.None;

            timerRecherche = new Timer { Interval = 250 };
            timerRecherche.Tick += (s, e) =>
            {
                timerRecherche.Stop();
                ChargerProduits();
            };

            // ---- Zone produits (remplit l'espace restant) ----------------
            Panel pnlGauche = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 10, 10, 10),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            Label lblProduits = new Label
            {
                Text = "Catalogue produits (double-clic ou Entrée pour ajouter)",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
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
                Text = "🔍",
                AutoSize = true,
                Margin = new Padding(0, 9, 4, 0)
            };
            txtRecherche = new TextBox
            {
                Width = 200,
                Margin = new Padding(0, 6, 10, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtRecherche.TextChanged += (s, e) =>
            {
                timerRecherche.Stop();
                timerRecherche.Start();
            };

            Label lblCat = new Label
            {
                Text = "Catégorie :",
                AutoSize = true,
                Margin = new Padding(0, 9, 6, 0)
            };
            cbCategories = new ComboBox
            {
                Width = 155,
                Margin = new Padding(0, 6, 8, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cbCategories.SelectedIndexChanged += (s, e) =>
            {
                if (!chargementEnCours)
                {
                    ChargerProduits();
                }
            };

            btnEffacerFiltre = new Button
            {
                Text = "✕",
                Width = 30,
                Height = 28,
                Margin = new Padding(0, 6, 0, 0),
                BackColor = Color.FromArgb(220, 224, 228),
                ForeColor = Color.FromArgb(44, 62, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEffacerFiltre.FlatAppearance.BorderSize = 0;
            btnEffacerFiltre.Click += (s, e) =>
            {
                txtRecherche.Text = string.Empty;
                if (cbCategories.Items.Count > 0) cbCategories.SelectedIndex = 0;
                ChargerProduits();
            };

            barreProduits.Controls.Add(lblRecherche);
            barreProduits.Controls.Add(txtRecherche);
            barreProduits.Controls.Add(lblCat);
            barreProduits.Controls.Add(cbCategories);
            barreProduits.Controls.Add(btnEffacerFiltre);

            // ---- Filtres avancés : fourchette de prix et matériau ---------
            FlowLayoutPanel barreFiltres = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 4)
            };

            Label lblPrix = new Label
            {
                Text = "Prix TTC de",
                AutoSize = true,
                Margin = new Padding(0, 9, 4, 0)
            };
            txtPrixMin = new TextBox
            {
                Width = 70,
                Margin = new Padding(0, 6, 6, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtPrixMin.TextChanged += (s, e) =>
            {
                timerRecherche.Stop();
                timerRecherche.Start();
            };

            Label lblPrixA = new Label
            {
                Text = "à",
                AutoSize = true,
                Margin = new Padding(0, 9, 4, 0)
            };
            txtPrixMax = new TextBox
            {
                Width = 70,
                Margin = new Padding(0, 6, 8, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtPrixMax.TextChanged += (s, e) =>
            {
                timerRecherche.Stop();
                timerRecherche.Start();
            };

            Label lblEuro = new Label
            {
                Text = "€",
                AutoSize = true,
                Margin = new Padding(0, 9, 10, 0)
            };
            Label lblMateriau = new Label
            {
                Text = "Matériau :",
                AutoSize = true,
                Margin = new Padding(0, 9, 6, 0)
            };
            cbMateriaux = new ComboBox
            {
                Width = 150,
                Margin = new Padding(0, 6, 8, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cbMateriaux.SelectedIndexChanged += (s, e) =>
            {
                if (!chargementEnCours)
                {
                    ChargerProduits();
                }
            };

            btnEffacerFiltres = new Button
            {
                Text = "✕",
                Width = 30,
                Height = 28,
                Margin = new Padding(0, 6, 0, 0),
                BackColor = Color.FromArgb(220, 224, 228),
                ForeColor = Color.FromArgb(44, 62, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEffacerFiltres.FlatAppearance.BorderSize = 0;
            btnEffacerFiltres.Click += (s, e) =>
            {
                txtPrixMin.Text = string.Empty;
                txtPrixMax.Text = string.Empty;
                if (cbMateriaux.Items.Count > 0) cbMateriaux.SelectedIndex = 0;
                ChargerProduits();
            };

            barreFiltres.Controls.Add(lblPrix);
            barreFiltres.Controls.Add(txtPrixMin);
            barreFiltres.Controls.Add(lblPrixA);
            barreFiltres.Controls.Add(txtPrixMax);
            barreFiltres.Controls.Add(lblEuro);
            barreFiltres.Controls.Add(lblMateriau);
            barreFiltres.Controls.Add(cbMateriaux);
            barreFiltres.Controls.Add(btnEffacerFiltres);

            dgvProduits = OutilsUi.CreerGrille();
            dgvProduits.MultiSelect = false;
            dgvProduits.DoubleClick += (s, e) => AjouterAuPanier();
            dgvProduits.CellFormatting += DgvProduits_CellFormatting;
            dgvProduits.SelectionChanged += (s, e) => MettreAJourInfoStockCatalogue();
            dgvProduits.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    AjouterAuPanier();
                }
            };

            Panel pnlAjout = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                Padding = new Padding(0, 8, 0, 0)
            };

            Label lblQte = new Label
            {
                Text = "Quantité :",
                Location = new Point(0, 16),
                AutoSize = true
            };
            numQuantite = new NumericUpDown
            {
                Location = new Point(76, 12),
                Width = 68,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Font = new Font("Segoe UI", 11F)
            };
            btnAjouter = CreerBouton("Ajouter au panier →", 154, 8, 184, Color.FromArgb(52, 152, 219));
            btnAjouter.Click += (s, e) => AjouterAuPanier();

            lblInfoStock = new Label
            {
                Text = string.Empty,
                Location = new Point(350, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(95, 106, 118)
            };

            pnlAjout.Controls.Add(lblQte);
            pnlAjout.Controls.Add(numQuantite);
            pnlAjout.Controls.Add(btnAjouter);
            pnlAjout.Controls.Add(lblInfoStock);

            pnlGauche.Controls.Add(dgvProduits);   // Fill
            pnlGauche.Controls.Add(pnlAjout);      // Bottom
            pnlGauche.Controls.Add(barreFiltres);   // Top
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
                Text = "Panier de la commande (+ / - / Suppr)",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            dgvPanier = OutilsUi.CreerGrille();
            dgvPanier.MultiSelect = false;
            dgvPanier.ReadOnly = true;
            dgvPanier.DataBindingComplete += (s, e) => MettreEnFormePanier();
            dgvPanier.SelectionChanged += DgvPanier_SelectionChanged;
            dgvPanier.KeyDown += DgvPanier_KeyDown;
            dgvPanier.CellContentClick += DgvPanier_CellContentClick;

            FlowLayoutPanel pnlActionsPanier = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            btnMoinsUn = CreerBoutonFlow("−1", 44, Color.FromArgb(127, 140, 141));
            btnMoinsUn.Click += (s, e) => AjusterQuantiteSelectionnee(-1);

            btnPlusUn = CreerBoutonFlow("+1", 44, Color.FromArgb(52, 152, 219));
            btnPlusUn.Click += (s, e) => AjusterQuantiteSelectionnee(+1);

            numQuantitePanier = new NumericUpDown
            {
                Width = 62,
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Margin = new Padding(6, 6, 4, 0),
                Font = new Font("Segoe UI", 11F)
            };

            btnAppliquerQte = CreerBoutonFlow("Appliquer", 95, Color.FromArgb(52, 73, 94));
            btnAppliquerQte.Click += BtnModifierQuantite_Click;

            btnRetirer = CreerBoutonFlow("Retirer", 85, Color.FromArgb(192, 57, 43));
            btnRetirer.Click += BtnRetirer_Click;

            btnVider = CreerBoutonFlow("Vider", 75, Color.FromArgb(149, 165, 166));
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
                    MettreAJourInfoStockCatalogue();
                }
            };

            pnlActionsPanier.Controls.Add(btnMoinsUn);
            pnlActionsPanier.Controls.Add(btnPlusUn);
            pnlActionsPanier.Controls.Add(numQuantitePanier);
            pnlActionsPanier.Controls.Add(btnAppliquerQte);
            pnlActionsPanier.Controls.Add(btnRetirer);
            pnlActionsPanier.Controls.Add(btnVider);

            infoBullePanier = new ToolTip { ShowAlways = true };
            infoBullePanier.SetToolTip(dgvPanier,
                "Sélectionnez une ligne : −1 / +1 ajustent la quantité, × ou Suppr la retirent.");
            infoBullePanier.SetToolTip(btnMoinsUn,
                "Diminuer la quantité (touche −). À 1 article, utilisez × pour retirer la ligne.");
            infoBullePanier.SetToolTip(btnPlusUn, "Augmenter la quantité (touche +).");
            infoBullePanier.SetToolTip(numQuantitePanier, "Quantité à appliquer à la ligne sélectionnée.");
            infoBullePanier.SetToolTip(btnAppliquerQte, "Appliquer la quantité saisie à la ligne sélectionnée.");
            infoBullePanier.SetToolTip(btnRetirer, "Retirer la ligne sélectionnée du panier (touche Suppr).");

            pnlDroite.Controls.Add(dgvPanier);          // Fill
            pnlDroite.Controls.Add(pnlActionsPanier);   // Bottom
            pnlDroite.Controls.Add(lblPanier);          // Top

            // ---- Bas de fenêtre : total et validation (responsive) -------
            Panel pnlBas = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 92,
                BackColor = Color.White,
                Padding = new Padding(18, 12, 18, 12)
            };

            Panel pnlTotaux = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            lblTotal = new Label
            {
                Text = "Total TTC : 0,00 €",
                Location = new Point(0, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43)
            };

            lblStatut = new Label
            {
                Text = "Panier vide — sélectionnez un client et ajoutez des produits",
                Location = new Point(2, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            pnlTotaux.Controls.Add(lblTotal);
            pnlTotaux.Controls.Add(lblStatut);

            FlowLayoutPanel pnlBoutonsValidation = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 530,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 12, 0, 0),
                BackColor = Color.White
            };

            btnValider = CreerBoutonFlow("✅ Valider la commande", 210, Color.FromArgb(39, 174, 96));
            btnValider.Height = 44;
            btnValider.Click += BtnValider_Click;

            btnGenererPDF = CreerBoutonFlow("📄 Générer le PDF", 175, Color.FromArgb(230, 126, 34));
            btnGenererPDF.Height = 44;
            btnGenererPDF.Click += (s, e) => GenererPdf();

            btnApercu = CreerBoutonFlow("🖨️ Aperçu", 115, Color.FromArgb(52, 73, 94));
            btnApercu.Height = 44;
            btnApercu.Click += (s, e) => AfficherApercu();

            pnlBoutonsValidation.Controls.Add(btnValider);
            pnlBoutonsValidation.Controls.Add(btnGenererPDF);
            pnlBoutonsValidation.Controls.Add(btnApercu);

            pnlBas.Controls.Add(pnlTotaux);
            pnlBas.Controls.Add(pnlBoutonsValidation);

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
                Width = 340,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            cbClients.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbClients.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            btnNouveauClient = new Button
            {
                Text = "+ Client",
                Location = new Point(438, 51),
                Size = new Size(84, 29),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = utilisateur != null && utilisateur.EstAdmin
            };
            btnNouveauClient.FlatAppearance.BorderSize = 0;
            btnNouveauClient.Click += BtnNouveauClient_Click;

            int xInfos = btnNouveauClient.Visible ? 545 : 460;

            Label lblDate = new Label
            {
                Text = "Date : " + DateTime.Now.ToString("dd/MM/yyyy"),
                Location = new Point(xInfos, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray
            };

            Label lblVendeur = new Label
            {
                Text = "Vendeur : " + (utilisateur == null ? "-" : utilisateur.Nom),
                Location = new Point(xInfos + 145, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray
            };

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblClient);
            pnlTop.Controls.Add(cbClients);
            pnlTop.Controls.Add(btnNouveauClient);
            pnlTop.Controls.Add(lblDate);
            pnlTop.Controls.Add(lblVendeur);

            // Ordre d'ajout important pour le Dock
            this.Controls.Add(pnlGauche);  // Fill
            this.Controls.Add(pnlDroite);  // Right
            this.Controls.Add(pnlBas);     // Bottom
            this.Controls.Add(pnlTop);     // Top

            // Le panier garde une largeur confortable sans écraser le catalogue
            // quand la fenêtre est réduite (portables 1366×768).
            this.Resize += (s, e) => pnlDroite.Width = Math.Max(480, (int)(ClientSize.Width * 0.42));

            Control[] ordreTabulation =
            {
                txtRecherche, cbCategories, txtPrixMin, txtPrixMax, cbMateriaux,
                dgvProduits, numQuantite, btnAjouter,
                dgvPanier, numQuantitePanier, btnMoinsUn, btnPlusUn, btnAppliquerQte,
                btnRetirer, btnVider, btnApercu, btnGenererPDF, btnValider, cbClients,
                btnNouveauClient
            };

            for (int i = 0; i < ordreTabulation.Length; i++)
            {
                ordreTabulation[i].TabIndex = i;
            }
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

        private static Button CreerBoutonFlow(string texte, int largeur, Color couleur)
        {
            Button bouton = new Button
            {
                Text = texte,
                Size = new Size(largeur, 38),
                Margin = new Padding(0, 2, 6, 0),
                BackColor = couleur,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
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
                Journal.Erreur("Chargement clients", ex);
                MessageBox.Show("Impossible de charger les clients :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerCategories()
        {
            try
            {
                chargementEnCours = true;
                DataTable categories = GestionProduits.getCategories();

                DataRow toutes = categories.NewRow();
                toutes["id"] = 0;
                toutes["libelle"] = "Toutes";
                categories.Rows.InsertAt(toutes, 0);

                cbCategories.DataSource = categories;
                cbCategories.DisplayMember = "libelle";
                cbCategories.ValueMember = "id";
                cbCategories.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les catégories : " + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                chargementEnCours = false;
            }
        }

        private void ChargerMateriaux()
        {
            try
            {
                chargementEnCours = true;
                DataTable materiaux = GestionProduits.getMateriaux();

                DataRow tous = materiaux.NewRow();
                tous["material"] = "Tous";
                materiaux.Rows.InsertAt(tous, 0);

                cbMateriaux.DataSource = materiaux;
                cbMateriaux.DisplayMember = "material";
                cbMateriaux.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les matériaux : " + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                chargementEnCours = false;
            }
        }

        private static decimal? LirePrix(TextBox champ)
        {
            if (champ == null || string.IsNullOrWhiteSpace(champ.Text))
            {
                return null;
            }

            decimal valeur;
            string texte = champ.Text.Trim().Replace('.', ',');

            return decimal.TryParse(texte, out valeur) ? (decimal?)valeur : null;
        }

        private void ChargerProduits()
        {
            try
            {
                int idCategorie = 0;
                if (cbCategories != null && cbCategories.SelectedValue != null)
                {
                    int.TryParse(Convert.ToString(cbCategories.SelectedValue), out idCategorie);
                }

                string material = string.Empty;
                if (cbMateriaux != null && cbMateriaux.SelectedIndex > 0)
                {
                    material = Convert.ToString(cbMateriaux.Text);
                }

                dgvProduits.DataSource = GestionProduits.getTuplesByRecherche(
                    txtRecherche.Text.Trim(), idCategorie,
                    LirePrix(txtPrixMin), LirePrix(txtPrixMax), material);

                MettreEnFormeProduits();
                MettreAJourInfoStockCatalogue();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement catalogue", ex);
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
            dgvProduits.Columns["type_label"].FillWeight = 68;
            dgvProduits.Columns["material_label"].HeaderText = "Matériau";
            dgvProduits.Columns["material_label"].FillWeight = 68;
            dgvProduits.Columns["prix_unitaire"].HeaderText = "Prix TTC";
            dgvProduits.Columns["prix_unitaire"].FillWeight = 68;
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Format = "C2";
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvProduits.Columns["stock"].HeaderText = "Stock";
            dgvProduits.Columns["stock"].FillWeight = 45;
            dgvProduits.Columns["stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        private void DgvProduits_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvProduits.Columns.Contains("stock"))
            {
                return;
            }

            DataGridViewRow row = dgvProduits.Rows[e.RowIndex];
            bool actif = !dgvProduits.Columns.Contains("active") ||
                         row.Cells["active"].Value == DBNull.Value ||
                         Convert.ToBoolean(row.Cells["active"].Value);

            if (!actif)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.Font = new Font(dgvProduits.Font, FontStyle.Italic);
                return;
            }

            if (dgvProduits.Columns[e.ColumnIndex].Name == "stock" && e.Value != null)
            {
                int stock;
                if (int.TryParse(Convert.ToString(e.Value), out stock))
                {
                    if (stock <= 0)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                        e.CellStyle.Font = new Font(dgvProduits.Font, FontStyle.Bold);
                    }
                    else if (stock <= 5)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(211, 84, 0);
                        e.CellStyle.Font = new Font(dgvProduits.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void MettreAJourInfoStockCatalogue()
        {
            if (dgvProduits.CurrentRow == null)
            {
                lblInfoStock.Text = string.Empty;
                btnAjouter.Enabled = false;
                return;
            }

            int idProduit = Convert.ToInt32(dgvProduits.CurrentRow.Cells["id"].Value);
            int stockTotal = Convert.ToInt32(dgvProduits.CurrentRow.Cells["stock"].Value);
            int dejaAuPanier = panier.QuantiteDe(idProduit);
            int restant = Math.Max(0, stockTotal - dejaAuPanier);

            bool actif = !dgvProduits.Columns.Contains("active") ||
                         dgvProduits.CurrentRow.Cells["active"].Value == DBNull.Value ||
                         Convert.ToBoolean(dgvProduits.CurrentRow.Cells["active"].Value);

            if (!actif)
            {
                lblInfoStock.Text = "Produit inactif";
                lblInfoStock.ForeColor = Color.Gray;
                btnAjouter.Enabled = false;
                return;
            }

            if (restant <= 0)
            {
                lblInfoStock.Text = stockTotal <= 0
                    ? "Rupture de stock"
                    : "Tout le stock est déjà dans le panier";
                lblInfoStock.ForeColor = Color.FromArgb(192, 57, 43);
                btnAjouter.Enabled = false;
            }
            else
            {
                lblInfoStock.Text = dejaAuPanier > 0
                    ? "Disponible : " + restant + " (dont " + dejaAuPanier + " au panier)"
                    : "Disponible : " + restant;
                lblInfoStock.ForeColor = Color.FromArgb(39, 174, 96);
                btnAjouter.Enabled = true;
                numQuantite.Maximum = Math.Max(1, restant);
                if (numQuantite.Value > numQuantite.Maximum)
                {
                    numQuantite.Value = numQuantite.Maximum;
                }
            }
        }

        private void RafraichirPanier()
        {
            RafraichirPanier(0);
        }

        /// <summary>
        /// Rafraîchit la grille du panier en conservant la ligne de travail :
        /// la ligne du produit indiqué si elle est encore au panier, sinon la
        /// ligne qui reprend la position occupée avant l'action.
        ///
        /// Sans cela, la grille sélectionnait silencieusement la première ligne
        /// après chaque +1 / -1 / Retirer : l'action suivante s'appliquait alors
        /// à la ligne du haut, que l'utilisateur n'avait pas choisie.
        /// </summary>
        /// <param name="idProduitSelectionne">
        /// Produit à garder sélectionné (0 : garder la position).
        /// </param>
        private void RafraichirPanier(int idProduitSelectionne)
        {
            int position = dgvPanier.CurrentRow == null ? -1 : dgvPanier.CurrentRow.Index;

            dgvPanier.DataSource = null;
            dgvPanier.DataSource = panier.Lignes.ToList();

            SelectionnerLignePanier(idProduitSelectionne, position);
            OrdonnerColonnesPanier();

            decimal totalTtc = panier.Total;
            decimal totalHt = totalTtc / 1.20m;
            decimal tva = totalTtc - totalHt;

            lblTotal.Text = "Total TTC : " + totalTtc.ToString("N2") + " €";

            if (panier.EstVide)
            {
                lblStatut.Text = derniereCommande > 0
                    ? "✅ Commande " + (string.IsNullOrEmpty(referenceDerniereCommande)
                        ? "n° " + derniereCommande
                        : referenceDerniereCommande) + " enregistrée — PDF disponible à droite"
                    : "Panier vide — sélectionnez un client et ajoutez des produits";
                lblStatut.ForeColor = derniereCommande > 0
                    ? Color.FromArgb(39, 174, 96)
                    : Color.Gray;
            }
            else
            {
                lblStatut.Text = string.Format(
                    "HT : {0:N2} €  |  TVA 20 % : {1:N2} €  |  {2} ligne(s), {3} article(s)",
                    totalHt, tva, panier.NombreLignes, panier.NombreArticles);
                lblStatut.ForeColor = Color.FromArgb(74, 85, 104);
            }

            bool panierRempli = !panier.EstVide;
            btnValider.Enabled = panierRempli;
            btnRetirer.Enabled = panierRempli;
            btnVider.Enabled = panierRempli;
            btnMoinsUn.Enabled = panierRempli;
            btnPlusUn.Enabled = panierRempli;
            btnAppliquerQte.Enabled = panierRempli;
            numQuantitePanier.Enabled = panierRempli;
            btnApercu.Enabled = derniereCommande > 0;
            btnGenererPDF.Enabled = derniereCommande > 0;

            MettreAJourInfoStockCatalogue();
        }

        /// <summary>
        /// Sélectionne la ligne à conserver après un rafraîchissement : le
        /// produit demandé s'il est encore au panier, sinon la ligne qui
        /// reprend la position occupée juste avant l'action.
        ///
        /// Si aucune ligne ne peut être sélectionnée (panier vide, produit
        /// retiré en fin de liste), la sélection est vidée : aucun bouton
        /// (-1, +1, Retirer) ni la touche Suppr ne doit agir sur une ligne
        /// choisie par la grille plutôt que par l'utilisateur.
        /// </summary>
        private void SelectionnerLignePanier(int idProduit, int position)
        {
            int cible = -1;

            if (idProduit > 0)
            {
                foreach (DataGridViewRow row in dgvPanier.Rows)
                {
                    LigneCommande l = row.DataBoundItem as LigneCommande;
                    if (l != null && l.IdProduit == idProduit)
                    {
                        cible = row.Index;
                        break;
                    }
                }
            }

            if (cible < 0 && position >= 0 && dgvPanier.Rows.Count > 0)
            {
                cible = Math.Min(position, dgvPanier.Rows.Count - 1);
            }

            dgvPanier.ClearSelection();
            dgvPanier.CurrentCell = null;

            if (cible < 0)
            {
                return;
            }

            dgvPanier.CurrentCell = dgvPanier.Rows[cible].Cells["Nom"];
            dgvPanier.Rows[cible].Selected = true;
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

            if (dgvPanier.Columns.Contains("StockDisponible"))
            {
                dgvPanier.Columns["StockDisponible"].HeaderText = "Stock";
                dgvPanier.Columns["StockDisponible"].FillWeight = 45;
                dgvPanier.Columns["StockDisponible"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            if (!dgvPanier.Columns.Contains("Supprimer"))
            {
                DataGridViewButtonColumn boutonSupprimer = new DataGridViewButtonColumn
                {
                    Name = "Supprimer",
                    HeaderText = string.Empty,
                    Text = "×",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    FillWeight = 28,
                    ToolTipText = "Retirer cette ligne du panier"
                };
                boutonSupprimer.DefaultCellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                boutonSupprimer.DefaultCellStyle.SelectionForeColor = Color.White;
                dgvPanier.Columns.Add(boutonSupprimer);
            }

        }

        /// <summary>
        /// Ordre d'affichage du panier : Produit, Qté, Stock, Prix, Sous-total,
        /// puis la croix de suppression en dernier.
        /// L'ordre est appliqué après la liaison de données : le fixer pendant
        /// DataBindingComplete était sans effet et la croix arrivait en tête.
        /// </summary>
        private void OrdonnerColonnesPanier()
        {
            string[] ordreColonnes =
            {
                "Nom", "Quantite", "StockDisponible", "PrixUnitaire", "SousTotal", "Supprimer"
            };

            int position = 0;

            foreach (string nomColonne in ordreColonnes)
            {
                if (dgvPanier.Columns.Contains(nomColonne))
                {
                    dgvPanier.Columns[nomColonne].DisplayIndex = position++;
                }
            }
        }

        #endregion

        #region actions sur le panier

        private void BtnNouveauClient_Click(object sender, EventArgs e)
        {
            using (FrmAjoutModifClient form = new FrmAjoutModifClient(utilisateur, null))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.IdClientEnregistre > 0)
                {
                    ChargerClients();
                    cbClients.SelectedValue = form.IdClientEnregistre;
                }
            }
        }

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

                bool actif = !dgvProduits.Columns.Contains("active") ||
                             ligne.Cells["active"].Value == DBNull.Value ||
                             Convert.ToBoolean(ligne.Cells["active"].Value);
                if (!actif)
                {
                    MessageBox.Show("Ce produit est inactif et ne peut pas être commandé.",
                                    "Produit inactif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idProduit = Convert.ToInt32(ligne.Cells["id"].Value);
                string nom = Convert.ToString(ligne.Cells["name"].Value);
                decimal prix = Convert.ToDecimal(ligne.Cells["prix_unitaire"].Value);
                int stock = Convert.ToInt32(ligne.Cells["stock"].Value);
                int quantite = Convert.ToInt32(numQuantite.Value);

                panier.Ajouter(idProduit, nom, prix, quantite, stock);
                RafraichirPanier(idProduit);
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
            LigneCommande ligne = LigneSelectionnee();
            if (ligne != null)
            {
                decimal valeur = ligne.Quantite;
                numQuantitePanier.Value = Math.Min(
                    numQuantitePanier.Maximum,
                    Math.Max(numQuantitePanier.Minimum, valeur));
            }
        }

        private void DgvPanier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnRetirer_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            {
                AjusterQuantiteSelectionnee(+1);
            }
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            {
                AjusterQuantiteSelectionnee(-1);
            }
        }

        private void AjusterQuantiteSelectionnee(int delta)
        {
            LigneCommande ligne = LigneSelectionnee();

            if (ligne == null)
            {
                Signaler("Sélectionnez d'abord une ligne du panier.");
                return;
            }

            if (delta < 0 && ligne.Quantite + delta < 1)
            {
                Signaler("Quantité minimale atteinte : utilisez × ou « Retirer » pour supprimer la ligne.");
                return;
            }

            try
            {
                int idProduit = ligne.IdProduit;
                int nouvelleQte = ligne.Quantite + delta;
                int stock = GestionProduits.getStock(idProduit);

                if (delta > 0 && nouvelleQte > stock)
                {
                    Signaler("Stock maximum atteint : il reste " + stock +
                              " article(s) en stock pour « " + ligne.Nom + " ».");
                    return;
                }

                panier.ModifierQuantite(idProduit, nouvelleQte, stock);
                RafraichirPanier(idProduit);
            }
            catch (InvalidOperationException ex)
            {
                Signaler(ex.Message);
            }
        }

        private void BtnModifierQuantite_Click(object sender, EventArgs e)
        {
            LigneCommande ligne = LigneSelectionnee();

            if (ligne == null)
            {
                Signaler("Sélectionnez d'abord une ligne du panier.");
                return;
            }

            try
            {
                int idProduit = ligne.IdProduit;
                int stock = GestionProduits.getStock(idProduit);
                int demandee = Convert.ToInt32(numQuantitePanier.Value);

                if (demandee > stock)
                {
                    Signaler("Stock maximum atteint : il reste " + stock +
                              " article(s) en stock pour « " + ligne.Nom + " ».");
                    numQuantitePanier.Value = Math.Max(1, Math.Min(stock, ligne.Quantite));
                    return;
                }

                panier.ModifierQuantite(idProduit, demandee, stock);
                RafraichirPanier(idProduit);
            }
            catch (InvalidOperationException ex)
            {
                Signaler(ex.Message);
            }
        }

        private void BtnRetirer_Click(object sender, EventArgs e)
        {
            LigneCommande ligne = LigneSelectionnee();

            if (ligne == null)
            {
                Signaler("Sélectionnez d'abord une ligne du panier.");
                return;
            }

            panier.Supprimer(ligne.IdProduit);
            RafraichirPanier();
        }

        /// <summary>
        /// Croix « × » de la ligne : retire uniquement la ligne cliquée, sans
        /// dépendre de la sélection courante.
        /// </summary>
        private void DgvPanier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dgvPanier.Columns[e.ColumnIndex].Name != "Supprimer")
            {
                return;
            }

            LigneCommande ligne = dgvPanier.Rows[e.RowIndex].DataBoundItem as LigneCommande;

            if (ligne == null)
            {
                return;
            }

            panier.Supprimer(ligne.IdProduit);
            RafraichirPanier();
        }

        /// <summary>
        /// Message d'aide affiché dans la ligne de statut (actions sans effet
        /// silencieux : l'utilisateur voit pourquoi rien ne se passe).
        /// </summary>
        private void Signaler(string message)
        {
            lblStatut.Text = message;
            lblStatut.ForeColor = Color.FromArgb(211, 84, 0);
        }

        private LigneCommande LigneSelectionnee()
        {
            // Ligne courante de la grille ; à défaut, la ligne surlignée :
            // après un rafraîchissement, la grille peut afficher une ligne
            // sélectionnée sans cellule courante, et les boutons -1 / +1 /
            // Retirer restaient alors sans effet sur la ligne visible.
            DataGridViewRow row = dgvPanier.CurrentRow;

            if (row == null && dgvPanier.SelectedRows.Count > 0)
            {
                row = dgvPanier.SelectedRows[0];
            }

            return row == null ? null : row.DataBoundItem as LigneCommande;
        }

        #endregion

        #region validation et PDF

        private void BtnValider_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedIndex < 0 || cbClients.SelectedValue == null)
            {
                MessageBox.Show("Sélectionnez un client valide dans la liste.",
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
                    "Valider la commande pour " + cbClients.Text + " (" +
                    panier.NombreArticles + " article(s), total TTC " +
                    panier.Total.ToString("N2") + " €) ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnValider.Enabled = false;

                int idClient = Convert.ToInt32(cbClients.SelectedValue);
                int numero = GestionCommandes.creerCommande(idClient, panier.Lignes);

                derniereCommande = numero;
                referenceDerniereCommande = GestionCommandes.getReference(numero);
                decimal total = GestionCommandes.getTotalCommande(numero);

                panier.Vider();
                RafraichirPanier();
                ChargerProduits();

                MessageBox.Show(
                    "Commande " + referenceDerniereCommande + " enregistrée.\n\n" +
                    "Montant total TTC : " + total.ToString("N2") + " €\n" +
                    "Le stock a été mis à jour automatiquement.",
                    "Commande validée", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (MessageBox.Show("Générer le récapitulatif PDF maintenant ?", "Récapitulatif",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    GenererPdf();
                }
            }
            catch (MySqlException ex)
            {
                Journal.Erreur("Création commande", ex);
                MessageBox.Show(
                    "La commande n'a pas été enregistrée.\n\n" + ex.Message,
                    "Commande refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Journal.Erreur("Enregistrement commande", ex);
                MessageBox.Show("Erreur lors de l'enregistrement :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnValider.Enabled = !panier.EstVide;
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
                Journal.Erreur("Génération PDF commande", ex);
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
