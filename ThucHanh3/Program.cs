global using ThucHanh3.Chung;

namespace ThucHanh3;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormChinh());
    }
}
