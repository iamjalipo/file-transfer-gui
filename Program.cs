using System.Windows.Forms;

namespace Win95Copy;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        // Intentionally skip Application.EnableVisualStyles() to preserve classic Win95 aesthetic.
        Application.SetCompatibleTextRenderingDefault(false);

        if (args.Length >= 1 && string.Equals(args[0], "--demo", StringComparison.OrdinalIgnoreCase))
        {
            Application.Run(new CopyProgressForm(TransferMode.Copy, [], "", demoMode: true));
            return;
        }

        if (args.Length >= 2 && string.Equals(args[0], "--sendto", StringComparison.OrdinalIgnoreCase))
        {
            string[] sources = args[1..];
            using var folderDlg = new FolderBrowserDialog
            {
                Description = "Select destination folder for Win95 Copy"
            };
            if (folderDlg.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(folderDlg.SelectedPath))
            {
                Application.Run(new CopyProgressForm(TransferMode.Copy, sources, folderDlg.SelectedPath));
            }
            return;
        }

        if (args.Length >= 3 &&
            (string.Equals(args[0], "--copy", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(args[0], "--move", StringComparison.OrdinalIgnoreCase)))
        {
            TransferMode mode = string.Equals(args[0], "--move", StringComparison.OrdinalIgnoreCase)
                ? TransferMode.Move
                : TransferMode.Copy;
            string destination = args[1];
            string[] sources = args[2..];
            Application.Run(new CopyProgressForm(mode, sources, destination));
            return;
        }

        if (args.Length >= 1 && string.Equals(args[0], "--tray", StringComparison.OrdinalIgnoreCase))
        {
            Application.Run(new LauncherForm(startInTray: true));
            return;
        }

        Application.Run(new LauncherForm());
    }
}
