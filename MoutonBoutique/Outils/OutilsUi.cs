using System;
using System.Drawing;
using System.Windows.Forms;

namespace MoutonBoutique
{
    /// <summary>
    /// Contrôles et mise en page communs aux formulaires : une seule grille
    /// de lecture et des fenêtres qui tiennent dans l'écran du poste.
    /// </summary>
    internal static class OutilsUi
    {
        /// <summary>
        /// Grille de lecture seule utilisée par toutes les listes de l'application.
        /// </summary>
        public static DataGridView CreerGrille()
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
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36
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

        /// <summary>
        /// Applique une taille de fenêtre qui reste dans la zone utile de
        /// l'écran (barre des tâches exclue).
        ///
        /// Sur un portable 1366×768, une fenêtre de 1240×760 centrée dépassait
        /// par le bas : la barre des totaux et les boutons de validation
        /// devenaient inaccessibles.
        /// </summary>
        /// <param name="form">Fenêtre à dimensionner</param>
        /// <param name="tailleSouhaitee">Taille de zone client souhaitée</param>
        /// <param name="tailleMinimale">Taille minimale acceptable</param>
        public static void AjusterTaille(Form form, Size tailleSouhaitee, Size tailleMinimale)
        {
            Rectangle zone = Screen.FromControl(form).WorkingArea;

            int largeur = Math.Min(tailleSouhaitee.Width, zone.Width - 40);
            int hauteur = Math.Min(tailleSouhaitee.Height, zone.Height - 40);

            form.ClientSize = new Size(largeur, hauteur);
            form.MinimumSize = new Size(Math.Min(tailleMinimale.Width, largeur),
                                        Math.Min(tailleMinimale.Height, hauteur));
        }
    }
}
