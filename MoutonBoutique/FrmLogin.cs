using System;
using System.Drawing;
using System.Windows.Forms;
using GestionBD.MySQL;
using MySqlConnector;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire d'authentification.
    ///
    /// Les identifiants sont vérifiés dans la table users (mot de passe haché
    /// en PBKDF2). Le rôle retourné détermine ensuite le compte MySQL utilisé
    /// par l'application : administrateur (tous droits) ou vendeur (lecture et
    /// procédures de commande uniquement).
    /// </summary>
    public class FrmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private int tentatives;

        /// <summary>Utilisateur authentifié (null tant que la connexion échoue).</summary>
        public Utilisateur UtilisateurConnecte { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Connexion - Mouton Boutique";
            this.ClientSize = new Size(460, 430);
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
                Text = "🔒 Connexion à l'application",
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
                Font = new Font("Segoe UI", 12F)
            };

            btnLogin = new Button
            {
                Text = "Se connecter",
                Location = new Point(40, 310),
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
                Location = new Point(40, 362),
                Size = new Size(370, 40),
                Visible = false,
                Font = new Font("Segoe UI", 9F)
            };

            LinkLabel lnkComptes = new LinkLabel
            {
                Text = "Comptes de démonstration",
                Location = new Point(40, 395),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                LinkColor = Color.FromArgb(120, 130, 140)
            };
            lnkComptes.LinkClicked += (s, e) => MessageBox.Show(
                "Comptes disponibles :\n\n" +
                "• grandChef / Admin@2026  (administrateur)\n" +
                "• petitChef / Vendeur@2026  (vendeur)\n" +
                "• commercial / Vente@2026  (vendeur)",
                "Comptes de démonstration",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblError);
            this.Controls.Add(lnkComptes);

            this.AcceptButton = btnLogin;
            this.Shown += (s, e) => txtUsername.Focus();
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
                    AfficherErreur("Identifiant ou mot de passe incorrect.");

                    if (tentatives >= 5)
                    {
                        btnLogin.Enabled = false;
                        AfficherErreur("Trop de tentatives. Relancez l'application.");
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
