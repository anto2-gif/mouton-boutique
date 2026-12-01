using System;
using System.Drawing;
using System.Windows.Forms;
using GestionBD.MySQL;
using MySqlConnector;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire d'authentification sécurisée.
    ///
    /// Les identifiants sont vérifiés dans la table users (PBKDF2-HMAC-SHA256,
    /// 100 000 itérations). Aucun compte de démonstration n'est intégré.
    /// Si aucun administrateur n'existe en base au lancement, l'assistant de
    /// configuration du premier administrateur est proposé automatiquement.
    /// </summary>
    public class FrmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private int tentatives;
        private bool verificationPremierLancementEffectuee;

        /// <summary>Utilisateur authentifié (null tant que la connexion échoue).</summary>
        public Utilisateur UtilisateurConnecte { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Connexion - Mouton Boutique";
            this.ClientSize = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Panel pnlBandeau = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Color.FromArgb(18, 32, 50)
            };

            Label lblMarque = new Label
            {
                Text = "🏪 MOUTON BOUTIQUE",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBandeau.Controls.Add(lblMarque);
            this.Controls.Add(pnlBandeau);

            Label lblTitle = new Label
            {
                Text = "🔒 Connexion sécurisée",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(40, 118),
                ForeColor = Color.FromArgb(22, 45, 75)
            };
            this.Controls.Add(lblTitle);

            Label lblUser = new Label
            {
                Text = "Identifiant",
                Location = new Point(40, 165),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            txtUsername = new TextBox
            {
                Location = new Point(40, 190),
                Width = 370,
                Font = new Font("Segoe UI", 12F)
            };

            Label lblPass = new Label
            {
                Text = "Mot de passe",
                Location = new Point(40, 235),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            txtPassword = new TextBox
            {
                Location = new Point(40, 260),
                Width = 370,
                PasswordChar = '•',
                ShortcutsEnabled = false,
                Font = new Font("Segoe UI", 12F)
            };

            btnLogin = new Button
            {
                Text = "Se connecter",
                Location = new Point(40, 315),
                Width = 370,
                Height = 45,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            lblError = new Label
            {
                ForeColor = Color.FromArgb(192, 57, 43),
                Location = new Point(40, 368),
                Size = new Size(370, 42),
                Visible = false,
                Font = new Font("Segoe UI", 9F)
            };

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblError);

            this.AcceptButton = btnLogin;
            this.Shown += FrmLogin_Shown;
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            if (verificationPremierLancementEffectuee)
            {
                txtUsername.Focus();
                return;
            }

            verificationPremierLancementEffectuee = true;

            try
            {
                if (GestionUtilisateurs.NombreAdministrateurs() == 0)
                {
                    using (FrmAjoutModifUser init = new FrmAjoutModifUser(initialisationPremierAdmin: true))
                    {
                        if (init.ShowDialog(this) == DialogResult.OK &&
                            !string.IsNullOrEmpty(init.IdentifiantCree))
                        {
                            txtUsername.Text = init.IdentifiantCree;
                            txtPassword.Focus();
                            return;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Si la base est inaccessible au lancement, la gestion d'erreur
                // s'affichera proprement lors de la tentative de connexion.
            }

            txtUsername.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                AfficherErreur("Veuillez saisir votre identifiant et votre mot de passe.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                Utilisateur utilisateur = GestionUtilisateurs.verifierIdentifiants(
                    txtUsername.Text.Trim(), txtPassword.Text);

                if (utilisateur == null)
                {
                    tentatives++;
                    txtPassword.Text = string.Empty;
                    AfficherErreur("Identifiant ou mot de passe incorrect.");

                    if (tentatives >= 5)
                    {
                        btnLogin.Enabled = false;
                        txtUsername.Enabled = false;
                        txtPassword.Enabled = false;
                        AfficherErreur("Compte verrouillé après 5 tentatives infructueuses. Relancez l'application.");
                    }
                    else
                    {
                        txtPassword.Focus();
                    }

                    return;
                }

                UtilisateurConnecte = utilisateur;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException)
            {
                AfficherErreur("Base de données injoignable. Vérifiez que le service MySQL (WAMP) est démarré.");
            }
            catch (Exception ex)
            {
                AfficherErreur("Erreur inattendue : " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void AfficherErreur(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
