using System;
using System.IO;
using System.Text;

namespace MoutonBoutique
{
    /// <summary>
    /// Journal d'application : erreurs et événements horodatés.
    ///
    /// Les messages sont écrits dans logs/app.log, à côté de l'exécutable.
    /// Le fichier est limité à 1 Mo : il est alors renommé app.log.1 avant
    /// de recommencer (une seule génération conservée).
    /// </summary>
    internal static class Journal
    {
        private const long TailleMaximale = 1024 * 1024;
        private static readonly object verrou = new object();

        /// <summary>Dossier du journal (logs, à côté de l'exécutable).</summary>
        public static string Dossier
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"); }
        }

        /// <summary>Chemin du fichier de journal.</summary>
        public static string CheminFichier
        {
            get { return Path.Combine(Dossier, "app.log"); }
        }

        public static void Info(string message)
        {
            Ecrire("INFO", message);
        }

        public static void Avertissement(string message)
        {
            Ecrire("ATTENTION", message);
        }

        public static void Erreur(string contexte, Exception ex)
        {
            if (ex == null)
            {
                Ecrire("ERREUR", contexte);
                return;
            }

            Ecrire("ERREUR", contexte + " -> " + ex.GetType().Name + " : " + ex.Message);
        }

        private static void Ecrire(string niveau, string message)
        {
            try
            {
                lock (verrou)
                {
                    Directory.CreateDirectory(Dossier);

                    if (File.Exists(CheminFichier) &&
                        new FileInfo(CheminFichier).Length > TailleMaximale)
                    {
                        File.Copy(CheminFichier, CheminFichier + ".1", true);
                        File.Delete(CheminFichier);
                    }

                    string ligne = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                                    "  " + niveau.PadRight(9) + "  " + message;

                    File.AppendAllText(CheminFichier, ligne + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (Exception)
            {
                // Le journal ne doit jamais faire échouer l'application.
            }
        }
    }
}
