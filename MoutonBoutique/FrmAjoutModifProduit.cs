using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire d'ajout et de modification d'un produit.
    /// Prix, stock, catégorie et fournisseur sont contrôlés avant
    /// l'enregistrement ; l'image choisie est prévisualisée.
    /// </summary>
    public class FrmAjoutModifProduit : Form
    {
        private readonly Utilisateur utilisateur;
        private readonly int? idProduit;

        private TextBox txtNom;
        private TextBox txtDescription;
        private TextBox txtPrix;
        private TextBox txtStock;
        private TextBox txtImage;
        private ComboBox cbCategorie;
        private ComboBox cbFournisseur;
        private PictureBox apercuImage;
        private Label lblImageAbsente;
        private Button btnParcourir;
        private Button btnEnregistrer;
        private Button btnAnnuler;
        private ErrorProvider errorProvider;

        public int IdProduitEnregistre { get; private set; }

        public FrmAjoutModifProduit(Utilisateur utilisateur, int? idProduit = null)
        {
            this.utilisateur = utilisateur;
            this.idProduit = idProduit;
            InitializeComponent();
            ChargerListes();

            if (idProduit.HasValue)
            {
                ChargerProduit(idProduit.Value);
            }
        }

        private void InitializeComponent()
        {
            this.Text = idProduit.HasValue ? "Modifier un produit" : "Nouveau produit";
            this.ClientSize = new Size(760, 590);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            errorProvider = new ErrorProvider(this);
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            Label lblTitle = new Label
            {
                Text = idProduit.HasValue ? "✏️ Modifier le produit" : "📦 Nouveau produit",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20),
                ForeColor = Color.FromArgb(22, 45, 75)
            };
            this.Controls.Add(lblTitle);

            int y = 72;
            txtNom = CreerChamp("Désignation *", y); y += 56;
            txtDescription = CreerChamp("Description", y); y += 56;
            txtPrix = CreerChamp("Prix TTC (€) *", y); y += 56;
            txtStock = CreerChamp("Stock *", y); y += 56;

            Label lblCat = new Label
            {
                Text = "Catégorie",
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            cbCategorie = new ComboBox
            {
                Location = new Point(180, y - 2),
                Width = 300,
                Font = new Font("Segoe UI", 11F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(lblCat);
            this.Controls.Add(cbCategorie);
            y += 56;

            Label lblFour = new Label
            {
                Text = "Fournisseur",
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            cbFournisseur = new ComboBox
            {
                Location = new Point(180, y - 2),
                Width = 300,
                Font = new Font("Segoe UI", 11F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(lblFour);
            this.Controls.Add(cbFournisseur);
            y += 56;

            Label lblImage = new Label
            {
                Text = "Image",
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            txtImage = new TextBox
            {
                Location = new Point(180, y - 2),
                Width = 240,
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true
            };
            btnParcourir = new Button
            {
                Text = "Parcourir…",
                Location = new Point(430, y - 4),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnParcourir.FlatAppearance.BorderSize = 0;
            btnParcourir.Click += BtnParcourir_Click;

            this.Controls.Add(lblImage);
            this.Controls.Add(txtImage);
            this.Controls.Add(btnParcourir);

            Panel pnlApercu = new Panel
            {
                Location = new Point(560, 72),
                Size = new Size(160, 160),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            apercuImage = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                Visible = false
            };
            lblImageAbsente = new Label
            {
                Text = "Aucune image",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic)
            };
            pnlApercu.Controls.Add(apercuImage);
            pnlApercu.Controls.Add(lblImageAbsente);
            this.Controls.Add(pnlApercu);

            txtNom.MaxLength = 100;
            txtDescription.MaxLength = 255;
            txtImage.MaxLength = 255;

            txtPrix.Validating += TxtPrix_Validating;
            txtStock.Validating += TxtStock_Validating;

            btnEnregistrer = new Button
            {
                Text = "💾 Enregistrer",
                Location = new Point(430, y + 50),
                Width = 210,
                Height = 42,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEnregistrer.FlatAppearance.BorderSize = 0;
            btnEnregistrer.Click += BtnEnregistrer_Click;
            this.Controls.Add(btnEnregistrer);

            btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(180, y + 50),
                Width = 210,
                Height = 42,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnAnnuler);

            this.AcceptButton = btnEnregistrer;
            this.CancelButton = btnAnnuler;
        }

        private TextBox CreerChamp(string libelle, int y)
        {
            Label lbl = new Label
            {
                Text = libelle,
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(180, y - 2),
                Width = 300,
                Font = new Font("Segoe UI", 11F)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            return txt;
        }

        private void ChargerListes()
        {
            try
            {
                DataTable categories = GestionProduits.getCategories();
                AjouterLigneVide(categories, "libelle", "(Aucune)");
                cbCategorie.DataSource = categories;
                cbCategorie.DisplayMember = "libelle";
                cbCategorie.ValueMember = "id";

                DataTable fournisseurs = GestionProduits.getFournisseurs();
                AjouterLigneVide(fournisseurs, "nom", "(Aucun)");
                cbFournisseur.DataSource = fournisseurs;
                cbFournisseur.DisplayMember = "nom";
                cbFournisseur.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de charger les listes : " + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AjouterLigneVide(DataTable table, string colonne, string libelle)
        {
            DataRow ligne = table.NewRow();
            ligne["id"] = 0;
            ligne[colonne] = libelle;
            table.Rows.InsertAt(ligne, 0);
        }

        private void ChargerProduit(int id)
        {
            DataRow ligne = GestionProduits.getTupleById(id);

            if (ligne == null)
            {
                MessageBox.Show("Ce produit n'existe plus.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            txtNom.Text = Convert.ToString(ligne["nom"]);
            txtDescription.Text = Convert.ToString(ligne["description"]);
            txtPrix.Text = Convert.ToDecimal(ligne["prix"]).ToString("0.00");
            txtStock.Text = Convert.ToString(ligne["stock"]);
            txtImage.Text = Convert.ToString(ligne["image"]);

            int idCategorie = ligne["idCategorie"] == DBNull.Value ? 0 : Convert.ToInt32(ligne["idCategorie"]);
            int idFournisseur = ligne["idFournisseur"] == DBNull.Value ? 0 : Convert.ToInt32(ligne["idFournisseur"]);

            cbCategorie.SelectedValue = idCategorie;
            cbFournisseur.SelectedValue = idFournisseur;

            AfficherApercu(txtImage.Text);
        }

        private void BtnParcourir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogue = new OpenFileDialog())
            {
                dialogue.Title = "Choisir l'image du produit";
                dialogue.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tous les fichiers|*.*";

                if (dialogue.ShowDialog() == DialogResult.OK)
                {
                    txtImage.Text = dialogue.FileName;
                    AfficherApercu(dialogue.FileName);
                }
            }
        }

        private void AfficherApercu(string chemin)
        {
            apercuImage.Visible = false;
            lblImageAbsente.Visible = true;

            if (string.IsNullOrWhiteSpace(chemin) || !File.Exists(chemin))
            {
                return;
            }

            try
            {
                apercuImage.Image = Image.FromFile(chemin);
                apercuImage.Visible = true;
                lblImageAbsente.Visible = false;
            }
            catch (Exception)
            {
                lblImageAbsente.Text = "Image illisible";
            }
        }

        private void TxtPrix_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string motif = @"^\d{1,6}([.,]\d{1,2})?$";

            if (!Regex.IsMatch(txtPrix.Text.Trim(), motif))
            {
                errorProvider.SetError(txtPrix, "Prix invalide (ex : 289,90).");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txtPrix, string.Empty);
        }

        private void TxtStock_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int stock;

            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                errorProvider.SetError(txtStock, "Le stock doit être un nombre entier positif.");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txtStock, string.Empty);
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            errorProvider.SetError(txtNom, string.Empty);

            bool saisieValide = this.ValidateChildren();

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                errorProvider.SetError(txtNom, "La désignation est obligatoire.");
                saisieValide = false;
            }

            if (!saisieValide)
            {
                MessageBox.Show("Veuillez corriger les erreurs signalées dans le formulaire.",
                                "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string nom = txtNom.Text.Trim();
                string description = txtDescription.Text.Trim();
                decimal prix = Convert.ToDecimal(txtPrix.Text.Trim().Replace('.', ','));
                int stock = Convert.ToInt32(txtStock.Text.Trim());
                string image = txtImage.Text.Trim();
                int idCategorie = Convert.ToInt32(cbCategorie.SelectedValue ?? 0);
                int idFournisseur = Convert.ToInt32(cbFournisseur.SelectedValue ?? 0);

                if (idProduit.HasValue)
                {
                    GestionProduits.modifier(idProduit.Value, nom, description, prix, stock,
                                             image, idCategorie, idFournisseur);
                    IdProduitEnregistre = idProduit.Value;
                }
                else
                {
                    GestionProduits.ajouter(nom, description, prix, stock, image,
                                            idCategorie, idFournisseur);
                    IdProduitEnregistre = 1;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("L'enregistrement a échoué :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
