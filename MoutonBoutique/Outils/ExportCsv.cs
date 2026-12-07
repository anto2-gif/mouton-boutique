using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MoutonBoutique
{
    /// <summary>
    /// Export d'une grille (colonnes visibles) au format CSV compatible
    /// avec le tableur : séparateur « ; », encodage UTF-8 avec BOM.
    /// </summary>
    internal static class ExportCsv
    {
        /// <summary>
        /// Écrit les lignes affichées de la grille dans le fichier demandé.
        /// </summary>
        /// <returns>Nombre de lignes exportées.</returns>
        public static int Exporter(DataGridView grille, string chemin)
        {
            if (grille == null || grille.Columns.Count == 0)
            {
                throw new InvalidOperationException("La grille est vide : rien à exporter.");
            }

            StringBuilder contenu = new StringBuilder();
            int nbColonnes = 0;

            foreach (DataGridViewColumn colonne in grille.Columns)
            {
                if (!colonne.Visible)
                {
                    continue;
                }

                if (nbColonnes > 0)
                {
                    contenu.Append(';');
                }

                contenu.Append(Echapper(string.IsNullOrWhiteSpace(colonne.HeaderText)
                    ? colonne.Name
                    : colonne.HeaderText));
                nbColonnes++;
            }

            contenu.AppendLine();

            int nbLignes = 0;

            foreach (DataGridViewRow ligne in grille.Rows)
            {
                if (ligne.IsNewRow)
                {
                    continue;
                }

                int nbCellules = 0;

                foreach (DataGridViewColumn colonne in grille.Columns)
                {
                    if (!colonne.Visible)
                    {
                        continue;
                    }

                    DataGridViewCell cellule = ligne.Cells[colonne.Index];
                    object valeur = cellule.FormattedValue ?? cellule.Value;

                    if (nbCellules > 0)
                    {
                        contenu.Append(';');
                    }

                    contenu.Append(Echapper(Convertir(valeur)));
                    nbCellules++;
                }

                contenu.AppendLine();
                nbLignes++;
            }

            File.WriteAllText(chemin, contenu.ToString(), new UTF8Encoding(true));
            return nbLignes;
        }

        private static string Convertir(object valeur)
        {
            if (valeur == null || valeur == DBNull.Value)
            {
                return string.Empty;
            }

            if (valeur is DateTime)
            {
                return ((DateTime)valeur).ToString("dd/MM/yyyy HH:mm");
            }

            if (valeur is decimal)
            {
                return ((decimal)valeur).ToString("N2");
            }

            return Convert.ToString(valeur);
        }

        private static string Echapper(string valeur)
        {
            string texte = valeur ?? string.Empty;

            if (texte.IndexOfAny(new[] { ';', '"', '\r', '\n' }) >= 0)
            {
                return "\"" + texte.Replace("\"", "\"\"") + "\"";
            }

            return texte;
        }
    }
}
