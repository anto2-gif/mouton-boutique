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
    /// Formulaire d'ajout et de modification d'un produit dans la table `produits`.
    /// Gère les champs communs (désignation, description, prix unitaire TTC, stock,
    /// catégorie, fournisseur, image) ainsi que les attributs métier de menuiserie
    /// (type, matériau, performance Uw, dimensions, couleurs, statut actif).
    /// </summary>
    public class FrmAjoutModifProduit : Form
    {
        private readonly Utilisateur utilisateur;
        private readonly int? idProduit;

        private TextBox txtName;
        private ComboBox cbType;
        private ComboBox cbMaterial;
        private TextBox txtDescription;
        private TextBox txtPrix;
        private TextBox txtStock;
        private TextBox txtSeuil;
        private TextBox txtUw;
        private TextBox txtDimensions;
        private TextBox txtCouleurs;
        private TextBox txtImage;
        private ComboBox cbCategorie;
        private ComboBox cbFournisseur;
        private CheckBox chkActive;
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
            OutilsUi.AjusterTaille(this, new Size(800, 740), new Size(720, 620));
            this.AutoScroll = true;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleMode = AutoScaleMode.None;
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
                Location = new Point(30, 18),
                ForeColor = Color.FromArgb(22, 45, 75)
            };
            this.Controls.Add(lblTitle);

            int y = 66;
            txtName = CreerChamp("Désignation *", y); y += 48;

            cbType = CreerCombo("Type *", y, new[]
            {
                new ElementListe("fenetre", "Fenêtre"),
                new ElementListe("porte", "Porte"),
                new ElementListe("baie", "Baie vitrée"),
                new ElementListe("volet", "Volet"),
                new ElementListe("accessoire", "Accessoire"),
                new ElementListe("autre", "Autre")
            });
            y += 48;

            cbMaterial = CreerCombo("Matériau *", y, new[]
            {
                new ElementListe("bois", "Bois"),
                new ElementListe("pvc", "PVC"),
                new ElementListe("alu", "Aluminium"),
                new ElementListe("mixte", "Mixte Bois/Alu"),
                new ElementListe("acier", "Acier"),
                new ElementListe("autre", "Autre")
            });
            y += 48;

            txtDescription = CreerChamp("Description", y); y += 48;
            txtPrix = CreerChamp("Prix TTC (€) *", y); y += 48;
            txtStock = CreerChamp("Stock *", y); y += 48;
            txtSeuil = CreerChamp("Seuil de réappro *", y); y += 48;
            txtUw = CreerChamp("Perf. Uw", y); y += 48;
            txtDimensions = CreerChamp("Dimensions", y); y += 48;
            txtCouleurs = CreerChamp("Couleurs", y); y += 48;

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
                Width = 340,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(lblCat);
            this.Controls.Add(cbCategorie);
            y += 48;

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
                Width = 340,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(lblFour);
            this.Controls.Add(cbFournisseur);
            y += 48;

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
                Width = 230,
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true
            };
            btnParcourir = new Button
            {
                Text = "Parcourir…",
                Location = new Point(420, y - 4),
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
            y += 42;

            chkActive = new CheckBox
            {
                Text = "Produit actif (visible au catalogue)",
                Location = new Point(180, y),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(chkActive);

            Panel pnlApercu = new Panel
            {
                Location = new Point(560, 66),
                Size = new Size(200, 200),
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

            txtName.MaxLength = 150;
            txtDescription.MaxLength = 1000;
            txtUw.MaxLength = 50;
            txtDimensions.MaxLength = 150;
            txtCouleurs.MaxLength = 200;
            txtImage.MaxLength = 255;

            txtPrix.Validating += TxtPrix_Validating;
            txtStock.Validating += TxtStock_Validating;
            txtSeuil.Validating += TxtSeuil_Validating;
            txtSeuil.MaxLength = 4;

            btnEnregistrer = new Button
            {
                Text = "💾 Enregistrer",
                Location = new Point(420, y + 40),
                Width = 220,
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
                Location = new Point(180, y + 40),
                Width = 220,
                Height = 42,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnAnnuler);

            Control[] ordreTabulation =
            {
                txtName, cbType, cbMaterial, txtDescription, txtPrix, txtStock, txtSeuil,
                txtUw, txtDimensions, txtCouleurs, cbCategorie, cbFournisseur,
                txtImage, btnParcourir, chkActive, btnAnnuler, btnEnregistrer
            };

            for (int i = 0; i < ordreTabulation.Length; i++)
            {
                ordreTabulation[i].TabIndex = i;
            }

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
                Width = 340,
                Font = new Font("Segoe UI", 10.5F)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            return txt;
        }

        private ComboBox CreerCombo(string libelle, int y, ElementListe[] elements)
        {
            Label lbl = new Label
            {
                Text = libelle,
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            ComboBox cb = new ComboBox
            {
                Location = new Point(180, y - 2),
                Width = 340,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cb.Items.AddRange(elements);
            if (cb.Items.Count > 0)
            {
                cb.SelectedIndex = 0;
            }

            this.Controls.Add(lbl);
            this.Controls.Add(cb);
            return cb;
        }

        private static void SelectionnerCode(ComboBox cb, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return;
            }

            for (int i = 0; i < cb.Items.Count; i++)
            {
                ElementListe el = cb.Items[i] as ElementListe;
                if (el != null && string.Equals(el.Code, code, StringComparison.OrdinalIgnoreCase))
                {
                    cb.SelectedIndex = i;
                    return;
                }
            }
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

            txtName.Text = Convert.ToString(ligne["name"]);
            SelectionnerCode(cbType, Convert.ToString(ligne["type"]));
            SelectionnerCode(cbMaterial, Convert.ToString(ligne["material"]));
            txtDescription.Text = Convert.ToString(ligne["description"]);
            txtPrix.Text = Convert.ToDecimal(ligne["prix_unitaire"]).ToString("0.00");
            txtStock.Text = Convert.ToString(ligne["stock"]);
            txtSeuil.Text = ligne["seuil"] == DBNull.Value
                ? "5"
                : Convert.ToString(ligne["seuil"]);
            txtUw.Text = Convert.ToString(ligne["uw"]);
            txtDimensions.Text = Convert.ToString(ligne["dimensions"]);
            txtCouleurs.Text = Convert.ToString(ligne["couleurs"]);
            txtImage.Text = Convert.ToString(ligne["image"]);
            chkActive.Checked = ligne["active"] == DBNull.Value || Convert.ToBoolean(ligne["active"]);

            int idCategorie = ligne["categorie_id"] == DBNull.Value ? 0 : Convert.ToInt32(ligne["categorie_id"]);
            int idFournisseur = ligne["fournisseur_id"] == DBNull.Value ? 0 : Convert.ToInt32(ligne["fournisseur_id"]);

            cbCategorie.SelectedValue = idCategorie;
            cbFournisseur.SelectedValue = idFournisseur;

            AfficherApercu(txtImage.Text);
        }

        private void BtnParcourir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogue = new OpenFileDialog())
            {
                dialogue.Title = "Choisir l'image du produit";
                dialogue.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp|Tous les fichiers|*.*";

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
            string motif = @"^\d{1,7}([.,]\d{1,2})?$";

            if (!Regex.IsMatch(txtPrix.Text.Trim(), motif))
            {
                errorProvider.SetError(txtPrix, "Prix invalide (ex : 650,00).");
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

        private void TxtSeuil_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int seuil;

            if (!int.TryParse(txtSeuil.Text.Trim(), out seuil) || seuil < 0)
            {
                errorProvider.SetError(txtSeuil,
                    "Le seuil doit être un nombre entier positif (0 pour désactiver l'alerte).");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txtSeuil, string.Empty);
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            // Évite le double enregistrement si l'utilisateur double-clique.
            if (!btnEnregistrer.Enabled)
            {
                return;
            }

            btnEnregistrer.Enabled = false;
            errorProvider.SetError(txtName, string.Empty);

            bool saisieValide = this.ValidateChildren();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider.SetError(txtName, "La désignation est obligatoire.");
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
                string name = txtName.Text.Trim();
                string type = ((ElementListe)cbType.SelectedItem)?.Code ?? "autre";
                string material = ((ElementListe)cbMaterial.SelectedItem)?.Code ?? "autre";
                string description = txtDescription.Text.Trim();
                decimal prix = Convert.ToDecimal(txtPrix.Text.Trim().Replace('.', ','));
                int stock = Convert.ToInt32(txtStock.Text.Trim());
                int seuil = Convert.ToInt32(txtSeuil.Text.Trim());
                string uw = txtUw.Text.Trim();
                string dimensions = txtDimensions.Text.Trim();
                string couleurs = txtCouleurs.Text.Trim();
                string image = txtImage.Text.Trim();
                bool active = chkActive.Checked;
                int idCategorie = Convert.ToInt32(cbCategorie.SelectedValue ?? 0);
                int idFournisseur = Convert.ToInt32(cbFournisseur.SelectedValue ?? 0);

                if (idProduit.HasValue)
                {
                    GestionProduits.modifier(idProduit.Value, name, type, material, description,
                                             prix, stock, seuil, uw, dimensions, couleurs, image,
                                             active, idCategorie, idFournisseur);
                    IdProduitEnregistre = idProduit.Value;
                }
                else
                {
                    IdProduitEnregistre = GestionProduits.ajouter(
                        name, type, material, description, prix, stock, seuil, uw, dimensions,
                        couleurs, image, active, idCategorie, idFournisseur);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Enregistrement produit", ex);
                MessageBox.Show("L'enregistrement a échoué :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEnregistrer.Enabled = true;
            }
        }

        private sealed class ElementListe
        {
            public string Code { get; }
            private string Libelle { get; }

            public ElementListe(string code, string libelle)
            {
                Code = code;
                Libelle = libelle;
            }

            public override string ToString()
            {
                return Libelle;
            }
        }
    }
}
