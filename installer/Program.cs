using System.Windows.Forms;

namespace Win95Copy;

internal static class SetupProgram
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.SetCompatibleTextRenderingDefault(false);

        string exeName = Path.GetFileNameWithoutExtension(Environment.ProcessPath ?? "");
        bool uninstallMode =
            args.Any(a => string.Equals(a, "--uninstall", StringComparison.OrdinalIgnoreCase)) ||
            string.Equals(exeName, "Uninstall", StringComparison.OrdinalIgnoreCase);

        Application.Run(new SetupForm(uninstallMode));
    }
}
