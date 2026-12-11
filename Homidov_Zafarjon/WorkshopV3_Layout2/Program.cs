using RepairWorkshop_OOP_V3.Forms;

namespace RepairWorkshop_OOP_V3;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
