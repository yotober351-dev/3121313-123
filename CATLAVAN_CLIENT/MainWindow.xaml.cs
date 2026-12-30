using System.Diagnostics;
using System.Windows;

namespace CATLAVAN_CLIENT;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void LaunchButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Opens the official Minecraft Launcher. Microsoft sign-in and game
            // installation remain handled by the official launcher.
            Process.Start(new ProcessStartInfo
            {
                FileName = "minecraft-launcher:",
                UseShellExecute = true
            });
            StatusText.Text = "Открываем официальный Minecraft Launcher…";
        }
        catch
        {
            StatusText.Text = "Не найден Minecraft Launcher. Установи его из Microsoft Store или minecraft.net.";
            MessageBox.Show(
                "Не удалось открыть Minecraft Launcher. Установи официальный лаунчер Minecraft и попробуй снова.",
                "CATLAVAN CLIENT",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
