using System;
using System.Drawing;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire sécurisé de création de compte ou de réinitialisation de mot de passe.
    /// Utilisé à la fois pour l'initialisation du premier administrateur (quand aucun
    /// compte admin n'existe en base) et pour la gestion des comptes par l'administrateur.
    /// </summary>
    public class FrmAjoutModifUser : Form
    {
        private readonly bool initialisationPremierAdmin;
        private readonly int? idUtilisateur;
        private readonly string identifiantExistant;

        private TextBox txtIdentifiant;
        private TextBox txtNom;
        private ComboBox cbRole;
        private TextBox txtMotDePasse;
        private TextBox txtConfirmation;
        private Button btnEnregistrer;
        private Button btnAnnuler;
        private ErrorProvider errorProvider;

        public string IdentifiantCree { get; private set; }

        public FrmAjoutModifUser(bool initialisationPremierAdmin = false,
                                 int? idUtilisateur = null,
                                 string identifiantExistant = null)
        {
            this.initialisationPremierAdmin = initialisationPremierAdmin;
            this.idUtilisateur = idUtilisateur;
            this.identifiantExistant = identifiantExistant;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            bool modeMotDePasseSeulement = idUtilisateur.HasValue;

            if (initialisationPremierAdmin)
            {
                this.Text = "Initialisation sécurisée - Premier administrateur";
            }
            else if (modeMotDePasseSeulement)
            {
                this.Text = "Réinitialiser le mot de passe";
            }
            else
            {
                this.Text = "Nouveau compte utilisateur";
            }

            this.ClientSize = new Size(520, modeMotDePasseSeulement ? 410 : 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            errorProvider = new ErrorProvider(this);
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            Panel pnlBandeau = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(18, 32, 50)
            };

            Label lblTitre = new Label
            {
                Text = initialisationPremierAdmin
                    ? "🛡️ Configuration du premier administrateur"
                    : (modeMotDePasseSeulement ? "🔑 Changer le mot de passe" : "👤 Créer un utilisateur"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBandeau.Controls.Add(lblTitre);
            this.Controls.Add(pnlBandeau);

            int y = 88;

            if (initialisationPremierAdmin)
            {
                Label lblInfo = new Label
                {
                    Text = "Aucun compte administrateur n'est présent dans la base.\nCréez votre compte administrateur personnel pour sécuriser l'accès.",
                    Location = new Point(30, y),
                    Size = new Size(460, 42),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(44, 62, 80)
                };
                this.Controls.Add(lblInfo);
                y += 48;
            }

            txtIdentifiant = CreerChamp("Identifiant *", y);
            txtIdentifiant.MaxLength = 120;
            if (modeMotDePasseSeulement)
            {
                txtIdentifiant.Text = identifiantExistant ?? string.Empty;
                txtIdentifiant.ReadOnly = true;
                txtIdentifiant.BackColor = Color.FromArgb(236, 240, 241);
            }
            y += 60;

            if (!modeMotDePasseSeulement)
            {
                txtNom = CreerChamp("Nom complet *", y);
                txtNom.MaxLength = 100;
                y += 60;

                Label lblRole = new Label
                {
                    Text = "Rôle *",
                    Location = new Point(30, y),
                    AutoSize = true,
                    ForeColor = Color.FromArgb(44, 62, 80)
                };
                cbRole = new ComboBox
                {
                    Location = new Point(30, y + 22),
                    Width = 450,
                    Font = new Font("Segoe UI", 10.5F),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cbRole.Items.Add(new ElementRole("admin", "Administrateur (tous droits)"));
                cbRole.Items.Add(new ElementRole("user", "Vendeur (consultation et commandes)"));
                cbRole.SelectedIndex = initialisationPremierAdmin ? 0 : 1;
                cbRole.Enabled = !initialisationPremierAdmin;

                this.Controls.Add(lblRole);
                this.Controls.Add(cbRole);
                y += 62;
            }

            txtMotDePasse = CreerChamp("Mot de passe *", y);
            txtMotDePasse.PasswordChar = '•';
            txtMotDePasse.ShortcutsEnabled = false;
            txtMotDePasse.MaxLength = 128;
            y += 60;

            txtConfirmation = CreerChamp("Confirmer le mot de passe *", y);
            txtConfirmation.PasswordChar = '•';
            txtConfirmation.ShortcutsEnabled = false;
            txtConfirmation.MaxLength = 128;
            y += 54;

            Label lblRegles = new Label
            {
                Text = "Exigence sécurité : 12 caractères minimum, avec majuscule, minuscule, chiffre et caractère spécial.",
                Location = new Point(30, y),
                Size = new Size(460, 36),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(95, 106, 118)
            };
            this.Controls.Add(lblRegles);
            y += 44;

            btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(30, y),
                Width = 210,
                Height = 42,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;

            btnEnregistrer = new Button
            {
                Text = "Enregistrer",
                Location = new Point(270, y),
                Width = 210,
                Height = 42,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEnregistrer.FlatAppearance.BorderSize = 0;
            btnEnregistrer.Click += BtnEnregistrer_Click;

            this.Controls.Add(btnAnnuler);
            this.Controls.Add(btnEnregistrer);

            Control[] ordreTabulation =
            {
                txtIdentifiant, txtNom, cbRole, txtMotDePasse, txtConfirmation,
                btnAnnuler, btnEnregistrer
            };

            for (int i = 0; i < ordreTabulation.Length; i++)
            {
                if (ordreTabulation[i] != null)
                {
                    ordreTabulation[i].TabIndex = i;
                }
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
                Location = new Point(30, y + 22),
                Width = 450,
                Font = new Font("Segoe UI", 11F)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            return txt;
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            // Évite le double enregistrement si l'utilisateur double-clique.
            if (!btnEnregistrer.Enabled)
            {
                return;
            }

            btnEnregistrer.Enabled = false;
            errorProvider.Clear();
            bool valide = true;

            if (!idUtilisateur.HasValue)
            {
                string identifiant = txtIdentifiant.Text.Trim();
                if (identifiant.Length < 3)
                {
                    errorProvider.SetError(txtIdentifiant, "L'identifiant doit contenir au moins 3 caractères.");
                    valide = false;
                }
                else if (GestionUtilisateurs.IdentifiantExiste(identifiant))
                {
                    errorProvider.SetError(txtIdentifiant, "Cet identifiant est déjà utilisé.");
                    valide = false;
                }

                if (string.IsNullOrWhiteSpace(txtNom.Text))
                {
                    errorProvider.SetError(txtNom, "Le nom complet est obligatoire.");
                    valide = false;
                }
            }

            string erreurMdp;
            if (!GestionUtilisateurs.MotDePasseRobuste(txtMotDePasse.Text, out erreurMdp))
            {
                errorProvider.SetError(txtMotDePasse, erreurMdp);
                valide = false;
            }

            if (!string.Equals(txtMotDePasse.Text, txtConfirmation.Text, StringComparison.Ordinal))
            {
                errorProvider.SetError(txtConfirmation, "Les deux mots de passe ne correspondent pas.");
                valide = false;
            }

            if (!valide)
            {
                return;
            }

            try
            {
                if (idUtilisateur.HasValue)
                {
                    GestionUtilisateurs.ChangerMotDePasse(idUtilisateur.Value, txtMotDePasse.Text);
                    IdentifiantCree = identifiantExistant;
                }
                else
                {
                    ElementRole roleSel = cbRole.SelectedItem as ElementRole;
                    string role = roleSel == null ? "user" : roleSel.Code;
                    string identifiant = txtIdentifiant.Text.Trim();

                    GestionUtilisateurs.CreerUtilisateur(
                        identifiant, txtNom.Text.Trim(), txtMotDePasse.Text, role);

                    IdentifiantCree = identifiant;
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Enregistrement compte utilisateur", ex);
                MessageBox.Show("Impossible d'enregistrer le compte :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEnregistrer.Enabled = true;
            }
        }

        private sealed class ElementRole
        {
            public string Code { get; }
            private string Libelle { get; }

            public ElementRole(string code, string libelle)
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
