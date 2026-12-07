using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace MoutonBoutique
{
    /// <summary>
    /// Formulaire d'ajout et de modification d'une catégorie.
    /// Le même écran sert aux deux opérations : si un identifiant est fourni,
    /// le libellé est prérempli et l'enregistrement effectue un UPDATE.
    /// </summary>
    public class FrmAjoutModifCategorie : Form
    {
        private readonly int? idCategorie;

        private TextBox txtLibelle;
        private Button btnEnregistrer;
        private Button btnAnnuler;
        private ErrorProvider errorProvider;

        /// <summary>Identifiant de la catégorie enregistrée (0 en cas d'échec).</summary>
        public int IdCategorieEnregistree { get; private set; }

        public FrmAjoutModifCategorie(int? idCategorie = null)
        {
            this.idCategorie = idCategorie;
            InitializeComponent();

            if (idCategorie.HasValue)
            {
                ChargerCategorie(idCategorie.Value);
            }
        }

        private void InitializeComponent()
        {
            this.Text = idCategorie.HasValue ? "Renommer une catégorie" : "Nouvelle catégorie";
            this.ClientSize = new Size(460, 240);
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
                Text = idCategorie.HasValue ? "🏷️ Renommer la catégorie" : "🏷️ Nouvelle catégorie",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 18),
                ForeColor = Color.FromArgb(22, 45, 75)
            };
            this.Controls.Add(lblTitle);

            Label lblLibelle = new Label
            {
                Text = "Libellé *",
                Location = new Point(30, 78),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            txtLibelle = new TextBox
            {
                Location = new Point(120, 76),
                Width = 300,
                Font = new Font("Segoe UI", 11F),
                MaxLength = 50
            };

            this.Controls.Add(lblLibelle);
            this.Controls.Add(txtLibelle);

            btnEnregistrer = new Button
            {
                Text = "💾 Enregistrer",
                Location = new Point(210, 140),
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

            btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(30, 140),
                Width = 170,
                Height = 42,
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;

            this.Controls.Add(btnAnnuler);
            this.Controls.Add(btnEnregistrer);

            Control[] ordreTabulation = { txtLibelle, btnAnnuler, btnEnregistrer };

            for (int i = 0; i < ordreTabulation.Length; i++)
            {
                ordreTabulation[i].TabIndex = i;
            }

            this.AcceptButton = btnEnregistrer;
            this.CancelButton = btnAnnuler;
        }

        private void ChargerCategorie(int id)
        {
            DataRow ligne = GestionCategories.getTupleById(id);

            if (ligne == null)
            {
                MessageBox.Show("Cette catégorie n'existe plus.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            txtLibelle.Text = Convert.ToString(ligne["libelle"]);
        }

        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            // Évite le double enregistrement si l'utilisateur double-clique.
            if (!btnEnregistrer.Enabled)
            {
                return;
            }

            btnEnregistrer.Enabled = false;

            try
            {
                string libelle = txtLibelle.Text.Trim();
                int id = idCategorie ?? 0;

                if (!GestionCategories.LibelleDisponible(libelle, id))
                {
                    errorProvider.SetError(txtLibelle,
                        "Le libellé est obligatoire (50 caractères maximum) et ne doit pas être déjà utilisé.");
                    MessageBox.Show("Le libellé saisi n'est pas valide : il est vide, trop long ou déjà utilisé.",
                                    "Saisie incorrecte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLibelle.Focus();
                    return;
                }

                if (idCategorie.HasValue)
                {
                    GestionCategories.modifier(idCategorie.Value, libelle);
                    IdCategorieEnregistree = idCategorie.Value;
                }
                else
                {
                    IdCategorieEnregistree = GestionCategories.ajouter(libelle);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Journal.Erreur("Enregistrement catégorie", ex);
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
