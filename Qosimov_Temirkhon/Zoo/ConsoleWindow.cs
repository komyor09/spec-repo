using System.Runtime.InteropServices;

namespace Zoo;

/// <summary>Разворачивает окно консоли на весь экран (только Windows).</summary>
public static class ConsoleWindow
{
    private const int SwMaximize = 3; // команда «развернуть» для ShowWindow

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    public static void Maximize()
    {
        // На других системах и при выводе в файл ничего не делаем
        if (!OperatingSystem.IsWindows() || Console.IsOutputRedirected)
            return;

        IntPtr handle = GetConsoleWindow();
        if (handle != IntPtr.Zero)
            ShowWindow(handle, SwMaximize);
    }
}