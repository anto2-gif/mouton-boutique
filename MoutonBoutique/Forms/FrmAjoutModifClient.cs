using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire d'ajout ET de modification d'un client.
    /// Le même écran sert aux deux opérations : si un identifiant est fourni,
    /// les champs sont préremplis et l'enregistrement effectue un UPDATE.
    /// Les contrôles de saisie (expressions régulières + ErrorProvider) sont
    /// exécutés avant tout envoi en base.
    /// </summary>
    public class FrmAjoutModifClient : Form
    {
        private readonly Utilisateur utilisateur;
        private readonly int? idClient;

        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtRue;
        private TextBox txtCodePostal;
        private TextBox txtVille;
        private TextBox txtTel;
        private TextBox txtEmail;
        private Button btnEnregistrer;
        private Button btnAnnuler;
        private Label lblTitle;
        private ErrorProvider errorProvider;

        /// <summary>Identifiant du client enregistré (0 en cas d'échec).</summary>
        public int IdClientEnregistre { get; private set; }

        public FrmAjoutModifClient(Utilisateur utilisateur, int? idClient = null)
        {
            this.utilisateur = utilisateur;
            this.idClient = idClient;
            InitializeComponent();

            if (idClient.HasValue)
            {
                ChargerClient(idClient.Value);
            }
        }

        private void InitializeComponent()
        {
            this.Text = idClient.HasValue ? "Modifier un client" : "Nouveau client";
            this.ClientSize = new Size(520, 610);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            errorProvider = new ErrorProvider(this);
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblTitle = new Label
            {
                Text = idClient.HasValue ? "✏️ Modifier le client" : "👥 Nouveau client",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20),
                ForeColor = Color.FromArgb(22, 45, 75)
            };
            this.Controls.Add(lblTitle);

            int y = 70;
            txtNom = CreerChamp("Nom *", y); y += 62;
            txtPrenom = CreerChamp("Prénom *", y); y += 62;
            txtRue = CreerChamp("Rue", y); y += 62;
            txtCodePostal = CreerChamp("Code postal", y); y += 62;
            txtVille = CreerChamp("Ville", y); y += 62;
            txtTel = CreerChamp("Téléphone", y); y += 62;
            txtEmail = CreerChamp("E-mail", y); y += 62;

            txtNom.MaxLength = 50;
            txtPrenom.MaxLength = 50;
            txtRue.MaxLength = 255;
            txtVille.MaxLength = 255;
            txtCodePostal.MaxLength = 5;
            txtTel.MaxLength = 20;
            txtEmail.MaxLength = 120;

            txtEmail.Validating += TxtEmail_Validating;
            txtTel.Validating += TxtTel_Validating;
            txtCodePostal.Validating += TxtCodePostal_Validating;

            btnEnregistrer = new Button
            {
                Text = "💾 Enregistrer",
                Location = new Point(260, y + 6),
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
                Location = new Point(30, y + 6),
                Width = 200,
                Height = 42,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnAnnuler);

            Label lblObligatoire = new Label
            {
                Text = "* champs obligatoires",
                Location = new Point(30, y + 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblObligatoire);

            Control[] ordreTabulation =
            {
                txtNom, txtPrenom, txtRue, txtCodePostal, txtVille, txtTel, txtEmail,
                btnAnnuler, btnEnregistrer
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
                Width = 300,
                Font = new Font("Segoe UI", 11F)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            return txt;
        }

        private void ChargerClient(int id)
        {
            DataRow ligne = GestionClients.getTupleById(id);

            if (ligne == null)
            {
                MessageBox.Show("Ce client n'existe plus.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            txtNom.Text = Convert.ToString(ligne["nom"]);
            txtPrenom.Text = Convert.ToString(ligne["prenom"]);
            txtRue.Text = Convert.ToString(ligne["rue"]);
            txtCodePostal.Text = Convert.ToString(ligne["codePostal"]);
            txtVille.Text = Convert.ToString(ligne["ville"]);
            txtTel.Text = Convert.ToString(ligne["tel"]);
            txtEmail.Text = Convert.ToString(ligne["email"]);
        }

        #region contrôles de saisie

        private void TxtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            string motif = @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$";

            if (!string.IsNullOrWhiteSpace(txt.Text) && !Regex.IsMatch(txt.Text.Trim(), motif))
            {
                errorProvider.SetError(txt, "Format d'e-mail invalide (ex : nom@domaine.fr).");
                e.Cancel = true;
                return;
            }

            if (!string.IsNullOrWhiteSpace(txt.Text) &&
                GestionClients.emailExiste(txt.Text.Trim(), idClient ?? 0))
            {
                errorProvider.SetError(txt, "Cette adresse e-mail est déjà utilisée par un autre client.");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txt, string.Empty);
        }

        private void TxtTel_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            string motif = @"^(?:(?:\+|00)33|0)\s*[1-9](?:[\s.-]*\d{2}){4}$";

            if (!string.IsNullOrWhiteSpace(txt.Text) && !Regex.IsMatch(txt.Text.Trim(), motif))
            {
                errorProvider.SetError(txt, "Numéro invalide (ex : 06 12 34 56 78).");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txt, string.Empty);
        }

        private void TxtCodePostal_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            string motif = @"^[0-9]{5}$";

            if (!string.IsNullOrWhiteSpace(txt.Text) && !Regex.IsMatch(txt.Text.Trim(), motif))
            {
                errorProvider.SetError(txt, "Le code postal doit contenir exactement 5 chiffres.");
                e.Cancel = true;
                return;
            }

            errorProvider.SetError(txt, string.Empty);
        }

        #endregion

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            // Évite le double enregistrement si l'utilisateur double-clique.
            if (!btnEnregistrer.Enabled)
            {
                return;
            }

            btnEnregistrer.Enabled = false;
            errorProvider.SetError(txtNom, string.Empty);
            errorProvider.SetError(txtPrenom, string.Empty);

            bool saisieValide = this.ValidateChildren();

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                errorProvider.SetError(txtNom, "Le nom est obligatoire.");
                saisieValide = false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                errorProvider.SetError(txtPrenom, "Le prénom est obligatoire.");
                saisieValide = false;
            }

            if (!saisieValide)
            {
                MessageBox.Show("Veuillez corriger les erreurs signalées dans le formulaire.",
                                "Saisie incomplète", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CompteClient identifiantsCrees = null;

            try
            {
                string nom = txtNom.Text.Trim();
                string prenom = txtPrenom.Text.Trim();
                string rue = txtRue.Text.Trim();
                string codePostal = txtCodePostal.Text.Trim();
                string ville = txtVille.Text.Trim();
                string tel = txtTel.Text.Trim();
                string email = txtEmail.Text.Trim();

                if (idClient.HasValue)
                {
                    GestionClients.modifier(idClient.Value, nom, prenom, rue, codePostal,
                                            ville, tel, email);
                    IdClientEnregistre = idClient.Value;
                }
                else
                {
                    // Un client créé au magasin reçoit aussitôt son compte pour
                    // l'espace client du site (identifiant + mot de passe).
                    CompteClient compte = GestionClients.ajouterAvecCompte(nom, prenom, rue, codePostal,
                                                                          ville, tel, email);
                    IdClientEnregistre = compte.IdClient;
                    identifiantsCrees = compte;
                }

                if (identifiantsCrees != null)
                {
                    MessageBox.Show(
                        "Le client a été créé avec son compte du site.\r\n\r\n" +
                        "Identifiant : " + identifiantsCrees.Identifiant + "\r\n" +
                        "Mot de passe : " + identifiantsCrees.MotDePasse + "\r\n\r\n" +
                        "Communiquez ces informations au client : le mot de passe ne sera " +
                        "plus affiché et permet de se connecter à son espace sur le site.",
                        "Compte client créé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Enregistrement client", ex);
                MessageBox.Show("L'enregistrement a échoué :\n\n" + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEnregistrer.Enabled = true;
            }
        }
    }
}
