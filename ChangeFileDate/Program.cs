using System;
using System.IO;
using System.Windows.Forms;
using ChangeFileDate.Forms;
using ChangeFileDate.Services;

namespace ChangeFileDate
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 &&
                string.Equals(args[0], "--unregister", StringComparison.OrdinalIgnoreCase))
            {
                UnregisterContextMenuAndShowResult();
                return;
            }

            if (args.Length == 0)
            {
                OfferContextMenuRegistration();
                return;
            }

            string path = args[0];

            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "Die Datei wurde nicht gefunden:\r\n\r\n" + path,
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new DateDialog(path));
        }

        private static void OfferContextMenuRegistration()
        {
            if (ContextMenuService.IsRegistered())
            {
                MessageBox.Show(
                    "Der Kontextmenüeintrag \"" + AppInfo.ContextMenuText + "\" ist bereits eingerichtet.\r\n\r\n" +
                    "Zum Entfernen kann im Änderungsdialog die Schaltfläche \"Unregister from Menue\" verwendet werden.",
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Soll der Kontextmenüeintrag \"" + AppInfo.ContextMenuText + "\" für Dateien eingerichtet werden?\r\n\r\n" +
                "Dafür sind keine Administratorrechte erforderlich.",
                AppInfo.Name,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button1);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                ContextMenuService.Register();

                MessageBox.Show(
                    "Der Kontextmenüeintrag wurde eingerichtet.\r\n\r\n" +
                    "Unter Windows 11 ist er gegebenenfalls unter \"Weitere Optionen anzeigen\" zu finden.",
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Der Kontextmenüeintrag konnte nicht eingerichtet werden.\r\n\r\n" + ex.Message,
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void UnregisterContextMenuAndShowResult()
        {
            try
            {
                bool removed = ContextMenuService.Unregister();

                MessageBox.Show(
                    removed
                        ? "Der Kontextmenüeintrag wurde entfernt."
                        : "Der Kontextmenüeintrag ist nicht registriert.",
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Der Kontextmenüeintrag konnte nicht entfernt werden.\r\n\r\n" + ex.Message,
                    AppInfo.Name,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
