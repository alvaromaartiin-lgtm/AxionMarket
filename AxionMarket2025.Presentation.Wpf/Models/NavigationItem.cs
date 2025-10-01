namespace AxionMarket2025.Presentation.Wpf.Models;

public class NavigationItem
{
    public NavigationItem(string nombre, string categoria, string clave)
    {
        Nombre = nombre;
        Categoria = categoria;
        Clave = clave;
    }

    public string Nombre { get; }
    public string Categoria { get; }
    public string Clave { get; }
}
