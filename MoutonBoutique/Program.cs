using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace MoutonBoutique
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        ///
        /// Lancement normal : authentification, puis fenêtre principale.
        /// Après une déconnexion, l'écran de connexion réapparaît.
        ///
        /// Mode vérification : MoutonBoutique.exe --selftest
        /// exécute une série de contrôles (base, procédures, triggers, droits)
        /// et écrit le résultat dans le fichier selftest.log.
        ///
        /// MoutonBoutique.exe --smokeui vérifie la construction de tous les
        /// formulaires et la génération du PDF (rapport dans smokeui.log).
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length > 0 &&
                string.Equals(args[0], "--selftest", StringComparison.OrdinalIgnoreCase))
            {
                Environment.ExitCode = AutoTest.Executer();
                return;
            }

            if (args != null && args.Length > 0 &&
                string.Equals(args[0], "--smokeui", StringComparison.OrdinalIgnoreCase))
            {
                Environment.ExitCode = SmokeUi.Executer();
                return;
            }

            CultureInfo culture = new CultureInfo("fr-FR");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    using (FrmDemarrage principal = new FrmDemarrage(login.UtilisateurConnecte))
                    {
                        Application.Run(principal);

                        if (!principal.DeconnexionDemandee)
                        {
                            return;
                        }
                    }
                }
            }
        }
    }
}
