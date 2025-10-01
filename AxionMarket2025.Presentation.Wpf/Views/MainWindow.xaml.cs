using System.Windows;
using System.Windows.Input;

namespace AxionMarket2025.Presentation.Wpf.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Ayuda_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Axion Market 2025\nVersión 1.0.0\nDesarrollado por el equipo Axion.", "Acerca de", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Cerrar_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }
}
