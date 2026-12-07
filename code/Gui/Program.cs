namespace Messenger.Gui;

using System;
using System.Windows.Forms;
using Messenger.Gui.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        MessengerContext context = new();
        context.SeedDemoData();

        Application.Run(new LoginForm(context));
    }
}
