using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Fenêtre principale de l'application.
    ///
    /// Elle regroupe le tableau de bord (statistiques calculées par une
    /// procédure stockée), la gestion des clients, celle des produits et
    /// l'historique des commandes. Les actions d'administration sont
    /// désactivées pour le rôle « vendeur ».
    /// </summary>
    public partial class FrmDemarrage : Form
    {
        private readonly Utilisateur utilisateur;

        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblTitrePage;
        private Label lblSousTitrePage;
        private Label lblUtilisateur;
        private Label lblRole;

        private Button btnHome;
        private Button btnClients;
        private Button btnProduits;
        private Button btnCommandes;
        private Button btnCategories;
        private Button btnUtilisateurs;
        private Button btnActif;

        private Label lblKpiClients;
        private Label lblKpiProduits;
        private Label lblKpiCommandes;
        private Label lblKpiCA;

        private DataGridView dgvClients;
        private TextBox txtRechercheClients;
        private ComboBox cbVilles;
        private Label lblStatutClients;

        private DataGridView dgvProduits;
        private TextBox txtRechercheProduits;
        private ComboBox cbCategories;
        private Label lblStatutProduits;

        private DataGridView dgvCommandes;
        private TextBox txtRechercheCommandes;
        private ComboBox cbStatutsCommandes;
        private DataGridView dgvDetailCommande;
        private Label lblTitreDetailCommande;
        private Label lblStatutCommandes;

        private DataGridView dgvUtilisateurs;
        private Label lblStatutUtilisateurs;

        private DataGridView dgvCategories;
        private Label lblStatutCategories;

        private CheckBox chkReappro;
        private DateTimePicker dtpDu;
        private DateTimePicker dtpAu;

        private Timer timerRecherche;
        private Action rechercheEnAttente;
        private bool chargementEnCours;

        /// <summary>Vrai si l'utilisateur a demandé une déconnexion.</summary>
        public bool DeconnexionDemandee { get; private set; }

        private bool EstAdmin
        {
            get { return utilisateur != null && utilisateur.EstAdmin; }
        }

        public FrmDemarrage(Utilisateur utilisateur)
        {
            this.utilisateur = utilisateur;
            InitializeComponent();
            CreateModernUI();
        }

        #region construction de l'interface

        private void CreateModernUI()
        {
            this.Text = "Mouton Boutique - Gestion de la boutique";
            // Interface dessinée en pixels : pas de mise à l'échelle automatique.
            // Le faire AVANT de changer la police, sinon le changement de police
            // regrossit la fenêtre (1600×900 → 1680×1061) après le bornage.
            this.AutoScaleMode = AutoScaleMode.None;
            this.Font = new Font("Segoe UI", 10F);
            OutilsUi.AjusterTaille(this, new Size(1440, 860), new Size(1180, 720));
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 249, 250);

            timerRecherche = new Timer { Interval = 300 };
            timerRecherche.Tick += (s, e) =>
            {
                timerRecherche.Stop();

                if (rechercheEnAttente != null)
                {
                    rechercheEnAttente();
                }
            };

            ConstruireSidebar();

            pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(238, 241, 246) };

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(26, 18, 26, 18)
            };

            ConstruireEntete();

            pnlMain.Controls.Add(pnlContent); // Fill
            pnlMain.Controls.Add(pnlHeader);  // Top

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);

            this.Shown += FrmDemarrage_Shown;
        }

        private void ConstruireSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 262,
                BackColor = Color.FromArgb(18, 32, 50)
            };

            FlowLayoutPanel menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            Label logo = new Label
            {
                Text = "🏪\nMOUTON BOUTIQUE",
                Width = 262,
                Height = 132,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0)
            };
            menu.Controls.Add(logo);

            btnHome = CreerBoutonMenu("🏠  Tableau de bord");
            btnClients = CreerBoutonMenu("👥  Clients");
            btnProduits = CreerBoutonMenu("📦  Produits");
            btnCommandes = CreerBoutonMenu("🛒  Commandes");

            btnHome.Click += (s, e) => ShowDashboard();
            btnClients.Click += (s, e) => ShowClients();
            btnProduits.Click += (s, e) => ShowProduits();
            btnCommandes.Click += (s, e) => ShowCommandes();

            menu.Controls.Add(btnHome);
            menu.Controls.Add(btnClients);
            menu.Controls.Add(btnProduits);
            menu.Controls.Add(btnCommandes);

            if (EstAdmin)
            {
                btnCategories = CreerBoutonMenu("🏷️  Catégories");
                btnCategories.Click += (s, e) => ShowCategories();
                menu.Controls.Add(btnCategories);

                btnUtilisateurs = CreerBoutonMenu("🔐  Utilisateurs");
                btnUtilisateurs.Click += (s, e) => ShowUtilisateurs();
                menu.Controls.Add(btnUtilisateurs);
            }

            Panel pnlUtilisateur = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 158,
                Padding = new Padding(18, 10, 18, 14)
            };

            lblUtilisateur = new Label
            {
                Text = utilisateur == null ? "Utilisateur inconnu" : utilisateur.Nom,
                Dock = DockStyle.Top,
                Height = 26,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            lblRole = new Label
            {
                Text = utilisateur == null
                    ? "-"
                    : "Rôle : " + utilisateur.LibelleRole + "\nSession MySQL : " +
                      MysqlConfig.Utilisateur(utilisateur.Role),
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.FromArgb(150, 165, 180),
                Font = new Font("Segoe UI", 8.5F)
            };

            Button btnDeconnexion = new Button
            {
                Text = "🚪  Déconnexion",
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDeconnexion.FlatAppearance.BorderSize = 0;
            btnDeconnexion.Click += BtnDeconnexion_Click;

            pnlUtilisateur.Controls.Add(btnDeconnexion);
            pnlUtilisateur.Controls.Add(lblRole);
            pnlUtilisateur.Controls.Add(lblUtilisateur);

            pnlSidebar.Controls.Add(menu);
            pnlSidebar.Controls.Add(pnlUtilisateur);
        }

        private Button CreerBoutonMenu(string texte)
        {
            Button bouton = new Button
            {
                Text = texte,
                Width = 262,
                Height = 54,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(22, 45, 75),
                ForeColor = Color.FromArgb(185, 195, 205),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 2)
            };
            bouton.FlatAppearance.BorderSize = 0;

            bouton.MouseEnter += (s, e) =>
            {
                if (bouton != btnActif)
                {
                    bouton.BackColor = Color.FromArgb(34, 66, 104);
                    bouton.ForeColor = Color.White;
                }
            };

            bouton.MouseLeave += (s, e) =>
            {
                if (bouton != btnActif)
                {
                    bouton.BackColor = Color.FromArgb(22, 45, 75);
                    bouton.ForeColor = Color.FromArgb(185, 195, 205);
                }
            };

            return bouton;
        }

        private void ConstruireEntete()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.White,
                Padding = new Padding(26, 16, 26, 10)
            };

            lblTitrePage = new Label
            {
                Text = "Tableau de bord",
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            lblSousTitrePage = new Label
            {
                Text = "Vue d'ensemble de l'activité",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray
            };

            pnlHeader.Controls.Add(lblSousTitrePage);
            pnlHeader.Controls.Add(lblTitrePage);
        }

        private void SetEntete(string titre, string sousTitre)
        {
            lblTitrePage.Text = titre;
            lblSousTitrePage.Text = sousTitre;
        }

        private void SetActif(Button bouton)
        {
            btnActif = bouton;

            foreach (Button b in new Button[]
                     { btnHome, btnClients, btnProduits, btnCommandes, btnCategories, btnUtilisateurs })
            {
                if (b == null)
                {
                    continue;
                }

                bool actif = b == bouton;
                b.BackColor = actif ? Color.FromArgb(52, 152, 219) : Color.FromArgb(22, 45, 75);
                b.ForeColor = actif ? Color.White : Color.FromArgb(185, 195, 205);
            }
        }

        private static Button CreerBoutonAction(string texte, Color couleur)
        {
            Button bouton = new Button
            {
                Text = texte,
                Width = 178,
                Height = 40,
                BackColor = couleur,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };

            bouton.FlatAppearance.BorderSize = 0;
            return bouton;
        }

        private static Panel CreerCarte(string titre, string icone, Color accent, out Label valeur)
        {
            Panel carte = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 16, 0)
            };

            TableLayoutPanel contenu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 6));
            contenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            contenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel barre = new Panel { Dock = DockStyle.Fill, BackColor = accent };

            Label lblTitre = new Label
            {
                Text = icone + "  " + titre,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = accent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };

            valeur = new Label
            {
                Text = "…",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 34F, FontStyle.Bold),
                ForeColor = accent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };

            contenu.Controls.Add(barre, 0, 0);
            contenu.Controls.Add(lblTitre, 0, 1);
            contenu.Controls.Add(valeur, 0, 2);
            carte.Controls.Add(contenu);

            carte.Paint += (s, e) =>
            {
                using (Pen stylo = new Pen(Color.FromArgb(226, 230, 234)))
                {
                    e.Graphics.DrawRectangle(stylo, 0, 0, carte.Width - 1, carte.Height - 1);
                }
            };

            return carte;
        }

        #endregion

        #region démarrage

        private void FrmDemarrage_Shown(object sender, EventArgs e)
        {
            string message;

            try
            {
                Cursor = Cursors.WaitCursor;

                // Connexion avec le compte MySQL correspondant au rôle :
                // un vendeur n'obtient pas les droits d'écriture du catalogue.
                if (utilisateur != null)
                {
                    GestionBoutique.seConnecter(utilisateur.Role);
                }

                if (!GestionBoutique.testerConnexion(out message))
                {
                    MessageBox.Show(message, "Base de données indisponible",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                ShowDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur au démarrage :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnDeconnexion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            DeconnexionDemandee = true;
            GestionBoutique.seDeconnecter();
            Close();
        }

        #endregion

        #region tableau de bord

        private void ShowDashboard()
        {
            SetActif(btnHome);
            SetEntete("Tableau de bord", "Vue d'ensemble de l'activité de la boutique");
            pnlContent.Controls.Clear();

            TableLayoutPanel page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.FromArgb(248, 249, 250)
            };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label lblBienvenue = new Label
            {
                Text = "Bonjour " + (utilisateur == null ? "" : utilisateur.Nom) + " 👋",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblSousTitre = new Label
            {
                Text = "Les indicateurs sont calculés par la procédure stockée sp_stats_boutique.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.TopLeft
            };

            TableLayoutPanel cartes = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 6, 0, 0)
            };

            for (int i = 0; i < 4; i++)
            {
                cartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            Panel carteClients = CreerCarte("Clients", "👥", Color.FromArgb(0, 161, 194), out lblKpiClients);
            Panel carteProduits = CreerCarte("Produits", "📦", Color.FromArgb(48, 63, 159), out lblKpiProduits);
            Panel carteCommandes = CreerCarte("Commandes", "🛒", Color.FromArgb(39, 174, 96), out lblKpiCommandes);
            Panel carteCA = CreerCarte("Chiffre d'affaires", "💰", Color.FromArgb(192, 57, 43), out lblKpiCA);

            carteClients.Cursor = Cursors.Hand;
            carteProduits.Cursor = Cursors.Hand;
            carteCommandes.Cursor = Cursors.Hand;

            carteClients.Click += (s, e) => ShowClients();
            carteProduits.Click += (s, e) => ShowProduits();
            carteCommandes.Click += (s, e) => ShowCommandes();

            cartes.Controls.Add(carteClients, 0, 0);
            cartes.Controls.Add(carteProduits, 1, 0);
            cartes.Controls.Add(carteCommandes, 2, 0);
            cartes.Controls.Add(carteCA, 3, 0);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 12, 0, 0)
            };

            Button btnNouveauClient = CreerBoutonAction("➕  Nouveau client", Color.FromArgb(39, 174, 96));
            btnNouveauClient.Click += (s, e) => OuvrirFormulaireClient(null);

            Button btnNouvelArticle = CreerBoutonAction("➕  Nouvel article", Color.FromArgb(48, 63, 159));
            btnNouvelArticle.Click += (s, e) => OuvrirFormulaireProduit(null);

            Button btnNouvelleCommande = CreerBoutonAction("🛒  Nouvelle commande", Color.FromArgb(230, 126, 34));
            btnNouvelleCommande.Click += (s, e) => OuvrirCommandes();

            Button btnActualiser = CreerBoutonAction("🔄  Actualiser", Color.FromArgb(52, 152, 219));
            btnActualiser.Click += (s, e) => ChargerStatistiques();

            btnNouveauClient.Enabled = EstAdmin;
            btnNouvelArticle.Enabled = EstAdmin;

            actions.Controls.Add(btnNouveauClient);
            actions.Controls.Add(btnNouvelArticle);
            actions.Controls.Add(btnNouvelleCommande);
            actions.Controls.Add(btnActualiser);

            Label lblAide = new Label
            {
                Text = "Astuce : cliquez sur une carte pour ouvrir la section correspondante.\n" +
                       (EstAdmin
                           ? "Profil administrateur : vous pouvez créer, modifier et supprimer clients et produits."
                           : "Profil vendeur : vous pouvez consulter le catalogue et enregistrer des commandes."),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                Padding = new Padding(0, 14, 0, 0)
            };

            page.Controls.Add(lblBienvenue, 0, 0);
            page.Controls.Add(lblSousTitre, 0, 1);
            page.Controls.Add(cartes, 0, 2);
            page.Controls.Add(actions, 0, 3);
            page.Controls.Add(lblAide, 0, 4);

            pnlContent.Controls.Add(page);
            ChargerStatistiques();
        }

        private void ChargerStatistiques()
        {
            try
            {
                int nbClients;
                int nbProduits;
                int nbCommandes;
                decimal chiffreAffaires;

                GestionCommandes.getStatistiques(out nbClients, out nbProduits,
                                                 out nbCommandes, out chiffreAffaires);

                if (lblKpiClients != null) lblKpiClients.Text = nbClients.ToString();
                if (lblKpiProduits != null) lblKpiProduits.Text = nbProduits.ToString();
                if (lblKpiCommandes != null) lblKpiCommandes.Text = nbCommandes.ToString();
                if (lblKpiCA != null) lblKpiCA.Text = chiffreAffaires.ToString("N0") + " €";

                MettreAJourBadgeReappro();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement statistiques", ex);
                MessageBox.Show("Impossible de charger les statistiques :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region clients

        private void ShowClients()
        {
            SetActif(btnClients);
            SetEntete("Gestion des clients", "Rechercher, créer, modifier ou supprimer une fiche client");
            pnlContent.Controls.Clear();

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            dgvClients = OutilsUi.CreerGrille();
            dgvClients.CellDoubleClick += (s, e) => ModifierClientSelectionne();
            dgvClients.KeyDown += DgvClients_KeyDown;

            FlowLayoutPanel barre = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Label lblRecherche = new Label
            {
                Text = "🔍 Rechercher :",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            };

            txtRechercheClients = new TextBox
            {
                Width = 260,
                Margin = new Padding(0, 8, 14, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtRechercheClients.TextChanged += (s, e) => DemanderRecherche(ChargerClients);

            Label lblVille = new Label
            {
                Text = "Ville :",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            };

            cbVilles = new ComboBox
            {
                Width = 170,
                Margin = new Padding(0, 8, 16, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cbVilles.SelectedIndexChanged += (s, e) =>
            {
                if (!chargementEnCours)
                {
                    ChargerClients();
                }
            };

            Button btnAjouter = CreerBoutonAction("➕  Ajouter", Color.FromArgb(39, 174, 96));
            btnAjouter.Margin = new Padding(0, 8, 8, 0);
            btnAjouter.Click += (s, e) => OuvrirFormulaireClient(null);

            Button btnModifier = CreerBoutonAction("✏️  Modifier", Color.FromArgb(52, 152, 219));
            btnModifier.Margin = new Padding(0, 8, 8, 0);
            btnModifier.Click += (s, e) => ModifierClientSelectionne();

            Button btnSupprimer = CreerBoutonAction("🗑️  Supprimer", Color.FromArgb(192, 57, 43));
            btnSupprimer.Margin = new Padding(0, 8, 8, 0);
            btnSupprimer.Click += (s, e) => SupprimerClientSelectionne();

            btnAjouter.Enabled = EstAdmin;
            btnModifier.Enabled = EstAdmin;
            btnSupprimer.Enabled = EstAdmin;

            ToolTip info = new ToolTip { ShowAlways = true };

            if (!EstAdmin)
            {
                info.SetToolTip(btnAjouter, "Action réservée au profil administrateur.");
                info.SetToolTip(btnModifier, "Action réservée au profil administrateur.");
                info.SetToolTip(btnSupprimer, "Action réservée au profil administrateur.");
            }
            else
            {
                info.SetToolTip(dgvClients, "Double-cliquez sur une ligne pour modifier la fiche.");
            }

            barre.Controls.Add(lblRecherche);
            barre.Controls.Add(txtRechercheClients);
            barre.Controls.Add(lblVille);
            barre.Controls.Add(cbVilles);
            barre.Controls.Add(btnAjouter);
            barre.Controls.Add(btnModifier);
            barre.Controls.Add(btnSupprimer);

            txtRechercheClients.TabIndex = 0;
            cbVilles.TabIndex = 1;
            dgvClients.TabIndex = 2;
            btnAjouter.TabIndex = 3;
            btnModifier.TabIndex = 4;
            btnSupprimer.TabIndex = 5;

            lblStatutClients = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            page.Controls.Add(dgvClients);       // Fill
            page.Controls.Add(lblStatutClients); // Bottom
            page.Controls.Add(barre);            // Top

            pnlContent.Controls.Add(page);

            ChargerVilles();
            ChargerClients();
        }

        private void ChargerVilles()
        {
            try
            {
                chargementEnCours = true;
                DataTable villes = GestionClients.getVilles();

                DataRow toutes = villes.NewRow();
                toutes["ville"] = "Toutes";
                villes.Rows.InsertAt(toutes, 0);

                cbVilles.DataSource = villes;
                cbVilles.DisplayMember = "ville";
                cbVilles.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les villes : " + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                chargementEnCours = false;
            }
        }

        private void ChargerClients()
        {
            try
            {
                string motCle = txtRechercheClients == null ? string.Empty : txtRechercheClients.Text.Trim();
                string ville = string.Empty;

                if (cbVilles != null && cbVilles.SelectedIndex > 0)
                {
                    ville = Convert.ToString(cbVilles.Text);
                }

                dgvClients.DataSource = GestionClients.getTuplesByRecherche(motCle, ville);
                MettreEnFormeClients();

                if (lblStatutClients != null)
                {
                    lblStatutClients.Text = dgvClients.Rows.Count + " client(s) affiché(s)" +
                        (EstAdmin ? " - double-clic pour modifier" : string.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les clients :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MettreEnFormeClients()
        {
            if (dgvClients.Columns.Count == 0)
            {
                return;
            }

            dgvClients.Columns["id"].HeaderText = "N°";
            dgvClients.Columns["id"].FillWeight = 25;
            dgvClients.Columns["nom"].HeaderText = "Nom";
            dgvClients.Columns["nom"].FillWeight = 70;
            dgvClients.Columns["prenom"].HeaderText = "Prénom";
            dgvClients.Columns["prenom"].FillWeight = 70;
            dgvClients.Columns["rue"].HeaderText = "Rue";
            dgvClients.Columns["rue"].FillWeight = 120;
            dgvClients.Columns["codePostal"].HeaderText = "CP";
            dgvClients.Columns["codePostal"].FillWeight = 35;
            dgvClients.Columns["ville"].HeaderText = "Ville";
            dgvClients.Columns["ville"].FillWeight = 85;
            dgvClients.Columns["tel"].HeaderText = "Téléphone";
            dgvClients.Columns["tel"].FillWeight = 70;
            dgvClients.Columns["email"].HeaderText = "E-mail";
            dgvClients.Columns["email"].FillWeight = 130;
        }

        private void DgvClients_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                SupprimerClientSelectionne();
            }
        }

        private void ModifierClientSelectionne()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut modifier une fiche client.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvClients.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvClients.CurrentRow.Cells["id"].Value);
            OuvrirFormulaireClient(id);
        }

        private void SupprimerClientSelectionne()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut supprimer un client.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvClients.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvClients.CurrentRow.Cells["id"].Value);
            string nom = Convert.ToString(dgvClients.CurrentRow.Cells["nom"].Value) + " " +
                         Convert.ToString(dgvClients.CurrentRow.Cells["prenom"].Value);

            if (MessageBox.Show("Supprimer définitivement le client « " + nom + " » ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionClients.supprimer(id);
                ChargerClients();
                ChargerVilles();
            }
            catch (MySqlConnector.MySqlException)
            {
                MessageBox.Show(
                    "Suppression impossible : ce client possède des commandes.\n" +
                    "L'intégrité référentielle de la base empêche la suppression.",
                    "Suppression refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Suppression impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OuvrirFormulaireClient(int? idClient)
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut gérer les fiches clients.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FrmAjoutModifClient formulaire = new FrmAjoutModifClient(utilisateur, idClient))
            {
                if (formulaire.ShowDialog(this) == DialogResult.OK)
                {
                    if (btnActif == btnClients)
                    {
                        ChargerClients();
                    }
                    else
                    {
                        ShowClients();
                    }

                    ChargerVilles();
                }
            }
        }

        #endregion

        #region catégories

        private void ShowCategories()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Accès réservé à l'administrateur.", "Droits insuffisants",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetActif(btnCategories);
            SetEntete("Gestion des catégories",
                      "Créer, renommer ou supprimer une catégorie du catalogue");
            pnlContent.Controls.Clear();

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            dgvCategories = OutilsUi.CreerGrille();
            dgvCategories.CellDoubleClick += (s, e) => ModifierCategorieSelectionnee();
            dgvCategories.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete)
                {
                    SupprimerCategorieSelectionnee();
                }
            };

            FlowLayoutPanel barre = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Button btnAjouter = CreerBoutonAction("➕  Ajouter", Color.FromArgb(39, 174, 96));
            btnAjouter.Margin = new Padding(0, 8, 8, 0);
            btnAjouter.Click += (s, e) => OuvrirFormulaireCategorie(null);

            Button btnModifier = CreerBoutonAction("✏️  Renommer", Color.FromArgb(52, 152, 219));
            btnModifier.Margin = new Padding(0, 8, 8, 0);
            btnModifier.Click += (s, e) => ModifierCategorieSelectionnee();

            Button btnSupprimer = CreerBoutonAction("🗑️  Supprimer", Color.FromArgb(192, 57, 43));
            btnSupprimer.Margin = new Padding(0, 8, 8, 0);
            btnSupprimer.Click += (s, e) => SupprimerCategorieSelectionnee();

            ToolTip info = new ToolTip { ShowAlways = true };
            info.SetToolTip(dgvCategories, "Double-cliquez sur une ligne pour renommer la catégorie.");
            info.SetToolTip(btnSupprimer,
                "Les produits de la catégorie restent au catalogue, sans catégorie.");

            barre.Controls.Add(btnAjouter);
            barre.Controls.Add(btnModifier);
            barre.Controls.Add(btnSupprimer);

            lblStatutCategories = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvCategories.TabIndex = 0;
            btnAjouter.TabIndex = 1;
            btnModifier.TabIndex = 2;
            btnSupprimer.TabIndex = 3;

            page.Controls.Add(dgvCategories);
            page.Controls.Add(lblStatutCategories);
            page.Controls.Add(barre);

            pnlContent.Controls.Add(page);

            ChargerListeCategories();
        }

        private void ChargerListeCategories()
        {
            try
            {
                dgvCategories.DataSource = GestionCategories.getTuplesAvecCompteur();

                if (dgvCategories.Columns.Count > 0)
                {
                    dgvCategories.Columns["id"].HeaderText = "N°";
                    dgvCategories.Columns["id"].FillWeight = 25;
                    dgvCategories.Columns["libelle"].HeaderText = "Catégorie";
                    dgvCategories.Columns["libelle"].FillWeight = 200;
                    dgvCategories.Columns["nbProduits"].HeaderText = "Produits";
                    dgvCategories.Columns["nbProduits"].FillWeight = 60;
                    dgvCategories.Columns["nbProduits"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (lblStatutCategories != null)
                {
                    lblStatutCategories.Text = dgvCategories.Rows.Count + " catégorie(s) au catalogue";
                }
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement catégories", ex);
                MessageBox.Show("Impossible de charger les catégories :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModifierCategorieSelectionnee()
        {
            if (!EstAdmin || dgvCategories.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["id"].Value);
            OuvrirFormulaireCategorie(id);
        }

        private void SupprimerCategorieSelectionnee()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut supprimer une catégorie.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvCategories.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["id"].Value);
            string libelle = Convert.ToString(dgvCategories.CurrentRow.Cells["libelle"].Value);

            if (MessageBox.Show(
                    "Supprimer la catégorie « " + libelle + " » ?\n\n" +
                    "Ses produits resteront au catalogue, sans catégorie.",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionCategories.supprimer(id);
                ChargerListeCategories();
                MettreAJourBadgeReappro();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Suppression catégorie", ex);
                MessageBox.Show("Suppression impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OuvrirFormulaireCategorie(int? idCategorie)
        {
            if (!EstAdmin)
            {
                return;
            }

            using (FrmAjoutModifCategorie formulaire = new FrmAjoutModifCategorie(idCategorie))
            {
                if (formulaire.ShowDialog(this) == DialogResult.OK)
                {
                    if (btnActif == btnCategories)
                    {
                        ChargerListeCategories();
                    }
                    else
                    {
                        ShowCategories();
                    }
                }
            }
        }

        /// <summary>
        /// Affiche dans le menu le nombre de produits sous le seuil de
        /// réapprovisionnement (silencieux si la base est injoignable).
        /// </summary>
        private void MettreAJourBadgeReappro()
        {
            if (btnProduits == null)
            {
                return;
            }

            try
            {
                int nb = GestionProduits.getNbProduitsAReapprovisionner();

                btnProduits.Text = nb > 0
                    ? "📦  Produits  ⚠ " + nb
                    : "📦  Produits";
            }
            catch (Exception ex)
            {
                Journal.Erreur("Badge réapprovisionnement", ex);
            }
        }

        #endregion

        #region produits

        private void ShowProduits()
        {
            SetActif(btnProduits);
            SetEntete("Gestion des produits", "Catalogue, prix, stock et catégories");
            pnlContent.Controls.Clear();

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            dgvProduits = OutilsUi.CreerGrille();
            dgvProduits.CellDoubleClick += (s, e) => ModifierProduitSelectionne();
            dgvProduits.KeyDown += DgvProduits_KeyDown;
            dgvProduits.CellFormatting += DgvProduits_CellFormatting;

            FlowLayoutPanel barre = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Label lblRecherche = new Label
            {
                Text = "🔍 Rechercher :",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            };

            txtRechercheProduits = new TextBox
            {
                Width = 160,
                Margin = new Padding(0, 8, 14, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtRechercheProduits.TextChanged += (s, e) => DemanderRecherche(ChargerProduits);

            Label lblCategorie = new Label
            {
                Text = "Catégorie :",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            };

            cbCategories = new ComboBox
            {
                Width = 130,
                Margin = new Padding(0, 8, 16, 0),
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

            Button btnAjouter = CreerBoutonAction("➕  Ajouter", Color.FromArgb(39, 174, 96));
            btnAjouter.Width = 125;
            btnAjouter.Margin = new Padding(0, 8, 6, 0);
            btnAjouter.Click += (s, e) => OuvrirFormulaireProduit(null);

            Button btnModifier = CreerBoutonAction("✏️  Modifier", Color.FromArgb(52, 152, 219));
            btnModifier.Width = 125;
            btnModifier.Margin = new Padding(0, 8, 6, 0);
            btnModifier.Click += (s, e) => ModifierProduitSelectionne();

            Button btnSupprimer = CreerBoutonAction("🗑️  Supprimer", Color.FromArgb(192, 57, 43));
            btnSupprimer.Width = 125;
            btnSupprimer.Margin = new Padding(0, 8, 6, 0);
            btnSupprimer.Click += (s, e) => SupprimerProduitSelectionne();

            chkReappro = new CheckBox
            {
                Text = "⚠ À réapprovisionner",
                AutoSize = true,
                Margin = new Padding(0, 11, 12, 0),
                ForeColor = Color.FromArgb(192, 57, 43),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            chkReappro.CheckedChanged += (s, e) => ChargerProduits();

            btnAjouter.Enabled = EstAdmin;
            btnModifier.Enabled = EstAdmin;
            btnSupprimer.Enabled = EstAdmin;

            ToolTip info = new ToolTip { ShowAlways = true };

            if (!EstAdmin)
            {
                info.SetToolTip(btnAjouter, "Action réservée au profil administrateur.");
                info.SetToolTip(btnModifier, "Action réservée au profil administrateur.");
                info.SetToolTip(btnSupprimer, "Action réservée au profil administrateur.");
            }
            else
            {
                info.SetToolTip(dgvProduits, "Double-cliquez sur une ligne pour modifier le produit.");
            }

            barre.Controls.Add(lblRecherche);
            barre.Controls.Add(txtRechercheProduits);
            barre.Controls.Add(lblCategorie);
            barre.Controls.Add(cbCategories);
            barre.Controls.Add(chkReappro);
            barre.Controls.Add(btnAjouter);
            barre.Controls.Add(btnModifier);
            barre.Controls.Add(btnSupprimer);

            lblStatutProduits = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtRechercheProduits.TabIndex = 0;
            cbCategories.TabIndex = 1;
            chkReappro.TabIndex = 2;
            dgvProduits.TabIndex = 3;
            btnAjouter.TabIndex = 4;
            btnModifier.TabIndex = 5;
            btnSupprimer.TabIndex = 6;

            page.Controls.Add(dgvProduits);
            page.Controls.Add(lblStatutProduits);
            page.Controls.Add(barre);

            pnlContent.Controls.Add(page);

            ChargerCategories();
            ChargerProduits();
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

        private void ChargerProduits()
        {
            try
            {
                string motCle = txtRechercheProduits == null ? string.Empty : txtRechercheProduits.Text.Trim();
                int idCategorie = 0;

                if (cbCategories != null && cbCategories.SelectedValue != null)
                {
                    idCategorie = Convert.ToInt32(cbCategories.SelectedValue);
                }

                dgvProduits.DataSource = (chkReappro != null && chkReappro.Checked)
                    ? GestionProduits.getProduitsAReapprovisionner()
                    : GestionProduits.getTuplesByRecherche(motCle, idCategorie);

                MettreEnFormeProduits();

                if (lblStatutProduits != null)
                {
                    lblStatutProduits.Text = dgvProduits.Rows.Count + " produit(s) affiché(s)" +
                        (chkReappro != null && chkReappro.Checked
                            ? " — stock inférieur ou égal au seuil de réapprovisionnement"
                            : string.Empty);
                }

                MettreAJourBadgeReappro();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement produits", ex);
                MessageBox.Show("Impossible de charger les produits :\n\n" + ex.Message,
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
                "type", "material", "prix", "dimensions", "couleurs",
                "image", "categorie_id", "fournisseur_id", "seuil"
            };

            foreach (string col in colonnesCachees)
            {
                if (dgvProduits.Columns.Contains(col))
                {
                    dgvProduits.Columns[col].Visible = false;
                }
            }

            dgvProduits.Columns["id"].HeaderText = "N°";
            dgvProduits.Columns["id"].FillWeight = 25;
            dgvProduits.Columns["name"].HeaderText = "Désignation";
            dgvProduits.Columns["name"].FillWeight = 135;
            dgvProduits.Columns["type_label"].HeaderText = "Type";
            dgvProduits.Columns["type_label"].FillWeight = 65;
            dgvProduits.Columns["material_label"].HeaderText = "Matériau";
            dgvProduits.Columns["material_label"].FillWeight = 65;
            dgvProduits.Columns["description"].HeaderText = "Description";
            dgvProduits.Columns["description"].FillWeight = 140;
            dgvProduits.Columns["prix_unitaire"].HeaderText = "Prix TTC";
            dgvProduits.Columns["prix_unitaire"].FillWeight = 60;
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Format = "C2";
            dgvProduits.Columns["prix_unitaire"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvProduits.Columns["stock"].HeaderText = "Stock";
            dgvProduits.Columns["stock"].FillWeight = 40;
            dgvProduits.Columns["stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvProduits.Columns["uw"].HeaderText = "Perf. Uw";
            dgvProduits.Columns["uw"].FillWeight = 65;
            dgvProduits.Columns["active"].HeaderText = "Actif";
            dgvProduits.Columns["active"].FillWeight = 35;
            dgvProduits.Columns["libelleCategorie"].HeaderText = "Catégorie";
            dgvProduits.Columns["libelleCategorie"].FillWeight = 75;
            dgvProduits.Columns["nomFournisseur"].HeaderText = "Fournisseur";
            dgvProduits.Columns["nomFournisseur"].FillWeight = 85;
        }

        private void DgvProduits_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProduits.Columns[e.ColumnIndex].Name != "stock" || e.Value == null)
            {
                return;
            }

            int stock;
            int seuil = 5;

            if (dgvProduits.Columns.Contains("seuil") && e.RowIndex >= 0 &&
                dgvProduits.Rows[e.RowIndex].Cells["seuil"].Value != null &&
                dgvProduits.Rows[e.RowIndex].Cells["seuil"].Value != DBNull.Value)
            {
                seuil = Convert.ToInt32(dgvProduits.Rows[e.RowIndex].Cells["seuil"].Value);
            }

            if (int.TryParse(Convert.ToString(e.Value), out stock))
            {
                if (stock <= 0)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font(dgvProduits.Font, FontStyle.Bold);
                }
                else if (stock <= seuil)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(211, 84, 0);
                    e.CellStyle.Font = new Font(dgvProduits.Font, FontStyle.Bold);
                }
            }
        }

        private void DgvProduits_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                SupprimerProduitSelectionne();
            }
        }

        private void ModifierProduitSelectionne()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut modifier un produit.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvProduits.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvProduits.CurrentRow.Cells["id"].Value);
            OuvrirFormulaireProduit(id);
        }

        private void SupprimerProduitSelectionne()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut supprimer un produit.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvProduits.CurrentRow == null)
            {
                return;
            }

            int id = Convert.ToInt32(dgvProduits.CurrentRow.Cells["id"].Value);
            string nom = Convert.ToString(dgvProduits.CurrentRow.Cells["name"].Value);

            if (MessageBox.Show("Supprimer définitivement le produit « " + nom + " » ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionProduits.supprimer(id);
                ChargerProduits();
            }
            catch (MySqlConnector.MySqlException)
            {
                MessageBox.Show(
                    "Suppression impossible : ce produit figure dans une commande.\n" +
                    "L'intégrité référentielle de la base empêche la suppression.",
                    "Suppression refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Suppression impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OuvrirFormulaireProduit(int? idProduit)
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Seul un administrateur peut gérer le catalogue.",
                                "Droits insuffisants", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FrmAjoutModifProduit formulaire = new FrmAjoutModifProduit(utilisateur, idProduit))
            {
                if (formulaire.ShowDialog(this) == DialogResult.OK)
                {
                    if (btnActif == btnProduits)
                    {
                        ChargerProduits();
                    }
                    else
                    {
                        ShowProduits();
                    }
                }
            }
        }

        #endregion

        #region commandes

        private void ShowCommandes()
        {
            SetActif(btnCommandes);
            SetEntete("Commandes", "Historique, suivi de statut, détail des articles et prise de commande");
            pnlContent.Controls.Clear();

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            dgvCommandes = OutilsUi.CreerGrille();
            dgvCommandes.CellDoubleClick += (s, e) => ApercuCommandeSelectionnee();
            dgvCommandes.SelectionChanged += (s, e) => ChargerDetailCommande();
            dgvCommandes.CellFormatting += DgvCommandes_CellFormatting;

            FlowLayoutPanel barre = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Label lblRech = new Label
            {
                Text = "🔍",
                AutoSize = true,
                Margin = new Padding(0, 12, 4, 0)
            };

            txtRechercheCommandes = new TextBox
            {
                Width = 180,
                Margin = new Padding(0, 8, 10, 0),
                Font = new Font("Segoe UI", 10F)
            };
            txtRechercheCommandes.TextChanged += (s, e) => DemanderRecherche(ChargerCommandes);

            Label lblStatutFiltre = new Label
            {
                Text = "Statut :",
                AutoSize = true,
                Margin = new Padding(0, 12, 4, 0)
            };

            cbStatutsCommandes = new ComboBox
            {
                Width = 135,
                Margin = new Padding(0, 8, 12, 0),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
            cbStatutsCommandes.Items.AddRange(new object[] { "Tous", "validee", "en preparation", "livree", "annulee" });
            cbStatutsCommandes.SelectedIndex = 0;
            cbStatutsCommandes.SelectedIndexChanged += (s, e) =>
            {
                if (!chargementEnCours) ChargerCommandes();
            };

            Button btnNouvelle = CreerBoutonAction("🛒  Nouvelle commande", Color.FromArgb(39, 174, 96));
            btnNouvelle.Width = 182;
            btnNouvelle.Margin = new Padding(0, 6, 6, 0);
            btnNouvelle.Click += (s, e) => OuvrirCommandes();

            Button btnApercu = CreerBoutonAction("🖨️  Aperçu", Color.FromArgb(52, 73, 94));
            btnApercu.Width = 115;
            btnApercu.Margin = new Padding(0, 6, 6, 0);
            btnApercu.Click += (s, e) => ApercuCommandeSelectionnee();

            Button btnPdf = CreerBoutonAction("📄  PDF", Color.FromArgb(230, 126, 34));
            btnPdf.Width = 100;
            btnPdf.Margin = new Padding(0, 6, 6, 0);
            btnPdf.Click += (s, e) => GenererPdfCommandeSelectionnee();

            Button btnImprimer = CreerBoutonAction("🖨️  Imprimer", Color.FromArgb(52, 73, 94));
            btnImprimer.Width = 135;
            btnImprimer.Margin = new Padding(0, 6, 6, 0);
            btnImprimer.Click += (s, e) => ImprimerCommandeSelectionnee();

            barre.Controls.Add(lblRech);
            barre.Controls.Add(txtRechercheCommandes);
            barre.Controls.Add(lblStatutFiltre);
            barre.Controls.Add(cbStatutsCommandes);
            barre.Controls.Add(btnNouvelle);
            barre.Controls.Add(btnApercu);
            barre.Controls.Add(btnPdf);
            barre.Controls.Add(btnImprimer);

            // ---- Seconde barre : période, statut, annulation, export ------
            FlowLayoutPanel barreOutils = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 44,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 4)
            };

            Label lblDu = new Label
            {
                Text = "Du :",
                AutoSize = true,
                Margin = new Padding(0, 9, 4, 0)
            };
            dtpDu = new DateTimePicker
            {
                Width = 118,
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false,
                Margin = new Padding(0, 5, 10, 0),
                Font = new Font("Segoe UI", 9.5F)
            };
            dtpDu.ValueChanged += (s, e) =>
            {
                if (!chargementEnCours) ChargerCommandes();
            };

            Label lblAu = new Label
            {
                Text = "Au :",
                AutoSize = true,
                Margin = new Padding(0, 9, 4, 0)
            };
            dtpAu = new DateTimePicker
            {
                Width = 118,
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Checked = false,
                Margin = new Padding(0, 5, 14, 0),
                Font = new Font("Segoe UI", 9.5F)
            };
            dtpAu.ValueChanged += (s, e) =>
            {
                if (!chargementEnCours) ChargerCommandes();
            };

            Button btnStatut = CreerBoutonAction("🔄  Statut", Color.FromArgb(52, 152, 219));
            btnStatut.Width = 115;
            btnStatut.Margin = new Padding(0, 4, 6, 0);
            btnStatut.Enabled = EstAdmin;
            btnStatut.Click += (s, e) => ChangerStatutCommandeSelectionnee();

            Button btnSupprimerCmd = CreerBoutonAction("🗑️  Annuler", Color.FromArgb(192, 57, 43));
            btnSupprimerCmd.Width = 120;
            btnSupprimerCmd.Margin = new Padding(0, 4, 6, 0);
            btnSupprimerCmd.Enabled = EstAdmin;
            btnSupprimerCmd.Click += (s, e) => SupprimerCommandeSelectionnee();

            Button btnCsv = CreerBoutonAction("📤  CSV", Color.FromArgb(127, 140, 141));
            btnCsv.Width = 110;
            btnCsv.Margin = new Padding(0, 4, 0, 0);
            btnCsv.Click += (s, e) => ExporterCommandesCsv();

            barreOutils.Controls.Add(lblDu);
            barreOutils.Controls.Add(dtpDu);
            barreOutils.Controls.Add(lblAu);
            barreOutils.Controls.Add(dtpAu);
            barreOutils.Controls.Add(btnStatut);
            barreOutils.Controls.Add(btnSupprimerCmd);
            barreOutils.Controls.Add(btnCsv);

            txtRechercheCommandes.TabIndex = 0;
            cbStatutsCommandes.TabIndex = 1;
            dtpDu.TabIndex = 2;
            dtpAu.TabIndex = 3;
            dgvCommandes.TabIndex = 4;
            btnNouvelle.TabIndex = 5;
            btnApercu.TabIndex = 6;
            btnPdf.TabIndex = 7;
            btnImprimer.TabIndex = 8;
            btnStatut.TabIndex = 9;
            btnSupprimerCmd.TabIndex = 10;
            btnCsv.TabIndex = 11;

            Panel pnlDetail = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 200,
                Padding = new Padding(0, 12, 0, 0),
                BackColor = Color.White
            };

            lblTitreDetailCommande = new Label
            {
                Text = "Détail des articles de la commande sélectionnée",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 45, 75)
            };

            dgvDetailCommande = OutilsUi.CreerGrille();
            pnlDetail.Controls.Add(dgvDetailCommande);
            pnlDetail.Controls.Add(lblTitreDetailCommande);

            lblStatutCommandes = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            page.Controls.Add(dgvCommandes);
            page.Controls.Add(pnlDetail);
            page.Controls.Add(lblStatutCommandes);
            page.Controls.Add(barreOutils);
            page.Controls.Add(barre);

            pnlContent.Controls.Add(page);

            ChargerCommandes();
        }

        private void ChargerCommandes()
        {
            try
            {
                string motCle = txtRechercheCommandes == null ? string.Empty : txtRechercheCommandes.Text.Trim();
                string statut = (cbStatutsCommandes == null || cbStatutsCommandes.SelectedIndex <= 0)
                    ? string.Empty
                    : Convert.ToString(cbStatutsCommandes.SelectedItem);

                DateTime? du = (dtpDu != null && dtpDu.Checked) ? (DateTime?)dtpDu.Value.Date : null;
                DateTime? au = (dtpAu != null && dtpAu.Checked) ? (DateTime?)dtpAu.Value.Date : null;

                dgvCommandes.DataSource = GestionCommandes.getCommandesByRecherche(
                    motCle, statut, du, au, 100);
                MettreEnFormeCommandes();
                ChargerDetailCommande();

                if (lblStatutCommandes != null)
                {
                    lblStatutCommandes.Text = dgvCommandes.Rows.Count +
                        " commande(s) affichée(s) - double-clic pour l'aperçu du récapitulatif";
                }
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement commandes", ex);
                MessageBox.Show("Impossible de charger les commandes :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MettreEnFormeCommandes()
        {
            if (dgvCommandes.Columns.Count == 0)
            {
                return;
            }

            dgvCommandes.Columns["Numero"].HeaderText = "N° commande";
            dgvCommandes.Columns["Numero"].FillWeight = 95;

            if (dgvCommandes.Columns.Contains("Id"))
            {
                dgvCommandes.Columns["Id"].Visible = false;
            }
            dgvCommandes.Columns["DateCommande"].HeaderText = "Date";
            dgvCommandes.Columns["DateCommande"].FillWeight = 80;
            dgvCommandes.Columns["DateCommande"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvCommandes.Columns["Nom"].HeaderText = "Nom";
            dgvCommandes.Columns["Nom"].FillWeight = 80;
            dgvCommandes.Columns["Prenom"].HeaderText = "Prénom";
            dgvCommandes.Columns["Prenom"].FillWeight = 80;
            dgvCommandes.Columns["Total"].HeaderText = "Total TTC";
            dgvCommandes.Columns["Total"].FillWeight = 60;
            dgvCommandes.Columns["Total"].DefaultCellStyle.Format = "C2";
            dgvCommandes.Columns["Total"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCommandes.Columns["Statut"].HeaderText = "Statut";
            dgvCommandes.Columns["Statut"].FillWeight = 60;
            dgvCommandes.Columns["IdClient"].Visible = false;
        }

        private void DgvCommandes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCommandes.Columns[e.ColumnIndex].Name != "Statut" || e.Value == null)
            {
                return;
            }

            string statut = Convert.ToString(e.Value).Trim().ToLowerInvariant();
            if (statut == "validee")
            {
                e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                e.CellStyle.Font = new Font(dgvCommandes.Font, FontStyle.Bold);
            }
            else if (statut == "en preparation")
            {
                e.CellStyle.ForeColor = Color.FromArgb(41, 128, 185);
                e.CellStyle.Font = new Font(dgvCommandes.Font, FontStyle.Bold);
            }
            else if (statut == "livree")
            {
                e.CellStyle.ForeColor = Color.FromArgb(22, 160, 133);
                e.CellStyle.Font = new Font(dgvCommandes.Font, FontStyle.Bold);
            }
            else if (statut == "annulee")
            {
                e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                e.CellStyle.Font = new Font(dgvCommandes.Font, FontStyle.Bold);
            }
        }

        private void ChargerDetailCommande()
        {
            if (dgvDetailCommande == null || lblTitreDetailCommande == null)
            {
                return;
            }

            if (dgvCommandes == null || dgvCommandes.CurrentRow == null)
            {
                dgvDetailCommande.DataSource = null;
                lblTitreDetailCommande.Text = "Détail des articles : aucune commande sélectionnée";
                return;
            }

            int numero = Convert.ToInt32(dgvCommandes.CurrentRow.Cells["Id"].Value);
            string reference = Convert.ToString(dgvCommandes.CurrentRow.Cells["Numero"].Value);
            string client = Convert.ToString(dgvCommandes.CurrentRow.Cells["Prenom"].Value) + " " +
                            Convert.ToString(dgvCommandes.CurrentRow.Cells["Nom"].Value);

            lblTitreDetailCommande.Text = "Détail de la commande " + reference + " — " + client.Trim();

            try
            {
                dgvDetailCommande.DataSource = GestionCommandes.getLignesCommande(numero);

                if (dgvDetailCommande.Columns.Count > 0)
                {
                    if (dgvDetailCommande.Columns.Contains("idProduit"))
                        dgvDetailCommande.Columns["idProduit"].Visible = false;
                    dgvDetailCommande.Columns["Produit"].HeaderText = "Produit";
                    dgvDetailCommande.Columns["Produit"].FillWeight = 180;
                    dgvDetailCommande.Columns["Quantite"].HeaderText = "Qté";
                    dgvDetailCommande.Columns["Quantite"].FillWeight = 45;
                    dgvDetailCommande.Columns["Quantite"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetailCommande.Columns["PrixUnitaire"].HeaderText = "Prix unitaire TTC";
                    dgvDetailCommande.Columns["PrixUnitaire"].FillWeight = 75;
                    dgvDetailCommande.Columns["PrixUnitaire"].DefaultCellStyle.Format = "C2";
                    dgvDetailCommande.Columns["PrixUnitaire"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetailCommande.Columns["SousTotal"].HeaderText = "Sous-total TTC";
                    dgvDetailCommande.Columns["SousTotal"].FillWeight = 75;
                    dgvDetailCommande.Columns["SousTotal"].DefaultCellStyle.Format = "C2";
                    dgvDetailCommande.Columns["SousTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                lblTitreDetailCommande.Text = "Impossible de charger le détail : " + ex.Message;
            }
        }

        private void ChangerStatutCommandeSelectionnee()
        {
            if (!EstAdmin) return;

            int numero = NumeroCommandeSelectionnee();
            if (numero == 0) return;

            string reference = Convert.ToString(dgvCommandes.CurrentRow.Cells["Numero"].Value);
            string actuel = Convert.ToString(dgvCommandes.CurrentRow.Cells["Statut"].Value);
            string[] statuts = { "validee", "en preparation", "livree", "annulee" };
            int idx = Array.IndexOf(statuts, actuel);
            string suivant = statuts[(idx + 1) % statuts.Length];

            string effet = string.Empty;

            if (suivant == "annulee")
            {
                effet = "\n\nLe stock des articles sera restitué.";
            }
            else if (actuel == "annulee")
            {
                effet = "\n\nLe stock des articles sera de nouveau décompté.";
            }

            if (MessageBox.Show(
                    "Passer la commande " + reference + " du statut « " + actuel +
                    " » à « " + suivant + " » ?" + effet,
                    "Changer le statut", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionCommandes.modifierStatut(numero, suivant);
                ChargerCommandes();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Changement statut commande", ex);
                MessageBox.Show("Modification du statut impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SupprimerCommandeSelectionnee()
        {
            if (!EstAdmin) return;

            int numero = NumeroCommandeSelectionnee();
            if (numero == 0) return;

            string reference = GestionCommandes.getReference(numero);

            if (MessageBox.Show(
                    "Supprimer définitivement la commande " + reference + " ?\n\n" +
                    "Le stock des articles commandés sera automatiquement restitué.",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionCommandes.supprimerCommande(numero);
                ChargerCommandes();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Suppression commande", ex);
                MessageBox.Show("Suppression impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OuvrirCommandes()
        {
            using (FrmCommandes formulaire = new FrmCommandes(utilisateur))
            {
                formulaire.ShowDialog(this);
            }

            if (btnActif == btnCommandes)
            {
                ChargerCommandes();
            }
            else
            {
                ShowCommandes();
            }
        }

        private int NumeroCommandeSelectionnee()
        {
            if (dgvCommandes == null || dgvCommandes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une commande dans la liste.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            return Convert.ToInt32(dgvCommandes.CurrentRow.Cells["Id"].Value);
        }

        private void ApercuCommandeSelectionnee()
        {
            int numero = NumeroCommandeSelectionnee();

            if (numero == 0)
            {
                return;
            }

            try
            {
                FacturePdf.Apercu(numero);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aperçu impossible : " + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenererPdfCommandeSelectionnee()
        {
            int numero = NumeroCommandeSelectionnee();

            if (numero == 0)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                string chemin = FacturePdf.Generer(numero);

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

        private void ImprimerCommandeSelectionnee()
        {
            int numero = NumeroCommandeSelectionnee();

            if (numero == 0)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                FacturePdf.Imprimer(numero);
            }
            catch (Exception ex)
            {
                Journal.Erreur("Impression récapitulatif commande", ex);
                MessageBox.Show("Impression impossible :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ExporterCommandesCsv()
        {
            if (dgvCommandes == null || dgvCommandes.Rows.Count == 0)
            {
                MessageBox.Show("La liste des commandes est vide : rien à exporter.",
                                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogue = new SaveFileDialog())
            {
                dialogue.Title = "Exporter les commandes au format CSV";
                dialogue.Filter = "Fichier CSV|*.csv";
                dialogue.FileName = "commandes_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";

                if (dialogue.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    int nb = ExportCsv.Exporter(dgvCommandes, dialogue.FileName);

                    MessageBox.Show(nb + " commande(s) exportée(s) :\n\n" + dialogue.FileName,
                                    "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Journal.Erreur("Export CSV commandes", ex);
                    MessageBox.Show("Export impossible :\n\n" + ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region utilisateurs

        private void ShowUtilisateurs()
        {
            if (!EstAdmin)
            {
                MessageBox.Show("Accès réservé à l'administrateur.", "Droits insuffisants",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetActif(btnUtilisateurs);
            SetEntete("Gestion des utilisateurs", "Comptes applicatifs sécurisés (PBKDF2-HMAC-SHA256)");
            pnlContent.Controls.Clear();

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(22)
            };

            dgvUtilisateurs = OutilsUi.CreerGrille();

            FlowLayoutPanel barre = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 10)
            };

            Button btnNouveau = CreerBoutonAction("➕  Nouvel utilisateur", Color.FromArgb(39, 174, 96));
            btnNouveau.Width = 195;
            btnNouveau.Margin = new Padding(0, 8, 8, 0);
            btnNouveau.Click += (s, e) => CreerUtilisateur();

            Button btnMotDePasse = CreerBoutonAction("🔑  Changer mot de passe", Color.FromArgb(52, 152, 219));
            btnMotDePasse.Width = 215;
            btnMotDePasse.Margin = new Padding(0, 8, 8, 0);
            btnMotDePasse.Click += (s, e) => ChangerMotDePasseSelectionne();

            Button btnSupprimer = CreerBoutonAction("🗑️  Supprimer", Color.FromArgb(192, 57, 43));
            btnSupprimer.Margin = new Padding(0, 8, 8, 0);
            btnSupprimer.Click += (s, e) => SupprimerUtilisateurSelectionne();

            barre.Controls.Add(btnNouveau);
            barre.Controls.Add(btnMotDePasse);
            barre.Controls.Add(btnSupprimer);

            lblStatutUtilisateurs = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            page.Controls.Add(dgvUtilisateurs);
            page.Controls.Add(lblStatutUtilisateurs);
            page.Controls.Add(barre);

            pnlContent.Controls.Add(page);

            ChargerUtilisateurs();
        }

        private void ChargerUtilisateurs()
        {
            try
            {
                dgvUtilisateurs.DataSource = GestionUtilisateurs.GetUtilisateurs();

                if (dgvUtilisateurs.Columns.Count > 0)
                {
                    dgvUtilisateurs.Columns["id"].HeaderText = "N°";
                    dgvUtilisateurs.Columns["id"].FillWeight = 25;
                    dgvUtilisateurs.Columns["identifiant"].HeaderText = "Identifiant";
                    dgvUtilisateurs.Columns["identifiant"].FillWeight = 120;
                    dgvUtilisateurs.Columns["nom"].HeaderText = "Nom complet";
                    dgvUtilisateurs.Columns["nom"].FillWeight = 130;
                    dgvUtilisateurs.Columns["role"].HeaderText = "Rôle";
                    dgvUtilisateurs.Columns["role"].FillWeight = 60;
                    dgvUtilisateurs.Columns["created_at"].HeaderText = "Créé le";
                    dgvUtilisateurs.Columns["created_at"].FillWeight = 90;
                    dgvUtilisateurs.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }

                if (lblStatutUtilisateurs != null)
                {
                    lblStatutUtilisateurs.Text = dgvUtilisateurs.Rows.Count + " compte(s) enregistré(s)";
                }
            }
            catch (Exception ex)
            {
                Journal.Erreur("Chargement utilisateurs", ex);
                MessageBox.Show("Impossible de charger les utilisateurs :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreerUtilisateur()
        {
            if (!EstAdmin) return;

            using (FrmAjoutModifUser form = new FrmAjoutModifUser())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    ChargerUtilisateurs();
                }
            }
        }

        private void ChangerMotDePasseSelectionne()
        {
            if (!EstAdmin || dgvUtilisateurs.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUtilisateurs.CurrentRow.Cells["id"].Value);
            string identifiant = Convert.ToString(dgvUtilisateurs.CurrentRow.Cells["identifiant"].Value);

            using (FrmAjoutModifUser form = new FrmAjoutModifUser(false, id, identifiant))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Mot de passe mis à jour avec succès.", "Sécurité",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void SupprimerUtilisateurSelectionne()
        {
            if (!EstAdmin || dgvUtilisateurs.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUtilisateurs.CurrentRow.Cells["id"].Value);
            string identifiant = Convert.ToString(dgvUtilisateurs.CurrentRow.Cells["identifiant"].Value);

            if (MessageBox.Show("Supprimer définitivement le compte « " + identifiant + " » ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                GestionUtilisateurs.SupprimerUtilisateur(id, utilisateur == null ? 0 : utilisateur.Id);
                ChargerUtilisateurs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Suppression impossible :\n\n" + ex.Message,
                                "Sécurité", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region recherche différée

        /// <summary>
        /// Lance une recherche 300 ms après la dernière frappe : la recherche
        /// est ainsi « en direct » sans interroger la base à chaque caractère.
        /// </summary>
        private void DemanderRecherche(Action recherche)
        {
            rechercheEnAttente = recherche;
            timerRecherche.Stop();
            timerRecherche.Start();
        }

        #endregion
    }
}
