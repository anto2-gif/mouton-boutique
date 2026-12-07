using System.Data;
using System.Windows.Forms;

namespace MoutonBoutique
{
    /// <summary>
    /// Liaison d'un jeu de données à une liste déroulante.
    /// Les contrôles communs (grille, dimensionnement) sont dans OutilsUi.
    /// </summary>
    internal static class GestionInterface
    {
        public static void remplirComboBox(ComboBox maComboBox, DataTable maDataTable,
                                           string displayMember, string valueMember)
        {
            maComboBox.DataSource = maDataTable;
            maComboBox.DisplayMember = displayMember;
            maComboBox.ValueMember = valueMember;
        }
    }
}
