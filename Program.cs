using System.Windows.Forms;
using FuelManagementSystem.Forms;

namespace FuelManagementSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}
